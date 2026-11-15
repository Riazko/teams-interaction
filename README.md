# Сервис «Взаимодействие проектных команд» (СВПК)

Репозиторий содержит исходный код и инфраструктурную конфигурацию для разработки и локального запуска сервиса «Взаимодействие проектных команд» (TeamProject).

## О проекте

СВПК — сервис для организации проектной деятельности студентов УрФУ. Он поддерживает взаимодействие участников проектных команд, кураторов и руководителей образовательных программ: работу с проектами, задачами, материалами и результатами.

Развитие экосистемы СВПК в рамках проекта включает три направления:

1. **Мобильная веб-версия сервиса.** Адаптация существующего интерфейса для телефонов и планшетов с сохранением визуальных решений текущей веб-версии.
2. **Система уведомлений.** Описание бизнес-процессов и пользовательских сценариев, определение значимых событий и интеграция СВПК с модулем рассылки уведомлений ДИТ УрФУ.
3. **Взаимодействие через мобильное приложение «УрФУ.Учёба».** Развитие мобильных сценариев, чтобы студент мог не только просматривать задачи и оценки, но и выполнять действия: выставлять оценки, оставлять комментарии и отправлять документы.

Требования и технологии новых интеграций согласовываются с ДИТ УрФУ.

## Технологический стек

| Часть | Технологии |
|---|---|
| Frontend веб-сервиса | Vue 3, Webpack, Bootstrap (частично) |
| Backend веб-сервиса | C#, .NET 8 |
| Аутентификация | Keycloak |
| База данных | PostgreSQL |
| Очереди сообщений | RabbitMQ |
| Поиск | Elasticsearch |
| Контейнеризация | Docker, Docker Compose |
| Макеты мобильной веб-версии | Figma |
| Мобильное приложение (направление проекта) | Flutter |
| Backend мобильного приложения (направление проекта) | Node.js, TypeScript |

> В текущем репозитории `backend/` и `frontend/` относятся к существующему веб-сервису. Наличие в описании проекта Flutter и Node.js/TypeScript не означает, что соответствующие исходники уже находятся в этом репозитории.

## Структура репозитория

```text
.
├── backend/                 # .NET 8 backend
│   ├── Dockerfile
│   ├── TeamProject.sln
│   └── src/
├── frontend/                # Vue 3 frontend
│   ├── Dockerfile
│   ├── package.json
│   ├── package-lock.json
│   ├── webpack.config.js
│   └── src/
├── docker/
│   ├── docker-compose.yml   # локальная инфраструктура и запуск приложения
│   └── .env.example        # шаблон переменных окружения
├── .gitignore
└── README.md
```

## Требования для запуска

- Docker Engine и Docker Compose v2;
- доступ к `nexus.urfu.ru` — Dockerfile обоих приложений использует образы и пакеты из Nexus УрФУ;
- параметры подключения к внешним интеграциям, которые обязательны для старта backend;
- свободные локальные порты: `8081`, `8080`, `5445`, `5672`, `15672`, `9200` (или изменённые значения в `.env`).

Проверить установку:

```bash
docker --version
docker compose version
```

## Настройка переменных окружения

Создайте локальный файл `docker/.env` на основе шаблона.

Linux / macOS:

```bash
cp docker/.env.example docker/.env
```

Windows PowerShell:

```powershell
Copy-Item docker/.env.example docker/.env
```

Откройте `docker/.env` и замените все `CHANGE_ME_*` на выданные значения. Не коммитьте этот файл в Git.

### Переменные frontend

- `KEYCKLOAK_URL` — адрес Keycloak;
- `KEYCKLOAK_REALM` — realm;
- `KEYCKLOAK_CLIENT_ID` — client ID;
- `LKP_URL` — адрес сервиса/раздела ЛКП;
- `TELEGRAM_BOT_NAME`, `CERTIFICATE_HOST` — дополнительные параметры frontend.

Написание `KEYCKLOAK` сохранено намеренно: именно такое имя использует исходный frontend.

Frontend Dockerfile передаёт эти значения в сборку. Они встраиваются в клиентский JavaScript, поэтому здесь нельзя хранить пароли, приватные ключи или другие секреты.

### Переменные backend

Для подключения к инфраструктуре используются группы:

- `DB_*` — PostgreSQL;
- `RABBITMQ_*` — RabbitMQ;
- `ELASTIC_*` — Elasticsearch;
- `JWT_ISSUER` — issuer Keycloak;
- `BASE_URL`, `STORAGE_PATH`, `LOG_PATH` — адрес приложения, файловое хранилище и логи.

В Docker Compose для backend используются имена сервисов `postgres`, `rabbitmq`, `elasticsearch` как сетевые адреса контейнеров. Не указывайте `localhost` в `DB_HOST`, `RABBITMQ_HOST` или `ELASTIC_HOST` внутри backend-контейнера: `localhost` там означает сам backend-контейнер.

**Обязательные дополнительные параметры, обнаруженные в исходном backend:**

- `LK_CONNECT_URL`;
- `LK_CONNECT_AUTH_KEY`;
- `LK_CONNECT_INCOMING_CHANNELS`;
- `LK_CONNECT_OUTGOING_CHANNEL_LKP`;
- `LK_CONNECT_OUTGOING_CHANNEL_CERT`;
- `RUNP_BASE_URL`;
- `RUNP_USERNAME`;
- `RUNP_PASSWORD`.

Они считываются при старте приложения в `GlobalAppSettingsConfigurator.cs` и `Program.cs`. Если их не задать, backend может завершиться с ошибкой ещё до обработки запросов. Получите значения у владельца интеграций. Не подставляйте случайные данные: непустое значение не гарантирует успешное подключение к внешнему сервису.

Дополнительно `STUDENT_SCHEDULE_*` и `TEACHER_SCHEDULE_*` используются для проверки пересечений встреч с расписанием; `GITLAB_*` относится к интеграции страницы команды. Их необходимость зависит от используемых функций и окружения.

## Запуск всего проекта через Docker Compose

Команды выполняются из корня репозитория — там, где лежат `backend/`, `frontend/` и `docker/`.

### 1. Проверить конфигурацию Compose

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml config
```

Если команда выводит итоговую конфигурацию без ошибок, Compose смог прочитать файл и переменные. Не публикуйте вывод команды, если в нём присутствуют секреты.

### 2. Собрать образы и запустить контейнеры

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml up -d --build
```

Первый запуск может занять время: Docker скачивает базовые образы и восстанавливает зависимости через Nexus.

### 3. Посмотреть состояние контейнеров

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml ps
```

### 4. Посмотреть логи

Все сервисы:

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml logs -f
```

Только backend:

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml logs -f backend
```

Только frontend:

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml logs -f frontend
```

Остановить просмотр логов: `Ctrl+C`. Контейнеры при этом продолжат работать.

### 5. Локальные адреса по умолчанию

| Компонент | Адрес |
|---|---|
| Frontend | http://localhost:8081 |
| Backend | http://localhost:8080 |
| RabbitMQ Management UI | http://localhost:15672 |
| Elasticsearch | http://localhost:9200 |
| PostgreSQL | `localhost:5445` |

Порты можно изменить в `docker/.env`. Для RabbitMQ Management и Elasticsearch используйте credentials, заданные в `.env`.

## Запуск frontend отдельно в режиме разработки

Для разработки интерфейса можно запустить webpack-dev-server на хостовой машине. Требуется Node.js версии 24 (как в Dockerfile) и npm.

Из каталога `frontend/`:

```bash
npm ci
```

Создайте `frontend/.env` и укажите frontend-переменные:

```dotenv
KEYCKLOAK_URL=https://keys.urfu.ru/auth/
KEYCKLOAK_REALM=test
KEYCKLOAK_CLIENT_ID=proedu-frontend-test
LKP_URL=https://domain.ru/location
TELEGRAM_BOT_NAME=
CERTIFICATE_HOST=
```

Затем:

```bash
npm start
```

Webpack dev server настроен на порт `8080`. Это может конфликтовать с опубликованным backend-портом Docker Compose. При одновременном запуске измените один из портов или запускайте frontend в Docker.

Дополнительные команды из `frontend/package.json`:

```bash
npm run build
npm run lint
npm run stylelint
```

## Запуск и сборка backend отдельно

Основной рекомендуемый способ запуска backend — Docker Compose: он поднимает PostgreSQL, RabbitMQ и Elasticsearch и передаёт конфигурацию в backend.

Для локальной сборки без Docker потребуется .NET 8 SDK, доступ к Nexus и все обязательные переменные окружения. Команды из корня репозитория:

```bash
dotnet restore backend/TeamProject.sln
dotnet build backend/TeamProject.sln -c Release
```

Запуск приложения напрямую:

```bash
dotnet run --project backend/src/TeamProject.App/TeamProject.App.csproj
```

Перед `dotnet run` нужно экспортировать те же переменные backend, что и для контейнера, но с адресами сервисов на хосте (например, PostgreSQL `localhost:5445`, RabbitMQ `localhost:5672`, Elasticsearch `http://localhost:9200`). Также должны быть доступны внешние интеграции. Для Windows PowerShell переменные задаются через `$env:NAME="value"`; для Linux/macOS — `export NAME="value"`.

## Проверка работоспособности

Команды ниже позволяют проверить контейнеры и инфраструктурные зависимости. Выполняйте их из корня репозитория.

### Проверка статуса и ошибок

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml ps
docker compose --env-file docker/.env -f docker/docker-compose.yml logs --tail=200 backend
docker compose --env-file docker/.env -f docker/docker-compose.yml logs --tail=100 frontend
```

Проверьте, что контейнеры не находятся в статусе `Exited` или `Restarting`.

### Проверка HTTP-доступности frontend и backend

Linux / macOS / Git Bash:

```bash
curl -I http://localhost:8081
curl -i http://localhost:8080
```

PowerShell:

```powershell
Invoke-WebRequest http://localhost:8081 -Method Head
Invoke-WebRequest http://localhost:8080
```

Frontend должен отдавать HTML-страницу. Для backend конкретный URL проверки здоровья в предоставленном исходном коде не подтверждён: ответ `404` на корневой `/` сам по себе не доказывает неисправность. Проверьте согласованный с backend-разработчиком endpoint или Swagger, если он включён в данном окружении.

### Проверка PostgreSQL

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml exec postgres pg_isready -U tpuser -d teamproject
```

Ожидаемый результат — сервер принимает подключения. Если вы меняли имя БД или пользователя в `.env`, используйте новые значения.

### Проверка RabbitMQ

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml exec rabbitmq rabbitmq-diagnostics -q ping
```

Ожидаемый результат — `Ping succeeded`.

### Проверка Elasticsearch

```bash
curl -u elastic http://localhost:9200/_cluster/health?pretty
```

Команда запросит пароль интерактивно не во всех терминалах. Надёжный вариант — подставить пароль из `.env` в локальной консоли, не отправляя его в переписку и не сохраняя в истории команд. В PowerShell:

```powershell
$env:ELASTIC_PASSWORD = "значение_из_docker/.env"
curl.exe -u "elastic:$env:ELASTIC_PASSWORD" "http://localhost:9200/_cluster/health?pretty"
Remove-Item Env:ELASTIC_PASSWORD
```

В ответе ожидается JSON со статусом кластера `green` или `yellow` для однод-node окружения. `red` означает проблему с кластером.

### Проверка итоговой сборки

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml build
```

Успешное завершение команды означает, что Docker смог собрать описанные образы. Это ещё не доказывает, что внешние интеграции, авторизация и бизнес-сценарии работают корректно.

## Тестовая база данных

В проекте передан отдельный архив с резервной копией тестовой базы. Его формат и версия PostgreSQL должны быть проверены до восстановления. Не загружайте backup в Git: он может содержать персональные или служебные данные.

Порядок восстановления согласуйте с backend-разработчиком или администратором БД. Важно выяснить формат дампа (`.sql` или custom `.dump`), версию PostgreSQL, наличие ролей и расширений. Не выполняйте `docker compose down -v` до сохранения нужных данных: эта команда удаляет Docker volumes.

## Остановка и очистка

Остановить контейнеры, сохранив данные:

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml down
```

Остановить контейнеры и удалить volumes (БД, Elasticsearch и локальные данные приложения):

```bash
docker compose --env-file docker/.env -f docker/docker-compose.yml down -v
```

Вторая команда необратимо удаляет локальные данные. Используйте её только если уверены, что данные больше не нужны.

## Известные ограничения и важные замечания

- Backend Dockerfile использует приватные образы `nexus.urfu.ru/dotnet/aspnet:8.0`, `nexus.urfu.ru/dotnet/sdk:8.0` и приватный NuGet feed. Frontend Dockerfile использует приватные Node/Nginx образы и npm registry. При ошибках загрузки сначала проверьте VPN/сеть и права доступа к Nexus.
- Внешние Keycloak, LKP, RUNP, LK Connect и другие интеграции должны быть доступны из среды запуска и иметь корректные credentials.
- Наличие переменной окружения не гарантирует доступность внешнего сервиса.
- `docker-compose.yml` предназначен для локальной разработки и тестирования, а не для production. Для production нужны TLS/reverse proxy, защищённое хранение секретов, резервное копирование, мониторинг и ограничение доступа к инфраструктурным портам.
- Не коммитьте `docker/.env`, frontend `.env`, токены, пароли, приватные ключи и дампы баз данных.

## Распределение ответственности

**DevOps**
- Docker Compose и инфраструктурные контейнеры;
- настройка окружений и секретов;
- доступ к Nexus;
- CI/CD и развёртывание;
- мониторинг и резервное копирование.

**Backend-разработчик**
- API и бизнес-логика;
- миграции и восстановление базы;
- конфигурация и тестирование внешних интеграций;
- согласование endpoint проверки здоровья.

**Frontend-разработчик**
- интерфейс Vue 3;
- переменные сборки;
- авторизация через Keycloak;
- проверка API-интеграции и адаптивной вёрстки.

## Цели и результаты проекта

Итоговая цель — развитие единой экосистемы СВПК: адаптивная мобильная веб-версия, система уведомлений и полноценные мобильные сценарии взаимодействия с проектом. Результаты этапов должны быть согласованы с ДИТ УрФУ, не конфликтовать с текущей архитектурой и сопровождаться документацией и тестированием.

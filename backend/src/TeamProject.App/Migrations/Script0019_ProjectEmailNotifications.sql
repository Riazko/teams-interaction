ALTER TABLE public.task_assignment_email_outbox
    ALTER COLUMN task_id DROP NOT NULL,
    ALTER COLUMN participant_id DROP NOT NULL,
    ADD COLUMN recipient_id uuid,
    ADD COLUMN subject text,
    ADD COLUMN message text,
    ADD COLUMN reminder_key text,
    ADD COLUMN meeting_id uuid,
    ADD COLUMN link_path text,
    ADD CONSTRAINT project_email_reminder_unique UNIQUE (reminder_key, recipient_id);

CREATE INDEX IF NOT EXISTS project_email_user_action_instance_date_idx
    ON public.user_action (instance_id, created_at DESC);

CREATE VIEW public.project_email_task_context AS
SELECT task.id, task.title, task.end_date, task.status, task.iteration_id,
       member.user_guid AS student_id, student.fullname AS student_name,
       COALESCE(project.external_curator_person_guid, subgroup.curator_guid) AS curator_id,
       instance.id AS instance_id, project.title AS project_title
FROM public.pe_task AS task
JOIN public.pe_member AS member ON member.id = task.executor_id AND NOT member.deleted
JOIN public."user" AS student ON student.person_id = member.user_guid
JOIN public.pe_iteration AS iteration ON iteration.id = task.iteration_id AND NOT iteration.is_deleted
JOIN public.project_instance AS instance ON instance.id = iteration.instance_id AND NOT instance.completed
JOIN public.project AS project ON project.id = instance.project_id
LEFT JOIN public.pe_project AS subgroup ON subgroup.id = member.project_id AND NOT subgroup.deleted
WHERE NOT task.deleted;

CREATE VIEW public.project_email_team AS
SELECT member.instance_id, member.user_guid, member.student_uuid,
       COALESCE(project.external_curator_person_guid, subgroup.curator_guid) AS curator_id
FROM public.pe_member AS member
JOIN public.project_instance AS instance ON instance.id = member.instance_id AND NOT instance.completed
JOIN public.project AS project ON project.id = instance.project_id
LEFT JOIN public.pe_project AS subgroup ON subgroup.id = member.project_id AND NOT subgroup.deleted
WHERE NOT member.deleted AND member.user_guid IS NOT NULL;

CREATE VIEW public.project_email_reminders AS
WITH local_day AS (SELECT (now() AT TIME ZONE 'Asia/Yekaterinburg')::date AS today),
team_recipients AS (
    SELECT instance_id, user_guid AS recipient_id, false AS is_curator FROM public.project_email_team
    UNION
    SELECT instance_id, curator_id, true FROM public.project_email_team WHERE curator_id IS NOT NULL
)
SELECT concat('task:', task.id, ':', task.student_id, ':', task.end_date, ':', task.end_date - today) AS reminder_key,
       recipient.id AS recipient_id,
       'Приближается срок задачи в СВПК'::text AS subject,
       concat('Задача «', task.title, '». Исполнитель: ', task.student_name,
              '. Срок — ', to_char(task.end_date, 'DD.MM.YYYY'),
              CASE WHEN recipient.id = task.student_id THEN '. Проверьте, что успеваете завершить задачу.'
                   ELSE '. Проверьте прогресс и при необходимости свяжитесь с исполнителем.' END) AS message
FROM public.project_email_task_context AS task
CROSS JOIN local_day
CROSS JOIN LATERAL (SELECT DISTINCT id FROM unnest(ARRAY[task.student_id, task.curator_id]) AS users(id)) AS recipient
WHERE task.status IS DISTINCT FROM 3 AND task.end_date - today IN (1, 3) AND recipient.id IS NOT NULL
UNION ALL
SELECT concat('iteration:', iteration.id, ':', iteration.date_end, ':', iteration.date_end - today),
       recipient.recipient_id, 'Скоро завершится итерация в СВПК',
       concat('Итерация «', iteration.title, '» завершится ', to_char(iteration.date_end, 'DD.MM.YYYY'),
              '. Открытые задачи: ', string_agg(DISTINCT task.title, ', ' ORDER BY task.title),
              CASE WHEN recipient.is_curator THEN '. Проверьте прогресс команды.' ELSE '. Проверьте свои задачи.' END)
FROM public.pe_iteration AS iteration
JOIN team_recipients AS recipient ON recipient.instance_id = iteration.instance_id
JOIN public.project_email_task_context AS task ON task.iteration_id = iteration.id
    AND task.status IS DISTINCT FROM 3
    AND (recipient.is_curator OR task.student_id = recipient.recipient_id)
CROSS JOIN local_day
WHERE NOT iteration.is_deleted AND iteration.date_end - today IN (1, 7)
GROUP BY iteration.id, iteration.date_end, iteration.title, today, recipient.recipient_id, recipient.is_curator
UNION ALL
SELECT concat('grading:', iteration.id, ':', iteration.grading_period_ending, ':', iteration.grading_period_ending - today),
       member.curator_id, 'Скоро завершится оценивание в СВПК',
       concat('Итерация «', iteration.title, '». Срок выставления оценок — ',
              to_char(iteration.grading_period_ending, 'DD.MM.YYYY'), '. Студентов без оценки: ',
              count(DISTINCT member.student_uuid), '. Выставьте оставшиеся оценки в СВПК.')
FROM public.pe_iteration AS iteration
JOIN public.project_instance AS instance ON instance.id = iteration.instance_id AND NOT instance.grading_closed
JOIN public.project_email_team AS member ON member.instance_id = instance.id
CROSS JOIN local_day
WHERE NOT iteration.is_deleted AND member.curator_id IS NOT NULL AND member.student_uuid IS NOT NULL
  AND iteration.grading_period_ending - today IN (1, 3)
  AND NOT EXISTS (
    SELECT 1 FROM public.pe_estimation_curator2student AS grade
    WHERE grade.iteration_id = iteration.id AND grade.student_id = member.student_uuid AND grade.score IS NOT NULL
  )
GROUP BY iteration.id, iteration.grading_period_ending, iteration.title, today, member.curator_id
UNION ALL
SELECT DISTINCT concat('protection:', protection.instance_id, ':', protection.protection_date, ':',
                       protection.begin_time, ':', protection.protection_date - today),
       recipient.recipient_id, 'Приближается защита проекта в СВПК',
       concat('Защита проекта «', project.title, '» состоится ', to_char(protection.protection_date, 'DD.MM.YYYY'),
              ' в ', to_char(protection.begin_time, 'HH24:MI'), '. Место: ', protection.location, '. Проверьте готовность к защите.')
FROM public.project_instance_protection AS protection
JOIN public.project_instance AS instance ON instance.id = protection.instance_id
JOIN public.project AS project ON project.id = instance.project_id
JOIN team_recipients AS recipient ON recipient.instance_id = protection.instance_id
CROSS JOIN local_day
WHERE protection.protection_date - today IN (1, 7)
UNION ALL
SELECT concat('inactive:', instance.id, ':', extract(epoch FROM last_activity.at)),
       program.manager_id, 'Проект требует внимания в СВПК',
       concat('Проект «', project.title, '», команда № ', instance.number,
              '. Последняя активность — ', to_char(last_activity.at AT TIME ZONE 'Asia/Yekaterinburg', 'DD.MM.YYYY'),
              '. Проверьте состояние проекта и при необходимости свяжитесь с куратором.')
FROM public.project_instance AS instance
JOIN public.project AS project ON project.id = instance.project_id
JOIN public.project_program AS thematic_group ON thematic_group.id = instance.main_project_program_id
JOIN public.program ON program.id = thematic_group.program_id
JOIN public.edu_period AS period ON period.edu_year = instance.edu_year AND period.edu_term = instance.edu_term AND period.is_current
CROSS JOIN LATERAL (
    SELECT GREATEST(instance.created_at, max(action.created_at)) AS at
    FROM public.user_action AS action WHERE action.instance_id = instance.id
) AS last_activity
WHERE NOT instance.completed AND program.manager_id IS NOT NULL
  AND last_activity.at <= now() - interval '7 days';

CREATE FUNCTION public.queue_project_email_event() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF TG_TABLE_NAME = 'pe_task' THEN
        INSERT INTO public.task_assignment_email_outbox (recipient_id, subject, message, link_path)
        SELECT curator_id, 'Работа ждёт проверки в СВПК',
               concat(student_name, ' отправил(а) задачу «', title, '» на проверку. Срок — ',
                      COALESCE(to_char(end_date, 'DD.MM.YYYY'), 'не указан'), '. Откройте задачу в СВПК.'),
               concat('/#/', instance_id, '/tasks/', id)
        FROM public.project_email_task_context WHERE id = NEW.id AND curator_id IS NOT NULL;
    ELSIF TG_TABLE_NAME = 'pe_event' THEN
        INSERT INTO public.task_assignment_email_outbox (recipient_id, subject, message, meeting_id)
        SELECT DISTINCT invitee, 'Назначена встреча команды в СВПК',
               concat('Встреча «', NEW.title, '» состоится ', to_char(NEW.begin_date, 'DD.MM.YYYY'),
                      ' в ', to_char(NEW.begin_time, 'HH24:MI'), '. Место: ',
                      COALESCE(NULLIF(NEW.location, ''), 'уточните в СВПК'), '. Проверьте детали встречи.'), NEW.id
        FROM unnest(NEW.participant_ids) AS invitee
        WHERE invitee IS NOT NULL;
    ELSIF TG_TABLE_NAME = 'pe_estimation_curator2student' THEN
        INSERT INTO public.task_assignment_email_outbox (recipient_id, subject, message)
        SELECT DISTINCT member.user_guid, 'Оценка за итерацию в СВПК',
               concat('Проект «', project.title, '», итерация «', iteration.title, '». ',
                      CASE WHEN TG_OP = 'UPDATE' THEN concat('Предыдущая оценка: ', OLD.score, '. ') ELSE '' END,
                      'Оценка: ', NEW.score, '. Подробности доступны в СВПК.')
        FROM public.pe_iteration AS iteration
        JOIN public.project_instance AS instance ON instance.id = iteration.instance_id
        JOIN public.project AS project ON project.id = instance.project_id
        JOIN public.pe_member AS member ON member.instance_id = instance.id
        WHERE iteration.id = NEW.iteration_id AND member.student_uuid = NEW.student_id
          AND NOT member.deleted AND member.user_guid IS NOT NULL;
    ELSIF TG_TABLE_NAME = 'project_instance_student_result' THEN
        INSERT INTO public.task_assignment_email_outbox (recipient_id, subject, message)
        SELECT DISTINCT member.user_guid, 'Итоговая оценка за проект в СВПК',
               concat('По проекту «', project.title, '» сохранена итоговая оценка: ', NEW.final_score,
                      '. Подробности доступны в СВПК.')
        FROM public.project_instance AS instance
        JOIN public.project AS project ON project.id = instance.project_id
        JOIN public.pe_member AS member ON member.instance_id = instance.id
        WHERE instance.id = NEW.instance_id AND member.student_uuid = NEW.student_id
          AND NOT member.deleted AND member.user_guid IS NOT NULL;
    ELSIF TG_TABLE_NAME = 'pe_member' THEN
        INSERT INTO public.task_assignment_email_outbox (recipient_id, subject, message)
        SELECT DISTINCT recipient.id, 'Изменился состав команды в СВПК',
               concat('Проект «', project.title, '», команда № ', instance.number, '. ',
                      changed.fullname, CASE WHEN NEW.deleted THEN ' — исключение из команды.' ELSE ' — добавление в команду.' END,
                      ' Проверьте состав команды в СВПК.')
        FROM public.project_instance AS instance
        JOIN public.project AS project ON project.id = instance.project_id
        JOIN public."user" AS changed ON changed.person_id = NEW.user_guid
        CROSS JOIN LATERAL (
            SELECT member.user_guid AS id FROM public.pe_member AS member
            WHERE member.instance_id = instance.id AND NOT member.deleted
            UNION SELECT NEW.user_guid
            UNION
            SELECT program.manager_id
            FROM public.project_program AS thematic_group
            JOIN public.program ON program.id = thematic_group.program_id
            WHERE thematic_group.id = instance.main_project_program_id
        ) AS recipient
        WHERE instance.id = NEW.instance_id AND NOT instance.completed AND recipient.id IS NOT NULL;
    END IF;
    RETURN NEW;
END;
$$;

CREATE TRIGGER project_email_task_review AFTER UPDATE OF status ON public.pe_task FOR EACH ROW
    WHEN (NEW.status = 2 AND OLD.status IS DISTINCT FROM NEW.status)
    EXECUTE FUNCTION public.queue_project_email_event();
CREATE TRIGGER project_email_meeting_created AFTER INSERT ON public.pe_event FOR EACH ROW
    WHEN (NOT NEW.deleted) EXECUTE FUNCTION public.queue_project_email_event();
CREATE TRIGGER project_email_grade_created AFTER INSERT ON public.pe_estimation_curator2student FOR EACH ROW
    WHEN (NEW.score IS NOT NULL) EXECUTE FUNCTION public.queue_project_email_event();
CREATE TRIGGER project_email_grade_changed AFTER UPDATE OF score ON public.pe_estimation_curator2student FOR EACH ROW
    WHEN (NEW.score IS NOT NULL AND OLD.score IS DISTINCT FROM NEW.score)
    EXECUTE FUNCTION public.queue_project_email_event();
CREATE TRIGGER project_email_final_grade_created AFTER INSERT ON public.project_instance_student_result FOR EACH ROW
    WHEN (NEW.final_score IS NOT NULL) EXECUTE FUNCTION public.queue_project_email_event();
CREATE TRIGGER project_email_final_grade_changed AFTER UPDATE OF final_score ON public.project_instance_student_result FOR EACH ROW
    WHEN (NEW.final_score IS NOT NULL AND OLD.final_score IS DISTINCT FROM NEW.final_score)
    EXECUTE FUNCTION public.queue_project_email_event();
CREATE TRIGGER project_email_member_added AFTER INSERT ON public.pe_member FOR EACH ROW
    WHEN (NOT NEW.deleted) EXECUTE FUNCTION public.queue_project_email_event();
CREATE TRIGGER project_email_member_changed AFTER UPDATE OF deleted ON public.pe_member FOR EACH ROW
    WHEN (OLD.deleted IS DISTINCT FROM NEW.deleted) EXECUTE FUNCTION public.queue_project_email_event();

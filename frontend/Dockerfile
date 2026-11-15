### STAGE 1: Build ###
FROM nexus.urfu.ru/node:24-alpine AS build
WORKDIR /usr/src/app
COPY package.json package-lock.json ./
RUN npm --registry https://nexus.urfu.ru/repository/npm/ install
COPY . .

ARG KEYCKLOAK_URL
ENV KEYCKLOAK_URL=$KEYCKLOAK_URL
ARG KEYCKLOAK_REALM
ENV KEYCKLOAK_REALM=$KEYCKLOAK_REALM
ARG KEYCKLOAK_CLIENT_ID
ENV KEYCKLOAK_CLIENT_ID=$KEYCKLOAK_CLIENT_ID
ARG LKP_URL
ENV LKP_URL=$LKP_URL
ARG TELEGRAM_BOT_NAME
ENV TELEGRAM_BOT_NAME=$TELEGRAM_BOT_NAME
ARG CERTIFICATE_HOST
ENV CERTIFICATE_HOST=$CERTIFICATE_HOST


RUN npm run build
### STAGE 2: Run ###
FROM nexus.urfu.ru/nginx:alpine
COPY nginx.conf /etc/nginx/nginx.conf
COPY --from=build /usr/src/app/dist/ /usr/share/nginx/html

#docker build -t  .
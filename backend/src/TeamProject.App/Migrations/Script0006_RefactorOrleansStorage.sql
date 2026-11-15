ALTER TABLE "project" DROP COLUMN IF EXISTS "customer_person_guid";

ALTER TABLE "project_instance" ADD "created_at" timestamptz NULL;

ALTER TABLE "project_instance_protection_invite" RENAME COLUMN "user_guid" TO "invited_user_guid";
ALTER TABLE "notification"                       RENAME COLUMN "user_guid" TO "addressee_id";

ALTER TABLE "user" ADD "external_email"      varchar(255) NULL;
ALTER TABLE "user" ADD "is_external"         bool         NOT NULL DEFAULT false;
ALTER TABLE "user" ADD "permissions"         int          NOT NULL DEFAULT 0;
ALTER TABLE "user" ADD "advert_closed_at"    timestamptz  NULL;
ALTER TABLE "user" ADD "bot_modal_closed_at" timestamptz  NULL;
ALTER TABLE "user" ADD "row_version"         bigint       NOT NULL DEFAULT 1;

ALTER TABLE "organization" ADD "created_at"  timestamptz NOT NULL DEFAULT now();
ALTER TABLE "organization" ADD "updated_at"  timestamptz NULL;
ALTER TABLE "organization" ADD "row_version" bigint      NOT NULL DEFAULT 1;

DROP TABLE IF EXISTS "orleans_company_state";


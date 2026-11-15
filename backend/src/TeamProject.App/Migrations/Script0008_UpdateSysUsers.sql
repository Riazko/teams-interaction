DROP TABLE IF EXISTS "system_user";

CREATE TABLE IF NOT EXISTS "system_user" (
	"username"      text        NOT NULL,
	"password_hash" text        NOT NULL,
	"created_at"    timestamptz NOT NULL,
	"updated_at"    timestamptz NULL,
	"row_version"   bigint      NOT NULL DEFAULT 1,
	CONSTRAINT "system_user_pk" PRIMARY KEY ("username")
);

insert into "system_user" ("username", "password_hash", "created_at", "row_version")
select 'ssnpr'                  as "username", payload->'accounts'->>'ssnpr'                  as "password_hash", now(), 1 from orleans_systemusers_state union all
select 'portal'                 as "username", payload->'accounts'->>'portal'                 as "password_hash", now(), 1 from orleans_systemusers_state union all
select 'colibri'                as "username", payload->'accounts'->>'colibri'                as "password_hash", now(), 1 from orleans_systemusers_state union all
select 'lkp-customer'           as "username", payload->'accounts'->>'lkp-customer'           as "password_hash", now(), 1 from orleans_systemusers_state union all
select 'lkp-showcase'           as "username", payload->'accounts'->>'lkp-showcase'           as "password_hash", now(), 1 from orleans_systemusers_state union all
select 'edu-programs-site'      as "username", payload->'accounts'->>'edu-programs-site'      as "password_hash", now(), 1 from orleans_systemusers_state union all
select 'digital-chair-showcase' as "username", payload->'accounts'->>'digital-chair-showcase' as "password_hash", now(), 1 from orleans_systemusers_state;
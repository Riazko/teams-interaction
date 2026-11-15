DROP TABLE IF EXISTS "user_impersonation";

CREATE TABLE IF NOT EXISTS "user_impersonation" (
	"payload"     jsonb       NULL,
	"created_at"  timestamptz NOT NULL,
	"updated_at"  timestamptz NULL,
	"row_version" bigint      NOT NULL DEFAULT 1
);

insert into "user_impersonation" ("payload", "created_at", "row_version")
select jsonb_object_agg(ou."person_id", iu."person_id") AS "payload", now(), 1
from (
	select (kv."key")::int as "original_user_id", (kv."value")::int as "impersonated_user_id"
	from "orleans_userimpersonation_state" t,
	lateral jsonb_each_text(t."payload"->'impersonations') kv
) imp
join "user" ou on ou."id" = imp."original_user_id"
join "user" iu on iu."id" = imp."impersonated_user_id";
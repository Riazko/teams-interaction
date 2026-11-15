DROP TABLE IF EXISTS "platform_feature_flag";

CREATE TABLE IF NOT EXISTS "platform_feature_flag" (
	"id"          text        NOT NULL,
	"description" text        NOT NULL,
	"is_enabled"  bool        NOT NULL DEFAULT false,
	"created_at"  timestamptz NOT NULL,
	"updated_at"  timestamptz NULL,
	"row_version" bigint      NOT NULL DEFAULT 1,
	CONSTRAINT "platform_feature_flag_pk" PRIMARY KEY ("id")
);

insert into "platform_feature_flag" ("id", "description", "is_enabled", "created_at", "updated_at", "row_version")
select
	"id",
	t."payload"->>'description'       as "description",
	(t."payload"->>'isEnabled')::bool as "is_enabled",
	"created_at",
	"updated_at",
	1
from "orleans_featureflag_state" t;
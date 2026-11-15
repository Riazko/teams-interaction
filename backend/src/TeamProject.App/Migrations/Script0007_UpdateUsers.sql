update "user" "u"
set 
    "username"        = src."username",
    "fullname"        = src."fullname",
    "photo"           = src."avatar",
    "email"           = src."email",
    "phone"           = src."phone",
    "external_email"  = src."external_email",
    "gitlab_user_id"  = src."git_lab_id",
    "tkey"            = src."teacher_key",
    "is_external"     = src."is_external",
    "permissions"     = src."permissions",
    "updated_at"      = src."updated_at",
    "row_version"     = src."version"
from (
	select
		"id",
		"payload"->>'account'                             as "username",
		"payload"->>'avatar'                              as "avatar",
		"payload"->>'email'                               as "email",
	    "payload"->>'extEmail'                            as "external_email",
		"payload"->>'fullname'                            as "fullname",
	    ("payload"->>'gitLabId')::int                     as "git_lab_id",
	    coalesce(("payload"->>'isExternal')::bool, false) as "is_external",
	    "payload"->>'phone'                               as "phone",
		coalesce(("payload"->>'role')::int, 0)            as "permissions",
	    "payload"->>'teacherKey'                          as "teacher_key",
		"updated_at",
		"version"
	from "orleans_user_state"
) as "src"
where "u"."id" = "src"."id";
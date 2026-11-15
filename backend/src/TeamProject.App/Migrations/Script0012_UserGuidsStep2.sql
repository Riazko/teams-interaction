-- участники встреч
with w1 as (
    select "id", cast(unnest(string_to_array("participants", ';')) as integer) as "user_id"
    from "pe_event"
),
w2 as (
    select w1."id", array_agg(u1."person_id") as "user_ids"
    from w1
    join "user" as u1 on w1."user_id" = u1."id"
    group by w1."id"
)
update "pe_event" as dst
set "participant_ids" = coalesce(src."user_ids", array[]::uuid[])
from (
    select e1."id", w2."user_ids"
    from "pe_event" as e1
    left join w2 on e1."id" = w2."id"
) as src
where dst."id" = src."id";

-- зам ропов
with w1 as (
    select "id", cast(unnest(string_to_array("rop_deputy_user_ids", ',')) as integer) as "user_id"
    from "program"
),
w2 as (
    select w1."id", array_agg(u1."person_id") as "user_ids"
    from w1
    join "user" as u1 on w1."user_id" = u1."id"
    group by w1."id"
)
update "program" as dst
set "assistant_ids" = coalesce(src."user_ids", array[]::uuid[])
from (
    select e1."id", w2."user_ids"
    from "program" as e1
    left join w2 on e1."id" = w2."id"
) as src
where dst."id" = src."id";

-- витрина проектов
with w1 as (
    select "id", cast(unnest(string_to_array("program_head_user_ids", ',')) as integer) as "user_id"
    from "showcase"
),
w2 as (
    select w1."id", array_agg(u1."person_id") as "user_ids"
    from w1
    join "user" as u1 on w1."user_id" = u1."id"
    group by w1."id"
)
update "showcase" as dst
set "program_manager_ids" = coalesce(src."user_ids", array[]::uuid[])
from (
    select e1."id", w2."user_ids"
    from "showcase" as e1
    left join w2 on e1."id" = w2."id"
) as src
where dst."id" = src."id";
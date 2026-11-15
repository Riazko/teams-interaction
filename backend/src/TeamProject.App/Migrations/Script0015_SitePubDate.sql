alter table project_instance add site_published_at date null;

update project_instance dst
set site_published_at = coalesce(
    p.updated_at::date,
    (
        select (src.sent_to_customer_at + (i || ' days')::interval)::date
        from generate_series(1, 10) AS g(i)
        where extract(isodow from src.sent_to_customer_at + (i || ' days')::interval) not in (6, 7)
        offset 5
        limit 1
    )
)
from project_instance src
left join project_instance_permission_to_publish p on p.instance_id = src.id 
where dst.id = src.id and (src.auto_published or p.publish);
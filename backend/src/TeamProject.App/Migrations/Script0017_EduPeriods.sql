CREATE TABLE edu_period (
	edu_year int4 NOT NULL,
	edu_term int4 NOT NULL,
	is_current bool DEFAULT false NOT NULL,
	CONSTRAINT edu_period_pk PRIMARY KEY (edu_year,edu_term)
);

INSERT INTO edu_period (edu_year, edu_term, is_current)
SELECT 
    (avail.elem ->> 'eduYear')::int AS edu_year,
    (avail.elem ->> 'eduTerm')::int AS edu_term,
    -- Прямое сравнение текущего элемента массива с объектом current
    (avail.elem = (payload -> 'current')) AS is_current
FROM 
    orleans_periods_state,
    LATERAL jsonb_array_elements(payload -> 'available') AS avail(elem)
WHERE id = '00000000-0000-0000-0000-000000000000';

DROP TABLE orleans_periods_state;
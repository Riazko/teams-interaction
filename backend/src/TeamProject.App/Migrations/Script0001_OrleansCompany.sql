CREATE TABLE IF NOT EXISTS orleans_company_state (
	id uuid NOT NULL,
	payload jsonb NOT NULL,
	created_at timestamptz NOT NULL DEFAULT now(),
	updated_at timestamptz NOT NULL DEFAULT now(),
	"version" int8 NOT NULL,
	CONSTRAINT orleans_company_state_pkey PRIMARY KEY (id)
);
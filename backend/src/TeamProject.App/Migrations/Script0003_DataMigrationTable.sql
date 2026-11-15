CREATE TABLE IF NOT EXISTS completed_data_migration (
	id text NOT NULL,
	status text NOT NULL,
	created_at timestamptz NOT NULL,
	CONSTRAINT completed_data_migration_pkey PRIMARY KEY (id)
);
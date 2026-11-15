CREATE TABLE IF NOT EXISTS user_action (
	id serial8 NOT NULL,
	created_at timestamptz NOT NULL,
	user_id int NULL,
	user_guid uuid NULL,
	instance_id uuid NULL,
	description text NOT NULL,
	CONSTRAINT user_action_pk PRIMARY KEY (id)
);

CREATE TABLE task_assignment_email_outbox (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    task_id integer NOT NULL,
    participant_id integer NOT NULL,
    status text NOT NULL DEFAULT 'pending'
        CHECK (status IN ('pending', 'sending', 'accepted', 'skipped', 'failed', 'uncertain')),
    attempts integer NOT NULL DEFAULT 0,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    next_attempt_at timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX task_assignment_email_outbox_pending_idx
    ON task_assignment_email_outbox (next_attempt_at, id) WHERE status = 'pending';
CREATE INDEX task_assignment_email_outbox_pending_task_idx
    ON task_assignment_email_outbox (task_id, id DESC);
CREATE INDEX task_assignment_email_outbox_sending_idx
    ON task_assignment_email_outbox (updated_at) WHERE status = 'sending';

CREATE FUNCTION queue_task_assignment_email() RETURNS trigger LANGUAGE plpgsql AS $$
BEGIN
    IF TG_OP = 'UPDATE' THEN
        UPDATE public.task_assignment_email_outbox
        SET status = 'skipped', updated_at = now()
        WHERE task_id = NEW.id AND status = 'pending';
    END IF;

    IF NEW.executor_id IS NOT NULL AND NOT NEW.deleted THEN
        INSERT INTO public.task_assignment_email_outbox (task_id, participant_id)
        VALUES (NEW.id, NEW.executor_id);
    END IF;
    RETURN NEW;
END;
$$;

CREATE TRIGGER queue_task_assignment_email_on_create
    AFTER INSERT ON pe_task FOR EACH ROW
    WHEN (NEW.executor_id IS NOT NULL AND NOT NEW.deleted)
    EXECUTE FUNCTION queue_task_assignment_email();

CREATE TRIGGER queue_task_assignment_email_on_change
    AFTER UPDATE OF executor_id, deleted ON pe_task FOR EACH ROW
    WHEN (OLD.executor_id IS DISTINCT FROM NEW.executor_id OR (NOT OLD.deleted AND NEW.deleted))
    EXECUTE FUNCTION queue_task_assignment_email();

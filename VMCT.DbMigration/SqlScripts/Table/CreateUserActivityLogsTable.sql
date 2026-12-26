CREATE TABLE public.user_activity_logs (
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	actor_user_id UUID NULL,
	target_user_id UUID NULL,
	action VARCHAR(100) NOT NULL,
	details VARCHAR(1000) NULL,
	created_at_utc TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX ix_user_activity_logs_created_at_utc
	ON public.user_activity_logs (created_at_utc);

CREATE INDEX ix_user_activity_logs_target_user_id
	ON public.user_activity_logs (target_user_id);

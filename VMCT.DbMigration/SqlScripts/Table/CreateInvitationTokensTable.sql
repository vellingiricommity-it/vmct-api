CREATE TABLE public.invitation_tokens (
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	user_id UUID NOT NULL REFERENCES public.users(id) ON DELETE CASCADE,
	token_hash CHAR(64) NOT NULL UNIQUE,
	expires_at_utc TIMESTAMPTZ NOT NULL,
	used_at_utc TIMESTAMPTZ NULL,
	created_at_utc TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX ix_invitation_tokens_user_id
	ON public.invitation_tokens (user_id);

ALTER TABLE public.users
	ADD COLUMN normalized_email VARCHAR(250),
	ADD COLUMN password_hash VARCHAR(512),
	ADD COLUMN is_active BOOLEAN NOT NULL DEFAULT FALSE,
	ADD COLUMN must_change_password BOOLEAN NOT NULL DEFAULT TRUE;

UPDATE public.users
SET normalized_email = UPPER(TRIM(email));

ALTER TABLE public.users
	ALTER COLUMN normalized_email SET NOT NULL;

CREATE UNIQUE INDEX ux_users_normalized_email
	ON public.users (normalized_email);

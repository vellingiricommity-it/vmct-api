ALTER TABLE public.users
	RENAME COLUMN created_at TO created_at_utc;

ALTER TABLE public.users
	ALTER COLUMN created_at_utc TYPE TIMESTAMPTZ
	USING created_at_utc AT TIME ZONE 'UTC';

UPDATE public.users
SET created_at_utc = CURRENT_TIMESTAMP
WHERE created_at_utc IS NULL;

ALTER TABLE public.users
	ALTER COLUMN created_at_utc SET DEFAULT CURRENT_TIMESTAMP,
	ALTER COLUMN created_at_utc SET NOT NULL;

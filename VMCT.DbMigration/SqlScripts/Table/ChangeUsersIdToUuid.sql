ALTER TABLE public.users
	ALTER COLUMN id DROP IDENTITY;

ALTER TABLE public.users
	ALTER COLUMN id TYPE UUID USING gen_random_uuid();

ALTER TABLE public.users
	ALTER COLUMN id SET DEFAULT gen_random_uuid();

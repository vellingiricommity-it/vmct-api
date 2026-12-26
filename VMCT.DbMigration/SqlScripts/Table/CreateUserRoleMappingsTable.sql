CREATE TABLE public.user_role_mappings (
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	user_id UUID NOT NULL REFERENCES public.users(id) ON DELETE CASCADE,
	role_id UUID NOT NULL REFERENCES public.role_lookup(id) ON DELETE CASCADE,
	UNIQUE (user_id, role_id)
);

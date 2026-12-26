CREATE TABLE public.role_permission_mappings (
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	role_id UUID NOT NULL REFERENCES public.role_lookup(id) ON DELETE CASCADE,
	permission_id UUID NOT NULL REFERENCES public.permission_lookup(id) ON DELETE CASCADE,
	UNIQUE (role_id, permission_id)
);

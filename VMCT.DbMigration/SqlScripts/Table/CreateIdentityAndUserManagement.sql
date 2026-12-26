ALTER TABLE public.users
	ADD COLUMN normalized_email VARCHAR(250),
	ADD COLUMN password_hash VARCHAR(512),
	ADD COLUMN is_active BOOLEAN NOT NULL DEFAULT FALSE,
	ADD COLUMN must_change_password BOOLEAN NOT NULL DEFAULT TRUE;

UPDATE public.users SET normalized_email = UPPER(TRIM(email));
ALTER TABLE public.users ALTER COLUMN normalized_email SET NOT NULL;
CREATE UNIQUE INDEX ux_users_normalized_email ON public.users (normalized_email);

CREATE TABLE public.roles (
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	name VARCHAR(64) NOT NULL UNIQUE
);

CREATE TABLE public.permissions (
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	name VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE public.user_roles (
	user_id UUID NOT NULL REFERENCES public.users(id) ON DELETE CASCADE,
	role_id UUID NOT NULL REFERENCES public.roles(id) ON DELETE CASCADE,
	PRIMARY KEY (user_id, role_id)
);

CREATE TABLE public.role_permissions (
	role_id UUID NOT NULL REFERENCES public.roles(id) ON DELETE CASCADE,
	permission_id UUID NOT NULL REFERENCES public.permissions(id) ON DELETE CASCADE,
	PRIMARY KEY (role_id, permission_id)
);

CREATE TABLE public.invitation_tokens (
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	user_id UUID NOT NULL REFERENCES public.users(id) ON DELETE CASCADE,
	token_hash CHAR(64) NOT NULL UNIQUE,
	expires_at_utc TIMESTAMPTZ NOT NULL,
	used_at_utc TIMESTAMPTZ NULL,
	created_at_utc TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX ix_invitation_tokens_user_id ON public.invitation_tokens (user_id);

CREATE TABLE public.user_activity_logs (
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	actor_user_id UUID NULL,
	target_user_id UUID NULL,
	action VARCHAR(100) NOT NULL,
	details VARCHAR(1000) NULL,
	created_at_utc TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX ix_user_activity_logs_created_at_utc ON public.user_activity_logs (created_at_utc);
CREATE INDEX ix_user_activity_logs_target_user_id ON public.user_activity_logs (target_user_id);

INSERT INTO public.roles (name) VALUES
	('SuperAdmin'), ('Admin'), ('CommitteeMember'), ('Viewer'), ('UserManager');

INSERT INTO public.permissions (name) VALUES
	('Fundraising.View'), ('Fundraising.Create'), ('Fundraising.Edit'), ('Fundraising.Delete'), ('Fundraising.Export'),
	('Expenses.View'), ('Expenses.Create'), ('Expenses.Edit'), ('Expenses.Delete'), ('Expenses.Export'),
	('Reports.View'), ('Reports.Export'),
	('Announcements.View'), ('Announcements.Manage'),
	('Users.View'), ('Users.Manage'), ('Users.AssignRoles'), ('Admin.Access');

INSERT INTO public.role_permissions (role_id, permission_id)
SELECT role.id, permission.id
FROM public.roles role CROSS JOIN public.permissions permission
WHERE role.name = 'SuperAdmin';

INSERT INTO public.role_permissions (role_id, permission_id)
SELECT role.id, permission.id
FROM public.roles role CROSS JOIN public.permissions permission
WHERE role.name = 'Admin' AND permission.name <> 'Users.AssignRoles';

INSERT INTO public.role_permissions (role_id, permission_id)
SELECT role.id, permission.id
FROM public.roles role
JOIN public.permissions permission ON permission.name IN (
	'Fundraising.View', 'Fundraising.Create', 'Fundraising.Edit', 'Fundraising.Export',
	'Expenses.View', 'Expenses.Create', 'Expenses.Edit', 'Expenses.Export',
	'Reports.View', 'Reports.Export', 'Announcements.View'
)
WHERE role.name = 'CommitteeMember';

INSERT INTO public.role_permissions (role_id, permission_id)
SELECT role.id, permission.id
FROM public.roles role
JOIN public.permissions permission ON permission.name IN (
	'Fundraising.View', 'Expenses.View', 'Reports.View', 'Announcements.View'
)
WHERE role.name = 'Viewer';

INSERT INTO public.role_permissions (role_id, permission_id)
SELECT role.id, permission.id
FROM public.roles role
JOIN public.permissions permission ON permission.name IN ('Users.View', 'Users.Manage')
WHERE role.name = 'UserManager';
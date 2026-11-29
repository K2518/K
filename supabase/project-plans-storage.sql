-- JAVDAN SAZEH: private storage for architectural plans
-- Run once in Supabase SQL Editor for project eqpmqpsbaragfuvifrwl.

insert into storage.buckets (id, name, public, file_size_limit)
values ('project-plans', 'project-plans', false, 31457280)
on conflict (id) do update
set public = false,
    file_size_limit = 31457280;

drop policy if exists "Project owners upload their own plans" on storage.objects;
create policy "Project owners upload their own plans"
on storage.objects for insert to authenticated
with check (
  bucket_id = 'project-plans'
  and ((storage.foldername(name))[1] = auth.uid()::text or public.is_super_admin())
);

drop policy if exists "Project owners read their own plans" on storage.objects;
create policy "Project owners read their own plans"
on storage.objects for select to authenticated
using (
  bucket_id = 'project-plans'
  and ((storage.foldername(name))[1] = auth.uid()::text or public.is_super_admin())
);

drop policy if exists "Project owners delete their own plans" on storage.objects;
create policy "Project owners delete their own plans"
on storage.objects for delete to authenticated
using (
  bucket_id = 'project-plans'
  and ((storage.foldername(name))[1] = auth.uid()::text or public.is_super_admin())
);

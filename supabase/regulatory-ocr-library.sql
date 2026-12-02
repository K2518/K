-- JAVDAN SAZEH | Regulatory OCR Library (phase 1)
-- Run once in Supabase SQL Editor. Source documents stay private; only approved page text is searchable.
create extension if not exists pgcrypto;
create extension if not exists pg_trgm;

create table if not exists public.regulatory_documents (
  id uuid primary key default gen_random_uuid(),
  title text not null,
  country_code text not null default 'IR',
  standard_id text not null,
  edition text not null default '',
  language_code text not null default 'fas+eng',
  source_url text,
  file_path text not null,
  page_count integer not null default 0,
  status text not null default 'draft' check (status in ('draft','review','published','rejected')),
  ocr_engine text,
  ocr_completed_at timestamptz,
  created_by uuid not null references auth.users(id),
  approved_by uuid references auth.users(id),
  approved_at timestamptz,
  created_at timestamptz not null default now(),
  updated_at timestamptz not null default now()
);
create index if not exists regulatory_documents_status_idx on public.regulatory_documents(status);
create index if not exists regulatory_documents_country_standard_idx on public.regulatory_documents(country_code, standard_id);
create index if not exists regulatory_documents_created_at_idx on public.regulatory_documents(created_at desc);

create table if not exists public.regulatory_document_pages (
  id bigint generated always as identity primary key,
  document_id uuid not null references public.regulatory_documents(id) on delete cascade,
  page_number integer not null,
  extracted_text text not null default '',
  extraction_method text not null default 'Tesseract OCR',
  created_at timestamptz not null default now(),
  unique(document_id,page_number)
);
create index if not exists regulatory_pages_document_page_idx on public.regulatory_document_pages(document_id,page_number);
create index if not exists regulatory_pages_text_trgm_idx on public.regulatory_document_pages using gin (extracted_text gin_trgm_ops);

alter table public.regulatory_documents enable row level security;
alter table public.regulatory_document_pages enable row level security;

drop policy if exists regulatory_documents_admin_all on public.regulatory_documents;
create policy regulatory_documents_admin_all on public.regulatory_documents
for all to authenticated using (public.is_super_admin()) with check (public.is_super_admin());
drop policy if exists regulatory_documents_read_published on public.regulatory_documents;
create policy regulatory_documents_read_published on public.regulatory_documents
for select to authenticated using (
  status='published' and exists(select 1 from public.profiles p where p.user_id=auth.uid() and p.is_active=true)
);

drop policy if exists regulatory_pages_admin_all on public.regulatory_document_pages;
create policy regulatory_pages_admin_all on public.regulatory_document_pages
for all to authenticated using (public.is_super_admin()) with check (public.is_super_admin());
drop policy if exists regulatory_pages_read_published on public.regulatory_document_pages;
create policy regulatory_pages_read_published on public.regulatory_document_pages
for select to authenticated using (
  exists (
    select 1 from public.regulatory_documents d
    join public.profiles p on p.user_id=auth.uid() and p.is_active=true
    where d.id=regulatory_document_pages.document_id and d.status='published'
  )
);

insert into storage.buckets(id,name,public,file_size_limit,allowed_mime_types)
values ('regulatory-library','regulatory-library',false,104857600,
  array['application/pdf','image/png','image/jpeg','image/tiff'])
on conflict (id) do update set public=false,file_size_limit=104857600,
  allowed_mime_types=excluded.allowed_mime_types;

drop policy if exists regulatory_library_admin_insert on storage.objects;
create policy regulatory_library_admin_insert on storage.objects
for insert to authenticated with check (bucket_id='regulatory-library' and public.is_super_admin());
drop policy if exists regulatory_library_admin_select on storage.objects;
create policy regulatory_library_admin_select on storage.objects
for select to authenticated using (bucket_id='regulatory-library' and public.is_super_admin());
drop policy if exists regulatory_library_admin_delete on storage.objects;
create policy regulatory_library_admin_delete on storage.objects
for delete to authenticated using (bucket_id='regulatory-library' and public.is_super_admin());

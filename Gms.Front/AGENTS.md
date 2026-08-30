# AGENTS.md

React 18 + Vite + TypeScript + Tailwind v4 + shadcn/ui. Single-page gym management app with mock data only (no backend, no auth).

## Commands
- `npm run dev` — start dev server
- `npm run build` — production build
- There are NO lint, typecheck, or test scripts. `npm run build` does NOT typecheck (esbuild strips types). The build passing is the only automated verification available.

## Architecture
- Entry: `src/main.tsx` → `src/app/App.tsx` (react-router, `react-router` package v7 API).
- All page components live under `src/app/components/<module>/` (e.g. `members/MembersPage.tsx`).
- Shared shell: `src/app/components/layout/{Layout,Sidebar,Header}.tsx`. Header titles and sidebar nav groups are hand-maintained maps, not derived from routes.
- All data is mock state in `src/app/data/mockData.ts` exposed through `src/app/context/AppContext.tsx` (`useApp()` hook). No fetch/API calls anywhere.
- Toasts: `sonner` (`toast.success(...)`). shadcn/ui primitives under `src/app/components/ui/`.

## Routing & i18n
- `/` redirects to `/login`; the app's Dashboard lives at `/dashboard`. `/login` (in `src/app/components/login/LoginPage.tsx`) is a static demo form that navigates to `/dashboard` on submit (no real auth).
- All UI strings are translated. Dictionary: `src/app/i18n/translations.ts` with `Lang = 'en' | 'fr' | 'ar'`. The `useApp()` hook exposes `t(key, vars?, fallback?)`, `lang`, `setLang`, `isRTL`. `t` interpolates `{var}` placeholders and falls back to `en` then the raw key.
- NEVER hardcode UI text in components — add a key to `translations.ts` (all three languages) and call `t('key')`. Status/role strings (e.g. `status.Active`, `status.Pending`, `status.Super Admin`) are keys under `status.*`; `StatusBadge` does `t('status.' + status, undefined, status)`.
- Arabic (`ar`) is RTL: `useApp().isRTL` flips `document.documentElement.dir`. Use logical Tailwind classes (`start-*`/`end-*`, `me-*`/`ms-*`, `text-start`/`text-end`) instead of `left`/`right`/`text-left`/`text-right`.
- When a page needs translations inside `DataTable` columns, build the columns via a `use<Name>Columns()` hook (see `members/MembersPage.tsx`) so labels are reactive to the current language.
- `src/app/components/ui/LanguageSwitcher.tsx` renders the EN/FR/AR selector (used in Header and LoginPage).

## Theming (orange was changed to blue)
- Brand color tokens live ONLY in `src/styles/theme.css` (`:root` and `.dark` CSS variables: `--primary`, `--ring`, `--sidebar-primary`, `--chart-*`). `default_shadcn_theme.css` at repo root is an unused reference file — do not edit.
- Tailwind v4 config is CSS-only (`src/styles/tailwind.css` with `@source`); there is no `tailwind.config.*` file.
- Recharts charts hardcode hex colors in the components and do NOT read theme vars. Current brand palette: primary blue `#2563eb`, cyan `#06b6d4` for expenses/secondary series, red `#ef4444` for churned/destructive.
- Semantic status colors in `src/app/components/ui/StatusBadge.tsx` (green/red/amber/orange) are deliberate and unrelated to the brand color.
- Fonts: Nunito for headings/brand, Inter body, JetBrains Mono mono. Brand name is "IronPeak".

## Quirks
- `@` aliases to `src`; `figma:asset/...` import specifiers are resolved by a custom Vite plugin to `src/assets`.
- `src/styles/index.css` is the CSS entry imported by `src/main.tsx`; it imports fonts/tailwind/theme/globals.
- Dark mode is toggled by flipping `.dark` on `<html>` via `AppContext`; respect the existing `.dark` variants when adding classes.
- Dates in mock data are hardcoded strings (e.g. `'2026-08-02'`); dashboard stats filter on these exact values.

## Adding a new page
1. Create `src/app/components/<name>/<Name>Page.tsx` (mirror an existing page's structure; all visible strings via `t()`).
2. Add a `<Route>` in `src/app/App.tsx`.
3. Add a nav item to `navGroups` in `src/app/components/layout/Sidebar.tsx` (nav item labels are `nav.<key>` keys in `translations.ts`).
4. Add a title entry to `pageTitleKeys` in `src/app/components/layout/Header.tsx` (values are the same `nav.<key>` keys).

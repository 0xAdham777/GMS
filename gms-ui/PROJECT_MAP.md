# Gym Management System — PROJECT_MAP

## [TECH_STACK]

| Layer | Technology | Version | Purpose |
|---|---|---|---|
| Runtime | Node.js | 24.18.1 | Dev server & build |
| Language | TypeScript | 7.0.2 | Type safety |
| Framework | React | 19.2.8 | UI library |
| Build | Vite | 8.1.5 | Dev/build tool |
| Styling | Tailwind CSS | 4.3.3 | Utility CSS |
| UI Primitives | shadcn/ui (Radix) | 4.16.0 | Accessible components |
| Routing | React Router | 7.18.2 | Client-side routing |
| Forms | React Hook Form | 7.83.0 | Form state/validation |
| Validation | Zod | 4.4.3 | Schema validation |
| Resolvers | @hookform/resolvers | 5.5.7 | RHF ↔ Zod bridge |
| Table | TanStack Table | 8.21.3 | Data tables |
| Animations | Framer Motion | 12.43.0 | UI animations |
| Charts | Recharts | 3.10.1 | Data visualization |
| Icons | Lucide React | 1.28.0 | Icon library |
| i18n | react-i18next | 17.0.11 | Internationalization |
| Dates | date-fns | 4.4.0 | Date formatting |
| Toasts | Sonner | 2.0.7 | Toast notifications |
| State | Zustand | 5.0.14 | Lightweight stores |
| Utils | tailwind-merge + clsx | 3.6.0 / 2.1.1 | Class merging |
| CVA | class-variance-authority | 0.7.1 | Component variants |

## [SYSTEM_FLOW]

```
User Input
    ↓
React Component (feature/page)
    ↓
useState / useReducer / zustand (local state or store)
    ↓
Mock Service (src/mock-data/services/*.ts)
    ↓
Returns Promise<MockData>
    ↓
Component renders:
    ├── DataTable (TanStack) — lists
    ├── Form (RHF + Zod) — create/edit
    ├── Detail/Profile page
    └── Dialogs (confirm / form / info)
```

### Future API Integration Path
Replace `mock-data/services/*.ts` with `services/*.ts` using `fetch` or `@tanstack/react-query`.
No component changes needed — mock services return the same shapes.

## [ARCHITECTURE]

### Design Tokens (CSS Variables)
Defined in `src/index.css` via Tailwind v4 `@theme` directive.

```
--color-primary:        #0A1628  (Midnight Navy)
--color-primary-light:  #1B2A4A
--color-accent:         #0066FF  (Electric Blue)
--color-accent-hover:   #0052CC
--color-secondary:      #4F46E5  (Indigo)
--color-info:           #06B6D4  (Cyan)
--color-success:        #10B981  (Emerald)
--color-warning:        #F59E0B  (Amber)
--color-error:          #EF4444  (Crimson)
--color-surface:        #FFFFFF / #0F172A
--color-surface-muted:  #F8FAFC / #1E293B
--color-border:         #E2E8F0 / #334155
--color-text:           #0F172A / #F1F5F9
--color-text-muted:     #64748B / #94A3B8
```

### Component Tree (App Shell)
```
<App>
  <ThemeProvider>        ← light/dark/system + persistence
    <LanguageProvider>   ← i18next + persistence
      <Router>
        <AppLayout>
          <Sidebar />    ← collapsible, nav groups, active indicator
          <TopNav />     ← breadcrumb, search, lang, theme, notifications, user
          <main>
            <AnimatePresence>
              <PageTransition>
                <Outlet />  ← routed feature pages
              </PageTransition>
            </AnimatePresence>
          </main>
        </AppLayout>
      </Router>
    </LanguageProvider>
  </ThemeProvider>
</App>
```

### Feature Module Template
```typescript
// features/members/page.tsx
export default function MembersPage() {
  const { data, loading, error } = useMockData(() => fetchMembers());
  // Returns: <DataTable /> or <EmptyState /> or <ErrorState /> or <Skeleton />
}
```

## [ORPHANS & PENDING]

### Currently Missing (to be built)
- All 22 feature modules (zero pages exist yet)
- shadcn/ui component initialization (`npx shadcn@latest init`)
- Theme system (CSS variables for dark/light)
- i18n resource files (EN + FR)
- Mock data layer for all entities
- Responsive mobile navigation drawer
- Accessibility audit (aria labels, keyboard nav, focus rings)
- `prefers-reduced-motion` support

### Decisions Deferred
- Authentication UI (mock only; no real login)
- Real-time attendance polling (simulated data only)
- PDF download library (print preview only)
- Bulk import/export (future milestone)

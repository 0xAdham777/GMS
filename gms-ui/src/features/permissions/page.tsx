import { useState, useEffect, useMemo } from 'react';
import { useTranslation } from 'react-i18next';
import { Search, Shield, CheckSquare, Square } from 'lucide-react';
import { PageHeader } from '@/components/common/page-header';
import { ErrorState } from '@/components/common/error-state';
import { TableSkeleton } from '@/components/common/skeleton';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { Button } from '@/components/ui/button';
import { api } from '@/mock-data/services';
import type { Permission, UserRole } from '@/types';

export default function PermissionsPage() {
  const { t } = useTranslation();
  const [perms, setPerms] = useState<Permission[]>([]);
  const [roles, setRoles] = useState<UserRole[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [search, setSearch] = useState('');
  const [selectedRole, setSelectedRole] = useState<string>('ur1');
  const [assigned, setAssigned] = useState<Set<string>>(new Set(['perm1', 'perm2', 'perm3', 'perm5', 'perm8', 'perm11', 'perm14', 'perm15', 'perm18', 'perm19']));

  function load() { setLoading(true); setError(false); Promise.all([api.permissions.list(), api.userRoles.list()]).then(([p, r]) => { setPerms(p); setRoles(r); }).catch(() => setError(true)).finally(() => setLoading(false)); }
  useEffect(() => { load(); }, []);

  const grouped = useMemo(() => {
    const g: Record<string, Permission[]> = {};
    perms.forEach((p) => { if (!g[p.category]) g[p.category] = []; g[p.category].push(p); });
    return g;
  }, [perms]);

  const filtered = useMemo(() => {
    const result: Record<string, Permission[]> = {};
    Object.entries(grouped).forEach(([cat, permsList]) => {
      const f = permsList.filter((p) => p.name.toLowerCase().includes(search.toLowerCase()) || p.key.includes(search));
      if (f.length) result[cat] = f;
    });
    return result;
  }, [grouped, search]);

  function toggle(key: string) {
    setAssigned((prev) => { const n = new Set(prev); if (n.has(key)) n.delete(key); else n.add(key); return n; });
  }

  function selectAll(catPerms: Permission[]) {
    const allSelected = catPerms.every((p) => assigned.has(p.id));
    setAssigned((prev) => { const n = new Set(prev); catPerms.forEach((p) => { if (allSelected) n.delete(p.id); else n.add(p.id); }); return n; });
  }

  if (error) return <ErrorState onRetry={load} />;

  return (
    <div>
      <PageHeader title={t('permission.list')} description="Manage role-based permissions" />
      <div className="flex gap-4 mb-6">
        <div className="flex gap-2 flex-wrap">
          {roles.map((r) => (
            <Button key={r.id} variant={selectedRole === r.id ? 'default' : 'outline'} size="sm" onClick={() => setSelectedRole(r.id)}>{r.name}</Button>
          ))}
        </div>
        <div className="relative flex-1 max-w-xs ml-auto">
          <Search size={16} className="absolute left-3 top-1/2 -translate-y-1/2 text-text-muted" />
          <Input placeholder={t('permission.search')} value={search} onChange={(e) => setSearch(e.target.value)} className="pl-9" />
        </div>
      </div>
      {loading ? <TableSkeleton /> : (
        <div className="space-y-4">
          {Object.entries(filtered).map(([cat, catPerms]) => (
            <Card key={cat}>
              <CardHeader className="flex flex-row items-center justify-between py-4">
                <CardTitle className="text-base flex items-center gap-2"><Shield size={16} className="text-accent" />{cat}</CardTitle>
                <Button variant="ghost" size="sm" onClick={() => selectAll(catPerms)} className="text-xs">
                  {catPerms.every((p) => assigned.has(p.id)) ? <Square size={14} /> : <CheckSquare size={14} />}
                  {catPerms.every((p) => assigned.has(p.id)) ? ' Clear All' : ' Select All'}
                </Button>
              </CardHeader>
              <CardContent className="py-2 grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-2">
                {catPerms.map((p) => (
                  <label key={p.id} className="flex items-center gap-3 rounded-md px-3 py-2 hover:bg-surface-muted cursor-pointer transition-colors">
                    <input type="checkbox" checked={assigned.has(p.id)} onChange={() => toggle(p.id)} className="rounded border-border text-accent focus:ring-accent" />
                    <div><span className="text-sm text-text">{p.name}</span><p className="text-xs text-text-muted">{p.description}</p></div>
                  </label>
                ))}
              </CardContent>
            </Card>
          ))}
        </div>
      )}
    </div>
  );
}

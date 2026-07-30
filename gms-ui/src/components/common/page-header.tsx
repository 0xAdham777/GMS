import { Button } from '@/components/ui/button';
import { Plus } from 'lucide-react';

interface PageHeaderProps {
  title: string; description?: string; onAdd?: () => void; addLabel?: string; children?: React.ReactNode;
}

export function PageHeader({ title, description, onAdd, addLabel, children }: PageHeaderProps) {
  return (
    <div className="flex items-center justify-between mb-6">
      <div>
        <h1 className="text-2xl font-bold text-text">{title}</h1>
        {description && <p className="text-sm text-text-muted mt-1">{description}</p>}
      </div>
      <div className="flex items-center gap-2">
        {children}
        {onAdd && <Button onClick={onAdd}><Plus size={16} />{addLabel || 'Add'}</Button>}
      </div>
    </div>
  );
}

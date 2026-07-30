import { useRef } from 'react';
import { cn } from '@/utils/cn';
import { Calendar } from 'lucide-react';

interface DateInputProps {
  value: string;
  onChange: (value: string) => void;
  id?: string;
  className?: string;
  placeholder?: string;
  error?: boolean;
  onBlur?: () => void;
  disabled?: boolean;
}

export function DateInput({ value, onChange, id, className, placeholder = 'Select date', error, onBlur, disabled }: DateInputProps) {
  const ref = useRef<HTMLInputElement>(null);

  return (
    <div
      role="button"
      tabIndex={0}
      onClick={() => ref.current?.showPicker?.() ?? ref.current?.focus()}
      onKeyDown={(e) => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); ref.current?.showPicker?.() ?? ref.current?.focus(); } }}
      className={cn(
        'relative flex h-11 w-full cursor-pointer items-center rounded-md border bg-surface px-3 text-sm transition-colors',
        error ? 'border-error focus-within:ring-2 focus-within:ring-error/30' : 'border-border focus-within:ring-2 focus-within:ring-accent/30',
        'hover:border-accent/50',
        disabled && 'cursor-not-allowed opacity-50',
        className
      )}
    >
      {value ? (
        <span className="text-text">{value}</span>
      ) : (
        <span className="text-text-muted">{placeholder}</span>
      )}
      <Calendar size={16} className="ml-auto shrink-0 text-text-muted" />
      <input
        ref={ref}
        type="date"
        id={id}
        value={value}
        onChange={(e) => onChange(e.target.value)}
        onBlur={onBlur}
        disabled={disabled}
        className="absolute inset-0 opacity-0 cursor-pointer"
        tabIndex={-1}
      />
    </div>
  );
}

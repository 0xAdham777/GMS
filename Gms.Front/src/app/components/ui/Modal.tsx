import * as Dialog from '@radix-ui/react-dialog';
import { X } from 'lucide-react';

interface ModalProps {
  open: boolean;
  onClose: () => void;
  title: string;
  description?: string;
  children: React.ReactNode;
  size?: 'sm' | 'md' | 'lg' | 'xl';
}

const sizeClasses = {
  sm: 'max-w-sm',
  md: 'max-w-lg',
  lg: 'max-w-2xl',
  xl: 'max-w-4xl',
};

export function Modal({ open, onClose, title, description, children, size = 'md' }: ModalProps) {
  return (
    <Dialog.Root open={open} onOpenChange={v => !v && onClose()}>
      <Dialog.Portal>
        <Dialog.Overlay className="fixed inset-0 z-40 bg-black/50 backdrop-blur-sm animate-in fade-in" />
        <Dialog.Content
          className={`fixed z-50 inset-0 flex items-center justify-center p-4 ${sizeClasses[size]}`}
          style={{ maxWidth: 'min(100vw - 2rem, var(--modal-max-w, 40rem))', margin: 'auto' }}
          aria-describedby={description ? 'modal-description' : undefined}
        >
          <div className="bg-card border border-border rounded-2xl shadow-2xl w-full max-h-[90vh] flex flex-col">
            {/* Header */}
            <div className="flex items-center justify-between px-6 py-4 border-b border-border shrink-0">
              <Dialog.Title className="font-bold text-lg" style={{ fontFamily: 'Nunito, sans-serif' }}>
                {title}
              </Dialog.Title>
              <Dialog.Close
                onClick={onClose}
                className="p-1.5 rounded-lg hover:bg-muted transition-colors text-muted-foreground"
              >
                <X className="w-4 h-4" />
              </Dialog.Close>
            </div>

            {description && (
              <Dialog.Description id="modal-description" className="px-6 pt-2 text-sm text-muted-foreground">
                {description}
              </Dialog.Description>
            )}

            {/* Body */}
            <div className="flex-1 overflow-y-auto px-6 py-4">
              {children}
            </div>
          </div>
        </Dialog.Content>
      </Dialog.Portal>
    </Dialog.Root>
  );
}

import { useState } from 'react';
import { useApp } from '../../context/AppContext';
import { Modal } from '../../components/ui/Modal';
import { Coach } from '../../data/mockData';
import { Plus, Edit2, Users, Award } from 'lucide-react';
import { toast } from 'sonner';

function CoachCard({ coach, onEdit }: { coach: Coach; onEdit: () => void }) {
  const { t } = useApp();
  return (
    <div className="bg-card border border-border rounded-xl p-5 hover:shadow-md transition-shadow">
      <div className="flex items-start gap-4">
        <img src={coach.person.photo ?? `https://i.pravatar.cc/80?u=${coach.id}`} alt="" className="w-14 h-14 rounded-full object-cover ring-2 ring-primary/20 shrink-0" />
        <div className="flex-1 min-w-0">
          <div className="font-bold" style={{ fontFamily: 'Nunito, sans-serif' }}>{coach.person.firstName} {coach.person.lastName}</div>
          <div className="text-sm text-muted-foreground">{coach.person.email}</div>
          <div className="flex items-center gap-2 mt-2 flex-wrap">
            <span className={`text-xs px-2 py-0.5 rounded-full font-semibold ${coach.isActive ? 'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/40 dark:text-emerald-400' : 'bg-muted text-muted-foreground'}`}>
              {coach.isActive ? t('common.active') : t('common.inactive')}
            </span>
            {coach.employeeId && <span className="text-xs bg-blue-100 text-blue-700 dark:bg-blue-900/40 dark:text-blue-400 px-2 py-0.5 rounded-full font-semibold">{t('coach.staff')}</span>}
          </div>
        </div>
        <button onClick={onEdit} className="p-2 hover:bg-muted rounded-lg transition-colors text-muted-foreground hover:text-foreground shrink-0">
          <Edit2 className="w-4 h-4" />
        </button>
      </div>

      <div className="mt-4 space-y-3">
        <div>
          <div className="text-xs font-semibold text-muted-foreground uppercase tracking-wide mb-1.5">{t('coach.specializations')}</div>
          <div className="flex flex-wrap gap-1.5">
            {coach.specializations.map(s => (
              <span key={s} className="text-xs bg-primary/10 text-primary px-2 py-0.5 rounded-full font-medium">{s}</span>
            ))}
          </div>
        </div>
        <div>
          <div className="text-xs font-semibold text-muted-foreground uppercase tracking-wide mb-1.5">{t('coach.certifications')}</div>
          <div className="flex flex-wrap gap-1.5">
            {coach.certifications.map(c => (
              <span key={c} className="text-xs bg-amber-100 text-amber-700 dark:bg-amber-900/30 dark:text-amber-400 px-2 py-0.5 rounded-full font-medium flex items-center gap-1">
                <Award className="w-3 h-3" />{c}
              </span>
            ))}
          </div>
        </div>
        <div className="flex items-center gap-1.5 text-sm text-muted-foreground">
          <Users className="w-4 h-4" />
          <span>{t('coach.assignedMembers', { count: coach.assignedMembers.length })}</span>
        </div>
      </div>
    </div>
  );
}

export function CoachesPage() {
  const { coaches, t } = useApp();
  const [showModal, setShowModal] = useState(false);
  const [editing, setEditing] = useState<Coach | null>(null);

  return (
    <div className="space-y-5">
      <div className="flex items-center justify-between">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('coach.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('coach.sub', { count: coaches.length, active: coaches.filter(c => c.isActive).length })}</p>
        </div>
        <button onClick={() => { setEditing(null); setShowModal(true); }} className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 text-sm font-medium">
          <Plus className="w-4 h-4" /> {t('coach.add')}
        </button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-5">
        {coaches.map(coach => (
          <CoachCard key={coach.id} coach={coach} onEdit={() => { setEditing(coach); setShowModal(true); }} />
        ))}
      </div>

      <Modal open={showModal} onClose={() => { setShowModal(false); setEditing(null); }} title={editing ? t('coach.editTitle') : t('coach.addTitle')} size="lg">
        <form className="space-y-4" onSubmit={e => { e.preventDefault(); toast.success(t('coach.savedToast')); setShowModal(false); }}>
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium mb-1">{t('common.firstName')}</label>
              <input type="text" defaultValue={editing?.person.firstName} required className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
            </div>
            <div>
              <label className="block text-sm font-medium mb-1">{t('common.lastName')}</label>
              <input type="text" defaultValue={editing?.person.lastName} required className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
            </div>
            <div className="col-span-2">
              <label className="block text-sm font-medium mb-1">{t('coach.specializationsField')}</label>
              <input type="text" defaultValue={editing?.specializations.join(', ')} placeholder={t('coach.specPlaceholder')} className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
            </div>
            <div className="col-span-2">
              <label className="block text-sm font-medium mb-1">{t('coach.certField')}</label>
              <input type="text" defaultValue={editing?.certifications.join(', ')} placeholder={t('coach.certPlaceholder')} className="w-full px-3 py-2 bg-input-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30" />
            </div>
          </div>
          <div className="flex justify-end gap-3 pt-2">
            <button type="button" onClick={() => setShowModal(false)} className="px-4 py-2 rounded-lg border border-border text-sm font-medium hover:bg-muted">{t('common.cancel')}</button>
            <button type="submit" className="px-4 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90">{editing ? t('common.save') : t('common.add')}</button>
          </div>
        </form>
      </Modal>
    </div>
  );
}

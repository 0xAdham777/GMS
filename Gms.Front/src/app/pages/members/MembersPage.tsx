import { useEffect, useRef, useState, type ChangeEvent } from 'react';
import { useApp } from '../../context/AppContext';
import { DataTable, Column } from '../../components/ui/DataTable';
import { StatusBadge } from '../../components/ui/StatusBadge';
import { Modal } from '../../components/ui/Modal';
import { Member } from '../../data/mockData';
import { Eye, Edit2, UserPlus, Camera, Check, User, X, Upload } from 'lucide-react';
import { toast } from 'sonner';

/* ─────────────────────────────────────────────
   Plan options (single source of truth)
───────────────────────────────────────────── */
const PLANS = [
  { id: 'basic',     label: 'Monthly Basic',   price: '$49.99',  period: 'month' },
  { id: 'premium',   label: 'Monthly Premium', price: '$79.99',  period: 'month', popular: true },
  { id: 'quarterly', label: 'Quarterly',       price: '$129.99', period: '3 months' },
  { id: 'annual',    label: 'Annual Elite',    price: '$399.99', period: 'year' },
];

/* ─────────────────────────────────────────────
   Table columns
───────────────────────────────────────────── */
function useMemberColumns(): Column<Member>[] {
  const { t } = useApp();
  return [
    {
      key: 'person.photo', label: '', width: 'w-12',
      render: (_value: unknown, row: Member) => (
        <img
          src={row.person.photo ?? `https://i.pravatar.cc/40?u=${row.id}`}
          alt={row.person.firstName}
          className="w-8 h-8 rounded-full object-cover"
        />
      ),
    },
    {
      key: 'person.firstName', label: t('member.colName'), sortable: true,
      render: (_value: unknown, row: Member) => (
        <div>
          <div className="font-semibold">{row.person.firstName} {row.person.lastName}</div>
          <div className="text-xs text-muted-foreground font-mono">{row.person.email}</div>
        </div>
      ),
    },
    {
      key: 'person.phone', label: t('member.colPhone'),
      render: (_value: unknown, row: Member) => (
        <span className="font-mono text-sm">{row.person.phone}</span>
      ),
    },
    {
      key: 'status', label: t('member.colStatus'), sortable: true,
      render: (value: unknown) => <StatusBadge status={String(value)} />,
    },
    {
      key: 'joinDate', label: t('member.colJoin'), sortable: true,
      render: (value: unknown) => <span className="font-mono text-sm">{String(value)}</span>,
    },
    {
      key: 'subscriptionEndDate', label: t('member.colExpires'), sortable: true,
      render: (value: unknown) => {
        const d    = new Date(String(value));
        const today = new Date('2026-08-02');
        const diff  = Math.ceil((d.getTime() - today.getTime()) / 86_400_000);
        return (
          <span className={`font-mono text-sm ${
            diff < 0 ? 'text-red-500' : diff <= 7 ? 'text-amber-500' : 'text-foreground'
          }`}>
            {String(value)}
          </span>
        );
      },
    },
    {
      key: 'rfidCard', label: t('member.colRFID'),
      render: (_value: unknown, row: Member) => row.rfidCard
        ? <span className="font-mono text-xs text-emerald-600 dark:text-emerald-400">{row.rfidCard.cardNumber}</span>
        : <span className="text-xs text-muted-foreground">—</span>,
    },
  ];
}

/* ─────────────────────────────────────────────
   Main page
───────────────────────────────────────────── */
export function MembersPage() {
  const { members, t } = useApp();
  const columns = useMemberColumns();

  const [selected,     setSelected]     = useState<Member | null>(null);
  const [showDetail,   setShowDetail]   = useState(false);
  const [showAdd,      setShowAdd]      = useState(false);
  const [filter,       setFilter]       = useState<string>('All');
  const [photoPreview, setPhotoPreview] = useState<string | null>(null);
  const [selectedPlan, setSelectedPlan] = useState<string>('basic');
  const [isCameraOpen, setIsCameraOpen] = useState(false);
  const [cameraStream, setCameraStream] = useState<MediaStream | null>(null);
  const videoRef = useRef<HTMLVideoElement | null>(null);
  const canvasRef = useRef<HTMLCanvasElement | null>(null);

  const statusFilters = ['All', 'Active', 'Expired', 'Last Day'];
  const filtered = filter === 'All' ? members : members.filter(m => m.status === filter);

  /* handlers */
  const handleView = (m: Member) => { setSelected(m); setShowDetail(true); };

  const handleAddOpen = () => {
    setPhotoPreview(selected?.person.photo ?? null);
    setSelectedPlan('basic');
    setShowAdd(true);
  };

  const handleAddClose = () => {
    setShowAdd(false);
    setSelected(null);
    setPhotoPreview(null);
    setIsCameraOpen(false);
    cameraStream?.getTracks().forEach(track => track.stop());
    setCameraStream(null);
  };

  const stopCamera = () => {
    cameraStream?.getTracks().forEach(track => track.stop());
    setCameraStream(null);
    setIsCameraOpen(false);
  };

  const openCamera = async () => {
    if (!navigator.mediaDevices?.getUserMedia) {
      toast.error('Camera is not supported in this browser.');
      return;
    }

    try {
      const stream = await navigator.mediaDevices.getUserMedia({ video: { facingMode: 'user' }, audio: false });
      setCameraStream(stream);
      setIsCameraOpen(true);
    } catch {
      toast.error('Camera access was denied or unavailable.');
    }
  };

  const capturePhoto = () => {
    if (!videoRef.current || !canvasRef.current) return;

    const video = videoRef.current;
    const canvas = canvasRef.current;
    const width = video.videoWidth || 640;
    const height = video.videoHeight || 480;

    canvas.width = width;
    canvas.height = height;

    const context = canvas.getContext('2d');
    if (!context) return;

    context.drawImage(video, 0, 0, width, height);
    const dataUrl = canvas.toDataURL('image/jpeg', 0.9);
    setPhotoPreview(dataUrl);
    stopCamera();
  };

  const handlePhotoChange = (event: ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (!file) return;
    const reader = new FileReader();
    reader.onload = () => {
      if (typeof reader.result === 'string') setPhotoPreview(reader.result);
    };
    reader.readAsDataURL(file);
  };

  useEffect(() => {
    if (videoRef.current && cameraStream) {
      videoRef.current.srcObject = cameraStream;
    }
  }, [cameraStream]);

  useEffect(() => {
    return () => {
      cameraStream?.getTracks().forEach(track => track.stop());
    };
  }, [cameraStream]);

  /* ── render ── */
  return (
    <div className="space-y-5">

      {/* Page header */}
      <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-3">
        <div>
          <h2 style={{ fontFamily: 'Nunito, sans-serif' }}>{t('member.title')}</h2>
          <p className="text-sm text-muted-foreground">{t('member.sub', { count: members.length })}</p>
        </div>
        <button
          onClick={handleAddOpen}
          className="flex items-center gap-2 px-4 py-2 bg-primary text-primary-foreground rounded-lg hover:bg-primary/90 transition-colors text-sm font-medium shrink-0"
        >
          <UserPlus className="w-4 h-4" />
          {t('member.add')}
        </button>
      </div>

      {/* Status filter tabs */}
      <div className="flex gap-2 flex-wrap">
        {statusFilters.map(s => (
          <button
            key={s}
            onClick={() => setFilter(s)}
            className={`px-4 py-1.5 rounded-full text-sm font-medium transition-colors ${
              filter === s
                ? 'bg-primary text-primary-foreground'
                : 'bg-muted text-muted-foreground hover:bg-muted/80'
            }`}
          >
            {s === 'All' ? t('common.all') : t(`status.${s}`, undefined, s)}
            <span className="ms-1.5 font-mono text-xs opacity-70">
              ({s === 'All' ? members.length : members.filter(m => m.status === s).length})
            </span>
          </button>
        ))}
      </div>

      {/* Table */}
      <DataTable
        data={filtered}
        columns={columns}
        searchKeys={['person.firstName', 'person.lastName', 'person.email', 'person.phone'] as any}
        pageSize={8}
        actions={(row: Member) => (
          <>
            <button
              onClick={() => handleView(row)}
              className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground"
              title={t('common.view')}
            >
              <Eye className="w-4 h-4" />
            </button>
            <button
              onClick={() => { setSelected(row); setShowAdd(true); }}
              className="p-1.5 hover:bg-muted rounded transition-colors text-muted-foreground hover:text-foreground"
              title={t('common.edit')}
            >
              <Edit2 className="w-4 h-4" />
            </button>
          </>
        )}
      />

      {/* ── Detail Modal ── */}
      <Modal
        open={showDetail}
        onClose={() => setShowDetail(false)}
        title={t('member.detailTitle')}
        size="lg"
      >
        {selected && (
          <div className="space-y-5">
            <div className="flex items-center gap-4">
              <img
                src={selected.person.photo ?? `https://i.pravatar.cc/80?u=${selected.id}`}
                alt=""
                className="w-16 h-16 rounded-full object-cover ring-2 ring-primary/30"
              />
              <div>
                <div className="text-xl font-bold" style={{ fontFamily: 'Nunito, sans-serif' }}>
                  {selected.person.firstName} {selected.person.lastName}
                </div>
                <div className="text-sm text-muted-foreground">{selected.person.email}</div>
                <StatusBadge status={selected.status} />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4 text-sm">
              {([
                [t('common.phone'),        selected.person.phone],
                [t('common.gender'),       selected.person.gender],
                [t('common.dateOfBirth'),  selected.person.dateOfBirth],
                [t('member.colJoin'),      selected.joinDate],
                [t('member.subEnd'),       selected.subscriptionEndDate],
                [t('common.address'),      selected.person.address],
                [t('member.rfidCard'),     selected.rfidCard?.cardNumber ?? t('common.notAssigned')],
              ] as [string, string][]).map(([label, value]) => (
                <div key={label}>
                  <div className="text-muted-foreground text-xs font-semibold uppercase tracking-wide mb-0.5">{label}</div>
                  <div className="font-mono">{value}</div>
                </div>
              ))}
            </div>

            <div>
              <div className="text-sm font-semibold mb-2" style={{ fontFamily: 'Nunito, sans-serif' }}>
                {t('member.subHistory')}
              </div>
              <div className="space-y-2">
                {selected.subscriptions.map(sub => (
                  <div key={sub.id} className="flex items-center gap-3 p-3 bg-muted/50 rounded-lg text-sm">
                    <div className="flex-1">
                      <div className="font-semibold">{sub.planName}</div>
                      <div className="text-xs text-muted-foreground font-mono">
                        {sub.startDate} → {sub.endDate}
                      </div>
                    </div>
                    <div className="font-mono font-bold text-primary">${sub.price}</div>
                    {sub.isAutoRenew && (
                      <span className="text-xs bg-blue-100 text-blue-700 dark:bg-blue-900/40 dark:text-blue-400 px-2 py-0.5 rounded-full font-semibold">
                        {t('common.autoRenew')}
                      </span>
                    )}
                  </div>
                ))}
              </div>
            </div>
          </div>
        )}
      </Modal>

      {/* ── Add / Edit Modal (redesigned) ── */}
      <Modal
        open={showAdd}
        onClose={handleAddClose}
        title={selected ? t('member.editTitle') : t('member.addTitle')}
        size="lg"
      >
        <form
          className="space-y-5"
          onSubmit={e => {
            e.preventDefault();
            toast.success(
              selected ? t('member.updatedToast') : t('member.addedToast'),
              { description: t('member.savedDesc') },
            );
            handleAddClose();
          }}
        >
          {/* ── Photo section ── */}
          <div className="flex flex-col gap-3 p-4 rounded-xl border border-border bg-muted/30">
            <div className="flex items-center gap-4">
              {/* Avatar preview */}
              <div className="w-14 h-14 rounded-full border-2 border-primary/20 bg-muted flex items-center justify-center overflow-hidden shrink-0">
                {photoPreview
                  ? <img src={photoPreview} alt="Preview" className="w-full h-full object-cover" />
                  : <User className="w-6 h-6 text-muted-foreground" />
                }
              </div>

              {/* Text */}
              <div className="flex-1 min-w-0">
                <p className="text-sm font-medium text-foreground">Profile photo</p>
                <p className="text-xs text-muted-foreground mt-0.5">
                  Capture a new photo or choose one from your device.
                </p>
              </div>
            </div>

            <div className="flex flex-wrap gap-2">
              <button
                type="button"
                onClick={() => void openCamera()}
                className="flex items-center gap-2 px-3 py-2 bg-primary text-primary-foreground rounded-lg text-xs font-medium cursor-pointer hover:bg-primary/90 transition-colors shrink-0"
              >
                <Camera className="w-3.5 h-3.5" />
                Take photo
              </button>
              <label
                htmlFor="member-photo-file"
                className="flex items-center gap-2 px-3 py-2 border border-border bg-background text-foreground rounded-lg text-xs font-medium cursor-pointer hover:bg-muted transition-colors shrink-0"
              >
                <Upload className="w-3.5 h-3.5" />
                Choose from device
              </label>
              <input
                id="member-photo-file"
                type="file"
                accept="image/*"
                className="hidden"
                onChange={handlePhotoChange}
              />
            </div>

            {isCameraOpen && (
              <div className="rounded-xl border border-border bg-background p-3 shadow-sm">
                <div className="mb-2 flex items-center justify-between">
                  <p className="text-sm font-medium text-foreground">Camera preview</p>
                  <button
                    type="button"
                    onClick={stopCamera}
                    className="text-xs text-muted-foreground hover:text-foreground"
                  >
                    Close
                  </button>
                </div>
                <video
                  ref={videoRef}
                  autoPlay
                  playsInline
                  muted
                  className="w-full rounded-lg bg-black object-cover"
                />
                <canvas ref={canvasRef} className="hidden" />
                <div className="mt-2 flex justify-end">
                  <button
                    type="button"
                    onClick={capturePhoto}
                    className="flex items-center gap-2 rounded-lg bg-primary px-3 py-2 text-xs font-medium text-primary-foreground"
                  >
                    <Camera className="w-3.5 h-3.5" />
                    Capture photo
                  </button>
                </div>
              </div>
            )}
          </div>

          {/* ── Personal info ── */}
          <div>
            <p className="text-xs font-semibold text-muted-foreground uppercase tracking-wider mb-3 pb-2 border-b border-border">
              Personal info
            </p>
            <div className="grid grid-cols-2 gap-3">
              {([
                { label: t('common.firstName'), id: 'firstName', defaultValue: selected?.person.firstName, required: true },
                { label: t('common.lastName'),  id: 'lastName',  defaultValue: selected?.person.lastName,  required: true },
                { label: t('common.email'),     id: 'email',     defaultValue: selected?.person.email,     required: true, type: 'email' },
                { label: t('common.phone'),     id: 'phone',     defaultValue: selected?.person.phone },
                { label: t('common.dateOfBirth'), id: 'dob',     defaultValue: selected?.person.dateOfBirth, type: 'date' },
              ] as const).map(f => (
                <div key={f.id}>
                  <label htmlFor={f.id} className="block text-xs font-medium text-muted-foreground mb-1">
                    {f.label}
                  </label>
                  <input
                    id={f.id}
                    type={(f as any).type ?? 'text'}
                    defaultValue={(f as any).defaultValue}
                    required={(f as any).required}
                    className="w-full px-3 py-2 bg-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30 transition"
                  />
                </div>
              ))}

              {/* Gender */}
              <div>
                <label htmlFor="gender" className="block text-xs font-medium text-muted-foreground mb-1">
                  {t('common.gender')}
                </label>
                <select
                  id="gender"
                  defaultValue={selected?.person.gender}
                  className="w-full px-3 py-2 bg-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30"
                >
                  <option value="">{t('common.select', undefined, 'Select')}</option>
                  <option>{t('common.male')}</option>
                  <option>{t('common.female')}</option>
                  <option>{t('common.other')}</option>
                </select>
              </div>

              {/* Address (full width) */}
              <div className="col-span-2">
                <label htmlFor="address" className="block text-xs font-medium text-muted-foreground mb-1">
                  {t('common.address')}
                </label>
                <input
                  id="address"
                  type="text"
                  defaultValue={selected?.person.address}
                  className="w-full px-3 py-2 bg-background border border-border rounded-lg text-sm outline-none focus:ring-2 focus:ring-primary/30 transition"
                />
              </div>
            </div>
          </div>

          {/* ── Subscription plan ── */}
          <div>
            <p className="text-xs font-semibold text-muted-foreground uppercase tracking-wider mb-3 pb-2 border-b border-border">
              {t('member.planField')}
            </p>
            <div className="grid grid-cols-2 gap-2">
              {PLANS.map(plan => (
                <button
                  key={plan.id}
                  type="button"
                  onClick={() => setSelectedPlan(plan.id)}
                  className={`relative text-left p-3 rounded-xl border text-sm transition-all ${
                    selectedPlan === plan.id
                      ? 'border-primary bg-primary/5 ring-1 ring-primary/20'
                      : 'border-border bg-background hover:border-muted-foreground/40 hover:bg-muted/40'
                  }`}
                >
                  {/* Popular badge */}
                  {plan.popular && (
                    <span className="absolute top-2 right-2 text-[10px] font-semibold bg-blue-100 text-blue-700 dark:bg-blue-900/40 dark:text-blue-400 px-1.5 py-0.5 rounded-full">
                      Popular
                    </span>
                  )}

                  {/* Selected checkmark */}
                  {selectedPlan === plan.id && (
                    <span className="absolute top-2 right-2 w-4 h-4 rounded-full bg-primary flex items-center justify-center">
                      <Check className="w-2.5 h-2.5 text-primary-foreground" />
                    </span>
                  )}

                  <p className={`font-medium ${selectedPlan === plan.id ? 'text-primary' : 'text-foreground'} ${plan.popular ? 'pr-12' : ''}`}>
                    {plan.label}
                  </p>
                  <p className="text-xs text-muted-foreground mt-0.5 font-mono">
                    {plan.price} / {plan.period}
                  </p>
                </button>
              ))}
            </div>
          </div>

          {/* ── Footer actions ── */}
          <div className="flex justify-end gap-2 pt-1">
            <button
              type="button"
              onClick={handleAddClose}
              className="px-4 py-2 rounded-lg border border-border text-sm font-medium hover:bg-muted transition-colors"
            >
              {t('common.cancel')}
            </button>
            <button
              type="submit"
              className="flex items-center gap-1.5 px-4 py-2 bg-primary text-primary-foreground rounded-lg text-sm font-medium hover:bg-primary/90 transition-colors"
            >
              <Check className="w-4 h-4" />
              {selected ? t('member.saveChanges') : t('member.add')}
            </button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
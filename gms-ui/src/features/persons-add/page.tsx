import { useState, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import { useTranslation } from 'react-i18next';
import { motion } from 'framer-motion';
import { useCamera } from '@/hooks/useCamera';
import { useNotifStore } from '@/store/notifications';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Select } from '@/components/ui/select';
import { DateInput } from '@/components/ui/date-input';
import { cn } from '@/utils/cn';
import type { Person } from '@/types';
import { ArrowLeft, Camera, Upload, User, X, Check, AlertCircle, Loader2 } from 'lucide-react';

interface FormData {
  firstName: string;
  lastName: string;
  gender: number;
  dateOfBirth: string;
  nationalId: string;
  phone: string;
  email: string;
  picture: string | null;
}

interface FormErrors {
  firstName?: string;
  lastName?: string;
  gender?: string;
  dateOfBirth?: string;
  nationalId?: string;
  phone?: string;
  email?: string;
}

const ACCEPTED_TYPES = ['image/jpeg', 'image/png', 'image/webp'];
const MAX_FILE_SIZE = 5 * 1024 * 1024;

function validateForm(data: FormData): FormErrors {
  const errors: FormErrors = {};

  if (!data.firstName.trim()) errors.firstName = 'First name is required.';
  else if (data.firstName.length > 50) errors.firstName = 'First name must be 50 characters or less.';

  if (!data.lastName.trim()) errors.lastName = 'Last name is required.';
  else if (data.lastName.length > 50) errors.lastName = 'Last name must be 50 characters or less.';

  if (data.gender !== 0 && data.gender !== 1) errors.gender = 'Gender must be Male or Female.';

  if (data.dateOfBirth && !/^\d{4}-\d{2}-\d{2}$/.test(data.dateOfBirth)) errors.dateOfBirth = 'Use YYYY-MM-DD format.';

  if (!data.phone.trim()) errors.phone = 'Phone number is required.';
  else if (data.phone.length > 20) errors.phone = 'Phone number must be 20 characters or less.';

  if (data.nationalId && data.nationalId.length > 30) errors.nationalId = 'National ID must be 30 characters or less.';

  if (data.email) {
    if (data.email.length > 100) errors.email = 'Email must be 100 characters or less.';
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(data.email)) errors.email = 'Please enter a valid email address.';
  }

  return errors;
}

export default function AddPersonPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const addNotif = useNotifStore((s) => s.add);
  const fileRef = useRef<HTMLInputElement>(null);

  const [form, setForm] = useState<FormData>({ firstName: '', lastName: '', gender: 0, dateOfBirth: '', nationalId: '', phone: '', email: '', picture: null });
  const [errors, setErrors] = useState<FormErrors>({});
  const [touched, setTouched] = useState<Set<string>>(new Set());
  const [submitting, setSubmitting] = useState(false);
  const [cameraOpen, setCameraOpen] = useState(false);
  const [uploadError, setUploadError] = useState<string | null>(null);

  const cam = useCamera();

  function setField<K extends keyof FormData>(key: K, value: FormData[K]) {
    setForm((prev) => ({ ...prev, [key]: value }));
    if (touched.has(key)) {
      const next = { ...form, [key]: value };
      setErrors(validateForm(next));
    }
  }

  function handleBlur(key: string) {
    setTouched((prev) => new Set(prev).add(key));
    setErrors(validateForm(form));
  }

  function handleFileSelect(e: React.ChangeEvent<HTMLInputElement>) {
    setUploadError(null);
    const file = e.target.files?.[0];
    if (!file) return;
    if (!ACCEPTED_TYPES.includes(file.type)) {
      setUploadError('Invalid file type. Please select JPG, JPEG, PNG, or WEBP.');
      return;
    }
    if (file.size > MAX_FILE_SIZE) {
      setUploadError('File is too large. Maximum size is 5 MB.');
      return;
    }
    const reader = new FileReader();
    reader.onload = () => setField('picture', reader.result as string);
    reader.readAsDataURL(file);
  }

  function handleUsePhoto(dataUrl: string) {
    setField('picture', dataUrl);
    setCameraOpen(false);
    cam.stopCamera();
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    const allTouched = new Set(['firstName', 'lastName', 'gender', 'dateOfBirth', 'nationalId', 'phone', 'email']);
    setTouched(allTouched);
    const validation = validateForm(form);
    setErrors(validation);
    if (Object.keys(validation).length > 0) return;
    setSubmitting(true);
    setTimeout(() => {
      const person: Person = {
        id: crypto.randomUUID(),
        firstName: form.firstName,
        lastName: form.lastName,
        fullName: `${form.firstName} ${form.lastName}`,
        phone: form.phone,
        email: form.email || undefined,
        nationalId: form.nationalId || undefined,
        dateOfBirth: form.dateOfBirth || undefined,
        gender: form.gender,
        picturePath: form.picture || undefined,
      };
      addNotif({ title: 'Person Added', message: `${person.fullName} has been added successfully.`, type: 'success' });
      setSubmitting(false);
      navigate('/persons');
    }, 800);
  }

  function openCamera() {
    setCameraOpen(true);
    setTimeout(() => cam.requestCamera(), 100);
  }

  function closeCamera() {
    setCameraOpen(false);
    cam.stopCamera();
  }

  const fieldClass = (key: string) => cn(
    'h-11 transition-colors',
    errors[key as keyof FormErrors] && touched.has(key) && 'border-error focus-visible:ring-error'
  );

  return (
    <div className="min-h-screen bg-surface-muted pb-12">
      <div className="sticky top-0 z-30 border-b border-border bg-surface/80 backdrop-blur-md">
        <div className="mx-auto flex max-w-5xl items-center justify-between px-6 py-3">
          <div className="flex items-center gap-4">
            <button onClick={() => navigate('/persons')} className="flex items-center gap-2 rounded-lg px-3 py-2 text-sm text-text-muted hover:bg-surface-muted hover:text-text transition-colors">
              <ArrowLeft size={18} /> Back
            </button>
            <div className="h-5 w-px bg-border" />
            <div>
              <h1 className="text-base font-semibold text-text">Add Person</h1>
              <p className="text-xs text-text-muted">Fill in the details below to create a new person record.</p>
            </div>
          </div>
          <div className="flex items-center gap-3">
            <Button type="button" variant="outline" size="sm" onClick={() => navigate('/persons')} disabled={submitting}>Cancel</Button>
            <Button type="submit" size="sm" form="add-person-form" disabled={submitting}>
              {submitting ? <><Loader2 size={14} className="animate-spin" /> Saving</> : <><Check size={14} /> Save Person</>}
            </Button>
          </div>
        </div>
      </div>

      <form id="add-person-form" onSubmit={handleSubmit} className="mx-auto max-w-5xl px-6 pt-8">
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          <div className="lg:col-span-2 space-y-8">
            <motion.section initial={{ opacity: 0, y: 12 }} animate={{ opacity: 1, y: 0 }} transition={{ duration: 0.35 }}>
              <div className="rounded-xl border border-border bg-surface shadow-sm">
                <div className="border-b border-border px-6 py-4"><h2 className="text-base font-semibold text-text">Personal Information</h2></div>
                <div className="p-6">
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-5">
                    <div>
                      <label htmlFor="firstName" className="mb-1.5 block text-sm font-medium text-text">First Name <span className="text-error">*</span></label>
                      <Input id="firstName" placeholder="Enter first name" value={form.firstName} onChange={(e) => setField('firstName', e.target.value)} onBlur={() => handleBlur('firstName')} className={fieldClass('firstName')} />
                      {errors.firstName && touched.has('firstName') && <p className="mt-1 flex items-center gap-1 text-xs text-error"><AlertCircle size={12} />{errors.firstName}</p>}
                    </div>
                    <div>
                      <label htmlFor="lastName" className="mb-1.5 block text-sm font-medium text-text">Last Name <span className="text-error">*</span></label>
                      <Input id="lastName" placeholder="Enter last name" value={form.lastName} onChange={(e) => setField('lastName', e.target.value)} onBlur={() => handleBlur('lastName')} className={fieldClass('lastName')} />
                      {errors.lastName && touched.has('lastName') && <p className="mt-1 flex items-center gap-1 text-xs text-error"><AlertCircle size={12} />{errors.lastName}</p>}
                    </div>
                    <div>
                      <label htmlFor="gender" className="mb-1.5 block text-sm font-medium text-text">Gender <span className="text-error">*</span></label>
                      <Select id="gender" value={form.gender} onChange={(e) => setField('gender', Number(e.target.value))} onBlur={() => handleBlur('gender')} className={fieldClass('gender')}>
                        <option value={0}>Male</option>
                        <option value={1}>Female</option>
                      </Select>
                      {errors.gender && touched.has('gender') && <p className="mt-1 flex items-center gap-1 text-xs text-error"><AlertCircle size={12} />{errors.gender}</p>}
                    </div>
                    <div>
                      <label htmlFor="dateOfBirth" className="mb-1.5 block text-sm font-medium text-text">Date of Birth <span className="text-text-muted text-xs">(optional)</span></label>
                      <DateInput id="dateOfBirth" value={form.dateOfBirth} onChange={(v) => setField('dateOfBirth', v)} onBlur={() => handleBlur('dateOfBirth')} error={!!(errors.dateOfBirth && touched.has('dateOfBirth'))} />
                      {errors.dateOfBirth && touched.has('dateOfBirth') && <p className="mt-1 flex items-center gap-1 text-xs text-error"><AlertCircle size={12} />{errors.dateOfBirth}</p>}
                    </div>
                  </div>
                </div>
              </div>
            </motion.section>

            <motion.section initial={{ opacity: 0, y: 12 }} animate={{ opacity: 1, y: 0 }} transition={{ duration: 0.35, delay: 0.08 }}>
              <div className="rounded-xl border border-border bg-surface shadow-sm">
                <div className="border-b border-border px-6 py-4"><h2 className="text-base font-semibold text-text">Identification & Contact</h2></div>
                <div className="p-6">
                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-5">
                    <div>
                      <label htmlFor="nationalId" className="mb-1.5 block text-sm font-medium text-text">National ID <span className="text-error">*</span></label>
                      <Input id="nationalId" placeholder="Enter national ID" value={form.nationalId} onChange={(e) => setField('nationalId', e.target.value)} onBlur={() => handleBlur('nationalId')} className={fieldClass('nationalId')} />
                      {errors.nationalId && touched.has('nationalId') && <p className="mt-1 flex items-center gap-1 text-xs text-error"><AlertCircle size={12} />{errors.nationalId}</p>}
                    </div>
                    <div>
                      <label htmlFor="phone" className="mb-1.5 block text-sm font-medium text-text">Phone Number <span className="text-error">*</span></label>
                      <Input id="phone" type="tel" placeholder="+213 5XX XXX XXX" value={form.phone} onChange={(e) => setField('phone', e.target.value)} onBlur={() => handleBlur('phone')} className={fieldClass('phone')} />
                      {errors.phone && touched.has('phone') && <p className="mt-1 flex items-center gap-1 text-xs text-error"><AlertCircle size={12} />{errors.phone}</p>}
                    </div>
                    <div className="sm:col-span-2">
                      <label htmlFor="email" className="mb-1.5 block text-sm font-medium text-text">Email <span className="text-text-muted text-xs">(optional)</span></label>
                      <Input id="email" type="email" placeholder="person@example.com" value={form.email} onChange={(e) => setField('email', e.target.value)} onBlur={() => handleBlur('email')} className={cn(fieldClass('email'), 'max-w-md')} />
                      {errors.email && touched.has('email') && <p className="mt-1 flex items-center gap-1 text-xs text-error"><AlertCircle size={12} />{errors.email}</p>}
                    </div>
                  </div>
                </div>
              </div>
            </motion.section>
          </div>

          <div className="lg:col-span-1">
            <motion.section initial={{ opacity: 0, y: 12 }} animate={{ opacity: 1, y: 0 }} transition={{ duration: 0.35, delay: 0.16 }}>
              <div className="rounded-xl border border-border bg-surface shadow-sm">
                <div className="border-b border-border px-6 py-4"><h2 className="text-base font-semibold text-text">Person Picture</h2></div>
                <div className="p-6 space-y-5">
                  <div className="flex flex-col items-center">
                    <div className="relative mb-4 h-44 w-44 overflow-hidden rounded-2xl border-2 border-dashed border-border bg-surface-muted">
                      {form.picture ? (
                        <img src={form.picture} alt="Person" className="h-full w-full object-cover" />
                      ) : (
                        <div className="flex h-full w-full flex-col items-center justify-center text-text-muted">
                          <User size={40} className="mb-2 opacity-40" />
                          <span className="text-xs">No photo selected</span>
                        </div>
                      )}
                    </div>
                  </div>
                  {uploadError && <p className="flex items-center gap-1 text-xs text-error"><AlertCircle size={12} />{uploadError}</p>}
                  <div className="space-y-3">
                    <Button type="button" variant="outline" className="w-full h-11 gap-2" onClick={() => fileRef.current?.click()}>
                      <Upload size={16} /> Upload Picture
                    </Button>
                    <input ref={fileRef} type="file" accept="image/jpeg,image/png,image/webp" className="hidden" onChange={handleFileSelect} />
                    <Button type="button" variant="outline" className="w-full h-11 gap-2" onClick={openCamera}>
                      <Camera size={16} /> Take Picture
                    </Button>
                    {form.picture && (
                      <Button type="button" variant="ghost" className="w-full h-11 gap-2 text-error hover:text-error" onClick={() => setField('picture', null)}>
                        <X size={16} /> Remove Picture
                      </Button>
                    )}
                  </div>
                </div>
              </div>
            </motion.section>
          </div>
        </div>

        <div className="mt-8 pt-2" />
      </form>

      {cameraOpen && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/60 p-4">
          <motion.div initial={{ opacity: 0, scale: 0.95 }} animate={{ opacity: 1, scale: 1 }} exit={{ opacity: 0, scale: 0.95 }} className="w-full max-w-lg overflow-hidden rounded-2xl border border-border bg-surface shadow-2xl">
            <div className="flex items-center justify-between border-b border-border px-5 py-4">
              <h3 className="font-semibold text-text">Take Picture</h3>
              <button onClick={closeCamera} className="rounded-lg p-1.5 text-text-muted hover:bg-surface-muted hover:text-text transition-colors"><X size={18} /></button>
            </div>
            <div className="p-5">
              {cam.status === 'requesting' && (
                <div className="flex flex-col items-center justify-center gap-3 py-12 text-text-muted">
                  <Loader2 size={32} className="animate-spin text-accent" />
                  <p className="text-sm">Requesting camera access...</p>
                </div>
              )}
              {cam.status === 'error' && (
                <div className="flex flex-col items-center justify-center gap-3 py-12">
                  <AlertCircle size={32} className="text-error" />
                  <p className="text-sm text-error text-center">{cam.error}</p>
                  <Button variant="outline" onClick={closeCamera}>Close</Button>
                </div>
              )}
              {cam.status === 'streaming' && (
                <div className="space-y-4">
                  <div className="relative overflow-hidden rounded-xl bg-black">
                    <video ref={cam.videoRef} autoPlay playsInline className="w-full aspect-[4/3] object-cover" />
                  </div>
                  <div className="flex justify-center">
                    <Button onClick={cam.capture} className="h-12 w-12 rounded-full p-0 shadow-lg">
                      <div className="h-8 w-8 rounded-full border-2 border-white" />
                    </Button>
                  </div>
                </div>
              )}
              {cam.status === 'captured' && (
                <div className="space-y-4">
                  <div className="relative overflow-hidden rounded-xl bg-black">
                    {cam.capturedImage && <img src={cam.capturedImage} alt="Captured" className="w-full aspect-[4/3] object-cover" />}
                  </div>
                  <div className="flex justify-center gap-3">
                    <Button variant="outline" onClick={cam.retake}>Retake</Button>
                    <Button onClick={() => cam.capturedImage && handleUsePhoto(cam.capturedImage)}>Use Photo</Button>
                  </div>
                </div>
              )}
              <canvas ref={cam.canvasRef} className="hidden" />
            </div>
            <div className="flex justify-end border-t border-border px-5 py-3">
              <Button variant="ghost" onClick={closeCamera}>Cancel</Button>
            </div>
          </motion.div>
        </div>
      )}
    </div>
  );
}

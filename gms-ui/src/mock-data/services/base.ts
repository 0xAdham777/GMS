import { logger } from '@/utils/logger';

export function delay(ms = 400): Promise<void> {
  return new Promise((r) => setTimeout(r, ms));
}

export async function mockResponse<T>(data: T, fail = false): Promise<T> {
  await delay();
  if (fail) {
    logger.error('Mock API error', { data });
    throw new Error('Simulated server error');
  }
  return data;
}

type Item = { id: string };

export function createMockStore<T extends Item>(initial: T[]) {
  let items = [...initial];
  return {
    getAll: () => items,
    getById: (id: string) => items.find((i) => i.id === id),
    create: (item: T) => { items = [...items, item]; return item; },
    update: (id: string, updates: Partial<T>) => {
      items = items.map((i) => (i.id === id ? { ...i, ...updates } : i));
      return items.find((i) => i.id === id)!;
    },
    delete: (id: string) => { items = items.filter((i) => i.id !== id); },
  };
}

import type {
  CreateIngredientRequest,
  CreateProductRequest,
  CreateReceiptRequest,
  CreateRecipeRequest,
  CreateStoreRequest,
  Ingredient,
  PriceRecord,
  Product,
  Receipt,
  Recipe,
  Store,
  UpdateIngredientRequest,
  UpdateProductRequest,
  UpdateRecipeRequest,
  UpdateStoreRequest,
} from '../types/catalog'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || '/api'

let authToken: string | null = null

export function setCatalogAuthToken(token: string | null) {
  authToken = token
}

function authHeaders(): HeadersInit {
  return authToken
    ? { 'Content-Type': 'application/json', Authorization: `Bearer ${authToken}` }
    : { 'Content-Type': 'application/json' }
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...init,
    headers: { ...authHeaders(), ...(init?.headers ?? {}) },
  })
  if (!response.ok) {
    let message = `HTTP error! status: ${response.status}`
    try {
      const body = await response.json()
      if (body?.error) message = body.error
    } catch {
      /* ignore non-JSON error bodies */
    }
    throw new Error(message)
  }
  if (response.status === 204) return undefined as T
  return response.json() as Promise<T>
}

export const CatalogApi = {
  async checkHealth(): Promise<boolean> {
    try {
      const response = await fetch(`${API_BASE_URL}/ingredients`, { headers: authHeaders() })
      return response.ok || response.status === 401
    } catch {
      return false
    }
  },

  // ── Ingredients ─────────────────────────────────────────────────────────────
  ingredients: {
    list: () => request<Ingredient[]>('/ingredients'),
    get: (id: string) => request<Ingredient>(`/ingredients/${id}`),
    create: (data: CreateIngredientRequest) =>
      request<Ingredient>('/ingredients', { method: 'POST', body: JSON.stringify(data) }),
    update: (id: string, data: UpdateIngredientRequest) =>
      request<Ingredient>(`/ingredients/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
    remove: (id: string) => request<void>(`/ingredients/${id}`, { method: 'DELETE' }),
  },

  // ── Products ────────────────────────────────────────────────────────────────
  products: {
    list: () => request<Product[]>('/products'),
    byIngredient: (ingredientId: string) =>
      request<Product[]>(`/products?ingredientId=${ingredientId}`),
    get: (id: string) => request<Product>(`/products/${id}`),
    prices: (id: string, storeId?: string) =>
      request<PriceRecord[]>(`/products/${id}/prices${storeId ? `?storeId=${storeId}` : ''}`),
    create: (data: CreateProductRequest) =>
      request<Product>('/products', { method: 'POST', body: JSON.stringify(data) }),
    update: (id: string, data: UpdateProductRequest) =>
      request<Product>(`/products/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
    remove: (id: string) => request<void>(`/products/${id}`, { method: 'DELETE' }),
  },

  // ── Stores ──────────────────────────────────────────────────────────────────
  stores: {
    list: () => request<Store[]>('/stores'),
    get: (id: string) => request<Store>(`/stores/${id}`),
    create: (data: CreateStoreRequest) =>
      request<Store>('/stores', { method: 'POST', body: JSON.stringify(data) }),
    update: (id: string, data: UpdateStoreRequest) =>
      request<Store>(`/stores/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
    remove: (id: string) => request<void>(`/stores/${id}`, { method: 'DELETE' }),
  },

  // ── Recipes ─────────────────────────────────────────────────────────────────
  recipes: {
    list: () => request<Recipe[]>('/recipes'),
    get: (id: string) => request<Recipe>(`/recipes/${id}`),
    create: (data: CreateRecipeRequest) =>
      request<Recipe>('/recipes', { method: 'POST', body: JSON.stringify(data) }),
    update: (id: string, data: UpdateRecipeRequest) =>
      request<Recipe>(`/recipes/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
    remove: (id: string) => request<void>(`/recipes/${id}`, { method: 'DELETE' }),
  },

  // ── Receipts ────────────────────────────────────────────────────────────────
  receipts: {
    list: () => request<Receipt[]>('/receipts'),
    get: (id: string) => request<Receipt>(`/receipts/${id}`),
    create: (data: CreateReceiptRequest) =>
      request<Receipt>('/receipts', { method: 'POST', body: JSON.stringify(data) }),
    remove: (id: string) => request<void>(`/receipts/${id}`, { method: 'DELETE' }),
  },
}

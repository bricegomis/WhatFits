// Domain types for the Catalog module — mirror the backend DTOs.

/** How a product is measured and priced. Serialized as a string by the API. */
export type Unit = 'Kilogram' | 'Liter' | 'Piece'

export const UNIT_OPTIONS: { value: Unit; label: string; perLabel: string }[] = [
  { value: 'Kilogram', label: 'Kilogramme', perLabel: '€/kg' },
  { value: 'Liter', label: 'Litre', perLabel: '€/L' },
  { value: 'Piece', label: 'Pièce', perLabel: '€/pièce' },
]

export function unitLabel(unit: Unit): string {
  return UNIT_OPTIONS.find((u) => u.value === unit)?.label ?? unit
}

export function unitPerLabel(unit: Unit): string {
  return UNIT_OPTIONS.find((u) => u.value === unit)?.perLabel ?? unit
}

/** Nutritional values per 100 g/ml. */
export interface NutritionFacts {
  energy: number
  protein: number
  carbohydrates: number
  sugars: number
  fat: number
  saturatedFat: number
  fiber: number
  salt: number
}

export function emptyNutrition(): NutritionFacts {
  return {
    energy: 0,
    protein: 0,
    carbohydrates: 0,
    sugars: 0,
    fat: 0,
    saturatedFat: 0,
    fiber: 0,
    salt: 0,
  }
}

export interface Ingredient {
  id: string
  name: string
  category: string | null
  nutrition: NutritionFacts
  createdAt: string
}

export interface Product {
  id: string
  ingredientId: string
  name: string
  brand: string | null
  barcode: string | null
  pricingUnit: Unit
  packageSize: number | null
  nutrition: NutritionFacts
  createdAt: string
}

export interface Store {
  id: string
  name: string
  location: string | null
  createdAt: string
}

export interface RecipeIngredient {
  ingredientId: string
  quantity: number
  unit: Unit
}

export interface Recipe {
  id: string
  name: string
  description: string | null
  servings: number
  ingredients: RecipeIngredient[]
  createdAt: string
}

export interface ReceiptLine {
  productId: string
  quantity: number
  unit: Unit
  unitPrice: number
  lineTotal: number
}

export interface Receipt {
  id: string
  storeId: string
  purchasedAt: string
  lines: ReceiptLine[]
  total: number
  createdAt: string
}

export interface PriceRecord {
  id: string
  productId: string
  storeId: string
  unitPrice: number
  unit: Unit
  observedAt: string
  receiptId: string | null
}

// ── Request payloads ──────────────────────────────────────────────────────────

export interface CreateIngredientRequest {
  name: string
  category?: string | null
  nutrition?: NutritionFacts | null
}
export type UpdateIngredientRequest = Partial<CreateIngredientRequest>

export interface CreateProductRequest {
  ingredientId: string
  name: string
  pricingUnit: Unit
  brand?: string | null
  barcode?: string | null
  packageSize?: number | null
  nutrition?: NutritionFacts | null
}
export type UpdateProductRequest = Partial<Omit<CreateProductRequest, 'ingredientId'>>

export interface CreateStoreRequest {
  name: string
  location?: string | null
}
export type UpdateStoreRequest = Partial<CreateStoreRequest>

export interface CreateRecipeRequest {
  name: string
  servings: number
  ingredients: RecipeIngredient[]
  description?: string | null
}
export type UpdateRecipeRequest = Partial<CreateRecipeRequest>

export interface CreateReceiptLineRequest {
  productId: string
  quantity: number
  unit: Unit
  unitPrice: number
}

export interface CreateReceiptRequest {
  storeId: string
  purchasedAt: string
  lines: CreateReceiptLineRequest[]
}

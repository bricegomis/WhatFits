<template>
  <AdminLayout>
    <template #actions>
      <v-btn color="primary" prepend-icon="mdi-plus" @click="openCreate" :disabled="isLoading || ingredients.length === 0">
        Nouveau produit
      </v-btn>
    </template>

    <v-alert v-if="hasError" type="error" class="mb-6" closable @click:close="clearError">{{ error }}</v-alert>

    <v-alert v-if="ingredients.length === 0 && !isLoading" type="info" variant="tonal" class="mb-6">
      Créez d’abord un <RouterLink to="/ingredients">ingrédient</RouterLink> avant d’ajouter un produit.
    </v-alert>

    <v-row v-if="products.length > 0" class="mb-2" dense align="center">
      <v-col cols="12" sm="5">
        <v-text-field v-model="search" label="Rechercher" clearable density="compact"
          variant="outlined" hide-details prepend-inner-icon="mdi-magnify" />
      </v-col>
      <v-col cols="12" sm="4">
        <v-select v-model="ingredientFilter" :items="ingredientItems" label="Ingrédient" clearable
          density="compact" variant="outlined" hide-details prepend-inner-icon="mdi-food-apple-outline" />
      </v-col>
    </v-row>

    <div v-if="isLoading && products.length === 0" class="text-center pa-12">
      <v-progress-circular indeterminate color="primary" class="mb-4" />
      <p class="text-body-1">Chargement des produits…</p>
    </div>

    <v-card v-else-if="filtered.length > 0">
      <v-data-table :headers="headers" :items="filtered" :loading="isLoading" item-key="id">
        <template #item.ingredientId="{ item }">{{ ingredientName(item.ingredientId) }}</template>
        <template #item.brand="{ item }">{{ item.brand || '—' }}</template>
        <template #item.pricingUnit="{ item }">
          <v-chip size="small" variant="tonal">{{ unitLabel(item.pricingUnit) }}</v-chip>
        </template>
        <template #item.packageSize="{ item }">{{ item.packageSize ?? '—' }}</template>
        <template #item.actions="{ item }">
          <v-btn size="small" variant="text" icon="mdi-chart-line" title="Historique de prix" @click="openPrices(item)" />
          <v-btn size="small" variant="text" icon="mdi-pencil" @click="openEdit(item)" />
          <v-btn size="small" variant="text" color="error" icon="mdi-delete" @click="confirmRemove(item)" />
        </template>
      </v-data-table>
    </v-card>

    <v-card v-else class="text-center pa-12">
      <v-icon color="primary" size="64" class="mb-4">mdi-basket-outline</v-icon>
      <h2 class="text-h6 mb-2">Aucun produit</h2>
      <p class="text-body-2 text-medium-emphasis mb-6">Ajoutez un produit achetable lié à un ingrédient.</p>
      <v-btn color="primary" prepend-icon="mdi-plus" :disabled="ingredients.length === 0" @click="openCreate">
        Créer un produit
      </v-btn>
    </v-card>

    <!-- Create / Edit dialog -->
    <v-dialog v-model="dialog" max-width="680" :fullscreen="$vuetify.display.xs">
      <v-card>
        <v-card-title>{{ editingId ? 'Modifier le produit' : 'Nouveau produit' }}</v-card-title>
        <v-card-text>
          <v-row dense>
            <v-col cols="12" sm="6">
              <v-select v-model="form.ingredientId" :items="ingredientItems" label="Ingrédient *"
                variant="outlined" density="comfortable" :disabled="!!editingId"
                :error-messages="ingredientError" />
            </v-col>
            <v-col cols="12" sm="6">
              <v-text-field v-model="form.name" label="Nom du produit *" variant="outlined"
                density="comfortable" :error-messages="nameError" />
            </v-col>
            <v-col cols="12" sm="6">
              <v-text-field v-model="form.brand" label="Marque" variant="outlined" density="comfortable" />
            </v-col>
            <v-col cols="12" sm="6">
              <v-text-field v-model="form.barcode" label="Code-barres" variant="outlined" density="comfortable" />
            </v-col>
            <v-col cols="12" sm="6">
              <v-select v-model="form.pricingUnit" :items="unitItems" label="Unité de prix *"
                variant="outlined" density="comfortable" />
            </v-col>
            <v-col cols="12" sm="6">
              <v-text-field v-model.number="form.packageSize" label="Taille du conditionnement"
                type="number" min="0" :suffix="packageSuffix" variant="outlined" density="comfortable" />
            </v-col>
          </v-row>
          <v-divider class="my-3" />
          <NutritionFields v-model="form.nutrition" />
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn variant="text" @click="dialog = false">Annuler</v-btn>
          <v-btn color="primary" :loading="isLoading" @click="save">Enregistrer</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Price history dialog -->
    <v-dialog v-model="priceDialog" max-width="640">
      <v-card v-if="pricesProduct">
        <v-card-title>Historique de prix — {{ pricesProduct.name }}</v-card-title>
        <v-card-text>
          <div v-if="pricesLoading" class="text-center pa-6">
            <v-progress-circular indeterminate color="primary" />
          </div>
          <v-table v-else-if="prices.length > 0" density="comfortable">
            <thead>
              <tr><th>Date</th><th>Magasin</th><th class="text-end">Prix</th></tr>
            </thead>
            <tbody>
              <tr v-for="p in prices" :key="p.id">
                <td>{{ formatDate(p.observedAt) }}</td>
                <td>{{ storeName(p.storeId) }}</td>
                <td class="text-end">{{ p.unitPrice.toFixed(2) }} {{ unitPerLabel(p.unit) }}</td>
              </tr>
            </tbody>
          </v-table>
          <p v-else class="text-body-2 text-medium-emphasis text-center pa-6">
            Aucun relevé de prix. Enregistrez un ticket de caisse avec ce produit.
          </p>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn variant="text" @click="priceDialog = false">Fermer</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { storeToRefs } from 'pinia'
import AdminLayout from '../layouts/AdminLayout.vue'
import NutritionFields from '../components/NutritionFields.vue'
import { CatalogApi } from '../services/catalogApi'
import { useProductsStore } from '../stores/products'
import { useIngredientsStore } from '../stores/ingredients'
import { useStoresStore } from '../stores/stores'
import {
  emptyNutrition,
  unitLabel,
  unitPerLabel,
  UNIT_OPTIONS,
  type PriceRecord,
  type Product,
  type Unit,
} from '../types/catalog'

const productsStore = useProductsStore()
const ingredientsStore = useIngredientsStore()
const storesStore = useStoresStore()
const { products, error } = storeToRefs(productsStore)
const { ingredients } = storeToRefs(ingredientsStore)

const isLoading = computed(() => productsStore.isLoading)
const hasError = computed(() => productsStore.hasError)

const search = ref('')
const ingredientFilter = ref<string | null>(null)
const dialog = ref(false)
const editingId = ref<string | null>(null)
const nameError = ref('')
const ingredientError = ref('')

const unitItems = UNIT_OPTIONS.map((u) => ({ title: u.label, value: u.value }))

const form = reactive({
  ingredientId: '' as string,
  name: '',
  brand: '',
  barcode: '',
  pricingUnit: 'Kilogram' as Unit,
  packageSize: null as number | null,
  nutrition: emptyNutrition(),
})

const headers = [
  { title: 'Produit', key: 'name' },
  { title: 'Ingrédient', key: 'ingredientId' },
  { title: 'Marque', key: 'brand' },
  { title: 'Unité', key: 'pricingUnit' },
  { title: 'Conditionnement', key: 'packageSize', sortable: false },
  { title: '', key: 'actions', sortable: false, align: 'end' as const },
]

const ingredientItems = computed(() =>
  ingredients.value.map((i) => ({ title: i.name, value: i.id })),
)
const ingredientName = (id: string) => ingredientsStore.byId(id)?.name ?? '—'
const storeName = (id: string) => storesStore.byId(id)?.name ?? '—'

const packageSuffix = computed(() => {
  switch (form.pricingUnit) {
    case 'Kilogram': return 'kg'
    case 'Liter': return 'L'
    default: return 'pièce(s)'
  }
})

const filtered = computed(() =>
  products.value.filter((p) => {
    const matchSearch = !search.value || p.name.toLowerCase().includes(search.value.toLowerCase())
    const matchIngredient = !ingredientFilter.value || p.ingredientId === ingredientFilter.value
    return matchSearch && matchIngredient
  }),
)

function openCreate() {
  editingId.value = null
  nameError.value = ''
  ingredientError.value = ''
  form.ingredientId = ingredients.value[0]?.id ?? ''
  form.name = ''
  form.brand = ''
  form.barcode = ''
  form.pricingUnit = 'Kilogram'
  form.packageSize = null
  form.nutrition = emptyNutrition()
  dialog.value = true
}

function openEdit(item: Product) {
  editingId.value = item.id
  nameError.value = ''
  ingredientError.value = ''
  form.ingredientId = item.ingredientId
  form.name = item.name
  form.brand = item.brand ?? ''
  form.barcode = item.barcode ?? ''
  form.pricingUnit = item.pricingUnit
  form.packageSize = item.packageSize
  form.nutrition = { ...item.nutrition }
  dialog.value = true
}

async function save() {
  nameError.value = form.name.trim() ? '' : 'Le nom est requis'
  ingredientError.value = form.ingredientId ? '' : 'Sélectionnez un ingrédient'
  if (nameError.value || ingredientError.value) return

  try {
    if (editingId.value) {
      await productsStore.update(editingId.value, {
        name: form.name.trim(),
        brand: form.brand || null,
        barcode: form.barcode || null,
        pricingUnit: form.pricingUnit,
        packageSize: form.packageSize,
        nutrition: form.nutrition,
      })
    } else {
      await productsStore.add({
        ingredientId: form.ingredientId,
        name: form.name.trim(),
        brand: form.brand || null,
        barcode: form.barcode || null,
        pricingUnit: form.pricingUnit,
        packageSize: form.packageSize,
        nutrition: form.nutrition,
      })
    }
    dialog.value = false
  } catch {
    /* error surfaced via store.error */
  }
}

async function confirmRemove(item: Product) {
  if (confirm(`Supprimer le produit « ${item.name} » ?`)) await productsStore.remove(item.id)
}

// ── Price history ─────────────────────────────────────────────────────────────
const priceDialog = ref(false)
const pricesProduct = ref<Product | null>(null)
const prices = ref<PriceRecord[]>([])
const pricesLoading = ref(false)

async function openPrices(item: Product) {
  pricesProduct.value = item
  prices.value = []
  priceDialog.value = true
  pricesLoading.value = true
  try {
    prices.value = await CatalogApi.products.prices(item.id)
  } finally {
    pricesLoading.value = false
  }
}

function formatDate(iso: string): string {
  return new Date(iso).toLocaleDateString('fr-FR', { day: '2-digit', month: 'short', year: 'numeric' })
}

const clearError = () => productsStore.clearError()

onMounted(async () => {
  await Promise.all([ingredientsStore.fetch(), storesStore.fetch(), productsStore.fetch()])
})
</script>

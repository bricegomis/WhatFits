<template>
  <AdminLayout>
    <template #actions>
      <v-btn color="primary" prepend-icon="mdi-plus" @click="openCreate"
        :disabled="isLoading || stores.length === 0 || products.length === 0">
        Nouveau ticket
      </v-btn>
    </template>

    <v-alert v-if="hasError" type="error" class="mb-6" closable @click:close="clearError">{{ error }}</v-alert>

    <v-alert v-if="(stores.length === 0 || products.length === 0) && !isLoading" type="info" variant="tonal" class="mb-6">
      Il faut au moins un <RouterLink to="/stores">magasin</RouterLink> et un
      <RouterLink to="/products">produit</RouterLink> pour enregistrer un ticket.
    </v-alert>

    <div v-if="isLoading && receipts.length === 0" class="text-center pa-12">
      <v-progress-circular indeterminate color="primary" class="mb-4" />
      <p class="text-body-1">Chargement des tickets…</p>
    </div>

    <v-card v-else-if="receipts.length > 0">
      <v-data-table :headers="headers" :items="receipts" :loading="isLoading" item-key="id"
        :expanded="expanded" show-expand @update:expanded="expanded = $event">
        <template #item.storeId="{ item }">{{ storeName(item.storeId) }}</template>
        <template #item.purchasedAt="{ item }">{{ formatDate(item.purchasedAt) }}</template>
        <template #item.lines="{ item }">{{ item.lines.length }}</template>
        <template #item.total="{ item }">{{ item.total.toFixed(2) }} €</template>
        <template #item.actions="{ item }">
          <v-btn size="small" variant="text" color="error" icon="mdi-delete" @click="confirmRemove(item)" />
        </template>
        <template #expanded-row="{ columns, item }">
          <tr>
            <td :colspan="columns.length" class="pa-0">
              <v-table density="compact">
                <thead>
                  <tr><th>Produit</th><th class="text-end">Qté</th><th class="text-end">Prix unitaire</th><th class="text-end">Total</th></tr>
                </thead>
                <tbody>
                  <tr v-for="(line, i) in item.lines" :key="i">
                    <td>{{ productName(line.productId) }}</td>
                    <td class="text-end">{{ line.quantity }} {{ unitShort(line.unit) }}</td>
                    <td class="text-end">{{ line.unitPrice.toFixed(2) }} {{ unitPerLabel(line.unit) }}</td>
                    <td class="text-end">{{ line.lineTotal.toFixed(2) }} €</td>
                  </tr>
                </tbody>
              </v-table>
            </td>
          </tr>
        </template>
      </v-data-table>
    </v-card>

    <v-card v-else class="text-center pa-12">
      <v-icon color="primary" size="64" class="mb-4">mdi-receipt-text-outline</v-icon>
      <h2 class="text-h6 mb-2">Aucun ticket</h2>
      <p class="text-body-2 text-medium-emphasis mb-6">
        Enregistrez un ticket de caisse pour suivre les prix par magasin.
      </p>
      <v-btn color="primary" prepend-icon="mdi-plus"
        :disabled="stores.length === 0 || products.length === 0" @click="openCreate">
        Enregistrer un ticket
      </v-btn>
    </v-card>

    <v-dialog v-model="dialog" max-width="820" :fullscreen="$vuetify.display.xs" scrollable>
      <v-card>
        <v-card-title>Nouveau ticket de caisse</v-card-title>
        <v-card-text>
          <v-row dense>
            <v-col cols="12" sm="6">
              <v-select v-model="form.storeId" :items="storeItems" label="Magasin *"
                variant="outlined" density="comfortable" :error-messages="storeError" />
            </v-col>
            <v-col cols="12" sm="6">
              <v-text-field v-model="form.purchasedAt" label="Date d’achat *" type="date"
                variant="outlined" density="comfortable" />
            </v-col>
          </v-row>

          <div class="d-flex align-center mt-2 mb-1">
            <span class="text-subtitle-2">Lignes</span>
            <v-spacer />
            <v-btn size="small" variant="text" color="primary" prepend-icon="mdi-plus" @click="addLine">Ajouter</v-btn>
          </div>
          <v-alert v-if="linesError" type="error" variant="tonal" density="compact" class="mb-2">{{ linesError }}</v-alert>

          <v-row v-for="(line, index) in form.lines" :key="index" dense align="center">
            <v-col cols="12" sm="5">
              <v-select v-model="line.productId" :items="productItems" label="Produit"
                variant="outlined" density="compact" hide-details @update:model-value="syncUnit(line)" />
            </v-col>
            <v-col cols="4" sm="2">
              <v-text-field v-model.number="line.quantity" label="Qté" type="number" min="0"
                variant="outlined" density="compact" hide-details />
            </v-col>
            <v-col cols="4" sm="2">
              <v-select v-model="line.unit" :items="unitItems" label="Unité"
                variant="outlined" density="compact" hide-details />
            </v-col>
            <v-col cols="4" sm="2">
              <v-text-field v-model.number="line.unitPrice" label="Prix" type="number" min="0"
                variant="outlined" density="compact" hide-details />
            </v-col>
            <v-col cols="12" sm="1" class="text-end">
              <v-btn size="small" variant="text" color="error" icon="mdi-close" @click="form.lines.splice(index, 1)" />
            </v-col>
          </v-row>

          <div class="d-flex justify-end mt-3 text-h6">
            Total : {{ grandTotal.toFixed(2) }} €
          </div>
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn variant="text" @click="dialog = false">Annuler</v-btn>
          <v-btn color="primary" :loading="isLoading" @click="save">Enregistrer</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { storeToRefs } from 'pinia'
import AdminLayout from '../layouts/AdminLayout.vue'
import { useReceiptsStore } from '../stores/receipts'
import { useStoresStore } from '../stores/stores'
import { useProductsStore } from '../stores/products'
import {
  unitPerLabel,
  UNIT_OPTIONS,
  type CreateReceiptLineRequest,
  type Receipt,
  type Unit,
} from '../types/catalog'

const receiptsStore = useReceiptsStore()
const storesStore = useStoresStore()
const productsStore = useProductsStore()
const { receipts, error } = storeToRefs(receiptsStore)
const { stores } = storeToRefs(storesStore)
const { products } = storeToRefs(productsStore)

const isLoading = computed(() => receiptsStore.isLoading)
const hasError = computed(() => receiptsStore.hasError)

const expanded = ref<string[]>([])
const dialog = ref(false)
const storeError = ref('')
const linesError = ref('')

const unitItems = UNIT_OPTIONS.map((u) => ({ title: u.label, value: u.value }))
const unitShort = (unit: Unit) => (unit === 'Kilogram' ? 'kg' : unit === 'Liter' ? 'L' : 'pc')

const headers = [
  { title: 'Date', key: 'purchasedAt' },
  { title: 'Magasin', key: 'storeId' },
  { title: 'Lignes', key: 'lines', sortable: false },
  { title: 'Total', key: 'total' },
  { title: '', key: 'actions', sortable: false, align: 'end' as const },
]

const form = reactive({
  storeId: '' as string,
  purchasedAt: new Date().toISOString().slice(0, 10),
  lines: [] as CreateReceiptLineRequest[],
})

const storeItems = computed(() => stores.value.map((s) => ({ title: s.name, value: s.id })))
const productItems = computed(() => products.value.map((p) => ({ title: p.name, value: p.id })))
const storeName = (id: string) => storesStore.byId(id)?.name ?? '—'
const productName = (id: string) => productsStore.byId(id)?.name ?? '—'

const grandTotal = computed(() =>
  form.lines.reduce((sum, l) => sum + (l.quantity || 0) * (l.unitPrice || 0), 0),
)

function syncUnit(line: CreateReceiptLineRequest) {
  const product = productsStore.byId(line.productId)
  if (product) line.unit = product.pricingUnit
}

function addLine() {
  const firstProduct = products.value[0]
  form.lines.push({
    productId: firstProduct?.id ?? '',
    quantity: 1,
    unit: firstProduct?.pricingUnit ?? 'Kilogram',
    unitPrice: 0,
  })
}

function openCreate() {
  storeError.value = ''
  linesError.value = ''
  form.storeId = stores.value[0]?.id ?? ''
  form.purchasedAt = new Date().toISOString().slice(0, 10)
  form.lines = []
  addLine()
  dialog.value = true
}

async function save() {
  storeError.value = form.storeId ? '' : 'Sélectionnez un magasin'
  const validLines = form.lines.filter((l) => l.productId && l.quantity > 0)
  linesError.value = validLines.length > 0 ? '' : 'Ajoutez au moins une ligne valide.'
  if (storeError.value || linesError.value) return

  try {
    await receiptsStore.add({
      storeId: form.storeId,
      // Send an ISO 8601 UTC instant, not a date-only string.
      purchasedAt: new Date(`${form.purchasedAt}T00:00:00Z`).toISOString(),
      lines: validLines,
    })
    dialog.value = false
  } catch {
    /* error surfaced via store.error */
  }
}

async function confirmRemove(item: Receipt) {
  if (confirm('Supprimer ce ticket ?')) await receiptsStore.remove(item.id)
}

function formatDate(iso: string): string {
  return new Date(iso).toLocaleDateString('fr-FR', { day: '2-digit', month: 'short', year: 'numeric' })
}

const clearError = () => receiptsStore.clearError()

onMounted(async () => {
  await Promise.all([storesStore.fetch(), productsStore.fetch(), receiptsStore.fetch()])
})
</script>

<template>
  <AdminLayout>
    <v-row class="mb-2">
      <v-col v-for="card in cards" :key="card.to" cols="12" sm="6" md="4">
        <v-card elevation="2" class="pa-6" :to="card.to" style="cursor:pointer;">
          <div class="d-flex align-center">
            <v-avatar :color="card.color" size="56" class="me-4">
              <v-icon color="white" size="28">{{ card.icon }}</v-icon>
            </v-avatar>
            <div>
              <div class="text-h4 font-weight-bold">{{ card.value }}</div>
              <div class="text-body-2 text-medium-emphasis">{{ card.label }}</div>
            </div>
          </div>
        </v-card>
      </v-col>
    </v-row>

    <v-row>
      <!-- Dépenses -->
      <v-col cols="12" md="4">
        <v-card elevation="2" class="pa-6" height="100%">
          <div class="d-flex align-center mb-2">
            <v-avatar color="green" size="48" class="me-3">
              <v-icon color="white">mdi-cash-multiple</v-icon>
            </v-avatar>
            <div>
              <div class="text-h5 font-weight-bold">{{ totalSpend.toFixed(2) }} €</div>
              <div class="text-body-2 text-medium-emphasis">Dépenses totales</div>
            </div>
          </div>
          <div class="text-caption text-medium-emphasis">
            {{ receipts.length }} ticket(s) enregistré(s)
          </div>
        </v-card>
      </v-col>

      <!-- Derniers tickets -->
      <v-col cols="12" md="8">
        <v-card elevation="2" height="100%">
          <v-card-title class="text-subtitle-1">Derniers tickets</v-card-title>
          <v-divider />
          <v-list v-if="recentReceipts.length > 0" lines="two">
            <v-list-item v-for="r in recentReceipts" :key="r.id" :to="'/receipts'">
              <template #prepend>
                <v-avatar color="primary" variant="tonal"><v-icon>mdi-receipt-text-outline</v-icon></v-avatar>
              </template>
              <v-list-item-title>{{ storeName(r.storeId) }}</v-list-item-title>
              <v-list-item-subtitle>{{ formatDate(r.purchasedAt) }} · {{ r.lines.length }} ligne(s)</v-list-item-subtitle>
              <template #append>
                <span class="font-weight-medium">{{ r.total.toFixed(2) }} €</span>
              </template>
            </v-list-item>
          </v-list>
          <v-card-text v-else class="text-body-2 text-medium-emphasis">
            Aucun ticket pour le moment.
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { storeToRefs } from 'pinia'
import AdminLayout from '../layouts/AdminLayout.vue'
import { useIngredientsStore } from '../stores/ingredients'
import { useProductsStore } from '../stores/products'
import { useStoresStore } from '../stores/stores'
import { useRecipesStore } from '../stores/recipes'
import { useReceiptsStore } from '../stores/receipts'

const ingredientsStore = useIngredientsStore()
const productsStore = useProductsStore()
const storesStore = useStoresStore()
const recipesStore = useRecipesStore()
const receiptsStore = useReceiptsStore()

const { ingredients } = storeToRefs(ingredientsStore)
const { products } = storeToRefs(productsStore)
const { stores } = storeToRefs(storesStore)
const { recipes } = storeToRefs(recipesStore)
const { receipts } = storeToRefs(receiptsStore)

const cards = computed(() => [
  { to: '/ingredients', icon: 'mdi-food-apple-outline', color: 'primary', value: ingredients.value.length, label: 'Ingrédients' },
  { to: '/products', icon: 'mdi-basket-outline', color: 'deep-purple', value: products.value.length, label: 'Produits' },
  { to: '/stores', icon: 'mdi-storefront-outline', color: 'orange', value: stores.value.length, label: 'Magasins' },
  { to: '/recipes', icon: 'mdi-chef-hat', color: 'teal', value: recipes.value.length, label: 'Recettes' },
  { to: '/receipts', icon: 'mdi-receipt-text-outline', color: 'blue', value: receipts.value.length, label: 'Tickets' },
])

const totalSpend = computed(() => receipts.value.reduce((sum, r) => sum + r.total, 0))
const recentReceipts = computed(() =>
  [...receipts.value]
    .sort((a, b) => new Date(b.purchasedAt).getTime() - new Date(a.purchasedAt).getTime())
    .slice(0, 5),
)

const storeName = (id: string) => storesStore.byId(id)?.name ?? '—'

function formatDate(iso: string): string {
  return new Date(iso).toLocaleDateString('fr-FR', { day: '2-digit', month: 'short', year: 'numeric' })
}

onMounted(() => {
  ingredientsStore.fetch()
  productsStore.fetch()
  storesStore.fetch()
  recipesStore.fetch()
  receiptsStore.fetch()
})
</script>

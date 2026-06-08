<template>
  <AdminLayout>
    <template #actions>
      <v-btn color="primary" prepend-icon="mdi-plus" @click="openCreate" :disabled="isLoading">
        Nouvel ingrédient
      </v-btn>
    </template>

    <v-alert v-if="hasError" type="error" class="mb-6" closable @click:close="clearError">
      {{ error }}
      <v-btn size="small" variant="text" class="ms-2" @click="load">Réessayer</v-btn>
    </v-alert>

    <v-row v-if="ingredients.length > 0" class="mb-2" dense align="center">
      <v-col cols="12" sm="5">
        <v-text-field v-model="search" label="Rechercher" clearable density="compact"
          variant="outlined" hide-details prepend-inner-icon="mdi-magnify" />
      </v-col>
      <v-col cols="12" sm="4">
        <v-select v-model="categoryFilter" :items="categories" label="Catégorie" clearable
          density="compact" variant="outlined" hide-details prepend-inner-icon="mdi-shape-outline" />
      </v-col>
    </v-row>

    <div v-if="isLoading && ingredients.length === 0" class="text-center pa-12">
      <v-progress-circular indeterminate color="primary" class="mb-4" />
      <p class="text-body-1">Chargement des ingrédients…</p>
    </div>

    <v-card v-else-if="filtered.length > 0">
      <v-data-table :headers="headers" :items="filtered" :loading="isLoading" item-key="id">
        <template #item.category="{ item }">
          <v-chip v-if="item.category" size="small" variant="tonal" color="primary">{{ item.category }}</v-chip>
          <span v-else class="text-medium-emphasis">—</span>
        </template>
        <template #item.energy="{ item }">{{ item.nutrition.energy }} kcal</template>
        <template #item.protein="{ item }">{{ item.nutrition.protein }} g</template>
        <template #item.actions="{ item }">
          <v-btn size="small" variant="text" icon="mdi-pencil" @click="openEdit(item)" />
          <v-btn size="small" variant="text" color="error" icon="mdi-delete" @click="confirmRemove(item)" />
        </template>
      </v-data-table>
    </v-card>

    <v-card v-else class="text-center pa-12">
      <v-icon color="primary" size="64" class="mb-4">mdi-food-apple-outline</v-icon>
      <h2 class="text-h6 mb-2">Aucun ingrédient</h2>
      <p class="text-body-2 text-medium-emphasis mb-6">Créez votre premier ingrédient générique.</p>
      <v-btn color="primary" prepend-icon="mdi-plus" @click="openCreate">Créer un ingrédient</v-btn>
    </v-card>

    <!-- Create / Edit dialog -->
    <v-dialog v-model="dialog" max-width="640" :fullscreen="$vuetify.display.xs">
      <v-card>
        <v-card-title>{{ editingId ? 'Modifier l’ingrédient' : 'Nouvel ingrédient' }}</v-card-title>
        <v-card-text>
          <v-row dense>
            <v-col cols="12" sm="7">
              <v-text-field v-model="form.name" label="Nom *" variant="outlined" density="comfortable"
                :error-messages="nameError" @keyup.enter="save" />
            </v-col>
            <v-col cols="12" sm="5">
              <v-combobox v-model="form.category" :items="categories" label="Catégorie" clearable
                variant="outlined" density="comfortable" />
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
  </AdminLayout>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { storeToRefs } from 'pinia'
import AdminLayout from '../layouts/AdminLayout.vue'
import NutritionFields from '../components/NutritionFields.vue'
import { useIngredientsStore } from '../stores/ingredients'
import { emptyNutrition, type Ingredient } from '../types/catalog'

const store = useIngredientsStore()
const { ingredients, error, categories } = storeToRefs(store)
const isLoading = computed(() => store.isLoading)
const hasError = computed(() => store.hasError)

const search = ref('')
const categoryFilter = ref<string | null>(null)
const dialog = ref(false)
const editingId = ref<string | null>(null)
const nameError = ref('')

const form = reactive({
  name: '',
  category: null as string | null,
  nutrition: emptyNutrition(),
})

const headers = [
  { title: 'Nom', key: 'name' },
  { title: 'Catégorie', key: 'category' },
  { title: 'Énergie', key: 'energy', sortable: false },
  { title: 'Protéines', key: 'protein', sortable: false },
  { title: '', key: 'actions', sortable: false, align: 'end' as const },
]

const filtered = computed(() =>
  ingredients.value.filter((i) => {
    const matchSearch = !search.value || i.name.toLowerCase().includes(search.value.toLowerCase())
    const matchCategory = !categoryFilter.value || i.category === categoryFilter.value
    return matchSearch && matchCategory
  }),
)

function openCreate() {
  editingId.value = null
  nameError.value = ''
  form.name = ''
  form.category = null
  form.nutrition = emptyNutrition()
  dialog.value = true
}

function openEdit(item: Ingredient) {
  editingId.value = item.id
  nameError.value = ''
  form.name = item.name
  form.category = item.category
  form.nutrition = { ...item.nutrition }
  dialog.value = true
}

async function save() {
  if (!form.name.trim()) {
    nameError.value = 'Le nom est requis'
    return
  }
  const payload = { name: form.name.trim(), category: form.category, nutrition: form.nutrition }
  try {
    if (editingId.value) await store.update(editingId.value, payload)
    else await store.add(payload)
    dialog.value = false
  } catch {
    /* error surfaced via store.error */
  }
}

async function confirmRemove(item: Ingredient) {
  if (confirm(`Supprimer l’ingrédient « ${item.name} » ? Les produits liés seront aussi supprimés.`)) {
    await store.remove(item.id)
  }
}

const clearError = () => store.clearError()
const load = () => store.fetch()

onMounted(load)
</script>

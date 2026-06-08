<template>
  <AdminLayout>
    <template #actions>
      <v-btn color="primary" prepend-icon="mdi-plus" @click="openCreate"
        :disabled="isLoading || ingredients.length === 0">
        Nouvelle recette
      </v-btn>
    </template>

    <v-alert v-if="hasError" type="error" class="mb-6" closable @click:close="clearError">{{ error }}</v-alert>

    <v-alert v-if="ingredients.length === 0 && !isLoading" type="info" variant="tonal" class="mb-6">
      Créez d’abord des <RouterLink to="/ingredients">ingrédients</RouterLink> pour composer une recette.
    </v-alert>

    <div v-if="isLoading && recipes.length === 0" class="text-center pa-12">
      <v-progress-circular indeterminate color="primary" class="mb-4" />
      <p class="text-body-1">Chargement des recettes…</p>
    </div>

    <v-row v-else-if="recipes.length > 0" dense>
      <v-col v-for="recipe in recipes" :key="recipe.id" cols="12" sm="6" md="4">
        <v-card height="100%" class="d-flex flex-column">
          <v-card-item>
            <v-card-title>{{ recipe.name }}</v-card-title>
            <v-card-subtitle>
              <v-icon size="small">mdi-account-group-outline</v-icon> {{ recipe.servings }} portion(s)
            </v-card-subtitle>
          </v-card-item>
          <v-card-text class="flex-grow-1">
            <p v-if="recipe.description" class="text-body-2 mb-3">{{ recipe.description }}</p>
            <v-chip v-for="(line, i) in recipe.ingredients" :key="i" size="small" variant="tonal"
              class="me-1 mb-1">
              {{ ingredientName(line.ingredientId) }} · {{ line.quantity }} {{ unitShort(line.unit) }}
            </v-chip>
          </v-card-text>
          <v-divider />
          <v-card-actions>
            <v-spacer />
            <v-btn size="small" variant="text" icon="mdi-pencil" @click="openEdit(recipe)" />
            <v-btn size="small" variant="text" color="error" icon="mdi-delete" @click="confirmRemove(recipe)" />
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>

    <v-card v-else class="text-center pa-12">
      <v-icon color="primary" size="64" class="mb-4">mdi-chef-hat</v-icon>
      <h2 class="text-h6 mb-2">Aucune recette</h2>
      <p class="text-body-2 text-medium-emphasis mb-6">Composez une recette à partir de vos ingrédients.</p>
      <v-btn color="primary" prepend-icon="mdi-plus" :disabled="ingredients.length === 0" @click="openCreate">
        Créer une recette
      </v-btn>
    </v-card>

    <v-dialog v-model="dialog" max-width="720" :fullscreen="$vuetify.display.xs" scrollable>
      <v-card>
        <v-card-title>{{ editingId ? 'Modifier la recette' : 'Nouvelle recette' }}</v-card-title>
        <v-card-text>
          <v-row dense>
            <v-col cols="12" sm="8">
              <v-text-field v-model="form.name" label="Nom *" variant="outlined" density="comfortable"
                :error-messages="nameError" />
            </v-col>
            <v-col cols="12" sm="4">
              <v-text-field v-model.number="form.servings" label="Portions *" type="number" min="1"
                variant="outlined" density="comfortable" />
            </v-col>
            <v-col cols="12">
              <v-textarea v-model="form.description" label="Description" rows="2" auto-grow
                variant="outlined" density="comfortable" />
            </v-col>
          </v-row>

          <div class="d-flex align-center mt-2 mb-1">
            <span class="text-subtitle-2">Ingrédients</span>
            <v-spacer />
            <v-btn size="small" variant="text" color="primary" prepend-icon="mdi-plus" @click="addLine">
              Ajouter
            </v-btn>
          </div>
          <v-alert v-if="linesError" type="error" variant="tonal" density="compact" class="mb-2">{{ linesError }}</v-alert>

          <v-row v-for="(line, index) in form.lines" :key="index" dense align="center">
            <v-col cols="12" sm="6">
              <v-select v-model="line.ingredientId" :items="ingredientItems" label="Ingrédient"
                variant="outlined" density="compact" hide-details />
            </v-col>
            <v-col cols="6" sm="3">
              <v-text-field v-model.number="line.quantity" label="Quantité" type="number" min="0"
                variant="outlined" density="compact" hide-details />
            </v-col>
            <v-col cols="5" sm="2">
              <v-select v-model="line.unit" :items="unitItems" label="Unité"
                variant="outlined" density="compact" hide-details />
            </v-col>
            <v-col cols="1">
              <v-btn size="small" variant="text" color="error" icon="mdi-close" @click="form.lines.splice(index, 1)" />
            </v-col>
          </v-row>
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
import { useRecipesStore } from '../stores/recipes'
import { useIngredientsStore } from '../stores/ingredients'
import { UNIT_OPTIONS, type Recipe, type RecipeIngredient, type Unit } from '../types/catalog'

const recipesStore = useRecipesStore()
const ingredientsStore = useIngredientsStore()
const { recipes, error } = storeToRefs(recipesStore)
const { ingredients } = storeToRefs(ingredientsStore)

const isLoading = computed(() => recipesStore.isLoading)
const hasError = computed(() => recipesStore.hasError)

const dialog = ref(false)
const editingId = ref<string | null>(null)
const nameError = ref('')
const linesError = ref('')

const unitItems = UNIT_OPTIONS.map((u) => ({ title: u.label, value: u.value }))
const unitShort = (unit: Unit) => (unit === 'Kilogram' ? 'kg' : unit === 'Liter' ? 'L' : 'pc')

const form = reactive({
  name: '',
  description: '',
  servings: 1,
  lines: [] as RecipeIngredient[],
})

const ingredientItems = computed(() => ingredients.value.map((i) => ({ title: i.name, value: i.id })))
const ingredientName = (id: string) => ingredientsStore.byId(id)?.name ?? '—'

function addLine() {
  form.lines.push({ ingredientId: ingredients.value[0]?.id ?? '', quantity: 1, unit: 'Kilogram' })
}

function openCreate() {
  editingId.value = null
  nameError.value = ''
  linesError.value = ''
  form.name = ''
  form.description = ''
  form.servings = 1
  form.lines = []
  addLine()
  dialog.value = true
}

function openEdit(item: Recipe) {
  editingId.value = item.id
  nameError.value = ''
  linesError.value = ''
  form.name = item.name
  form.description = item.description ?? ''
  form.servings = item.servings
  form.lines = item.ingredients.map((l) => ({ ...l }))
  if (form.lines.length === 0) addLine()
  dialog.value = true
}

async function save() {
  nameError.value = form.name.trim() ? '' : 'Le nom est requis'
  const validLines = form.lines.filter((l) => l.ingredientId && l.quantity > 0)
  linesError.value = validLines.length > 0 ? '' : 'Ajoutez au moins un ingrédient avec une quantité.'
  if (nameError.value || linesError.value) return

  const payload = {
    name: form.name.trim(),
    description: form.description || null,
    servings: form.servings > 0 ? form.servings : 1,
    ingredients: validLines,
  }
  try {
    if (editingId.value) await recipesStore.update(editingId.value, payload)
    else await recipesStore.add(payload)
    dialog.value = false
  } catch {
    /* error surfaced via store.error */
  }
}

async function confirmRemove(item: Recipe) {
  if (confirm(`Supprimer la recette « ${item.name} » ?`)) await recipesStore.remove(item.id)
}

const clearError = () => recipesStore.clearError()

onMounted(async () => {
  await Promise.all([ingredientsStore.fetch(), recipesStore.fetch()])
})
</script>

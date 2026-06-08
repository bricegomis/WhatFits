<template>
  <AdminLayout>
    <template #actions>
      <v-btn color="primary" prepend-icon="mdi-plus" @click="openCreate" :disabled="isLoading">
        Nouveau magasin
      </v-btn>
    </template>

    <v-alert v-if="hasError" type="error" class="mb-6" closable @click:close="clearError">{{ error }}</v-alert>

    <div v-if="isLoading && stores.length === 0" class="text-center pa-12">
      <v-progress-circular indeterminate color="primary" class="mb-4" />
      <p class="text-body-1">Chargement des magasins…</p>
    </div>

    <v-card v-else-if="stores.length > 0">
      <v-data-table :headers="headers" :items="stores" :loading="isLoading" item-key="id">
        <template #item.location="{ item }">{{ item.location || '—' }}</template>
        <template #item.actions="{ item }">
          <v-btn size="small" variant="text" icon="mdi-pencil" @click="openEdit(item)" />
          <v-btn size="small" variant="text" color="error" icon="mdi-delete" @click="confirmRemove(item)" />
        </template>
      </v-data-table>
    </v-card>

    <v-card v-else class="text-center pa-12">
      <v-icon color="primary" size="64" class="mb-4">mdi-storefront-outline</v-icon>
      <h2 class="text-h6 mb-2">Aucun magasin</h2>
      <p class="text-body-2 text-medium-emphasis mb-6">Ajoutez les magasins où vous faites vos courses.</p>
      <v-btn color="primary" prepend-icon="mdi-plus" @click="openCreate">Créer un magasin</v-btn>
    </v-card>

    <v-dialog v-model="dialog" max-width="520" :fullscreen="$vuetify.display.xs">
      <v-card>
        <v-card-title>{{ editingId ? 'Modifier le magasin' : 'Nouveau magasin' }}</v-card-title>
        <v-card-text>
          <v-text-field v-model="form.name" label="Nom *" variant="outlined" density="comfortable"
            :error-messages="nameError" @keyup.enter="save" />
          <v-text-field v-model="form.location" label="Localisation" variant="outlined" density="comfortable" />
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
import { useStoresStore } from '../stores/stores'
import type { Store } from '../types/catalog'

const store = useStoresStore()
const { stores, error } = storeToRefs(store)
const isLoading = computed(() => store.isLoading)
const hasError = computed(() => store.hasError)

const dialog = ref(false)
const editingId = ref<string | null>(null)
const nameError = ref('')
const form = reactive({ name: '', location: '' })

const headers = [
  { title: 'Nom', key: 'name' },
  { title: 'Localisation', key: 'location' },
  { title: '', key: 'actions', sortable: false, align: 'end' as const },
]

function openCreate() {
  editingId.value = null
  nameError.value = ''
  form.name = ''
  form.location = ''
  dialog.value = true
}

function openEdit(item: Store) {
  editingId.value = item.id
  nameError.value = ''
  form.name = item.name
  form.location = item.location ?? ''
  dialog.value = true
}

async function save() {
  if (!form.name.trim()) {
    nameError.value = 'Le nom est requis'
    return
  }
  const payload = { name: form.name.trim(), location: form.location || null }
  try {
    if (editingId.value) await store.update(editingId.value, payload)
    else await store.add(payload)
    dialog.value = false
  } catch {
    /* error surfaced via store.error */
  }
}

async function confirmRemove(item: Store) {
  if (confirm(`Supprimer le magasin « ${item.name} » ?`)) await store.remove(item.id)
}

const clearError = () => store.clearError()

onMounted(() => store.fetch())
</script>

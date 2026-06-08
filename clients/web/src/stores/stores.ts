import { defineStore } from 'pinia'
import { CatalogApi } from '../services/catalogApi'
import type { CreateStoreRequest, Store, UpdateStoreRequest } from '../types/catalog'

export const useStoresStore = defineStore('stores', {
  state: () => ({
    stores: [] as Store[],
    loading: false,
    error: null as string | null,
  }),

  getters: {
    isLoading: (state) => state.loading,
    hasError: (state) => state.error !== null,
    byId: (state) => (id: string) => state.stores.find((s) => s.id === id),
  },

  actions: {
    async fetch() {
      this.loading = true
      this.error = null
      try {
        this.stores = await CatalogApi.stores.list()
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors du chargement des magasins'
      } finally {
        this.loading = false
      }
    },

    async add(data: CreateStoreRequest) {
      this.loading = true
      this.error = null
      try {
        const created = await CatalogApi.stores.create(data)
        this.stores.push(created)
        this.stores.sort((a, b) => a.name.localeCompare(b.name))
        return created
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors de la création du magasin'
        throw error
      } finally {
        this.loading = false
      }
    },

    async update(id: string, data: UpdateStoreRequest) {
      this.error = null
      try {
        const updated = await CatalogApi.stores.update(id, data)
        const index = this.stores.findIndex((s) => s.id === id)
        if (index !== -1) this.stores[index] = updated
        return updated
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors de la mise à jour du magasin'
        throw error
      }
    },

    async remove(id: string) {
      const index = this.stores.findIndex((s) => s.id === id)
      if (index === -1) return
      const [removed] = this.stores.splice(index, 1)
      try {
        await CatalogApi.stores.remove(id)
      } catch (error) {
        this.stores.splice(index, 0, removed)
        this.error = error instanceof Error ? error.message : 'Erreur lors de la suppression du magasin'
      }
    },

    clearError() {
      this.error = null
    },
  },
})

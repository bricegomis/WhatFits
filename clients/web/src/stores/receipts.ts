import { defineStore } from 'pinia'
import { CatalogApi } from '../services/catalogApi'
import type { CreateReceiptRequest, Receipt } from '../types/catalog'

export const useReceiptsStore = defineStore('receipts', {
  state: () => ({
    receipts: [] as Receipt[],
    loading: false,
    error: null as string | null,
  }),

  getters: {
    isLoading: (state) => state.loading,
    hasError: (state) => state.error !== null,
    byId: (state) => (id: string) => state.receipts.find((r) => r.id === id),
  },

  actions: {
    async fetch() {
      this.loading = true
      this.error = null
      try {
        this.receipts = await CatalogApi.receipts.list()
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors du chargement des tickets'
      } finally {
        this.loading = false
      }
    },

    async add(data: CreateReceiptRequest) {
      this.loading = true
      this.error = null
      try {
        const created = await CatalogApi.receipts.create(data)
        this.receipts.unshift(created)
        return created
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors de l’enregistrement du ticket'
        throw error
      } finally {
        this.loading = false
      }
    },

    async remove(id: string) {
      const index = this.receipts.findIndex((r) => r.id === id)
      if (index === -1) return
      const [removed] = this.receipts.splice(index, 1)
      try {
        await CatalogApi.receipts.remove(id)
      } catch (error) {
        this.receipts.splice(index, 0, removed)
        this.error = error instanceof Error ? error.message : 'Erreur lors de la suppression du ticket'
      }
    },

    clearError() {
      this.error = null
    },
  },
})

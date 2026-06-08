import { defineStore } from 'pinia'
import { CatalogApi } from '../services/catalogApi'
import type { CreateProductRequest, Product, UpdateProductRequest } from '../types/catalog'

export const useProductsStore = defineStore('products', {
  state: () => ({
    products: [] as Product[],
    loading: false,
    error: null as string | null,
  }),

  getters: {
    isLoading: (state) => state.loading,
    hasError: (state) => state.error !== null,
    byId: (state) => (id: string) => state.products.find((p) => p.id === id),
    byIngredient: (state) => (ingredientId: string) =>
      state.products.filter((p) => p.ingredientId === ingredientId),
  },

  actions: {
    async fetch() {
      this.loading = true
      this.error = null
      try {
        this.products = await CatalogApi.products.list()
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors du chargement des produits'
      } finally {
        this.loading = false
      }
    },

    async add(data: CreateProductRequest) {
      this.loading = true
      this.error = null
      try {
        const created = await CatalogApi.products.create(data)
        this.products.push(created)
        this.products.sort((a, b) => a.name.localeCompare(b.name))
        return created
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors de la création du produit'
        throw error
      } finally {
        this.loading = false
      }
    },

    async update(id: string, data: UpdateProductRequest) {
      this.error = null
      try {
        const updated = await CatalogApi.products.update(id, data)
        const index = this.products.findIndex((p) => p.id === id)
        if (index !== -1) this.products[index] = updated
        return updated
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors de la mise à jour du produit'
        throw error
      }
    },

    async remove(id: string) {
      const index = this.products.findIndex((p) => p.id === id)
      if (index === -1) return
      const [removed] = this.products.splice(index, 1)
      try {
        await CatalogApi.products.remove(id)
      } catch (error) {
        this.products.splice(index, 0, removed)
        this.error = error instanceof Error ? error.message : 'Erreur lors de la suppression du produit'
      }
    },

    clearError() {
      this.error = null
    },
  },
})

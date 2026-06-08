import { defineStore } from 'pinia'
import { CatalogApi } from '../services/catalogApi'
import type { CreateIngredientRequest, Ingredient, UpdateIngredientRequest } from '../types/catalog'

export const useIngredientsStore = defineStore('ingredients', {
  state: () => ({
    ingredients: [] as Ingredient[],
    loading: false,
    error: null as string | null,
    apiAvailable: true,
  }),

  getters: {
    isLoading: (state) => state.loading,
    hasError: (state) => state.error !== null,
    byId: (state) => (id: string) => state.ingredients.find((i) => i.id === id),
    categories: (state) =>
      [...new Set(state.ingredients.map((i) => i.category).filter((c): c is string => !!c))].sort(),
  },

  actions: {
    async checkApi() {
      const ok = await CatalogApi.checkHealth()
      this.apiAvailable = ok
      if (!ok) this.error = 'Le backend n’est pas disponible. Vérifiez que l’API est démarrée.'
      return ok
    },

    async fetch() {
      this.loading = true
      this.error = null
      try {
        if (!(await this.checkApi())) return
        this.ingredients = await CatalogApi.ingredients.list()
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors du chargement des ingrédients'
      } finally {
        this.loading = false
      }
    },

    async add(data: CreateIngredientRequest) {
      this.loading = true
      this.error = null
      try {
        const created = await CatalogApi.ingredients.create(data)
        this.ingredients.push(created)
        this.ingredients.sort((a, b) => a.name.localeCompare(b.name))
        return created
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors de la création de l’ingrédient'
        throw error
      } finally {
        this.loading = false
      }
    },

    async update(id: string, data: UpdateIngredientRequest) {
      this.error = null
      try {
        const updated = await CatalogApi.ingredients.update(id, data)
        const index = this.ingredients.findIndex((i) => i.id === id)
        if (index !== -1) this.ingredients[index] = updated
        return updated
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors de la mise à jour de l’ingrédient'
        throw error
      }
    },

    async remove(id: string) {
      const index = this.ingredients.findIndex((i) => i.id === id)
      if (index === -1) return
      const [removed] = this.ingredients.splice(index, 1)
      try {
        await CatalogApi.ingredients.remove(id)
      } catch (error) {
        this.ingredients.splice(index, 0, removed)
        this.error = error instanceof Error ? error.message : 'Erreur lors de la suppression de l’ingrédient'
      }
    },

    clearError() {
      this.error = null
    },
  },
})

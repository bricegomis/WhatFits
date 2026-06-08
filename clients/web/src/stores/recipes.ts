import { defineStore } from 'pinia'
import { CatalogApi } from '../services/catalogApi'
import type { CreateRecipeRequest, Recipe, UpdateRecipeRequest } from '../types/catalog'

export const useRecipesStore = defineStore('recipes', {
  state: () => ({
    recipes: [] as Recipe[],
    loading: false,
    error: null as string | null,
  }),

  getters: {
    isLoading: (state) => state.loading,
    hasError: (state) => state.error !== null,
    byId: (state) => (id: string) => state.recipes.find((r) => r.id === id),
  },

  actions: {
    async fetch() {
      this.loading = true
      this.error = null
      try {
        this.recipes = await CatalogApi.recipes.list()
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors du chargement des recettes'
      } finally {
        this.loading = false
      }
    },

    async add(data: CreateRecipeRequest) {
      this.loading = true
      this.error = null
      try {
        const created = await CatalogApi.recipes.create(data)
        this.recipes.push(created)
        this.recipes.sort((a, b) => a.name.localeCompare(b.name))
        return created
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors de la création de la recette'
        throw error
      } finally {
        this.loading = false
      }
    },

    async update(id: string, data: UpdateRecipeRequest) {
      this.error = null
      try {
        const updated = await CatalogApi.recipes.update(id, data)
        const index = this.recipes.findIndex((r) => r.id === id)
        if (index !== -1) this.recipes[index] = updated
        return updated
      } catch (error) {
        this.error = error instanceof Error ? error.message : 'Erreur lors de la mise à jour de la recette'
        throw error
      }
    },

    async remove(id: string) {
      const index = this.recipes.findIndex((r) => r.id === id)
      if (index === -1) return
      const [removed] = this.recipes.splice(index, 1)
      try {
        await CatalogApi.recipes.remove(id)
      } catch (error) {
        this.recipes.splice(index, 0, removed)
        this.error = error instanceof Error ? error.message : 'Erreur lors de la suppression de la recette'
      }
    },

    clearError() {
      this.error = null
    },
  },
})

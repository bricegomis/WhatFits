<template>
  <div>
    <div class="text-subtitle-2 text-medium-emphasis mb-2">
      Valeurs nutritionnelles (pour 100 g / 100 ml)
    </div>
    <v-row dense>
      <v-col cols="6" sm="3">
        <v-text-field v-model.number="model.energy" label="Énergie (kcal)" type="number" min="0"
          density="compact" variant="outlined" hide-details />
      </v-col>
      <v-col cols="6" sm="3">
        <v-text-field v-model.number="model.protein" label="Protéines (g)" type="number" min="0"
          density="compact" variant="outlined" hide-details />
      </v-col>
      <v-col cols="6" sm="3">
        <v-text-field v-model.number="model.carbohydrates" label="Glucides (g)" type="number" min="0"
          density="compact" variant="outlined" hide-details />
      </v-col>
      <v-col cols="6" sm="3">
        <v-text-field v-model.number="model.sugars" label="dont sucres (g)" type="number" min="0"
          density="compact" variant="outlined" hide-details />
      </v-col>
      <v-col cols="6" sm="3">
        <v-text-field v-model.number="model.fat" label="Lipides (g)" type="number" min="0"
          density="compact" variant="outlined" hide-details />
      </v-col>
      <v-col cols="6" sm="3">
        <v-text-field v-model.number="model.saturatedFat" label="dont saturés (g)" type="number" min="0"
          density="compact" variant="outlined" hide-details />
      </v-col>
      <v-col cols="6" sm="3">
        <v-text-field v-model.number="model.fiber" label="Fibres (g)" type="number" min="0"
          density="compact" variant="outlined" hide-details />
      </v-col>
      <v-col cols="6" sm="3">
        <v-text-field v-model.number="model.salt" label="Sel (g)" type="number" min="0"
          density="compact" variant="outlined" hide-details />
      </v-col>
    </v-row>
  </div>
</template>

<script setup lang="ts">
import type { NutritionFacts } from '../types/catalog'

// Two-way bound nutrition object (parent owns the reactive instance).
const model = defineModel<NutritionFacts>({ required: true })
</script>

<template>
  <v-app>
    <RouterView />
  </v-app>
</template>

<script setup lang="ts">
import { watch } from 'vue'
import { useAuth0 } from '@auth0/auth0-vue'
import { setCatalogAuthToken } from './services/catalogApi'

const { isAuthenticated, getAccessTokenSilently } = useAuth0()

watch(isAuthenticated, async (authenticated) => {
  if (authenticated) {
    const token = await getAccessTokenSilently()
    setCatalogAuthToken(token)
  } else {
    setCatalogAuthToken(null)
  }
}, { immediate: true })
</script>

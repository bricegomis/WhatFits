import { createRouter, createWebHistory } from 'vue-router'
import { authGuard } from '@auth0/auth0-vue'
import DashboardView from '../views/DashboardView.vue'
import UsersView from '../views/UsersView.vue'
import IngredientsView from '../views/IngredientsView.vue'
import ProductsView from '../views/ProductsView.vue'
import StoresView from '../views/StoresView.vue'
import RecipesView from '../views/RecipesView.vue'
import ReceiptsView from '../views/ReceiptsView.vue'
import LoginView from '../views/LoginView.vue'

const routes = [
  { path: '/login', name: 'Login', component: LoginView },
  {
    path: '/',
    name: 'Dashboard',
    component: DashboardView,
    beforeEnter: authGuard,
    meta: { title: 'Tableau de bord', subtitle: "Vue d'ensemble du catalogue et des dépenses." }
  },
  {
    path: '/ingredients',
    name: 'Ingredients',
    component: IngredientsView,
    beforeEnter: authGuard,
    meta: { title: 'Ingrédients', subtitle: 'Gérer les ingrédients et leurs valeurs nutritionnelles.' }
  },
  {
    path: '/products',
    name: 'Products',
    component: ProductsView,
    beforeEnter: authGuard,
    meta: { title: 'Produits', subtitle: 'Produits achetables liés à un ingrédient et leur prix.' }
  },
  {
    path: '/stores',
    name: 'Stores',
    component: StoresView,
    beforeEnter: authGuard,
    meta: { title: 'Magasins', subtitle: 'Lieux où vous faites vos courses.' }
  },
  {
    path: '/recipes',
    name: 'Recipes',
    component: RecipesView,
    beforeEnter: authGuard,
    meta: { title: 'Recettes', subtitle: 'Composer des recettes à partir de vos ingrédients.' }
  },
  {
    path: '/receipts',
    name: 'Receipts',
    component: ReceiptsView,
    beforeEnter: authGuard,
    meta: { title: 'Tickets de caisse', subtitle: 'Suivre les prix des produits par magasin.' }
  },
  {
    path: '/users',
    name: 'Users',
    component: UsersView,
    beforeEnter: authGuard,
    meta: { title: 'Mon profil', subtitle: 'Informations de votre compte Auth0.' }
  },
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes
})

router.beforeEach((to, _, next) => {
  const routeName = to.name ? String(to.name) : 'WhatFits'
  document.title = routeName === 'WhatFits' ? 'WhatFits' : `WhatFits • ${routeName}`
  next()
})

export default router

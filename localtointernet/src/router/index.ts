import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '../views/HomeView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
    },
    {
      path: '/pending',
      name: 'pending',
      component: () => import('../views/PendingView.vue'),
    },
    {
      path: '/entries',
      name: 'entries',
      component: () => import('../views/EntriesView.vue'),
    },
  ],
})

export default router

import { createRouter, createWebHistory } from 'vue-router'
import RegisterView from '../views/RegisterView.vue'
import { getAuthSession } from '../stores/auth'

// Configura las rutas disponibles y conserva la URL base de Vite.
const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'register',
      // La vista de registro se carga inmediatamente porque es la ruta inicial.
      component: RegisterView,
    },
    {
      path: '/login',
      name: 'login',
      // La vista de inicio de sesión se carga bajo demanda para reducir el bundle inicial.
      component: () => import('../views/LoginView.vue'),
    },
    {
      path: '/materias',
      name: 'materias',
      component: () => import('../views/MateriasView.vue'),
      meta: { requiresAuth: true },
    },
  ],
})

router.beforeEach((to) => {
  const session = getAuthSession()

  if (to.meta.requiresAuth && !session) {
    return { name: 'login' }
  }

  if (to.name === 'login' && session) {
    return { name: 'materias' }
  }
})

export default router

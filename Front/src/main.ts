import './assets/main.css'

// Inicializa Vue y los complementos globales de la aplicación.
import { createApp } from 'vue'
import { createPinia } from 'pinia'

import App from './App.vue'
import router from './router'

const app = createApp(App)

// Habilita el almacenamiento reactivo global y el enrutamiento.
app.use(createPinia())
app.use(router)

// Monta la aplicación dentro del elemento raíz definido en index.html.
app.mount('#app')

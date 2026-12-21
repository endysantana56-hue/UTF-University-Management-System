import { fileURLToPath, URL } from 'node:url'

import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import vueDevTools from 'vite-plugin-vue-devtools'

// Configura la compilación de Vue y crea un alias corto para importar desde src.
export default defineConfig({
  plugins: [
    // Procesa componentes Vue y habilita las herramientas de desarrollo.
    vue(),
    vueDevTools(),
  ],
  resolve: {
    alias: {
      // Permite usar @ como referencia al directorio src.
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
})

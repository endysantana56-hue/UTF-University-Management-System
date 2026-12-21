import { ref, computed } from 'vue'
import { defineStore } from 'pinia'

// Ejemplo de tienda Pinia con estado, dato calculado y acción.
export const useCounterStore = defineStore('counter', () => {
  // Guarda el valor actual del contador.
  const count = ref(0)

  // Calcula automáticamente el doble del contador cuando cambia su valor.
  const doubleCount = computed(() => count.value * 2)

  // Incrementa el contador en una unidad.
  function increment() {
    count.value++
  }

  // Expone el estado y la acción a los componentes que usan esta tienda.
  return { count, doubleCount, increment }
})

<script setup lang="ts">
// Recibe el texto de bienvenida desde el componente padre.
defineProps<{
  msg: string
}>()
</script>

<template>
  <!-- Presenta el mensaje recibido y enlaces de inicio para Vue y Vite. -->
  <div class="greetings">
    <h1 class="green">{{ msg }}</h1>
    <h3>
      You’ve successfully created a project with
      <a href="https://vite.dev/" target="_blank" rel="noopener">Vite</a> +
      <a href="https://vuejs.org/" target="_blank" rel="noopener">Vue 3</a>. What's next?
    </h3>
  </div>
</template>

<style scoped>
/* Define la escala del título y conserva la jerarquía visual. */
h1 {
  font-weight: 500;
  font-size: 2.6rem;
  position: relative;
  top: -10px;
}

h3 {
  font-size: 1.2rem;
}

.greetings h1,
.greetings h3 {
  text-align: center;
}

@media (min-width: 1024px) {
  /* Alinea el contenido a la izquierda cuando hay suficiente espacio. */
  .greetings h1,
  .greetings h3 {
    text-align: left;
  }
}
</style>

<template>
  <!-- Vista sencilla utilizada como ejemplo de ruta secundaria. -->
  <div class="about">
    <h1>This is an about page</h1>
  </div>
</template>

<style>
/* Centra el contenido verticalmente en pantallas de escritorio. */
@media (min-width: 1024px) {
  .about {
    min-height: 100vh;
    display: flex;
    align-items: center;
  }
}
</style>

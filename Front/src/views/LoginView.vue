<script setup lang="ts">
import { toTypedSchema } from '@vee-validate/zod'
import { Field, useForm } from 'vee-validate'
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { z } from 'zod'
import { setAuthSession, type UserRole } from '../stores/auth'

// Usa la URL configurada del backend o el puerto local como alternativa.
const backendUrl = import.meta.env.VITE_BACKEND_URL ?? 'http://localhost:5129'
const router = useRouter()

// Define las reglas de validación de los campos de inicio de sesión.
const schema = toTypedSchema(
  z.object({
    Email: z.string().trim().email('Ingresa un correo electrónico válido.'),
    Password: z.string().min(8, 'La contraseña debe tener al menos 8 caracteres.'),
  }),
)

// Conecta el esquema con el formulario y expone su estado de envío.
const { handleSubmit, isSubmitting } = useForm({ validationSchema: schema })

// Guarda el mensaje mostrado al usuario y su estilo según el resultado.
const message = ref('')
const messageType = ref<'success' | 'error'>('success')

// Extrae de forma segura el mensaje incluido en una respuesta JSON.
function getMessage(payload: unknown): string | undefined {
  if (typeof payload === 'object' && payload !== null && 'message' in payload) {
    return typeof payload.message === 'string' ? payload.message : undefined
  }
}

function getString(payload: unknown, key: string): string | undefined {
  if (typeof payload === 'object' && payload !== null && key in payload) {
    const record = payload as Record<string, unknown>
    return typeof record[key] === 'string' ? record[key] : undefined
  }
}

// Envía las credenciales cuando el formulario supera todas las validaciones.
const onSubmit = handleSubmit(async (values) => {
  message.value = ''

  try {
    // Incluye cookies para que el backend pueda guardar el token de acceso.
    const response = await fetch(`${backendUrl}/api/v1/Auth/login`, {
      method: 'POST',
      credentials: 'include',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(values),
    })
    const payload: unknown = await response.json()

    // Convierte respuestas HTTP fallidas en errores visibles para el usuario.
    if (!response.ok) {
      throw new Error(getMessage(payload) ?? 'No se pudo iniciar sesión.')
    }

    // Presenta el mensaje de éxito devuelto por el servidor.
    messageType.value = 'success'
    message.value = getMessage(payload) ?? 'Sesión iniciada correctamente.'

    const uuid = getString(payload, 'uuid')
    const nombre = getString(payload, 'nombre')
    const role = getString(payload, 'role')

    if (
      !uuid ||
      !nombre ||
      (role !== 'Estudiante' && role !== 'Profesor')
    ) {
      throw new Error('La sesión devuelta por el servidor no es válida.')
    }

    setAuthSession({ uuid, nombre, role: role as UserRole })
    await router.push({ name: 'materias' })
  } catch (error) {
    // Presenta un mensaje de error consistente cuando falla la solicitud.
    messageType.value = 'error'
    message.value = error instanceof Error ? error.message : 'Ocurrió un error al iniciar sesión.'
  }
})
</script>

<template>
  <main class="auth-page">
    <section class="auth-card">
      <!-- Encabezado descriptivo de la pantalla. -->
      <p class="eyebrow">Bienvenido</p>
      <h1>Iniciar sesión</h1>
      <p class="subtitle">Ingresa tus datos para continuar.</p>

      <form @submit="onSubmit">
        <div class="field">
          <label for="Email">Correo electrónico</label>
          <Field v-slot="{ field, errorMessage, meta }" name="Email">
            <!-- v-bind conecta el valor y eventos del campo con vee-validate. -->
            <input
              id="Email"
              v-bind="field"
              type="email"
              autocomplete="email"
              :aria-invalid="Boolean(errorMessage && meta.touched)"
            />
            <small v-if="errorMessage && meta.touched">{{ errorMessage }}</small>
          </Field>
        </div>

        <div class="field">
          <label for="Password">Contraseña</label>
          <Field v-slot="{ field, errorMessage, meta }" name="Password">
            <!-- El navegador ocultará el texto y ofrecerá autocompletado de contraseña. -->
            <input
              id="Password"
              v-bind="field"
              type="password"
              autocomplete="current-password"
              :aria-invalid="Boolean(errorMessage && meta.touched)"
            />
            <small v-if="errorMessage && meta.touched">{{ errorMessage }}</small>
          </Field>
        </div>

        <p v-if="message" class="feedback" :class="messageType" role="status">
          {{ message }}
        </p>

        <button type="submit" :disabled="isSubmitting">
          <!-- Deshabilita el botón mientras se procesa la solicitud. -->
          {{ isSubmitting ? 'Iniciando sesión...' : 'Iniciar sesión' }}
        </button>
      </form>

      <p class="auth-link">
        ¿No tienes una cuenta? <RouterLink to="/">Crea tu cuenta</RouterLink>
      </p>
    </section>
  </main>
</template>

<!-- Reutiliza los estilos comunes de autenticación. -->
<style scoped src="./auth.css"></style>

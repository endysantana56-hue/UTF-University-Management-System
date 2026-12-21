<script setup lang="ts">
import { toTypedSchema } from '@vee-validate/zod'
import { Field, useForm } from 'vee-validate'
import { onMounted, ref } from 'vue'
import { z } from 'zod'

interface RoleOption {
  id: number
  nombre: string
}

// Usa la URL configurada del backend o el puerto local como alternativa.
const backendUrl = import.meta.env.VITE_BACKEND_URL ?? 'http://localhost:5129'

// Define las reglas de validación y confirma que ambas contraseñas coincidan.
const schema = toTypedSchema(
  z
    .object({
      Nombre: z.string().trim().min(3, 'El nombre debe tener al menos 3 caracteres.'),
      Apellido: z.string().trim().min(2, 'El apellido debe tener al menos 2 caracteres.'),
      Matricula: z.string().trim().min(9, 'La matrícula debe tener al menos 9 caracteres.'),
      Email: z.string().trim().email('Ingresa un correo electrónico válido.'),
      Password: z.string().min(8, 'La contraseña debe tener al menos 8 caracteres.'),
      ConfirmPassword: z.string().min(1, 'Confirma tu contraseña.'),
      RoleId: z.coerce
        .number({
          required_error: 'Selecciona tu rol.',
          invalid_type_error: 'Selecciona tu rol.',
        })
        .int()
        .positive('Selecciona tu rol.'),
    })
    .refine((values) => values.Password === values.ConfirmPassword, {
      message: 'Las contraseñas no coinciden.',
      path: ['ConfirmPassword'],
    }),
)

// Conecta el esquema con el formulario y controla el estado de envío.
const { handleSubmit, isSubmitting } = useForm({ validationSchema: schema })

// Guarda el mensaje mostrado al usuario y su tipo visual.
const message = ref('')
const messageType = ref<'success' | 'error'>('success')
const roleOptions = ref<RoleOption[]>([])
const rolesLoading = ref(true)
const rolesMessage = ref('')

// Extrae de forma segura el mensaje incluido en una respuesta JSON.
function getMessage(payload: unknown): string | undefined {
  if (typeof payload === 'object' && payload !== null && 'message' in payload) {
    return typeof payload.message === 'string' ? payload.message : undefined
  }
}

function isRoleOption(value: unknown): value is RoleOption {
  if (typeof value !== 'object' || value === null) {
    return false
  }

  const role = value as Partial<RoleOption>
  return typeof role.id === 'number' && typeof role.nombre === 'string'
}

async function loadRoles(): Promise<void> {
  try {
    const response = await fetch(`${backendUrl}/api/v1/Role/GetAll`)
    const payload: unknown = await response.json()

    if (!response.ok) {
      throw new Error(getMessage(payload) ?? 'No se pudieron cargar los roles.')
    }

    if (!Array.isArray(payload)) {
      throw new Error('La respuesta de roles no es válida.')
    }

    roleOptions.value = payload.filter(isRoleOption)
  } catch (error) {
    rolesMessage.value =
      error instanceof Error ? error.message : 'No se pudieron cargar los roles.'
  } finally {
    rolesLoading.value = false
  }
}

// Envía los datos de registro cuando todas las validaciones son válidas.
const onSubmit = handleSubmit(async (values) => {
  message.value = ''

  try {
    // Solicita al backend que cree una cuenta con los datos validados.
    const response = await fetch(`${backendUrl}/api/v1/Auth/register`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(values),
    })

    const payload: unknown = await response.json()

    // Convierte respuestas HTTP fallidas en errores visibles para el usuario.
    if (!response.ok) {
      throw new Error(getMessage(payload) ?? 'No se pudo crear la cuenta.')
    }

    // Presenta el mensaje de éxito devuelto por el servidor.
    messageType.value = 'success'
    message.value = getMessage(payload) ?? 'Cuenta creada correctamente.'
  } catch (error) {
    // Presenta un mensaje de error consistente cuando falla la solicitud.
    messageType.value = 'error'
    message.value = error instanceof Error ? error.message : 'Ocurrió un error al registrarse.'
  }
})

onMounted(loadRoles)
</script>

<template>
  <main class="auth-page">
    <section class="auth-card">
      <!-- Encabezado descriptivo de la pantalla. -->
      <p class="eyebrow">Crear cuenta</p>
      <h1>Registro</h1>
      <p class="subtitle">Completa tus datos para acceder al sistema.</p>

      <form @submit="onSubmit">
        <div class="field-grid">
          <div class="field">
            <label for="Nombre">Nombre</label>
            <Field v-slot="{ field, errorMessage, meta }" name="Nombre">
              <!-- El campo usa el nombre real para habilitar autocompletado del navegador. -->
              <input
                id="Nombre"
                v-bind="field"
                autocomplete="given-name"
                :aria-invalid="Boolean(errorMessage && meta.touched)"
              />
              <small v-if="errorMessage && meta.touched">{{ errorMessage }}</small>
            </Field>
          </div>

          <div class="field">
            <label for="Apellido">Apellido</label>
            <Field v-slot="{ field, errorMessage, meta }" name="Apellido">
              <input
                id="Apellido"
                v-bind="field"
                autocomplete="family-name"
                :aria-invalid="Boolean(errorMessage && meta.touched)"
              />
              <small v-if="errorMessage && meta.touched">{{ errorMessage }}</small>
            </Field>
          </div>

          <div class="field field-wide">
            <label for="Matricula">Matrícula</label>
            <Field v-slot="{ field, errorMessage, meta }" name="Matricula">
              <input
                id="Matricula"
                v-bind="field"
                inputmode="numeric"
                autocomplete="off"
                :aria-invalid="Boolean(errorMessage && meta.touched)"
              />
              <small v-if="errorMessage && meta.touched">{{ errorMessage }}</small>
            </Field>
          </div>

          <div class="field field-wide">
            <label for="Email">Correo electrónico</label>
            <Field v-slot="{ field, errorMessage, meta }" name="Email">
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

          <div class="field field-wide">
            <label for="Password">Contraseña</label>
            <Field v-slot="{ field, errorMessage, meta }" name="Password">
              <!-- La contraseña se oculta y se configura para crear una nueva credencial. -->
              <input
                id="Password"
                v-bind="field"
                type="password"
                autocomplete="new-password"
                :aria-invalid="Boolean(errorMessage && meta.touched)"
              />
              <small v-if="errorMessage && meta.touched">{{ errorMessage }}</small>
            </Field>
          </div>

          <div class="field field-wide">
            <label for="ConfirmPassword">Confirmar contraseña</label>
            <Field v-slot="{ field, errorMessage, meta }" name="ConfirmPassword">
              <!-- El esquema verifica que este valor coincida con la contraseña principal. -->
              <input
                id="ConfirmPassword"
                v-bind="field"
                type="password"
                autocomplete="new-password"
                :aria-invalid="Boolean(errorMessage && meta.touched)"
              />
              <small v-if="errorMessage && meta.touched">{{ errorMessage }}</small>
            </Field>
          </div>

          <div class="field field-wide">
            <label for="RoleId">Rol</label>
            <Field v-slot="{ field, errorMessage, meta }" name="RoleId">
              <select
                id="RoleId"
                v-bind="field"
                :disabled="rolesLoading"
                :aria-invalid="Boolean(errorMessage && meta.touched)"
              >
                <option value="">Selecciona tu rol</option>
                <option
                  v-for="role in roleOptions"
                  :key="role.id"
                  :value="role.id"
                >
                  {{ role.nombre }}
                </option>
              </select>
              <small v-if="errorMessage && meta.touched">{{ errorMessage }}</small>
              <small v-if="rolesMessage">{{ rolesMessage }}</small>
            </Field>
          </div>
        </div>

        <p v-if="message" class="feedback" :class="messageType" role="status">
          {{ message }}
        </p>

        <button type="submit" :disabled="isSubmitting">
          <!-- Evita múltiples envíos mientras la operación está en progreso. -->
          {{ isSubmitting ? 'Creando cuenta...' : 'Crear cuenta' }}
        </button>
      </form>

      <p class="auth-link">
        ¿Ya tienes una cuenta? <RouterLink to="/login">Inicia sesión</RouterLink>
      </p>
    </section>
  </main>
</template>

<!-- Reutiliza los estilos comunes de autenticación. -->
<style scoped src="./auth.css"></style>

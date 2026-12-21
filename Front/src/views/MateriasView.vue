<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import {
  clearAuthSession,
  getAuthSession,
  type AuthSession,
} from '../stores/auth'

interface MateriaUsuario {
  id: number
  uuid: string
}

interface Materia {
  id: number
  nombre: string
  codigo: string
  descripcion: string | null
  usuarios: MateriaUsuario[]
}

interface MateriaPayload {
  message?: string
  [key: string]: unknown
}

const backendUrl = import.meta.env.VITE_BACKEND_URL ?? 'http://localhost:5129'
const router = useRouter()
const session: AuthSession | null = getAuthSession()

if (!session) {
  void router.replace({ name: 'login' })
}

const materias = ref<Materia[]>([])
const showEnrolledOnly = ref(false)
const isLoading = ref(true)
const enrollingId = ref<number | null>(null)
const editingId = ref<number | null>(null)
const deletingId = ref<number | null>(null)
const message = ref('')
const messageType = ref<'success' | 'error'>('success')
const createMessage = ref('')
const createMessageType = ref<'success' | 'error'>('success')
const subjectForm = reactive({
  nombre: '',
  codigo: '',
  descripcion: '',
})
const editForm = reactive({
  nombre: '',
  codigo: '',
  descripcion: '',
})

function getMessage(payload: unknown): string | undefined {
  if (typeof payload === 'object' && payload !== null && 'message' in payload) {
    return typeof payload.message === 'string' ? payload.message : undefined
  }
}

function handleUnauthorized(): void {
  clearAuthSession()
  void router.replace({ name: 'login' })
}

async function loadMaterias(): Promise<void> {
  isLoading.value = true
  message.value = ''

  try {
    const response = await fetch(`${backendUrl}/api/v1/Materia/GetAll`, {
      credentials: 'include',
    })

    if (response.status === 401) {
      handleUnauthorized()
      return
    }

    const payload: unknown = await response.json()
    if (!response.ok) {
      throw new Error(getMessage(payload) ?? 'No se pudieron cargar las materias.')
    }

    materias.value = payload as Materia[]
  } catch (error) {
    messageType.value = 'error'
    message.value =
      error instanceof Error ? error.message : 'No se pudieron cargar las materias.'
  } finally {
    isLoading.value = false
  }
}

function isEnrolled(materia: Materia): boolean {
  return materia.usuarios.some((usuario) => usuario.uuid === session?.uuid)
}

const visibleMaterias = computed(() =>
  showEnrolledOnly.value
    ? materias.value.filter(isEnrolled)
    : materias.value,
)

async function enroll(materia: Materia): Promise<void> {
  enrollingId.value = materia.id
  message.value = ''

  try {
    const response = await fetch(
      `${backendUrl}/api/v1/Materia/Enroll/${materia.id}`,
      {
        method: 'POST',
        credentials: 'include',
      },
    )

    if (response.status === 401) {
      handleUnauthorized()
      return
    }

    if (!response.ok) {
      const payload: unknown = await response.json()
      throw new Error(getMessage(payload) ?? 'No se pudo seleccionar la materia.')
    }

    await loadMaterias()
    messageType.value = 'success'
    message.value = `Seleccionaste ${materia.nombre}.`
  } catch (error) {
    messageType.value = 'error'
    message.value =
      error instanceof Error ? error.message : 'No se pudo seleccionar la materia.'
  } finally {
    enrollingId.value = null
  }

}

function startEditing(materia: Materia): void {
  editingId.value = materia.id
  editForm.nombre = materia.nombre
  editForm.codigo = materia.codigo
  editForm.descripcion = materia.descripcion ?? ''
  message.value = ''
}

function cancelEditing(): void {
  editingId.value = null
  editForm.nombre = ''
  editForm.codigo = ''
  editForm.descripcion = ''
}

async function updateMateria(materia: Materia): Promise<void> {
  message.value = ''

  try {
    const response = await fetch(
      `${backendUrl}/api/v1/Materia/Update/${materia.id}`,
      {
        method: 'PUT',
        credentials: 'include',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          nombre: editForm.nombre,
          codigo: editForm.codigo,
          descripcion: editForm.descripcion || null,
          usuarioIds: materia.usuarios.map((usuario) => usuario.id),
        }),
      },
    )

    if (response.status === 401) {
      handleUnauthorized()
      return
    }

    const payload: unknown = await response.json()
    if (!response.ok) {
      throw new Error(getMessage(payload) ?? 'No se pudo actualizar la materia.')
    }

    const index = materias.value.findIndex((item) => item.id === materia.id)
    if (index !== -1) {
      materias.value[index] = payload as Materia
    }

    cancelEditing()
    messageType.value = 'success'
    message.value = 'Materia actualizada correctamente.'
  } catch (error) {
    messageType.value = 'error'
    message.value =
      error instanceof Error
        ? error.message
        : 'No se pudo actualizar la materia.'
  }
}

async function deleteMateria(materia: Materia): Promise<void> {
  if (!window.confirm(`¿Eliminar la materia ${materia.nombre}?`)) {
    return
  }

  deletingId.value = materia.id
  message.value = ''

  try {
    const response = await fetch(
      `${backendUrl}/api/v1/Materia/Delete/${materia.id}`,
      {
        method: 'DELETE',
        credentials: 'include',
      },
    )

    if (response.status === 401) {
      handleUnauthorized()
      return
    }

    if (!response.ok) {
      const payload: unknown = await response.json()
      throw new Error(getMessage(payload) ?? 'No se pudo eliminar la materia.')
    }

    materias.value = materias.value.filter((item) => item.id !== materia.id)
    messageType.value = 'success'
    message.value = 'Materia eliminada correctamente.'
  } catch (error) {
    messageType.value = 'error'
    message.value =
      error instanceof Error ? error.message : 'No se pudo eliminar la materia.'
  } finally {
    deletingId.value = null
  }
}

async function createMateria(): Promise<void> {
  createMessage.value = ''

  try {
    const response = await fetch(`${backendUrl}/api/v1/Materia/Create`, {
      method: 'POST',
      credentials: 'include',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        nombre: subjectForm.nombre,
        codigo: subjectForm.codigo,
        descripcion: subjectForm.descripcion || null,
        usuarioIds: [],
      }),
    })

    if (response.status === 401) {
      handleUnauthorized()
      return
    }

    const payload: MateriaPayload = await response.json()
    if (!response.ok) {
      throw new Error(getMessage(payload) ?? 'No se pudo agregar la materia.')
    }

    materias.value.unshift(payload as unknown as Materia)
    subjectForm.nombre = ''
    subjectForm.codigo = ''
    subjectForm.descripcion = ''
    createMessageType.value = 'success'
    createMessage.value = 'Materia agregada correctamente.'
  } catch (error) {
    createMessageType.value = 'error'
    createMessage.value =
      error instanceof Error ? error.message : 'No se pudo agregar la materia.'
  }
}

async function logout(): Promise<void> {
  try {
    const response = await fetch(`${backendUrl}/api/v1/Auth/logout`, {
      method: 'POST',
      credentials: 'include',
    })

    if (!response.ok) {
      throw new Error('No se pudo cerrar la sesión en el servidor.')
    }
  } catch (error) {
    messageType.value = 'error'
    message.value =
      error instanceof Error ? error.message : 'No se pudo cerrar la sesión.'
  } finally {
    clearAuthSession()
    await router.replace({ name: 'login' })
  }
}

onMounted(loadMaterias)
</script>

<template>
  <main class="materias-page">
    <header class="page-header">
      <div>
        <p class="eyebrow">Portal académico</p>
        <h1>Materias</h1>
        <p v-if="session" class="welcome">
          Bienvenido, {{ session.nombre }} ({{ session.role }}).
        </p>
      </div>
      <button class="logout-button" type="button" @click="logout">
        Cerrar sesión
      </button>
    </header>

    <section v-if="session?.role === 'Profesor'" class="panel create-panel">
      <h2>Agregar materia</h2>
      <form @submit.prevent="createMateria">
        <label>
          Nombre
          <input v-model="subjectForm.nombre" required minlength="3" />
        </label>
        <label>
          Código
          <input v-model="subjectForm.codigo" required minlength="2" />
        </label>
        <label class="description-field">
          Descripción
          <textarea v-model="subjectForm.descripcion" maxlength="500" />
        </label>
        <button type="submit">Agregar materia</button>
      </form>
      <p
        v-if="createMessage"
        class="feedback"
        :class="createMessageType"
        role="status"
      >
        {{ createMessage }}
      </p>
    </section>

    <section class="panel">
      <div class="panel-heading">
        <h2>{{ showEnrolledOnly ? 'Mis materias' : 'Materias disponibles' }}</h2>
        <button
          v-if="session?.role === 'Estudiante'"
          class="filter-button"
          type="button"
          :aria-pressed="showEnrolledOnly"
          @click="showEnrolledOnly = !showEnrolledOnly"
        >
          {{ showEnrolledOnly ? 'Ver todas las materias' : 'Ver mis materias' }}
        </button>
      </div>
      <p v-if="isLoading">Cargando materias...</p>
      <p v-else-if="visibleMaterias.length === 0">
        {{
          showEnrolledOnly
            ? 'No tienes materias seleccionadas.'
            : 'No hay materias disponibles.'
        }}
      </p>

      <div v-else class="materias-grid">
        <article
          v-for="materia in visibleMaterias"
          :key="materia.id"
          class="materia-card"
        >
          <form
            v-if="session?.role === 'Profesor' && editingId === materia.id"
            class="edit-form"
            @submit.prevent="updateMateria(materia)"
          >
            <label>
              Nombre
              <input v-model="editForm.nombre" required minlength="3" />
            </label>
            <label>
              Código
              <input v-model="editForm.codigo" required minlength="2" />
            </label>
            <label class="description-field">
              Descripción
              <textarea v-model="editForm.descripcion" maxlength="500" />
            </label>
            <div class="card-actions">
              <button type="submit">Guardar cambios</button>
              <button class="secondary-button" type="button" @click="cancelEditing">
                Cancelar
              </button>
            </div>
          </form>

          <div v-else>
            <span class="materia-code">{{ materia.codigo }}</span>
            <h3>{{ materia.nombre }}</h3>
            <p>{{ materia.descripcion || 'Sin descripción.' }}</p>
          </div>

          <button
            v-if="session?.role === 'Estudiante'"
            type="button"
            :disabled="isEnrolled(materia) || enrollingId === materia.id"
            @click="enroll(materia)"
          >
            {{
              isEnrolled(materia)
                ? 'Materia seleccionada'
                : enrollingId === materia.id
                  ? 'Seleccionando...'
                  : 'Coger materia'
            }}
          </button>

          <div
            v-if="session?.role === 'Profesor' && editingId !== materia.id"
            class="card-actions"
          >
            <button type="button" @click="startEditing(materia)">
              Editar
            </button>
            <button
              class="delete-button"
              type="button"
              :disabled="deletingId === materia.id"
              @click="deleteMateria(materia)"
            >
              {{ deletingId === materia.id ? 'Eliminando...' : 'Eliminar' }}
            </button>
          </div>
        </article>
      </div>

      <p v-if="message" class="feedback" :class="messageType" role="status">
        {{ message }}
      </p>
    </section>
  </main>
</template>

<style scoped src="./materias.css"></style>

export type UserRole = 'Estudiante' | 'Profesor'

export interface AuthSession {
  uuid: string
  nombre: string
  role: UserRole
}

const storageKey = 'auth-session'

function isAuthSession(value: unknown): value is AuthSession {
  if (typeof value !== 'object' || value === null) {
    return false
  }

  const session = value as Partial<AuthSession>
  return (
    typeof session.uuid === 'string' &&
    typeof session.nombre === 'string' &&
    (session.role === 'Estudiante' || session.role === 'Profesor')
  )
}

export function getAuthSession(): AuthSession | null {
  const storedSession = sessionStorage.getItem(storageKey)
  if (!storedSession) {
    return null
  }

  try {
    const parsedSession: unknown = JSON.parse(storedSession)
    return isAuthSession(parsedSession) ? parsedSession : null
  } catch {
    sessionStorage.removeItem(storageKey)
    return null
  }
}

export function setAuthSession(session: AuthSession): void {
  sessionStorage.setItem(storageKey, JSON.stringify(session))
}

export function clearAuthSession(): void {
  sessionStorage.removeItem(storageKey)
}

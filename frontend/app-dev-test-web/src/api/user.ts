import { http } from './http'

// same shape as CreateUserRequest in the backend
export interface CreateUserRequest {
  firstName: string
  lastName: string
  email: string
  phone: string
  profile: string | null // base64 data URL
  birthday: string // 'YYYY-MM-DD'
  occupationId: number
}

// same shape as CreateUserResult in the backend
export interface CreateUserResult {
  id: number
}

// POST /api/users
// errors: 400 = invalid data ({ errors: { Field: [...] } }), 409 = email already registered
export async function saveUser(user: CreateUserRequest): Promise<CreateUserResult> {
  const { data } = await http.post<CreateUserResult>('/api/users', user)
  return data
}

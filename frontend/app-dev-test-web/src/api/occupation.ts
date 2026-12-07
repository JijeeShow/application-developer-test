import { http } from './http'

// same shape as OccupationDto in the backend
export interface Occupation {
  id: number
  nameTh: string
  nameEn: string
}

// GET /api/occupations/list
export async function getOccupations(): Promise<Occupation[]> {
  const { data } = await http.get<Occupation[]>('/api/occupations/list')
  return data
}

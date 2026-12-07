import axios from 'axios'
import { ElMessage } from 'element-plus'

// one axios instance for the whole app: every api file uses this
export const http = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  timeout: 15000,
})

// Show the errors every page handles the same way, so pages don't repeat it.
http.interceptors.response.use(
  (res) => res,
  (err) => {
    const status = err.response?.status
    if (!status) {
      ElMessage.error('Cannot connect to the server')
    }
    return Promise.reject(err)
  },
)


export function getStatus(err: unknown): number | undefined {
  return axios.isAxiosError(err) ? err.response?.status : undefined
}

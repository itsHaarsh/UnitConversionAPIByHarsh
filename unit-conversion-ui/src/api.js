import axios from 'axios'

// Harsh: all API calls go through here — one place to change the base URL,
// add auth headers later, or swap to a different HTTP client if needed.
const api = axios.create({ baseURL: '/api' })

export const getCategories = () => api.get('/conversions/categories')
export const convert = (payload) => api.post('/conversions/convert', payload)

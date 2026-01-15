import axios from 'axios'

const api = axios.create(
    {
        baseURL : 'http://localhost:5124/api'
    }
)

export default {
    getSessions: () => api.get('/chat/sessions'),
    startSession: (payload) => api.post('/chat/sessions', payload),
    getSessionMessages : (chatId) => api.get(`/chat/sessions/${chatId}/messages`),
    sendMessage : (sessionId,payload) => api.post(`/chat/sessions/${sessionId}/messages`,payload),
    deleteSession : (id) => api.delete(`/chat/sessions/${id}`),
    renameSession : (id,payload) => api.put(`/chat/sessions/${id}`,payload),
}
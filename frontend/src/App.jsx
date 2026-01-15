import { useEffect, useState } from 'react'
import './App.css'
import Header from './components/Header'
import Sidebar from './components/Sidebar'
import ChatWindow from './components/ChatWindow'
import chatApi from './chatApi'

function App() {
  const [sessions, setSessions] = useState([]);
  const [activeSessionId, setActiveSessionId] = useState(null);
  const [messages, setMessages] = useState([]);
  const [isSidebarOpen, setIsSidebarOpen] = useState(false);

  useEffect(() => {
    fetchSessions();
  }, []);

  async function fetchSessions() {
    try {
      const res = await chatApi.getSessions();
      console.log("Data returned from backend upon refresh:", res.data);
      setSessions(res.data || []);

      if (res.data.length && !activeSessionId) {
        setActiveSessionId(res.data[0].Id);
      }
    } catch (error) {
      console.error(error);
    }
  }


  useEffect(() => {
    if (activeSessionId) loadSession(activeSessionId);
  }, [activeSessionId]);

  async function loadSession(Id) {
    try {
      const res = await chatApi.getSessionMessages(Id);
      setMessages(res.data || []);
    } catch (error) {
      console.error(error);
    }
  }

  async function handleSendMessage(Text) {
    if (!activeSessionId) return;
    try {
      await chatApi.sendMessage(activeSessionId, { Text });
      await loadSession(activeSessionId);
    } catch (error) {
      console.error("Server Error Details:", error.response?.data);
    }
  }

  async function handleNewChat() {
    try {
      const res = await chatApi.startSession({ Title: 'New Chat' });
      const newSession = res.data;
      setSessions((prevSessions) => [newSession, ...prevSessions]);
      setActiveSessionId(newSession.Id);
    } catch (error) {
      console.error(error);
    }
  }

  async function handleDeleteSession(Id) {
    try {
      await chatApi.deleteSession(Id);
      const updated = sessions.filter((s) => s.Id !== Id);
      setSessions(updated);
      if (activeSessionId === Id) {
        setActiveSessionId(updated.length ? updated[0]?.Id : null);
      }
    } catch (error) {
      console.error(error);
    }
  }

  async function handleRenameSession(Id, Title) {
    try {
      await chatApi.renameSession(Id, { Title });
      setSessions(sessions.map((s) => (s.Id === Id ? { ...s, Title } : s)));
    } catch (error) {
      console.error(error);
    }
  }

  return (
    <div className="flex h-screen bg-slate-900 text-white">
      <Sidebar
        sessions={sessions}
        activeId={activeSessionId}
        onNewChat={handleNewChat}
        onSelect={setActiveSessionId}
        onDelete={handleDeleteSession}
        onRename={handleRenameSession}
        isOpen={isSidebarOpen}
        onClose={() => setIsSidebarOpen(false)}
      />

      {/* Main area */}
      <div className="flex-1 flex flex-col">
        <Header onMenuClick={() => setIsSidebarOpen(!isSidebarOpen)}
        className="relative z-40 bg-slate-800" />

        <main className="flex-1 overflow-hidden">
          {activeSessionId ? (
            <ChatWindow messages={messages} onSend={handleSendMessage} activeSessionId={activeSessionId} />
          ) : (
            <div className="flex items-center justify-center h-full text-slate-400">
              No chat selected — start a new one from sidebar.
            </div>
          )}
        </main>
      </div>
    </div>
  );
}

export default App;

import React, { useEffect, useState, useRef } from 'react'
import Message from './Message'

const ChatWindow = ({ messages, onSend , activeSessionId }) => {
  const [input, setInput] = useState('');
  const [localMessages, setLocalMessages] = useState([]);
  const [loading, setLoading] = useState(false);
  const bottomRef = useRef(null);

  const handleSend = async () => {

    const newMessage = { Id: Date.now(), Sender: 'user', Text: input };

    // 1️⃣ Show the user message instantly
    setLocalMessages((prev) => [...prev, newMessage]);

    if (input.trim()) {
      onSend(input);
      setInput('');
    }
    setLoading(true);
  };

  useEffect(() => {
    // 🧠 If backend sends both user + bot message, we’ll replace local copy
    setLocalMessages((prev) => {
      // Filter out duplicates by ID or by same text + sender
      const unique = prev.filter(
        (m) =>
          !messages.some(
            (pm) =>
              pm.Id === m.Id ||
              (pm.Sender === m.Sender && pm.Text === m.Text)
          )
      );
      return [...messages, ...unique];
    });
    if (messages.some((m) => m.Sender === "bot")) {
      setLoading(false);
    }
  }, [messages]);

  // Auto-scroll


  useEffect(() => {
    bottomRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [localMessages, loading]);

  useEffect(() => {
  // Whenever the user switches to a new chat, clear the local messages
  setLocalMessages([]);
  setLoading(false);
}, [activeSessionId]);


  return (
    <div className="flex flex-col h-[calc(100vh-4rem)] bg-slate-900 text-white">
      {/* Messages area */}
      <div className="flex-1 overflow-y-auto p-4 space-y-2">
        {localMessages.map((m) => (
          <Message key={m.Id} sender={m.Sender} Text={m.Text} />
        ))}

        {/* Show loading indicator */}
        {loading && <div className="flex items-center space-x-2">
          <img
            src="https://i.gifer.com/ZZ5H.gif"  // you can replace with any GIF URL
            alt="loading"
            className="w-8 h-8"
          />
          <span className="text-gray-400 italic">Bot is typing...</span>
        </div>}

        <div ref={bottomRef}></div>
      </div>

      {/* Input area */}
      <div className="flex items-center p-4 border-t border-slate-700 bg-slate-800">
        <input
          type="text"
          value={input}
          onChange={(e) => setInput(e.target.value)}
          placeholder="Type a message..."
          className="flex-1 bg-slate-700 text-white rounded-md p-3 outline-none"
          onKeyDown={(e) => e.key === 'Enter' && handleSend()}
        />
        <button
          onClick={handleSend}
          className="ml-3 bg-blue-500 hover:bg-blue-600 text-white px-5 py-2 rounded-lg transition"
        >
          Send
        </button>
      </div>
    </div>
  );
};

export default ChatWindow;

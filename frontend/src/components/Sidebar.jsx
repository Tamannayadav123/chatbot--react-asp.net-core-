import React, { useState } from 'react';
import { FaPencilAlt } from "react-icons/fa";
import { MdDelete } from "react-icons/md";
import { RxCross1 } from "react-icons/rx";

const Sidebar = ({ sessions = [], activeId, onNewChat, onSelect, onDelete, onRename, isOpen, onClose }) => {
  const [editing, setEditing] = useState(null);
  const [Title, setTitle] = useState('');

  const startRename = (s) => {
    setEditing(s.Id);
    setTitle(s.Title || 'New Chat');
  }

  const submitRename = (Id) => {
    onRename(Id, Title);
    setEditing(null);
  }

  return (
    <>
      {/* Overlay */}
      {isOpen && (
        <div className='fixed inset-0 bg-black/50 z-20' onClick={onClose}></div>
      )}

      {/* Sidebar */}
      <aside
        className={`fixed z-30 w-64 h-screen bg-slate-800 flex flex-col transition-transform duration-300 transform
        ${isOpen ? "translate-x-0" : "-translate-x-full"} border-r border-slate-700`}
      >

        {/* Header */}
        <div className='flex items-center justify-between p-4 border-b border-slate-700'>
          <h2 className='text-lg font-semibold'>Chats</h2>
          <button type='button' className='p-1 hover:bg-slate-700 rounded' onClick={onClose}><RxCross1 /></button>
        </div>

        {/* New Chat Button */}
        <button
          onClick={onNewChat}
          className='mb-4 py-2 px-3 rounded-md bg-[var(--accent)] hover:opacity-90 w-full'
        >
          + New Chat
        </button>

        {/* Session List */}
        <div className='flex-1 overflow-auto scrollbar-hidden'>
          {sessions.length === 0 && <div className='text-slate-400 p-2'>No chats yet</div>}
          <ul className='space-y-2'>
            {sessions.map((s) => (
              <li key={s.Id} className={`p-2 rounded-md ${activeId === s.Id ? 'bg-slate-700' : 'hover:bg-slate-800'}`}>
                <div className='flex justify-between items-center'>
                  <div onClick={() => onSelect(s.Id)} className='flex-1 cursor-pointer'>
                    {editing === s.Id ? (
                      <input
                        value={Title}
                        onChange={e => setTitle(e.target.value)}
                        onBlur={() => submitRename(s.Id)}
                        onKeyDown={e => e.key === 'Enter' && submitRename(s.Id)}
                        className='bg-transparent border-b border-slate-600 w-full'
                      />
                    ) : (
                      <span>{s.Title || 'Untitled'}</span>
                    )}
                  </div>
                  <div className='flex gap-2'>
                    <button type="button" onClick={() => startRename(s)}><FaPencilAlt /></button>
                    <button type="button" onClick={() => onDelete(s.Id)}><MdDelete /></button>
                  </div>
                </div>
              </li>
            ))}
          </ul>
        </div>
      </aside>
    </>
  )
}

export default Sidebar;


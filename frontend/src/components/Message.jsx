import React from 'react'

const Message = ({sender,Text}) => {
  const isUser = sender === 'user'
  return (
    <div className={`flex ${isUser ? 'justify-end' : 'justify-start'}`}>
      <div className={`max-w-[75%] px-4 py-2 rounded-2xl ${isUser ? 'bg-violet-600 text-white' : 'bg-slate-700 text-gray-100'} `}>
        {Text}
      </div>
    </div>
  )
}

export default Message
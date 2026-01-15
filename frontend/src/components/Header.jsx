import React from 'react'
import { FaBars } from "react-icons/fa";

const Header = ({onMenuClick}) => {
  return (
    <header className='h-16 flex items-center justify-between px-6 border-b border-slate-900'>
      <div className='flex items-center gap-3'>
        <button className=' p-2 rounded hover:bg-slate-800'
              onClick={onMenuClick}>
          <FaBars className='w-6 h-6 text-white cursor pointer'/>
        </button>
        <div className='flex items-center gap-3'>
            <div className='w-10 h-10 rounded-lg bg-gradient-to-br from-violet-600 to-sky-500 flex items-center justify-center font-bold '>AI</div>
            <h1 className='text-lg font-semibold'>MyChatBot</h1>
        </div>
      </div>
    </header>
    
    
  )
}

export default Header
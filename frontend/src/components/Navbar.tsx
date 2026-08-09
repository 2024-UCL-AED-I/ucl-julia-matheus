import { NavLink } from 'react-router-dom'

type NavItemProps = { to: string; emoji: string; label: string }

function NavItem({ to, emoji, label }: NavItemProps) {
  return (
    <NavLink
      to={to}
      className={({ isActive }) =>
        `flex flex-col items-center gap-0.5 px-5 py-1 transition-colors
         ${isActive ? 'text-spider-red' : 'text-gray-500'}`
      }
    >
      <span className="text-2xl">{emoji}</span>
      <span className="text-[10px] font-medium tracking-wide">{label}</span>
    </NavLink>
  )
}

export default function Navbar() {
  return (
    <nav className="fixed bottom-0 left-0 right-0 z-50
                    bg-spider-dark/90 backdrop-blur-md
                    border-t border-spider-line pb-safe">
      <div className="flex items-center justify-around py-1">
        <NavItem to="/"         emoji="🏠" label="Início" />
        <NavItem to="/favoritos" emoji="❤️" label="Favoritos" />
        <NavItem to="/vilao/novo" emoji="➕" label="Novo" />
      </div>
    </nav>
  )
}

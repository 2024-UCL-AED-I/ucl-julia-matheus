import { NavLink } from 'react-router-dom'

type NavItemProps = { to: string; emoji: string; label: string; end?: boolean }

function NavItem({ to, emoji, label, end }: NavItemProps) {
  return (
    <NavLink
      to={to}
      end={end}
      className={({ isActive }) =>
        `flex flex-col items-center gap-0.5 px-4 py-1 transition-colors
         ${isActive ? 'text-atlas-teal' : 'text-gray-500'}`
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
                    bg-atlas-bg/90 backdrop-blur-md
                    border-t border-atlas-line pb-safe">
      <div className="flex items-center justify-around py-1">
        <NavItem to="/"          emoji="🧭" label="Atlas" end />
        <NavItem to="/favoritos" emoji="❤️" label="Favoritos" />
        <NavItem to="/colecoes"  emoji="📚" label="Coleções" />
        <NavItem to="/doenca/novo" emoji="➕" label="Nova" />
      </div>
    </nav>
  )
}

import Link from 'next/link';

export default function Navbar() {
  return (
    <nav style={{ display: 'flex', gap: 12, padding: 12, borderBottom: '1px solid #e5e7eb' }}>
      <strong style={{ marginRight: 12 }}>SGC_ESCONT</strong>
      <Link href="/">Inicio</Link>
      <Link href="/about">Acerca de</Link>
      <Link href="/contact">Contacto</Link>
      <Link href="/dashboard">Dashboard</Link>
      {/*<a href="/mvc/home/index" style={{ marginLeft: 'auto' }}>MVC (C#)</a>*/}
    </nav>
  );
}

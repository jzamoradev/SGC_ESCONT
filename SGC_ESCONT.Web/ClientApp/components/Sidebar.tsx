import Link from 'next/link';
import styles from '../styles/Sidebar.module.css';

export default function Sidebar() {
  return (
    <aside className={styles.sidebar}>
      <div className={styles.title}>Menú</div>
      <ul className={styles.list}>
        <li><Link href="/">Inicio</Link></li>
        <li><Link href="/about">Acerca de</Link></li>
        <li><Link href="/contact">Contacto</Link></li>
        <li><Link href="/dashboard">Dashboard</Link></li>
      </ul>
    </aside>
  );
}

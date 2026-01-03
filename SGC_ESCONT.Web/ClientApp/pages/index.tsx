import { useEffect, useState } from 'react';
import Layout from '../components/Layout';
import Card from '../components/Card';
import styles from '../styles/Home.module.css';

type User = {
  id: number;
  name: string;
  email: string;
};

type Product = {
  id: number;
  name: string;
  price: number;
};

export default function HomePage() {
  const [users, setUsers] = useState<User[]>([]);
  const [products, setProducts] = useState<Product[]>([]);

  useEffect(() => {
    const load = async () => {
      const [usersRes, productsRes] = await Promise.all([
        fetch('/api/user'),
        fetch('/api/product')
      ]);

      setUsers(await usersRes.json());
      setProducts(await productsRes.json());
    };

    load().catch(() => {
      setUsers([]);
      setProducts([]);
    });
  }, []);

  return (
    <Layout>
      <div className={styles.container}>
        <h1 className={styles.title}>SGC_ESCONT</h1>
        <p className={styles.subtitle}>
          Interfaz Next.js + TypeScript consumiendo endpoints C# para depuración.
        </p>

        <div className={styles.grid}>
          <Card title="Usuarios" description="GET /api/user">
            <pre className={styles.pre}>{JSON.stringify(users, null, 2)}</pre>
          </Card>

          <Card title="Productos" description="GET /api/product">
            <pre className={styles.pre}>{JSON.stringify(products, null, 2)}</pre>
          </Card>
        </div>
      </div>
    </Layout>
  );
}

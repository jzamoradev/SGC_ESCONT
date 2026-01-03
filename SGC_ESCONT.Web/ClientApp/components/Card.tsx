import { ReactNode } from 'react';

type Props = {
  title: string;
  description?: string;
  children?: ReactNode;
};

export default function Card({ title, description, children }: Props) {
  return (
    <div style={{ border: '1px solid #e5e7eb', borderRadius: 8, padding: 16 }}>
      <h3 style={{ margin: 0 }}>{title}</h3>
      {description ? <p style={{ marginTop: 6, color: '#6b7280' }}>{description}</p> : null}
      {children}
    </div>
  );
}

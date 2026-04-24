import React, { useState, useEffect } from 'react';
import { createRoot } from 'react-dom/client';

function App() {
  const [products, setProducts] = useState([]);
  const API_URL = import.meta.env.VITE_API_URL;
  useEffect(() => {
    
    
    if (!API_URL) {
      console.error("КРИТИЧЕСКАЯ ОШИБКА: Vite не видит переменную VITE_API_URL. Проверь .env файл и перезапусти npm run dev!");
      return;
    }
  
    const fullUrl = `${API_URL}/products`;
    console.log("Запрос уходит на:", fullUrl);
  
    fetch(fullUrl)
      .then(res => res.json())
      .then(data => setProducts(data))
      .catch(err => console.error("Ошибка связи:", err));
  }, []);

  return (
    <div style={{ padding: '40px', fontFamily: 'Arial, sans-serif', backgroundColor: '#f4f4f4', minHeight: '100vh' }}>
      <h1 style={{ color: '#333' }}>Мой .NET Маркетплейс</h1>
      
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(200px, 1fr))', gap: '20px' }}>
        {products.map(product => (
          <div key={product.id} style={{ background: 'white', padding: '20px', borderRadius: '10px', boxShadow: '0 4px 6px rgba(0,0,0,0.1)' }}>
            <h3 style={{ margin: '0 0 10px 0' }}>{product.name}</h3>
            <p style={{ color: '#666' }}>Категория: {product.category}</p>
            <p style={{ fontSize: '20px', fontWeight: 'bold', color: '#007bff' }}>{product.price} ₽</p>
            <button style={{ width: '100%', padding: '10px', backgroundColor: '#28a745', color: 'white', border: 'none', borderRadius: '5px', cursor: 'pointer' }}>
              Купить
            </button>
          </div>
        ))}
      </div>
    </div>
  )
  
}

export default App

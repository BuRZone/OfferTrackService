import React, { useEffect, useState } from 'react';
import { PopularSupplier } from '../types';
import { offersApi } from '../services/api';

const PopularSuppliers: React.FC = () => {
  const [suppliers, setSuppliers] = useState<PopularSupplier[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchPopularSuppliers = async () => {
      try {
        setLoading(true);
        const data = await offersApi.getPopularSuppliers(3);
        setSuppliers(data);
      } catch (err) {
        setError('Ошибка при загрузке популярных поставщиков');
        console.error('Error fetching popular suppliers:', err);
      } finally {
        setLoading(false);
      }
    };

    fetchPopularSuppliers();
  }, []);

  if (loading) {
    return (
      <div className="popular-suppliers">
        <h2>Популярные поставщики</h2>
        <div className="loading">Загрузка...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="popular-suppliers">
        <h2>Популярные поставщики</h2>
        <div className="error">{error}</div>
      </div>
    );
  }

  return (
    <div className="popular-suppliers">
      <h2>Популярные поставщики</h2>
      <div className="suppliers-grid">
        {suppliers.map((supplier, index) => (
          <div key={index} className="supplier-card">
            <h3>{supplier.name}</h3>
            <p>Количество офферов: {supplier.offersCount}</p>
          </div>
        ))}
      </div>
    </div>
  );
};

export default PopularSuppliers; 
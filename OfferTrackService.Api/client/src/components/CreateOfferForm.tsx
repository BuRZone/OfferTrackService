import React, { useState, useEffect } from 'react';
import { CreateOffer } from '../types';
import { offersApi } from '../services/api';

interface Supplier {
  id: number;
  name: string;
}

interface CreateOfferFormProps {
  onOfferCreated?: () => void;
}

const CreateOfferForm: React.FC<CreateOfferFormProps> = ({ onOfferCreated }) => {
  const [formData, setFormData] = useState<CreateOffer>({
    brand: '',
    model: '',
    supplierId: 0
  });
  const [suppliers, setSuppliers] = useState<Supplier[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);

  useEffect(() => {
    // Загружаем список поставщиков для выпадающего списка
    const loadSuppliers = async () => {
      try {
        // Здесь нужно будет добавить API endpoint для получения всех поставщиков
        // Пока используем моковые данные
        const mockSuppliers: Supplier[] = [
          { id: 1, name: 'АвтоВАЗ' },
          { id: 2, name: 'BMW Group' },
          { id: 3, name: 'Mercedes-Benz' },
          { id: 4, name: 'Toyota Motor' },
          { id: 5, name: 'Volkswagen Group' }
        ];
        setSuppliers(mockSuppliers);
      } catch (err) {
        setError('Ошибка при загрузке поставщиков');
      }
    };

    loadSuppliers();
  }, []);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!formData.brand.trim() || !formData.model.trim() || formData.supplierId === 0) {
      setError('Пожалуйста, заполните все поля');
      return;
    }

    setLoading(true);
    setError(null);
    setSuccess(null);

    try {
      await offersApi.createOffer(formData);
      setSuccess('Оффер успешно создан!');
      setFormData({ brand: '', model: '', supplierId: 0 });
      // Вызываем callback для обновления списка офферов
      onOfferCreated?.();
      
      // Автоматически скрываем сообщение об успехе через 3 секунды
      setTimeout(() => {
        setSuccess(null);
      }, 3000);
    } catch (err: any) {
      const errorMessage = err.response?.data?.message || 'Ошибка при создании оффера';
      setError(errorMessage);
      
      // Автоматически скрываем сообщение об ошибке через 5 секунд
      setTimeout(() => {
        setError(null);
      }, 5000);
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: name === 'supplierId' ? parseInt(value) : value
    }));
  };

  return (
    <div className="create-offer-section">
      <h2>Создать новый оффер</h2>
      
      {error && (
        <div className="error-message">
          <span>{error}</span>
          <button 
            onClick={() => setError(null)} 
            className="message-close-button"
            aria-label="Закрыть"
          >
            ×
          </button>
        </div>
      )}
      
      {success && (
        <div className="success-message">
          <span>{success}</span>
          <button 
            onClick={() => setSuccess(null)} 
            className="message-close-button"
            aria-label="Закрыть"
          >
            ×
          </button>
        </div>
      )}

      <form onSubmit={handleSubmit} className="create-offer-form">
        <div className="form-group">
          <label htmlFor="brand">Марка автомобиля:</label>
          <input
            type="text"
            id="brand"
            name="brand"
            value={formData.brand}
            onChange={handleChange}
            placeholder="Например: BMW"
            required
          />
        </div>

        <div className="form-group">
          <label htmlFor="model">Модель автомобиля:</label>
          <input
            type="text"
            id="model"
            name="model"
            value={formData.model}
            onChange={handleChange}
            placeholder="Например: X5"
            required
          />
        </div>

        <div className="form-group">
          <label htmlFor="supplierId">Поставщик:</label>
          <select
            id="supplierId"
            name="supplierId"
            value={formData.supplierId}
            onChange={handleChange}
            required
          >
            <option value={0}>Выберите поставщика</option>
            {suppliers.map(supplier => (
              <option key={supplier.id} value={supplier.id}>
                {supplier.name}
              </option>
            ))}
          </select>
        </div>

        <button 
          type="submit" 
          className="submit-button"
          disabled={loading}
        >
          {loading ? 'Создание...' : 'Создать оффер'}
        </button>
      </form>
    </div>
  );
};

export default CreateOfferForm; 
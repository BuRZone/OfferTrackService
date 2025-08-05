import React, { useEffect, useState } from 'react';
import { Offer, OfferSearchResult } from '../types';
import { offersApi } from '../services/api';

interface OffersListProps {
  searchTerm?: string;
}

const OffersList: React.FC<OffersListProps> = ({ searchTerm }) => {
  const [offers, setOffers] = useState<Offer[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [pageNumber, setPageNumber] = useState(1);
  const [pageSize] = useState(10);
  const [totalPages, setTotalPages] = useState(0);
  const [hasPreviousPage, setHasPreviousPage] = useState(false);
  const [hasNextPage, setHasNextPage] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchOffers = async () => {
      try {
        setLoading(true);
        const data: OfferSearchResult = await offersApi.getOffers(searchTerm, pageNumber, pageSize);
        setOffers(data.offers);
        setTotalCount(data.totalCount);
        setTotalPages(data.totalPages);
        setHasPreviousPage(data.hasPreviousPage);
        setHasNextPage(data.hasNextPage);
      } catch (err) {
        setError('Ошибка при загрузке офферов');
        console.error('Error fetching offers:', err);
      } finally {
        setLoading(false);
      }
    };

    fetchOffers();
  }, [searchTerm, pageNumber, pageSize]);

  // Сбрасываем номер страницы при изменении поискового запроса
  useEffect(() => {
    setPageNumber(1);
  }, [searchTerm]);

  if (loading) {
    return (
      <div className="offers-section">
        <h2>Список офферов</h2>
        <div className="loading">Загрузка...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="offers-section">
        <h2>Список офферов</h2>
        <div className="error">{error}</div>
      </div>
    );
  }

  return (
    <div className="offers-section">
      <h2>Список офферов</h2>
      <div className="offers-info">
        <p>Всего записей: {totalCount}</p>
      </div>
      <div className="offers-grid">
        {offers.map((offer) => (
          <div key={offer.id} className="offer-card">
            <h3>{offer.brand} {offer.model}</h3>
            <p><strong>Поставщик:</strong> {offer.supplierName}</p>
            <p><strong>Дата регистрации:</strong> {new Date(offer.registrationDate).toLocaleDateString('ru-RU')}</p>
          </div>
        ))}
      </div>
      {offers.length === 0 && (
        <div className="no-offers">
          <p>Офферы не найдены</p>
        </div>
      )}
      
      {totalPages > 1 && (
        <div className="pagination">
          <button 
            onClick={() => setPageNumber(prev => Math.max(1, prev - 1))}
            disabled={!hasPreviousPage}
            className="pagination-button"
          >
            Предыдущая
          </button>
          <span className="pagination-info">
            Страница {pageNumber} из {totalPages}
          </span>
          <button 
            onClick={() => setPageNumber(prev => Math.min(totalPages, prev + 1))}
            disabled={!hasNextPage}
            className="pagination-button"
          >
            Следующая
          </button>
        </div>
      )}
    </div>
  );
};

export default OffersList; 
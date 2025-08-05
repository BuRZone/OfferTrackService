import React, { useState } from 'react';

interface SearchBarProps {
  onSearch: (searchTerm: string) => void;
}

const SearchBar: React.FC<SearchBarProps> = ({ onSearch }) => {
  const [searchTerm, setSearchTerm] = useState('');

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSearch(searchTerm);
  };

  const handleClear = () => {
    setSearchTerm('');
    onSearch('');
  };

  return (
    <div className="search-section">
      <h2>Поиск офферов</h2>
      <form onSubmit={handleSubmit} className="search-form">
        <input
          type="text"
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          placeholder="Поиск по марке, модели или поставщику..."
          className="search-input"
        />
        <button type="submit" className="search-button">
          Найти
        </button>
        <button type="button" onClick={handleClear} className="clear-button">
          Очистить
        </button>
      </form>
    </div>
  );
};

export default SearchBar; 
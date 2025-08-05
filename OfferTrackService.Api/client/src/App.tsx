import React, { useState } from 'react';
import './App.css';
import PopularSuppliers from './components/PopularSuppliers';
import SearchBar from './components/SearchBar';
import OffersList from './components/OffersList';
import CreateOfferForm from './components/CreateOfferForm';

function App() {
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [refreshKey, setRefreshKey] = useState<number>(0);

  const handleSearch = (term: string) => {
    setSearchTerm(term);
  };

  const handleOfferCreated = () => {
    // Принудительно обновляем список офферов
    setRefreshKey(prev => prev + 1);
  };

  return (
    <div className="App">
      <header className="App-header">
        <h1>Система отслеживания офферов</h1>
      </header>
      <main className="App-main">
        <PopularSuppliers />
        <CreateOfferForm onOfferCreated={handleOfferCreated} />
        <SearchBar onSearch={handleSearch} />
        <OffersList key={refreshKey} searchTerm={searchTerm} />
      </main>
    </div>
  );
}

export default App;

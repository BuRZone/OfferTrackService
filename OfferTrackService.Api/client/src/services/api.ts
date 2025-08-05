import axios from 'axios';
import { Offer, CreateOffer, OfferSearchResult, PopularSupplier } from '../types';

const api = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

export const offersApi = {
  getOffers: async (
    searchTerm?: string, 
    pageNumber: number = 1, 
    pageSize: number = 10,
    sortBy?: string,
    sortOrder?: string
  ): Promise<OfferSearchResult> => {
    const params: any = { pageNumber, pageSize };
    if (searchTerm) params.searchTerm = searchTerm;
    if (sortBy) params.sortBy = sortBy;
    if (sortOrder) params.sortOrder = sortOrder;
    
    const response = await api.get<OfferSearchResult>('/offers', { params });
    return response.data;
  },

  createOffer: async (offer: CreateOffer): Promise<Offer> => {
    const response = await api.post<Offer>('/offers', offer);
    return response.data;
  },

  getPopularSuppliers: async (count: number = 3): Promise<PopularSupplier[]> => {
    const response = await api.get<PopularSupplier[]>('/offers/popular-suppliers', { params: { count } });
    return response.data;
  },
}; 
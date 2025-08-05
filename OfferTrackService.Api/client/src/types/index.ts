export interface Offer {
  id: number;
  brand: string;
  model: string;
  supplierName: string;
  registrationDate: string;
}

export interface CreateOffer {
  brand: string;
  model: string;
  supplierId: number;
}

export interface OfferSearchResult {
  offers: Offer[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface PopularSupplier {
  name: string;
  offersCount: number;
} 
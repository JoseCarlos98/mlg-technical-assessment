import { PaginationQuery } from '../../../shared/interfaces/general-interfaces';

export interface ProductStore {
  storeId: number;
  branchName: string;
  assignedAt: string;
}

export interface Product {
  id: number;
  code: string;
  description: string;
  price: number;
  imageUrl: string;
  stock: number;
  stores: ProductStore[];
}

export interface ProductRequest {
  code: string;
  description: string;
  price: number;
  image: File | null;
  stock: number;
  storeIds: number[];
}

export interface ProductQuery extends PaginationQuery {
  storeId?: number;
  inStock?: boolean;
}

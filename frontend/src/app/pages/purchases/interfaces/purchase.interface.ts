export interface PurchaseItemRequest {
  productId: number;
  quantity: number;
}

export interface PurchaseRequest {
  items: PurchaseItemRequest[];
}

export interface Purchase {
  id: number;
  productId: number;
  code: string;
  description: string;
  quantity: number;
  purchasedAt: string;
}
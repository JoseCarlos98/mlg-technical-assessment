import { computed, Injectable, signal } from '@angular/core';
import { CartItem } from '../interfaces/cart.interface';
import { Product } from '../../products/interfaces/product.interface';

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly cartItems = signal<CartItem[]>([]);

  readonly items = this.cartItems.asReadonly();

  readonly totalItems = computed(() =>
    this.cartItems().reduce((total, item) => total + item.quantity, 0)
  );

  readonly total = computed(() =>
    this.cartItems().reduce((total, item) => total + item.product.price * item.quantity, 0)
  );

  add(product: Product): boolean {
    const existing = this.cartItems().find(item => item.product.id === product.id);
    const quantity = (existing?.quantity ?? 0) + 1;

    if (quantity > product.stock) return false;

    this.cartItems.update(items =>
      existing
        ? items.map(item => item.product.id === product.id ? { product, quantity } : item)
        : [...items, { product, quantity }]
    );

    return true;
  }

  updateQuantity(productId: number, quantity: number): boolean {
    const existing = this.cartItems().find(item => item.product.id === productId);

    if (!existing || !Number.isInteger(quantity) || quantity < 1 || quantity > existing.product.stock) return false;

    this.cartItems.update(items =>
      items.map(item => item.product.id === productId ? { ...item, quantity } : item)
    );

    return true;
  }

  remove(productId: number) {
    this.cartItems.update(items => items.filter(item => item.product.id !== productId));
  }

  clear() { this.cartItems.set([]); }
}
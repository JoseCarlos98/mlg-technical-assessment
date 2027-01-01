import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CurrencyPipe } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { EMPTY, catchError, finalize } from 'rxjs';
import { CartService } from './services/cart.service';
import { AuthService } from '../../auth/services/auth.service';
import { PurchasesService } from '../purchases/services/purchases.service';
import { NotificationService } from '../../shared/services/notification.service';
import { ModuleHeader } from '../../shared/ui/module-header/module-header';

@Component({
  selector: 'app-cart',
  imports: [
    CurrencyPipe,
    RouterLink,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    ModuleHeader
  ],
  templateUrl: './cart.html',
  styleUrl: './cart.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class Cart {
  private readonly cartService = inject(CartService);
  private readonly authService = inject(AuthService);
  private readonly purchasesService = inject(PurchasesService);
  private readonly notificationService = inject(NotificationService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly items = this.cartService.items;
  readonly totalItems = this.cartService.totalItems;
  readonly total = this.cartService.total;
  readonly isLoggedIn = this.authService.isLoggedIn;
  readonly loading = signal(false);

  updateQuantity(productId: number, quantity: number) {
    if (!this.cartService.updateQuantity(productId, quantity)) {
      this.notificationService.warning('La cantidad supera las existencias disponibles.');
    }
  }

  remove(productId: number) { this.cartService.remove(productId); }

  checkout() {
    if (this.loading() || !this.items().length) return;

    if (!this.isLoggedIn()) {
      this.router.navigate(['/login'], {
        queryParams: { returnUrl: '/carrito' }
      });

      return;
    }

    this.loading.set(true);

    const request = {
      items: this.items().map(item => ({
        productId: item.product.id,
        quantity: item.quantity
      }))
    };

    this.purchasesService.create(request).pipe(
      takeUntilDestroyed(this.destroyRef),
      catchError(() => EMPTY),
      finalize(() => this.loading.set(false))
    ).subscribe(response => {
      if (!response.success) return;

      this.cartService.clear();
      this.router.navigateByUrl('/mis-compras');
    });
  }
}
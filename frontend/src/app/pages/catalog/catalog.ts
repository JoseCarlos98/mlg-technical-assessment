import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import {
  EMPTY,
  catchError,
  debounceTime,
  distinctUntilChanged,
  finalize,
  map,
  switchMap,
} from 'rxjs';
import { Product, ProductQuery } from '../products/interfaces/product.interface';
import { ProductsService } from '../products/services/products.service';
import { Store } from '../stores/interfaces/store.interface';
import { StoresService } from '../stores/services/stores.service';
import { CartService } from '../cart/services/cart.service';
import { Pagination } from '../../shared/interfaces/general-interfaces';
import { NotificationService } from '../../shared/services/notification.service';
import { ModuleHeader } from '../../shared/ui/module-header/module-header';

@Component({
  selector: 'app-catalog',
  imports: [
    CurrencyPipe,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatPaginatorModule,
    MatProgressSpinnerModule,
    ModuleHeader,
  ],
  templateUrl: './catalog.html',
  styleUrl: './catalog.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Catalog {
  private readonly productsService = inject(ProductsService);
  private readonly storesService = inject(StoresService);
  private readonly cartService = inject(CartService);
  private readonly notificationService = inject(NotificationService);

  private readonly query = signal<ProductQuery>({
    page: 1,
    limit: 12,
  });

  readonly data = signal<Product[]>([]);
  readonly stores = signal<Store[]>([]);
  readonly pagination = signal<Pagination | null>(null);
  readonly loading = signal(true);
  readonly failedImages = signal<number[]>([]);

  readonly filters = new FormGroup({
    search: new FormControl('', { nonNullable: true }),
    storeId: new FormControl<number | null>(null),
    inStock: new FormControl<boolean | null>(null),
  });

  constructor() {
    this.storesService
      .getOptions()
      .pipe(
        catchError(() => EMPTY),
        takeUntilDestroyed(),
      )
      .subscribe((stores) => this.stores.set(stores));

    toObservable(this.query)
      .pipe(
        switchMap((query) => {
          this.loading.set(true);

          return this.productsService.getPaginated(query).pipe(
            catchError(() => {
              this.data.set([]);
              this.pagination.set(null);

              return EMPTY;
            }),
            finalize(() => this.loading.set(false)),
          );
        }),
        takeUntilDestroyed(),
      )
      .subscribe((response) => {
        this.data.set(
          response.data.map((product) => ({
            ...product,
            imageUrl: this.productsService.getImageUrl(product.imageUrl),
          })),
        );
        this.pagination.set(response.pagination);
      })

    this.filters.valueChanges
      .pipe(
        debounceTime(500),
        map(() => this.filters.getRawValue()),
        map((filters) => ({ ...filters, search: filters.search.trim() })),
        distinctUntilChanged(
          (a, b) => a.search === b.search && a.storeId === b.storeId && a.inStock === b.inStock,
        ),
        takeUntilDestroyed(),
      )
      .subscribe((filters) => {
        this.query.update((query) => ({
          ...query,
          page: 1,
          search: filters.search,
          storeId: filters.storeId ?? undefined,
          inStock: filters.inStock ?? undefined,
        }));
      });
  }

  onPageChange(event: PageEvent) {
    this.query.update((query) => ({
      ...query,
      page: query.limit !== event.pageSize ? 1 : event.pageIndex + 1,
      limit: event.pageSize,
    }));
  }

  onImageError(id: number) {
    this.failedImages.update((images) => [...images, id]);
  }

  addToCart(product: Product) {
    if (!this.cartService.add(product)) {
      this.notificationService.warning('No hay existencias suficientes.');
      return;
    }

    this.notificationService.success('Artículo agregado al carrito.');
  }
}

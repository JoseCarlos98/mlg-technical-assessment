import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatDialog } from '@angular/material/dialog';
import {
  EMPTY,
  catchError,
  debounceTime,
  distinctUntilChanged,
  filter,
  finalize,
  map,
  switchMap,
} from 'rxjs';
import { ProductsService } from './services/products.service';
import { Product, ProductQuery } from './interfaces/product.interface';
import { ProductModal } from './modals/product-modal/product-modal';
import { StoresService } from '../stores/services/stores.service';
import { Store } from '../stores/interfaces/store.interface';
import { Pagination, PaginationQuery } from '../../shared/interfaces/general-interfaces';
import { DataTable } from '../../shared/ui/data-table/data-table';
import {
  ColumnsConfig,
  DataTableAction,
  DataTableActionEvent,
} from '../../shared/ui/data-table/interfaces/table-interfaces';
import { ModuleHeader } from '../../shared/ui/module-header/module-header';
import { ConfirmModal, ConfirmModalData } from '../../shared/ui/confirm-modal/confirm-modal';

@Component({
  selector: 'app-products',
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    MatSelectModule,
    DataTable,
    ModuleHeader,
  ],
  templateUrl: './products.html',
  styleUrl: './products.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Products {
  private readonly productsService = inject(ProductsService);
  private readonly storesService = inject(StoresService);
  private readonly dialog = inject(MatDialog);
  private readonly destroyRef = inject(DestroyRef);

  private readonly currencyFormatter = new Intl.NumberFormat('es-MX', {
    style: 'currency',
    currency: 'MXN',
  });

  private readonly query = signal<ProductQuery>({
    page: 1,
    limit: 20,
  });

  readonly data = signal<Product[]>([]);
  readonly stores = signal<Store[]>([]);
  readonly pagination = signal<Pagination | null>(null);
  readonly loading = signal(true);
  readonly deleting = signal(false);

  readonly filters = new FormGroup({
    search: new FormControl('', { nonNullable: true }),
    storeId: new FormControl<number | null>(null),
    inStock: new FormControl<boolean | null>(null),
  });

  readonly columns: ColumnsConfig<Product>[] = [
    { key: 'code', label: 'Código' },
    { key: 'description', label: 'Descripción' },
    {
      key: 'price',
      label: 'Precio',
      align: 'right',
      format: (row) => this.currencyFormatter.format(row.price),
    },
    { key: 'stock', label: 'Existencias', align: 'center' },
    {
      key: 'stores',
      label: 'Tiendas',
      format: (row) => row.stores.map((store) => store.branchName).join(', ') || '—',
    },
  ];

  readonly actions: DataTableAction[] = [
    { type: 'edit', icon: 'edit', label: 'Editar' },
    { type: 'delete', icon: 'delete', label: 'Eliminar' },
  ];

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
        this.data.set(response.data);
        this.pagination.set(response.pagination);
      });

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

  onPageChange(event: PaginationQuery) {
    this.query.update((query) => ({
      ...query,
      page: query.limit !== event.limit ? 1 : event.page,
      limit: event.limit,
    }));
  }

  openCreateModal() {
    this.openProductModal(null);
  }

  onTableAction(event: DataTableActionEvent<Product>) {
    switch (event.type) {
      case 'edit':
        this.openProductModal(event.row);
        break;
      case 'delete':
        this.confirmDelete(event.row);
        break;
    }
  }

  private openProductModal(product: Product | null) {
    this.dialog
      .open<ProductModal, Product | null, boolean>(ProductModal, {
        width: '960px',
        maxWidth: 'calc(100vw - 32px)',
        data: product,
      })
      .afterClosed()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((saved) => {
        if (saved) this.query.update((query) => ({ ...query }));
      });
  }

  private confirmDelete(product: Product) {
    if (this.deleting()) return;

    this.dialog
      .open<ConfirmModal, ConfirmModalData, boolean>(ConfirmModal, {
        width: '420px',
        maxWidth: 'calc(100vw - 32px)',
        data: {
          title: 'Eliminar artículo',
          message: `¿Estás seguro de que deseas eliminar ${product.code}?`,
          confirmLabel: 'Eliminar',
        },
      })
      .afterClosed()
      .pipe(
        filter((confirmed) => confirmed === true),
        switchMap(() => {
          this.deleting.set(true);

          return this.productsService.delete(product.id).pipe(
            catchError(() => EMPTY),
            finalize(() => this.deleting.set(false)),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((response) => {
        if (!response.success) return;

        this.query.update((query) => ({
          ...query,
          page:
            this.data().length === 1 && this.data()[0]?.id === product.id
              ? Math.max(1, query.page - 1)
              : query.page,
        }));
      });
  }
}

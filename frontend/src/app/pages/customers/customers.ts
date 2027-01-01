import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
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
import { CustomersService } from './services/customers.service';
import { Customer } from './interfaces/customer.interface';
import { CustomerModal, CustomerModalData } from './modals/customer-modal/customer-modal';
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
  selector: 'app-customers',
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    DataTable,
    ModuleHeader,
  ],
  templateUrl: './customers.html',
  styleUrl: './customers.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Customers {
  private readonly customersService = inject(CustomersService);
  private readonly dialog = inject(MatDialog);
  private readonly destroyRef = inject(DestroyRef);

  private readonly query = signal<PaginationQuery>({
    page: 1,
    limit: 20,
  });

  readonly data = signal<Customer[]>([]);
  readonly pagination = signal<Pagination | null>(null);
  readonly loading = signal(true);
  readonly deleting = signal(false);
  readonly searchControl = new FormControl('', { nonNullable: true });

  readonly columns: ColumnsConfig<Customer>[] = [
    { key: 'firstName', label: 'Nombre' },
    { key: 'lastName', label: 'Apellido' },
    { key: 'email', label: 'Correo electrónico' },
    { key: 'address', label: 'Dirección' },
  ];

readonly actions: DataTableAction<Customer>[] = [
  { type: 'edit', icon: 'edit', label: 'Editar' },
  {
    type: 'delete',
    icon: 'delete',
    label: 'Eliminar',
    visible: customer => !customer.isAdmin
  }
];

  constructor() {
    toObservable(this.query)
      .pipe(
        switchMap((query) => {
          this.loading.set(true);

          return this.customersService.getPaginated(query).pipe(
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

    this.searchControl.valueChanges
      .pipe(
        map((value) => value.trim()),
        debounceTime(500),
        distinctUntilChanged(),
        takeUntilDestroyed(),
      )
      .subscribe((search) => {
        this.query.update((query) => ({ ...query, page: 1, search }));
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
    this.openCustomerModal(null);
  }

  onTableAction(event: DataTableActionEvent<Customer>) {
    switch (event.type) {
      case 'edit':
        this.openCustomerModal(event.row);
        break;
      case 'delete':
        this.confirmDelete(event.row);
        break;
    }
  }

  private openCustomerModal(customer: Customer | null) {
    this.dialog
      .open<CustomerModal, CustomerModalData, boolean>(CustomerModal, {
        width: '600px',
        maxWidth: 'calc(100vw - 32px)',
        data: { customer },
      })
      .afterClosed()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((saved) => {
        if (saved) this.query.update((query) => ({ ...query }));
      });
  }

  private confirmDelete(customer: Customer) {
    if (this.deleting()) return;

    this.dialog
      .open<ConfirmModal, ConfirmModalData, boolean>(ConfirmModal, {
        width: '420px',
        maxWidth: 'calc(100vw - 32px)',
        data: {
          title: 'Eliminar cliente',
          message: `¿Estás seguro de que deseas eliminar a ${customer.firstName} ${customer.lastName}?`,
          confirmLabel: 'Eliminar',
        },
      })
      .afterClosed()
      .pipe(
        filter((confirmed) => confirmed === true),
        switchMap(() => {
          this.deleting.set(true);

          return this.customersService.delete(customer.id).pipe(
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
            this.data().length === 1 && this.data()[0]?.id === customer.id
              ? Math.max(1, query.page - 1)
              : query.page,
        }));
      });
  }
}

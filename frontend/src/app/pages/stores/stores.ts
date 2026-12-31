import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog } from '@angular/material/dialog';
import { EMPTY, catchError, debounceTime, distinctUntilChanged, finalize, map, switchMap } from 'rxjs';
import { StoresService } from './services/stores.service';
import { Store } from './interfaces/store.interface';
import { StoreModal } from './modals/store-modal/store-modal';
import { Pagination, PaginationQuery } from '../../shared/interfaces/general-interfaces';
import { DataTable } from '../../shared/ui/data-table/data-table';
import { ColumnsConfig, DataTableAction, DataTableActionEvent } from '../../shared/ui/data-table/interfaces/table-interfaces';
import { ModuleHeader } from '../../shared/ui/module-header/module-header';

@Component({
  selector: 'app-stores',
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    DataTable,
    ModuleHeader
  ],
  templateUrl: './stores.html',
  styleUrl: './stores.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class Stores {
  private readonly storesService = inject(StoresService);
  private readonly dialog = inject(MatDialog);
  private readonly destroyRef = inject(DestroyRef);

  private readonly query = signal<PaginationQuery>({
    page: 1,
    limit: 20
  });

  readonly data = signal<Store[]>([]);
  readonly pagination = signal<Pagination | null>(null);
  readonly loading = signal(true);
  readonly searchControl = new FormControl('', { nonNullable: true });

  readonly columns: ColumnsConfig<Store>[] = [
    { key: 'branchName', label: 'Sucursal' },
    { key: 'address', label: 'Dirección' }
  ];

  readonly actions: DataTableAction[] = [
    { type: 'edit', icon: 'edit', label: 'Editar' }
  ];

  constructor() {
    toObservable(this.query).pipe(
      switchMap(query => {
        this.loading.set(true)

        return this.storesService.getPaginated(query).pipe(
          catchError(() => {
            this.data.set([]);
            this.pagination.set(null);

            return EMPTY;
          }),
          finalize(() => this.loading.set(false))
        );
      }),
      takeUntilDestroyed()
    ).subscribe(response => {
      this.data.set(response.data);
      this.pagination.set(response.pagination);
    });

    this.searchControl.valueChanges.pipe(
      map(value => value.trim()),
      debounceTime(300),
      distinctUntilChanged(),
      takeUntilDestroyed()
    ).subscribe(search => {
      this.query.update(query => ({ ...query, page: 1, search }));
    });
  }

  onPageChange(event: PaginationQuery) {
    this.query.update(query => ({
      ...query,
      page: query.limit !== event.limit ? 1 : event.page,
      limit: event.limit
    }))
  }

  openCreateModal() { this.openStoreModal(null); }

  onTableAction(event: DataTableActionEvent<Store>) {
    if (event.type === 'edit') this.openStoreModal(event.row)
  }

  private openStoreModal(store: Store | null) {
    this.dialog.open<StoreModal, Store | null, boolean>(StoreModal, {
      width: '480px',
      maxWidth: 'calc(100vw - 32px)',
      data: store
    }).afterClosed().pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(saved => {
      if (saved) this.query.update(query => ({ ...query }));
    })
  }
}
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { EMPTY, catchError, debounceTime, distinctUntilChanged, finalize, map, switchMap } from 'rxjs';
import { PurchasesService } from './services/purchases.service';
import { Purchase } from './interfaces/purchase.interface';
import { Pagination, PaginationQuery } from '../../shared/interfaces/general-interfaces';
import { DataTable } from '../../shared/ui/data-table/data-table';
import { ColumnsConfig } from '../../shared/ui/data-table/interfaces/table-interfaces';
import { ModuleHeader } from '../../shared/ui/module-header/module-header';

@Component({
  selector: 'app-purchases',
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    DataTable,
    ModuleHeader
  ],
  templateUrl: './purchases.html',
  styleUrl: './purchases.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class Purchases {
  private readonly purchasesService = inject(PurchasesService);

  private readonly dateFormatter = new Intl.DateTimeFormat('es-MX', {
    dateStyle: 'short',
    timeStyle: 'short'
  });

  private readonly query = signal<PaginationQuery>({
    page: 1,
    limit: 20
  });

  readonly data = signal<Purchase[]>([]);
  readonly pagination = signal<Pagination | null>(null);
  readonly loading = signal(true);
  readonly searchControl = new FormControl('', { nonNullable: true });

  readonly columns: ColumnsConfig<Purchase>[] = [
    { key: 'code', label: 'Código' },
    { key: 'description', label: 'Artículo' },
    { key: 'quantity', label: 'Cantidad', align: 'center' },
    { key: 'purchasedAt', label: 'Fecha de compra', format: row => this.formatDate(row.purchasedAt) }
  ];

  constructor() {
    toObservable(this.query).pipe(
      switchMap(query => {
        this.loading.set(true);

        return this.purchasesService.getPaginated(query).pipe(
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
    }));
  }

  private formatDate(value: string): string {
    const date = new Date(value.endsWith('Z') ? value : `${value}Z`);

    return this.dateFormatter.format(date);
  }
}
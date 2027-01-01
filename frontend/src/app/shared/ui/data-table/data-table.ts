import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { Pagination, PaginationQuery } from '../../interfaces/general-interfaces';
import { ColumnsConfig, DataTableAction, DataTableActionEvent } from './interfaces/table-interfaces';

@Component({
  selector: 'app-data-table',
  imports: [
    MatTableModule,
    MatPaginatorModule,
    MatButtonModule,
    MatIconModule,
    MatTooltipModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './data-table.html',
  styleUrl: './data-table.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DataTable<T extends { id: number }> {
  readonly data = input.required<T[]>();
  readonly columns = input.required<ColumnsConfig<T>[]>();
  readonly actions = input<DataTableAction<T>[]>([]);
  readonly loading = input(false);
  readonly pagination = input<Pagination | null>(null);

  
  readonly action = output<DataTableActionEvent<T>>();
  readonly pageChange = output<PaginationQuery>();

  readonly displayedColumns = computed(() => {
    const columns = this.columns().map(column => column.key);

    return this.actions().length ? [...columns, 'actions'] : columns;
  });

  getCellValue(row: T, column: ColumnsConfig<T>): string | number {
    if (column.format) return column.format(row);

    return String(row[column.key] ?? '—');
  }

  trackById(_: number, row: T): number { return row.id; }

  onAction(type: string, row: T): void { this.action.emit({ type, row }); }

  onPageChange(event: PageEvent): void {
    this.pageChange.emit({
      page: event.pageIndex + 1,
      limit: event.pageSize
    });
  }
}


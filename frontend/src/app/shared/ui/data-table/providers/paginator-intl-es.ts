import { Injectable } from '@angular/core';
import { MatPaginatorIntl } from '@angular/material/paginator';

@Injectable()
export class PaginatorIntlEs extends MatPaginatorIntl {
  override itemsPerPageLabel = 'Registros por página:';
  override nextPageLabel = 'Página siguiente';
  override previousPageLabel = 'Página anterior';
  override firstPageLabel = 'Primera página';
  override lastPageLabel = 'Última página';

  override getRangeLabel = (page: number, pageSize: number, length: number): string => {
    if (!length || !pageSize) return `0 de ${length}`;

    const start = page * pageSize;

    if (start >= length) return `0 de ${length}`;

    const end = Math.min(start + pageSize, length);

    return `${start + 1} - ${end} de ${length}`;
  };
}
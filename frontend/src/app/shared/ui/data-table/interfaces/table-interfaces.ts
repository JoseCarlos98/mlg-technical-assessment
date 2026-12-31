export interface ColumnsConfig<T> {
  key: keyof T & string;
  label: string;
  align?: 'left' | 'center' | 'right';
  format?: (row: T) => string | number;
}

export interface DataTableAction {
  type: string;
  icon: string;
  label: string;
}

export interface DataTableActionEvent<T> {
  type: string;
  row: T;
}


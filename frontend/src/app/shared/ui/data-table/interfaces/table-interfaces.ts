export interface ColumnsConfig<T> {
  key: keyof T & string;
  label: string;
  align?: 'left' | 'center' | 'right';
  format?: (row: T) => string | number;
}

export interface DataTableAction<T = unknown> {
  type: string;
  icon: string;
  label: string;
  visible?: (row: T) => boolean;
}

export interface DataTableActionEvent<T> {
  type: string;
  row: T;
}


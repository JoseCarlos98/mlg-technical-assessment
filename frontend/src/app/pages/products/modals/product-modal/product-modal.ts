import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { EMPTY, catchError, finalize } from 'rxjs';
import { Product, ProductRequest } from '../../interfaces/product.interface';
import { ProductsService } from '../../services/products.service';
import { Store } from '../../../stores/interfaces/store.interface';
import { StoresService } from '../../../stores/services/stores.service';

@Component({
  selector: 'app-product-modal',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './product-modal.html',
  styleUrl: './product-modal.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductModal {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly productsService = inject(ProductsService);
  private readonly storesService = inject(StoresService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialogRef = inject(MatDialogRef<ProductModal, boolean>);
  private readonly product = inject<Product | null>(MAT_DIALOG_DATA);

  readonly isEditing = !!this.product;
  readonly loading = signal(false);
  readonly loadingStores = signal(true);
  readonly stores = signal<Store[] | null>(null);

  readonly form = this.fb.group({
    code: [this.product?.code ?? '', [Validators.required, Validators.maxLength(50)]],
    description: [
      this.product?.description ?? '',
      [Validators.required, Validators.maxLength(500)],
    ],
    price: this.fb.control<number | null>(this.product?.price ?? null, [
      Validators.required,
      Validators.min(0),
    ]),
    imageUrl: [this.product?.imageUrl ?? '', [Validators.required, Validators.maxLength(2048)]],
    stock: this.fb.control<number | null>(this.product?.stock ?? null, [
      Validators.required,
      Validators.min(0),
      Validators.pattern(/^\d+$/),
    ]),
    storeIds: this.fb.control<number[]>(this.product?.stores.map((store) => store.storeId) ?? []),
  });

  constructor() {
    this.storesService
      .getOptions()
      .pipe(
        takeUntilDestroyed(),
        catchError(() => EMPTY),
        finalize(() => this.loadingStores.set(false)),
      )
      .subscribe((stores) => this.stores.set(stores));
  }

  onSubmit() {
    if (this.loading() || this.loadingStores() || !this.stores()) return;

    const { code, description, imageUrl } = this.form.getRawValue();

    this.form.patchValue({
      code: code.trim(),
      description: description.trim(),
      imageUrl: imageUrl.trim(),
    });

    const { price, stock, ...values } = this.form.getRawValue();

    if (this.form.invalid || price == null || stock == null) {
      this.form.markAllAsTouched();
      return;
    }

    const request: ProductRequest = { ...values, price, stock };

    this.loading.set(true);
    this.dialogRef.disableClose = true;

    const operation = this.product
      ? this.productsService.update(this.product.id, request)
      : this.productsService.create(request);

    operation
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        catchError(() => EMPTY),
        finalize(() => {
          this.loading.set(false);
          this.dialogRef.disableClose = false;
        }),
      )
      .subscribe((response) => {
        if (response.success) this.dialogRef.close(true);
      });
  }
}

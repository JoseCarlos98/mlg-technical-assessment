import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { EMPTY, catchError, finalize } from 'rxjs';
import { Store } from '../../interfaces/store.interface';
import { StoresService } from '../../services/stores.service';

@Component({
  selector: 'app-store-modal',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './store-modal.html',
  styleUrl: './store-modal.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class StoreModal {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly storesService = inject(StoresService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialogRef = inject(MatDialogRef<StoreModal, boolean>);
  private readonly store = inject<Store | null>(MAT_DIALOG_DATA);

  readonly isEditing = !!this.store;
  readonly loading = signal(false);

  readonly form = this.fb.group({
    branchName: [this.store?.branchName ?? '', [Validators.required, Validators.maxLength(100)]],
    address: [this.store?.address ?? '', [Validators.required, Validators.maxLength(250)]]
  });

  onSubmit() {
    if (this.loading()) return;

    const { branchName, address } = this.form.getRawValue()

    this.form.patchValue({
      branchName: branchName.trim(),
      address: address.trim()
    });

    if (this.form.invalid) {
      this.form.markAllAsTouched()
      return;
    }

    this.loading.set(true);
    this.dialogRef.disableClose = true;

    const request = this.form.getRawValue();

    const operation = this.store
      ? this.storesService.update(this.store.id, request)
      : this.storesService.create(request)

    operation.pipe(
      takeUntilDestroyed(this.destroyRef),
      catchError(() => EMPTY),
      finalize(() => {
        this.loading.set(false);
        this.dialogRef.disableClose = false;
      })
    ).subscribe(response => {
      if (response.success) this.dialogRef.close(true);
    })
  }
}
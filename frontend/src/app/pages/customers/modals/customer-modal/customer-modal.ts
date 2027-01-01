import { ChangeDetectionStrategy, Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { EMPTY, catchError, finalize, map, of, switchMap } from 'rxjs';
import { Customer } from '../../interfaces/customer.interface';
import { CustomersService } from '../../services/customers.service';
import { AuthService } from '../../../../auth/services/auth.service';
export interface CustomerModalData {
  customer: Customer | null;
  autoLogin?: boolean;
}

@Component({
  selector: 'app-customer-modal',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './customer-modal.html',
  styleUrl: './customer-modal.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CustomerModal {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly customersService = inject(CustomersService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialogRef = inject(MatDialogRef<CustomerModal, boolean>);
  private readonly data = inject<CustomerModalData>(MAT_DIALOG_DATA);
  private readonly customer = this.data.customer;
  private readonly authService = inject(AuthService);
  readonly isEditing = !!this.customer;
  readonly loading = signal(false);
  readonly hidePassword = signal(true);

  readonly form = this.fb.group({
    firstName: [this.customer?.firstName ?? '', [Validators.required, Validators.maxLength(100)]],
    lastName: [this.customer?.lastName ?? '', [Validators.required, Validators.maxLength(100)]],
    address: [this.customer?.address ?? '', [Validators.required, Validators.maxLength(250)]],
    email: [
      this.customer?.email ?? '',
      [Validators.required, Validators.email, Validators.maxLength(254)],
    ],
    password: [
      '',
      this.isEditing
        ? []
        : [Validators.required, Validators.minLength(15), Validators.maxLength(128)],
    ],
  });

  togglePasswordVisibility() {
    this.hidePassword.update((value) => !value);
  }

  onSubmit() {
    if (this.loading()) return;

    const { firstName, lastName, address, email } = this.form.getRawValue();

    this.form.patchValue({
      firstName: firstName.trim(),
      lastName: lastName.trim(),
      address: address.trim(),
      email: email.trim(),
    });

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { password, ...request } = this.form.getRawValue();

    this.loading.set(true);
    this.dialogRef.disableClose = true;

    const operation = this.customer
      ? this.customersService.update(this.customer.id, request)
      : this.customersService.create({ ...request, password });

    operation
      .pipe(
        switchMap((response) => {
          if (!response.success) return EMPTY;

          if (!this.data.autoLogin || this.isEditing) return of(true);

          return this.authService
            .login({
              email: request.email,
              password,
            })
            .pipe(
              map(() => true),
              catchError(() => of(false)),
            );
        }),
        takeUntilDestroyed(this.destroyRef),
        catchError(() => EMPTY),
        finalize(() => {
          this.loading.set(false);
          this.dialogRef.disableClose = false;
        }),
      )
      .subscribe((saved) => this.dialogRef.close(saved));
  }
}

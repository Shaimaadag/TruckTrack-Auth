import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { authError, AuthService, RegisterRequest } from '../../../core/auth/auth.service';
import { passwordMatchValidator } from '../../../shared/password-match.validator';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { NavigationIcon } from '../../../shared/components/navigation-icon';

@Component({
  imports: [ReactiveFormsModule, RouterLink, NavigationIcon],
  selector: 'app-register',
  styleUrl: './register.scss',
  templateUrl: './register.html',
})
export class Register {
  private readonly fb = inject(FormBuilder).nonNullable;
  private readonly auth = inject(AuthService);
private readonly router = inject(Router);

readonly loading = signal(false);
readonly error = signal('');

readonly showPassword = signal(false);
readonly showConfirmPassword = signal(false);

readonly form = this.fb.group({

  fullName: ['', [
    Validators.required,
    Validators.maxLength(150)
  ]],

  email: ['', [
    Validators.required,
    Validators.email,
    Validators.maxLength(254)
  ]],

  phoneNumber: ['', [
    Validators.required,
    Validators.maxLength(30),
    Validators.pattern(/^\+?(?:[0-9][ ()-]*){6,14}[0-9]$/)
  ]],

  requestedRole: this.fb.control<RegisterRequest['requestedRole'] | ''>(
    '',
    Validators.required
  ),

  password: ['', [
    Validators.required,
    Validators.minLength(8)
  ]],

   confirmPassword: ['', [
    Validators.required
  ]]

}, {
  validators: passwordMatchValidator

});

submit(): void {

  if (this.loading()) return;
  

  this.form.markAllAsTouched();
  this.error.set('');

  if (this.form.invalid) return;

  const data = this.form.getRawValue();

  if (!data.requestedRole) return;

  const request: RegisterRequest = {
    fullName: data.fullName.trim(),
    email: data.email.trim(),
    phoneNumber: data.phoneNumber.trim(),
    requestedRole: data.requestedRole,
    password: data.password,
    confirmPassword: data.confirmPassword
  };

  this.loading.set(true);

  this.auth.register(request)
    .pipe(finalize(() => this.loading.set(false)))
    .subscribe({

      next: (response) => {

        this.form.reset();

        void this.router.navigate(['/login'], {
          state: {
            successMessage: response.message
          }
        });

      },

      error: (err: HttpErrorResponse) => {

        if (err.status === 409) {

          this.form.controls.email.setErrors({
            server: 'Email is already registered.'
          });

          return;
        }

        if (err.status === 400 && err.error?.errors) {

          const errors = err.error.errors;

          for (const field of Object.keys(errors)) {

            const fieldName =
              field.charAt(0).toLowerCase() + field.slice(1);

            const control = this.form.get(fieldName);

            if (control) {
              control.setErrors({
                server: errors[field][0]
              });
            }
          }

          this.error.set('Please check the highlighted fields.');
          return;
        }

        this.error.set(authError(err));
      }
    });
}
}

import { Component, inject, signal } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  ActivatedRoute,
  Router,
  RouterLink
} from '@angular/router';

import { HttpErrorResponse } from '@angular/common/http';
import { finalize } from 'rxjs';

import {
  AuthService,
  authError
} from '../../../core/auth/auth.service';

import { passwordMatchValidator }
  from '../../../shared/password-match.validator';

import { NavigationIcon }
  from '../../../shared/components/navigation-icon';

@Component({
  selector: 'app-reset-password',
  imports: [ReactiveFormsModule, RouterLink, NavigationIcon],
  templateUrl: './reset-password.html',
  styleUrl: './reset-password.scss',
})
export class ResetPassword {

  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly loading = signal(false);
  readonly error = signal('');

  readonly showPassword = signal(false);
  readonly showConfirmPassword = signal(false);

  // Extract token from email link
  private readonly token = new URLSearchParams(
    this.route.snapshot.fragment ?? ''
  ).get('token') ?? '';

  readonly invalidLink = signal(
    !/^[a-f0-9]{64}$/i.test(this.token)
  );

  readonly form = this.fb.nonNullable.group({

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

    if (this.loading() || this.invalidLink()) return;

    this.form.markAllAsTouched();
    this.error.set('');

    if (this.form.invalid) return;

    const data = this.form.getRawValue();

    this.loading.set(true);

    this.auth.resetPassword({

      token: this.token,
      newPassword: data.password,
      confirmPassword: data.confirmPassword

    }).pipe(
      finalize(() => this.loading.set(false))
    ).subscribe({

      next: (response) => {

        this.form.reset();

        void this.router.navigate(['/login'], {
          replaceUrl: true,
          state: {
            successMessage: response.message
          }
        });
      },

      error: (err: HttpErrorResponse) => {

        if (err.status === 400) {

          const errors = err.error?.errors;

          if (errors?.NewPassword) {
            this.form.controls.password.setErrors({
              server: errors.NewPassword[0]
            });
            return;
          }

          if (errors?.ConfirmPassword) {
            this.form.controls.confirmPassword.setErrors({
              server: errors.ConfirmPassword[0]
            });
            return;
          }

          this.invalidLink.set(true);
          return;
        }

        this.error.set(authError(err));
      }
    });
  }
}
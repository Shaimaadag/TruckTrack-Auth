import { Component, inject, signal } from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';

import {
  AuthService,
  authError
} from '../../../core/auth/auth.service';

import { NavigationIcon } from '../../../shared/components/navigation-icon';

@Component({
  selector: 'app-forgot-password',
  imports: [ReactiveFormsModule, RouterLink, NavigationIcon],
  templateUrl: './forgot-password.html',
  styleUrl: './forgot-password.scss',
})
export class ForgotPassword {

  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);

  readonly loading = signal(false);
  readonly error = signal('');
  readonly successMessage = signal('');

  readonly form = this.fb.nonNullable.group({

    email: ['', [
      Validators.required,
      Validators.email,
      Validators.maxLength(254),
      Validators.pattern(
        /^[^@\s.]+(?:\.[^@\s.]+)*@[^@\s.]+(?:\.[^@\s.]+)+$/
      )
    ]]

  });

  submit(): void {

    if (this.loading()) return;

    this.form.markAllAsTouched();

    this.error.set('');
    this.successMessage.set('');

    if (this.form.invalid) return;

    this.loading.set(true);

    const data = this.form.getRawValue();

    this.auth.forgotPassword({
      email: data.email.trim()
    })
    .pipe(finalize(() => this.loading.set(false)))
    .subscribe({

      next: (response) => {

        this.successMessage.set(response.message);
        this.form.reset();

      },

      error: (err: HttpErrorResponse) => {

        if (err.status === 400) {
          this.form.controls.email.setErrors({
            server: 'Enter a valid email address.'
          });
          return;
        }

        this.error.set(authError(err));
      }
    });
  }
}
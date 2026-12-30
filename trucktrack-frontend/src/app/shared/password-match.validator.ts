import { ValidatorFn } from '@angular/forms';

export const passwordMatchValidator: ValidatorFn = (group) => {

  const password = group.get('password')?.value;
  const confirmPassword = group.get('confirmPassword')?.value;

  if (!password || !confirmPassword) {
    return null;
  }

  return password === confirmPassword
    ? null
    : { passwordMismatch: true };
};
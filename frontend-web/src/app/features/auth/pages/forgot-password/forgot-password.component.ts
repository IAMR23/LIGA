import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';
import { getApiErrorMessage } from '../../../../core/utils/http-error.util';

@Component({ selector: 'app-forgot-password', standalone: false, templateUrl: './forgot-password.component.html', styleUrl: './forgot-password.component.css' })
export class ForgotPasswordComponent {
  loading = false;
  message = '';
  errorMessage = '';
  readonly form = this.formBuilder.nonNullable.group({ email: ['', [Validators.required, Validators.email]] });

  constructor(private readonly formBuilder: FormBuilder, private readonly authService: AuthService) {}

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading = true; this.message = ''; this.errorMessage = '';
    this.authService.forgotPassword(this.form.controls.email.value).pipe(finalize(() => { this.loading = false; })).subscribe({
      next: (response) => { this.message = response.message; },
      error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo enviar la solicitud.'); },
    });
  }
}

import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';
import { getApiErrorMessage } from '../../../../core/utils/http-error.util';

@Component({ selector: 'app-reset-password', standalone: false, templateUrl: './reset-password.component.html', styleUrl: './reset-password.component.css' })
export class ResetPasswordComponent {
  loading = false; message = ''; errorMessage = '';
  readonly token = this.route.snapshot.queryParamMap.get('token') ?? '';
  readonly form = this.formBuilder.nonNullable.group({
    newPassword: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', Validators.required],
  });

  constructor(private readonly formBuilder: FormBuilder, private readonly authService: AuthService, private readonly route: ActivatedRoute) {}

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const value = this.form.getRawValue();
    if (value.newPassword !== value.confirmPassword) { this.errorMessage = 'Las contrasenas no coinciden.'; return; }
    this.loading = true; this.message = ''; this.errorMessage = '';
    this.authService.resetPassword(this.token, value.newPassword, value.confirmPassword).pipe(finalize(() => { this.loading = false; })).subscribe({
      next: (response) => { this.message = response.message; },
      error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo cambiar la contrasena.'); },
    });
  }
}

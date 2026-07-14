import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';
import { getApiErrorMessage } from '../../../../core/utils/http-error.util';

@Component({
  selector: 'app-register',
  standalone: false,
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
  loading = false;
  errorMessage = '';

  readonly form = this.formBuilder.nonNullable.group({
    nombreCompleto: ['', [Validators.required, Validators.maxLength(200)]],
    email: ['', [Validators.required, Validators.email]],
    username: ['', [Validators.required, Validators.maxLength(80)]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    confirmPassword: ['', Validators.required],
  });

  constructor(
    private readonly formBuilder: FormBuilder,
    private readonly authService: AuthService,
    private readonly router: Router,
  ) {}

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    if (this.form.controls.password.value !== this.form.controls.confirmPassword.value) {
      this.errorMessage = 'Las contrasenas no coinciden.';
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.authService.register(this.form.getRawValue()).pipe(
      finalize(() => { this.loading = false; }),
    ).subscribe({
      next: () => void this.router.navigate(['/dashboard']),
      error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo completar el registro.'); },
    });
  }
}

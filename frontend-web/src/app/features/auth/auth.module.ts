import { NgModule } from '@angular/core';
import { SharedModule } from '../../shared/shared.module';
import { AuthShellComponent } from './components/auth-shell/auth-shell.component';
import { ForgotPasswordComponent } from './pages/forgot-password/forgot-password.component';
import { LoginComponent } from './pages/login/login.component';
import { RegisterComponent } from './pages/register/register.component';
import { ResetPasswordComponent } from './pages/reset-password/reset-password.component';

@NgModule({
  declarations: [AuthShellComponent, LoginComponent, RegisterComponent, ForgotPasswordComponent, ResetPasswordComponent],
  imports: [SharedModule],
  exports: [LoginComponent, RegisterComponent, ForgotPasswordComponent, ResetPasswordComponent],
})
export class AuthModule {}

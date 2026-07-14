import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-auth-shell',
  standalone: false,
  templateUrl: './auth-shell.component.html',
  styleUrl: './auth-shell.component.css',
})
export class AuthShellComponent {
  @Input({ required: true }) title = '';
  @Input({ required: true }) subtitle = '';
}

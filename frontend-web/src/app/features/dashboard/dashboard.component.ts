import { Component } from '@angular/core';
import { TokenStorageService } from '../../core/services/token-storage.service';

@Component({ selector: 'app-dashboard', standalone: false, templateUrl: './dashboard.component.html', styleUrl: './dashboard.component.css' })
export class DashboardComponent {
  constructor(readonly tokenStorage: TokenStorageService) {}
}

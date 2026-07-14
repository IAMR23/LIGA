import { Component } from '@angular/core';

@Component({ selector: 'app-onboarding', standalone: false, templateUrl: './onboarding.component.html', styleUrl: './onboarding.component.css' })
export class OnboardingComponent {
  readonly features = ['Torneos', 'Equipos', 'Partidos', 'Estadisticas', 'Resultados'];
}

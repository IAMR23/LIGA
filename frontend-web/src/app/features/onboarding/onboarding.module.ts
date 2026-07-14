import { NgModule } from '@angular/core';
import { SharedModule } from '../../shared/shared.module';
import { OnboardingComponent } from './onboarding.component';

@NgModule({ declarations: [OnboardingComponent], imports: [SharedModule], exports: [OnboardingComponent] })
export class OnboardingModule {}

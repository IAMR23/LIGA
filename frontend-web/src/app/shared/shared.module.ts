import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import {
  Activity,
  CalendarDays,
  ChevronLeft,
  CirclePlus,
  ClipboardCheck,
  Edit3,
  Eye,
  EyeOff,
  LayoutDashboard,
  Lock,
  LogOut,
  LucideAngularModule,
  Menu,
  PenLine,
  Play,
  RefreshCw,
  Search,
  Shield,
  Trash2,
  Trophy,
  Users,
  X,
} from 'lucide-angular';
import { ForbiddenComponent } from './components/forbidden/forbidden.component';
import { AppLayoutComponent } from './layouts/app-layout/app-layout.component';

const icons = {
  Activity,
  CalendarDays,
  ChevronLeft,
  CirclePlus,
  ClipboardCheck,
  Edit3,
  Eye,
  EyeOff,
  LayoutDashboard,
  Lock,
  LogOut,
  Menu,
  PenLine,
  Play,
  RefreshCw,
  Search,
  Shield,
  Trash2,
  Trophy,
  Users,
  X,
};

@NgModule({
  declarations: [AppLayoutComponent, ForbiddenComponent],
  imports: [CommonModule, RouterModule, ReactiveFormsModule, LucideAngularModule.pick(icons)],
  exports: [
    CommonModule,
    RouterModule,
    ReactiveFormsModule,
    LucideAngularModule,
    AppLayoutComponent,
    ForbiddenComponent,
  ],
})
export class SharedModule {}

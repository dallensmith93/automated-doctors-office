import { Routes } from '@angular/router';

export const appRoutes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./features/dashboard/dashboard-home.component').then((module) => module.DashboardHomeComponent)
  },
  {
    path: '**',
    redirectTo: ''
  }
];

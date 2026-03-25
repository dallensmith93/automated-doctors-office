import { Routes } from '@angular/router';

export const appRoutes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./features/dashboard/dashboard-home.component').then((module) => module.DashboardHomeComponent)
  },
  {
    path: 'doctors',
    loadComponent: () =>
      import('./features/doctors/doctors-page.component').then((module) => module.DoctorsPageComponent)
  },
  {
    path: 'doctors/:id',
    loadComponent: () =>
      import('./features/doctors/doctor-detail-page.component').then((module) => module.DoctorDetailPageComponent)
  },
  {
    path: '**',
    redirectTo: ''
  }
];

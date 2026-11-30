import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/auth/auth.validation';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'tours' },
  { path: 'login', canActivate: [guestGuard], title: 'Sign in', loadComponent: () => import('./features/auth/login').then((m) => m.Login) },
  { path: 'register', canActivate: [guestGuard], title: 'Create account', loadComponent: () => import('./features/auth/register').then((m) => m.Register) },
  { path: 'availability', title: 'Availability', loadComponent: () => import('./features/availability/availability').then((m) => m.Availability) },
  {
    path: 'tours',
    canActivate: [authGuard],
    children: [
      { path: '', title: 'My tours', loadComponent: () => import('./features/tours/tour-list').then((m) => m.TourList) },
      { path: 'new', title: 'Schedule a tour', loadComponent: () => import('./features/tours/tour-form').then((m) => m.TourForm) },
      { path: ':id/edit', title: 'Edit tour', loadComponent: () => import('./features/tours/tour-form').then((m) => m.TourForm) },
    ],
  },
  { path: '**', redirectTo: 'tours' },
];

import { Routes } from '@angular/router';
import { allExamples } from './examples/registry';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/home/home').then((m) => m.Home),
    title: 'DashScope SDK 交互示例',
  },
  ...allExamples().map((example) => ({
    path: example.id,
    loadComponent: example.load,
    title: `DashScope SDK — ${example.id}`,
  })),
  {
    path: '**',
    redirectTo: '',
  },
];

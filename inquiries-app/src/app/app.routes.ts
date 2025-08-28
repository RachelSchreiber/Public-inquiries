import { Routes } from '@angular/router';
import { Home } from './home/home';
import { InquiryForm } from './inquiry-form/inquiry-form';
import { MonthlyReport } from './monthly-report/monthly-report';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'home', component: Home },
  { path: 'inquiry', component: InquiryForm },
  { path: 'reports', component: MonthlyReport },
  { path: '**', redirectTo: '' }
];

import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Inquiries, MonthlyReportData } from '../services/inquiries';

@Component({
  selector: 'app-monthly-report',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatTableModule,
    MatCardModule,
    MatButtonModule,
    MatSelectModule,
    MatFormFieldModule,
    MatIconModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './monthly-report.html',
  styleUrl: './monthly-report.scss'
})
export class MonthlyReport implements OnInit {
  private inquiriesService = inject(Inquiries);
  private snackBar = inject(MatSnackBar);
  private fb = inject(FormBuilder);

  reportData = signal<MonthlyReportData[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  
  filterForm: FormGroup;
  
  displayedColumns: string[] = [
    'department',
    'currentMonthTickets',
    'previousMonthTickets',
    'lastYearTickets',
    'diffFromPrevMonth',
    'diffFromLastYear'
  ];

  months = [
    { value: 1, name: 'January' },
    { value: 2, name: 'February' },
    { value: 3, name: 'March' },
    { value: 4, name: 'April' },
    { value: 5, name: 'May' },
    { value: 6, name: 'June' },
    { value: 7, name: 'July' },
    { value: 8, name: 'August' },
    { value: 9, name: 'September' },
    { value: 10, name: 'October' },
    { value: 11, name: 'November' },
    { value: 12, name: 'December' }
  ];

  years: number[] = [];

  constructor() {
    // Generate years from 2020 to current year + 1
    const currentYear = new Date().getFullYear();
    for (let year = 2020; year <= currentYear + 1; year++) {
      this.years.push(year);
    }

    // Initialize form with current month and year
    const now = new Date();
    this.filterForm = this.fb.group({
      year: [now.getFullYear(), [Validators.required]],
      month: [now.getMonth() + 1, [Validators.required]]
    });
  }

  ngOnInit() {
    this.loadReportData();
  }

  loadReportData() {
    if (this.filterForm.invalid) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const { year, month } = this.filterForm.value;

    this.inquiriesService.getMonthlyReport(year, month).subscribe({
      next: (data: MonthlyReportData[]) => {
        this.reportData.set(data);
        this.loading.set(false);
      },
      error: (error: Error) => {
        console.error('Error fetching report data:', error);
        this.error.set(error.message || 'Failed to load report data. Please try again.');
        this.loading.set(false);
        this.snackBar.open(error.message || 'Failed to load report data', 'Close', {
          duration: 5000,
          panelClass: ['error-snackbar']
        });
      }
    });
  }

  onFilterChange() {
    this.loadReportData();
  }

  getDiffClass(value: number): string {
    if (value > 0) return 'positive-diff';
    if (value < 0) return 'negative-diff';
    return 'neutral-diff';
  }

  getDiffIcon(value: number): string {
    if (value > 0) return 'trending_up';
    if (value < 0) return 'trending_down';
    return 'trending_flat';
  }

  formatDiff(value: number): string {
    const sign = value > 0 ? '+' : '';
    return `${sign}${value}`;
  }

  formatPercentage(current: number, previous: number): string {
    if (previous === 0) return 'N/A';
    const percentage = ((current - previous) / previous) * 100;
    const sign = percentage > 0 ? '+' : '';
    return `${sign}${percentage.toFixed(1)}%`;
  }

  getMonthName(monthValue: number): string {
    return this.months.find(m => m.value === monthValue)?.name || '';
  }
}

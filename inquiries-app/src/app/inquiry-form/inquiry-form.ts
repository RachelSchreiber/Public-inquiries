import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { CommonModule } from '@angular/common';
import { Inquiries, InquiryDto } from '../services/inquiries';

@Component({
  selector: 'app-inquiry-form',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatCardModule,
    MatIconModule
  ],
  templateUrl: './inquiry-form.html',
  styleUrl: './inquiry-form.scss'
})
export class InquiryForm {
  private fb = inject(FormBuilder);
  private inquiriesService = inject(Inquiries);
  private snackBar = inject(MatSnackBar);

  inquiryForm: FormGroup;
  isSubmitting = false;

  // Department options
  departments = [
    { value: 'sales', label: 'Sales' },
    { value: 'support', label: 'Technical Support' },
    { value: 'billing', label: 'Billing' },
    { value: 'general', label: 'General Inquiry' },
    { value: 'hr', label: 'Human Resources' },
    { value: 'marketing', label: 'Marketing' }
  ];

  constructor() {
    this.inquiryForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      phone: ['', [Validators.required, Validators.pattern('^\\+?[0-9]\\d{1,14}$')]],
      email: ['', [Validators.required, Validators.email]],
      departments: [[], [Validators.required]],
      description: ['', [Validators.required, Validators.minLength(10)]]
    });
  }

  onSubmit() {
    if (this.inquiryForm.valid) {
      this.isSubmitting = true;
      const formData: InquiryDto = this.inquiryForm.value;

      // Call the backend API using the service
      this.inquiriesService.createInquiry(formData)
        .subscribe({
          next: (response) => {
            this.isSubmitting = false;
            this.snackBar.open('Inquiry submitted successfully!', 'Close', {
              duration: 5000,
              panelClass: ['success-snackbar']
            });
            this.inquiryForm.reset();
          },
          error: (error: Error) => {
            this.isSubmitting = false;
            console.error('Error submitting inquiry:', error);
            this.snackBar.open(error.message || 'Failed to submit inquiry. Please try again.', 'Close', {
              duration: 5000,
              panelClass: ['error-snackbar']
            });
          }
        });
    } else {
      this.markFormGroupTouched();
      this.snackBar.open('Please fill in all required fields correctly.', 'Close', {
        duration: 3000,
        panelClass: ['warning-snackbar']
      });
    }
  }

  private markFormGroupTouched() {
    Object.keys(this.inquiryForm.controls).forEach(key => {
      const control = this.inquiryForm.get(key);
      control?.markAsTouched();
    });
  }

  getErrorMessage(fieldName: string): string {
    const control = this.inquiryForm.get(fieldName);
    if (control?.hasError('required')) {
      return `${fieldName.charAt(0).toUpperCase() + fieldName.slice(1)} is required`;
    }
    if (control?.hasError('email')) {
      return 'Please enter a valid email address';
    }
    if (control?.hasError('minlength')) {
      const requiredLength = control.errors?.['minlength']?.requiredLength;
      return `Minimum ${requiredLength} characters required`;
    }
    if (control?.hasError('pattern')) {
      return 'Please enter a valid phone number';
    }
    return '';
  }
}

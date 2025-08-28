import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, retry } from 'rxjs/operators';

// Interfaces for type safety
export interface InquiryDto {
  name: string;
  phone: string;
  email: string;
  departments: string[];
  description: string;
}

export interface InquiryResponse {
  id: string;
  name: string;
  phone: string;
  email: string;
  departments: string[];
  description: string;
  submittedAt: string;
  status: string;
}

export interface MonthlyReportData {
  department: string;
  currentMonthTickets: number;
  previousMonthTickets: number;
  lastYearTickets: number;
  diffFromPrevMonth: number;
  diffFromLastYear: number;
}

@Injectable({
  providedIn: 'root'
})
export class Inquiries {
  private http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5096/api';

  constructor() { }

  /**
   * Get all inquiries
   * @returns Observable<InquiryResponse[]>
   */
  getInquiries(): Observable<InquiryResponse[]> {
    return this.http.get<InquiryResponse[]>(`${this.baseUrl}/inquiries`)
      .pipe(
        retry(2), // Retry failed requests up to 2 times
        catchError(this.handleError)
      );
  }

  /**
   * Create a new inquiry
   * @param dto - The inquiry data to create
   * @returns Observable<InquiryResponse>
   */
  createInquiry(dto: InquiryDto): Observable<InquiryResponse> {
    return this.http.post<InquiryResponse>(`${this.baseUrl}/inquiries`, dto)
      .pipe(
        retry(1), // Retry failed requests once for POST requests
        catchError(this.handleError)
      );
  }

  /**
   * Get monthly report data
   * @param year - The year for the report
   * @param month - The month for the report (1-12)
   * @returns Observable<MonthlyReportData[]>
   */
  getMonthlyReport(year: number, month: number): Observable<MonthlyReportData[]> {
    const monthString = month.toString().padStart(2, '0');
    const url = `${this.baseUrl}/reports/monthly?year=${year}&month=${monthString}`;
    
    return this.http.get<MonthlyReportData[]>(url)
      .pipe(
        retry(2), // Retry failed requests up to 2 times
        catchError(this.handleError)
      );
  }

  /**
   * Handle HTTP errors
   * @param error - The HTTP error response
   * @returns Observable<never>
   */
  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = 'An unknown error occurred';
    
    if (typeof window !== 'undefined' && error.error instanceof ErrorEvent) {
      // Client-side or network error (only in browser environment)
      errorMessage = `Network error: ${error.error.message}`;
    } else {
      // Backend returned an unsuccessful response code
      switch (error.status) {
        case 0:
          errorMessage = 'Unable to connect to the server. Please check your connection.';
          break;
        case 400:
          errorMessage = 'Bad request. Please check your input data.';
          break;
        case 401:
          errorMessage = 'Unauthorized access. Please log in.';
          break;
        case 403:
          errorMessage = 'Access forbidden. You do not have permission.';
          break;
        case 404:
          errorMessage = 'The requested resource was not found.';
          break;
        case 500:
          errorMessage = 'Internal server error. Please try again later.';
          break;
        case 503:
          errorMessage = 'Service unavailable. Please try again later.';
          break;
        default:
          errorMessage = `Server error: ${error.status} - ${error.message}`;
      }
    }

    console.error('API Error:', error);
    return throwError(() => new Error(errorMessage));
  }
}

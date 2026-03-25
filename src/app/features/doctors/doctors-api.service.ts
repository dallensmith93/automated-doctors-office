import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

import { DoctorDetail, DoctorGenerationRequest, DoctorGenerationResult, DoctorListResult } from './doctor.models';

@Injectable({ providedIn: 'root' })
export class DoctorsApiService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = 'http://localhost:8080/api/doctors';

  getDoctors(filters?: { specialty?: string; telehealthOnly?: boolean }) {
    let params = new HttpParams();

    if (filters?.specialty) {
      params = params.set('specialty', filters.specialty);
    }

    if (filters?.telehealthOnly) {
      params = params.set('telehealthSupported', 'true');
    }

    return this.http.get<DoctorListResult>(this.apiBaseUrl, { params });
  }

  getDoctor(id: string) {
    return this.http.get<DoctorDetail>(`${this.apiBaseUrl}/${id}`);
  }

  generateDoctors(request: DoctorGenerationRequest) {
    return this.http.post<DoctorGenerationResult>(`${this.apiBaseUrl}/generate`, request);
  }
}

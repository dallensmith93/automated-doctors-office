import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { DoctorGenerationResult, DoctorListItem } from './doctor.models';
import { DoctorsApiService } from './doctors-api.service';

@Component({
  selector: 'app-doctors-page',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <section class="doctor-workspace">
      <article class="hero">
        <div>
          <p class="eyebrow">Phase 2 synthetic doctor engine</p>
          <h3>Doctor operations desk</h3>
          <p>
            Review seeded synthetic clinicians, filter by specialty or telehealth readiness, and generate additional
            deterministic doctor profiles for downstream workflow testing.
          </p>
        </div>
        <div class="hero-stats">
          <div>
            <span>Total clinicians</span>
            <strong>{{ totalCount() }}</strong>
          </div>
          <div>
            <span>Telehealth ready</span>
            <strong>{{ telehealthCount() }}</strong>
          </div>
        </div>
      </article>

      <section class="controls">
        <form class="filters" (ngSubmit)="applyFilters()">
          <label>
            <span>Specialty</span>
            <select [(ngModel)]="specialtyFilter" name="specialty">
              <option value="">All specialties</option>
              <option *ngFor="let specialty of availableSpecialties()" [value]="specialty">{{ specialty }}</option>
            </select>
          </label>

          <label class="toggle">
            <input type="checkbox" [(ngModel)]="telehealthOnly" name="telehealthOnly" />
            <span>Telehealth only</span>
          </label>

          <button type="submit">Apply filters</button>
          <button type="button" class="secondary" (click)="resetFilters()">Reset</button>
        </form>

        <form class="generator" (ngSubmit)="generateDoctors()">
          <div class="generator-fields">
            <label>
              <span>Seed</span>
              <input type="number" [(ngModel)]="generationSeed" name="generationSeed" />
            </label>
            <label>
              <span>Count</span>
              <input type="number" min="1" max="12" [(ngModel)]="generationCount" name="generationCount" />
            </label>
          </div>
          <button type="submit" [disabled]="isGenerating()">Generate doctors</button>
        </form>
      </section>

      <p *ngIf="generationMessage()" class="notice">{{ generationMessage() }}</p>
      <p *ngIf="errorMessage()" class="error">{{ errorMessage() }}</p>

      <section *ngIf="isLoading()" class="state-panel">
        <h4>Loading doctor roster</h4>
        <p>Pulling synthetic clinician data from the Phase 2 API.</p>
      </section>

      <section *ngIf="!isLoading() && doctors().length === 0" class="state-panel">
        <h4>No doctors match these filters</h4>
        <p>Adjust specialty or telehealth filters, or generate more synthetic clinicians.</p>
      </section>

      <section *ngIf="!isLoading() && doctors().length > 0" class="doctor-grid">
        <article *ngFor="let doctor of doctors()" class="doctor-card">
          <header>
            <div>
              <p class="eyebrow">{{ doctor.syntheticProfileCode }}</p>
              <h4>{{ doctor.displayName }}</h4>
            </div>
            <span class="badge">{{ doctor.telehealthSupported ? 'Telehealth' : 'In person' }}</span>
          </header>

          <p class="specialty">{{ doctor.specialty }}</p>

          <dl>
            <div>
              <dt>Experience</dt>
              <dd>{{ doctor.experienceLevel }} · {{ doctor.yearsExperience }} yrs</dd>
            </div>
            <div>
              <dt>Capacity</dt>
              <dd>{{ doctor.dailyCapacity }} visits/day</dd>
            </div>
            <div>
              <dt>Languages</dt>
              <dd>{{ joinValues(doctor.languages) }}</dd>
            </div>
            <div>
              <dt>Insurance</dt>
              <dd>{{ joinValues(doctor.acceptedInsurances) }}</dd>
            </div>
          </dl>

          <div class="chips">
            <span *ngFor="let visitType of doctor.visitTypes">{{ visitType }}</span>
          </div>

          <a [routerLink]="['/doctors', doctor.id]">Open doctor profile</a>
        </article>
      </section>
    </section>
  `,
  styles: [`
    .doctor-workspace { display: grid; gap: 20px; }
    .hero, .controls, .doctor-card, .state-panel { background: var(--panel); border: 1px solid var(--border); border-radius: 20px; padding: 24px; box-shadow: 0 12px 30px rgba(17, 34, 64, 0.06); }
    .hero { display: flex; justify-content: space-between; gap: 24px; align-items: flex-start; }
    .hero h3 { margin: 8px 0 12px; font-size: 2rem; }
    .hero p:last-child { color: var(--muted); line-height: 1.6; max-width: 60ch; }
    .hero-stats { display: grid; grid-template-columns: repeat(2, minmax(120px, 1fr)); gap: 12px; min-width: 260px; }
    .hero-stats div { background: #f5fbfc; border-radius: 16px; padding: 16px; }
    .hero-stats span, .filters span, .generator span, dt { display: block; font-size: 0.8rem; text-transform: uppercase; letter-spacing: 0.08em; color: var(--muted); }
    .hero-stats strong { display: block; margin-top: 8px; font-size: 1.9rem; color: #112240; }
    .controls { display: grid; gap: 16px; grid-template-columns: 2fr 1fr; }
    .filters, .generator { display: grid; gap: 14px; }
    .filters { grid-template-columns: 1.4fr auto auto auto; align-items: end; }
    .generator-fields { display: grid; gap: 14px; grid-template-columns: repeat(2, minmax(0, 1fr)); }
    label { display: grid; gap: 8px; }
    select, input, button { font: inherit; }
    select, input { border: 1px solid var(--border); border-radius: 12px; padding: 12px 14px; background: #fff; }
    .toggle { display: flex; align-items: center; gap: 10px; padding-bottom: 12px; }
    .toggle input { width: 18px; height: 18px; }
    button { border: none; border-radius: 12px; padding: 12px 16px; background: #00555c; color: #fff; cursor: pointer; }
    button.secondary { background: #d9e8ea; color: #17333a; }
    button:disabled { opacity: 0.6; cursor: wait; }
    .notice, .error { margin: 0; padding: 14px 18px; border-radius: 14px; }
    .notice { background: #edf7ec; color: #275d32; }
    .error { background: #fff0f0; color: #922b2b; }
    .doctor-grid { display: grid; gap: 16px; grid-template-columns: repeat(auto-fit, minmax(290px, 1fr)); }
    .doctor-card header { display: flex; justify-content: space-between; gap: 12px; align-items: flex-start; }
    .doctor-card h4 { margin: 6px 0 0; font-size: 1.35rem; }
    .badge { background: #d9f0f2; color: #00555c; border-radius: 999px; padding: 8px 12px; font-size: 0.85rem; white-space: nowrap; }
    .specialty { margin: 16px 0; font-size: 1rem; font-weight: 600; color: #17333a; }
    dl { display: grid; gap: 12px; margin: 0 0 16px; }
    dt { margin-bottom: 4px; }
    dd { margin: 0; color: #183248; }
    .chips { display: flex; flex-wrap: wrap; gap: 8px; margin-bottom: 16px; }
    .chips span { background: #f1f5f8; color: #31475f; padding: 6px 10px; border-radius: 999px; font-size: 0.85rem; }
    a { color: #00555c; font-weight: 600; text-decoration: none; }
    .eyebrow { margin: 0; text-transform: uppercase; letter-spacing: 0.08em; font-size: 0.75rem; color: var(--accent); }
    @media (max-width: 960px) {
      .hero, .controls { grid-template-columns: 1fr; display: grid; }
      .hero-stats { min-width: 0; }
      .filters { grid-template-columns: 1fr; }
    }
  `]
})
export class DoctorsPageComponent implements OnInit {
  private readonly doctorsApi = inject(DoctorsApiService);

  protected readonly doctors = signal<DoctorListItem[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly telehealthCount = signal(0);
  protected readonly isLoading = signal(true);
  protected readonly isGenerating = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly generationMessage = signal('');
  protected readonly availableSpecialties = signal<string[]>([]);

  protected specialtyFilter = '';
  protected telehealthOnly = false;
  protected generationSeed = 20260201;
  protected generationCount = 4;

  ngOnInit(): void {
    this.loadDoctors();
  }

  protected applyFilters(): void {
    this.loadDoctors();
  }

  protected resetFilters(): void {
    this.specialtyFilter = '';
    this.telehealthOnly = false;
    this.loadDoctors();
  }

  protected generateDoctors(): void {
    this.isGenerating.set(true);
    this.generationMessage.set('');
    this.errorMessage.set('');

    this.doctorsApi.generateDoctors({ seed: this.generationSeed, count: this.generationCount }).subscribe({
      next: (result) => {
        this.isGenerating.set(false);
        this.generationMessage.set(this.buildGenerationMessage(result));
        this.loadDoctors();
      },
      error: (error: HttpErrorResponse) => {
        this.isGenerating.set(false);
        this.errorMessage.set(this.toErrorMessage(error, 'Doctor generation failed.'));
      }
    });
  }

  protected joinValues(values: string[]): string {
    return values.length > 0 ? values.join(', ') : 'None listed';
  }

  private loadDoctors(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.doctorsApi
      .getDoctors({
        specialty: this.specialtyFilter || undefined,
        telehealthOnly: this.telehealthOnly
      })
      .subscribe({
        next: (result) => {
          this.doctors.set(result.items);
          this.totalCount.set(result.totalCount);
          this.telehealthCount.set(result.items.filter((doctor) => doctor.telehealthSupported).length);
          this.availableSpecialties.set([...new Set(result.items.map((doctor) => doctor.specialty))].sort());
          this.isLoading.set(false);
        },
        error: (error: HttpErrorResponse) => {
          this.isLoading.set(false);
          this.doctors.set([]);
          this.errorMessage.set(this.toErrorMessage(error, 'Doctor roster could not be loaded.'));
        }
      });
  }

  private buildGenerationMessage(result: DoctorGenerationResult): string {
    return `Generated ${result.requestedCount} synthetic doctors with seed ${result.seed}.`;
  }

  private toErrorMessage(error: HttpErrorResponse, fallback: string): string {
    return error.error?.title || error.message || fallback;
  }
}

import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { DoctorDetail } from './doctor.models';
import { DoctorsApiService } from './doctors-api.service';

@Component({
  selector: 'app-doctor-detail-page',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <section class="doctor-detail">
      <a routerLink="/doctors" class="back-link">← Back to doctors</a>

      <section *ngIf="isLoading()" class="state-panel">
        <h3>Loading doctor profile</h3>
        <p>Fetching specialty, schedule, and referral data.</p>
      </section>

      <section *ngIf="errorMessage()" class="state-panel error">
        <h3>Doctor profile unavailable</h3>
        <p>{{ errorMessage() }}</p>
      </section>

      <article *ngIf="doctor() as profile" class="panel hero">
        <div>
          <p class="eyebrow">{{ profile.syntheticProfileCode }}</p>
          <h3>{{ profile.displayName }}</h3>
          <p class="summary">
            {{ profile.specialty }} · {{ profile.experienceLevel }} · {{ profile.yearsExperience }} years ·
            {{ profile.telehealthSupported ? 'Telehealth + in-person' : 'In-person only' }}
          </p>
        </div>
        <div class="meta">
          <span class="status">{{ profile.active ? 'Active' : 'Inactive' }}</span>
          <span class="synthetic" *ngIf="profile.isSynthetic">Synthetic clinician</span>
        </div>
      </article>

      <section *ngIf="doctor() as profile" class="detail-grid">
        <article class="panel">
          <h4>Compatibility</h4>
          <dl>
            <div><dt>Languages</dt><dd>{{ joinValues(profile.languages) }}</dd></div>
            <div><dt>Visit types</dt><dd>{{ joinValues(profile.visitTypes) }}</dd></div>
            <div><dt>Insurance</dt><dd>{{ joinValues(profile.acceptedInsurances) }}</dd></div>
            <div><dt>Daily capacity</dt><dd>{{ profile.dailyCapacity }} visits</dd></div>
          </dl>
        </article>

        <article class="panel">
          <h4>Schedule templates</h4>
          <div *ngFor="let slot of profile.scheduleTemplates" class="list-card">
            <strong>{{ slot.dayOfWeek }}</strong>
            <p>{{ slot.startTime }} - {{ slot.endTime }}</p>
            <span>{{ slot.slotLengthMinutes }} minute slots</span>
            <span *ngIf="slot.note">{{ slot.note }}</span>
          </div>
        </article>

        <article class="panel">
          <h4>Referral patterns</h4>
          <div *ngFor="let pattern of profile.referralPatterns" class="list-card">
            <strong>{{ pattern.specialty }}</strong>
            <p>{{ pattern.rationale }}</p>
            <span>Priority {{ pattern.priority }}</span>
          </div>
        </article>
      </section>
    </section>
  `,
  styles: [`
    .doctor-detail { display: grid; gap: 20px; }
    .back-link { color: #00555c; text-decoration: none; font-weight: 600; }
    .panel, .state-panel { background: var(--panel); border: 1px solid var(--border); border-radius: 20px; padding: 24px; box-shadow: 0 12px 30px rgba(17, 34, 64, 0.06); }
    .hero { display: flex; justify-content: space-between; gap: 20px; align-items: flex-start; }
    .hero h3 { margin: 8px 0 12px; font-size: 2rem; }
    .summary { margin: 0; color: var(--muted); line-height: 1.6; }
    .meta { display: grid; gap: 10px; justify-items: end; }
    .status, .synthetic { border-radius: 999px; padding: 8px 12px; font-size: 0.85rem; }
    .status { background: #eaf6ef; color: #27613a; }
    .synthetic { background: #d9f0f2; color: #00555c; }
    .detail-grid { display: grid; gap: 16px; grid-template-columns: repeat(3, minmax(0, 1fr)); }
    dl { display: grid; gap: 12px; margin: 0; }
    dt { margin-bottom: 4px; font-size: 0.75rem; text-transform: uppercase; letter-spacing: 0.08em; color: var(--muted); }
    dd { margin: 0; color: #183248; }
    .list-card { border: 1px solid var(--border); border-radius: 14px; padding: 14px; background: #f9fbfc; }
    .list-card + .list-card { margin-top: 12px; }
    .list-card p, .list-card span { margin: 6px 0 0; color: var(--muted); }
    .error { background: #fff0f0; border-color: #f2c5c5; }
    .eyebrow { margin: 0; text-transform: uppercase; letter-spacing: 0.08em; font-size: 0.75rem; color: var(--accent); }
    @media (max-width: 960px) {
      .hero, .detail-grid { grid-template-columns: 1fr; display: grid; }
      .meta { justify-items: start; }
    }
  `]
})
export class DoctorDetailPageComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly doctorsApi = inject(DoctorsApiService);

  protected readonly doctor = signal<DoctorDetail | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal('');

  ngOnInit(): void {
    const doctorId = this.route.snapshot.paramMap.get('id');

    if (!doctorId) {
      this.errorMessage.set('Doctor id is missing from the route.');
      this.isLoading.set(false);
      return;
    }

    this.doctorsApi.getDoctor(doctorId).subscribe({
      next: (doctor) => {
        this.doctor.set(doctor);
        this.isLoading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(error.error?.title || error.message || 'Doctor detail could not be loaded.');
        this.isLoading.set(false);
      }
    });
  }

  protected joinValues(values: string[]): string {
    return values.length > 0 ? values.join(', ') : 'None listed';
  }
}

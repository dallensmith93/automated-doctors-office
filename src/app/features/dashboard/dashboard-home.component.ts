import { Component } from '@angular/core';

@Component({
  selector: 'app-dashboard-home',
  standalone: true,
  template: `
    <section class="dashboard">
      <article class="hero">
        <p class="eyebrow">Project foundation</p>
        <h3>Phase 1 is scaffold-only.</h3>
        <p>
          This workspace now reserves the shell, routing, and runtime boundaries for the clinic platform.
          Later phases will populate doctors, patients, matching, scheduling, intake, clinical support, billing,
          and governance workflows.
        </p>
      </article>

      <section class="cards">
        <article>
          <h4>Backend seam</h4>
          <p>ASP.NET Core API with layered projects, health checks, PostgreSQL configuration, and deterministic seeding.</p>
        </article>
        <article>
          <h4>Frontend seam</h4>
          <p>Standalone Angular shell organized into core, shared, and feature areas without prematurely locking feature UI.</p>
        </article>
        <article>
          <h4>Verification seam</h4>
          <p>Build, test, compose, and smoke harness contracts are defined in the Phase 1 plans and docs.</p>
        </article>
      </section>
    </section>
  `,
  styles: [`
    .dashboard { display: grid; gap: 20px; }
    .hero, .cards article { background: var(--panel); border: 1px solid var(--border); border-radius: 20px; padding: 24px; box-shadow: 0 12px 30px rgba(17, 34, 64, 0.06); }
    .hero h3 { margin: 8px 0 12px; font-size: 2rem; }
    .hero p:last-child, .cards p { color: var(--muted); line-height: 1.6; }
    .cards { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 16px; }
    .eyebrow { margin: 0; text-transform: uppercase; letter-spacing: 0.08em; font-size: 0.75rem; color: var(--accent); }
    @media (max-width: 900px) {
      .cards { grid-template-columns: 1fr; }
    }
  `]
})
export class DashboardHomeComponent {}

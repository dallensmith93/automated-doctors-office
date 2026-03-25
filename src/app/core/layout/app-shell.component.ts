import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <div class="shell">
      <aside class="rail">
        <p class="eyebrow">Phase 1 foundation</p>
        <h1>Autonomous Doctor's Office</h1>
        <nav>
          <a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{ exact: true }">Dashboard</a>
          <a routerLink="/doctors" routerLinkActive="active">Doctors</a>
          <a href="#" aria-disabled="true">Patients</a>
          <a href="#" aria-disabled="true">Scheduling</a>
        </nav>
      </aside>
      <main class="content">
        <header class="topbar">
          <div>
            <p class="eyebrow">Clinic operations shell</p>
            <h2>Clinic control surface</h2>
          </div>
          <span class="status">Synthetic-only</span>
        </header>
        <router-outlet></router-outlet>
      </main>
    </div>
  `,
  styles: [`
    .shell { display: grid; grid-template-columns: 280px 1fr; min-height: 100vh; }
    .rail { padding: 32px 24px; background: #112240; color: #f7fbff; display: flex; flex-direction: column; gap: 24px; }
    .rail h1 { margin: 0; font-size: 1.9rem; line-height: 1.1; }
    .rail nav { display: grid; gap: 10px; }
    .rail a { color: #d8e7f7; text-decoration: none; padding: 10px 12px; border-radius: 10px; background: rgba(255,255,255,0.05); }
    .rail a.active { background: rgba(217, 240, 242, 0.2); color: #ffffff; }
    .content { padding: 28px; display: grid; gap: 24px; }
    .topbar { display: flex; align-items: center; justify-content: space-between; gap: 12px; }
    .topbar h2 { margin: 6px 0 0; font-size: 1.8rem; }
    .eyebrow { margin: 0; text-transform: uppercase; letter-spacing: 0.08em; font-size: 0.75rem; color: #7d90ac; }
    .rail .eyebrow { color: #a8c1da; }
    .status { background: #d9f0f2; color: #00555c; padding: 8px 12px; border-radius: 999px; font-size: 0.9rem; }
    @media (max-width: 900px) {
      .shell { grid-template-columns: 1fr; }
      .rail { padding-bottom: 16px; }
    }
  `]
})
export class AppShellComponent {}

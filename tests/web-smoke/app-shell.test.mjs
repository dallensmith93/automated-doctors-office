import test from 'node:test';
import assert from 'node:assert/strict';
import { readFile } from 'node:fs/promises';

test('app shell template renders the shell selector', async () => {
  const template = await readFile(new URL('../../src/app/app.component.html', import.meta.url), 'utf8');
  assert.match(template, /app-shell/);
});

test('dashboard route is the default route', async () => {
  const routes = await readFile(new URL('../../src/app/app.routes.ts', import.meta.url), 'utf8');
  assert.match(routes, /path:\s*''/);
  assert.match(routes, /dashboard-home/);
});

test('doctor route is registered', async () => {
  const routes = await readFile(new URL('../../src/app/app.routes.ts', import.meta.url), 'utf8');
  assert.match(routes, /path:\s*'doctors'/);
  assert.match(routes, /doctors-page-component/);
});

test('doctor workspace includes loading and generation states', async () => {
  const component = await readFile(new URL('../../src/app/features/doctors/doctors-page.component.ts', import.meta.url), 'utf8');
  assert.match(component, /Doctor operations desk/);
  assert.match(component, /Loading doctor roster/);
  assert.match(component, /Generate doctors/);
  assert.match(component, /Open doctor profile/);
});

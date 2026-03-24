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

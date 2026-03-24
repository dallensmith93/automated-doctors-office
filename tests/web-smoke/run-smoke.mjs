import { readFile } from 'node:fs/promises';

const failures = [];

async function assertMatch(filePath, pattern, message) {
  const content = await readFile(new URL(filePath, import.meta.url), 'utf8');
  if (!pattern.test(content)) {
    failures.push(message);
  }
}

await assertMatch('../../src/app/app.component.html', /app-shell/, 'app.component.html should render app-shell.');
await assertMatch('../../src/app/app.routes.ts', /path:\s*''/, 'app.routes.ts should contain the default route.');
await assertMatch('../../src/app/app.routes.ts', /dashboard-home/, 'app.routes.ts should load the dashboard component.');

if (failures.length > 0) {
  console.error('Web smoke checks failed:');
  for (const failure of failures) {
    console.error(`- ${failure}`);
  }

  process.exit(1);
}

console.log('Web smoke checks passed.');

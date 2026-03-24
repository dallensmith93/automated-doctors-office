import { test, expect } from '@playwright/test';

test('app shell loads the scaffold dashboard', async ({ page }) => {
  await page.goto('/');
  await expect(page.getByText('Autonomous Doctor\'s Office')).toBeVisible();
  await expect(page.getByText('Phase 1 is scaffold-only.')).toBeVisible();
});

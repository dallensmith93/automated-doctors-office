import { test, expect } from '@playwright/test';

test('app shell loads the scaffold dashboard', async ({ page }) => {
  await page.goto('/');
  await expect(page.getByText('Autonomous Doctor\'s Office')).toBeVisible();
  await expect(page.getByText('Phase 1 is scaffold-only.')).toBeVisible();
});

test('doctor workspace route renders the phase 2 heading', async ({ page }) => {
  await page.goto('/doctors');
  await expect(page.getByText('Doctor operations desk')).toBeVisible();
  await expect(page.getByText('Phase 2 synthetic doctor engine')).toBeVisible();
});

test('doctor workspace loads and shows at least one seeded doctor record', async ({ page }) => {
  await page.goto('/doctors');

  await expect(page.getByRole('heading', { name: 'Doctor operations desk' })).toBeVisible();
  await expect(page.getByText('Phase 2 synthetic doctor engine')).toBeVisible();

  const doctorCards = page.locator('.doctor-card');
  await expect(doctorCards.first()).toBeVisible();
  await expect(doctorCards.first()).toContainText(/Dr\./);
  await expect(doctorCards.first()).toContainText(/Open doctor profile/);
});

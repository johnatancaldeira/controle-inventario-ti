import { chromium } from 'playwright';

const browser = await chromium.launch();
const page = await browser.newPage({ viewport: { width: 1280, height: 900 } });
await page.goto('http://localhost:5000/', { waitUntil: 'networkidle' });
await page.screenshot({ path: 'docs/dashboard.png' });
await page.goto('http://localhost:5000/Equipamentos', { waitUntil: 'networkidle' });
await page.screenshot({ path: 'docs/equipamentos.png' });
await browser.close();
console.log('screenshots ok');

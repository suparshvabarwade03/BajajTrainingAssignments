# Bajaj Finserv Product Portfolio (Training Project)

A responsive portfolio website showcasing 7 Bajaj Finserv products, built with plain HTML, CSS and JavaScript (no frameworks, no build step).

## Products
Personal Loan, Business Loan, Home Loan, Gold Loan, Loan Against Property, Fixed Deposit, Insurance.

## Features
- Responsive layout (mobile, tablet, desktop) with hamburger menu
- Category filter and product details pop-up
- Interactive EMI calculator
- FAQ, scroll animations, back-to-top button
- Accessible (keyboard, screen reader labels, reduced-motion support) and SEO meta tags

## Folder structure
```
bajaj-portfolio/
  index.html      page structure
  css/styles.css  all styling (colours are CSS variables at the top)
  js/main.js      product data, filters, modal, EMI calculator
  vercel.json     Vercel settings (security headers, caching)
```

## Run locally
Open `index.html` in a browser, or use the VS Code "Live Server" extension.

## Edit a product
Open `js/main.js` and change the `products` array at the top.

## Deploy on Vercel
**Option A - GitHub (recommended)**
1. Create a GitHub repository and upload these files (keep `index.html` at the root).
2. Go to vercel.com, sign in, click **Add New > Project** and import the repository.
3. Framework Preset: **Other**. Leave Build Command and Output Directory empty. Click **Deploy**.

**Option B - Vercel CLI**
```
npm i -g vercel
cd bajaj-portfolio
vercel --prod
```

## Disclaimer
Unofficial learning project, not affiliated with Bajaj Finserv. Product details are indicative; verify on https://www.bajajfinserv.in.

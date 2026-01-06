Project Rules – Static Restaurant Menu
1. Architecture Rules

This is a static-only project

No backend, no database, no authentication

All menu content MUST come from menu.json

JS must only read data, never hardcode menu items

2. Tech Stack Rules

Allowed:

HTML5

CSS3

Vanilla JavaScript (ES6+)

Not allowed:

React, Vue, Angular

jQuery

Build tools unless strictly optional (e.g., Vite for dev only)

3. File Structure Rules
/data/menu.json     → all menu content
/index.html         → menu page
/about.html         → restaurant info
/styles.css         → global styles
/app.js             → rendering, search, filters


No inline CSS or JS unless strictly necessary.

4. UI/UX Rules

Mobile-first design

Touch targets ≥ 44px

Sticky category navigation on mobile

Category sections clearly separated

Animations must be subtle and optional

Support prefers-reduced-motion

5. Accessibility Rules

Semantic HTML (header, nav, main, section)

Keyboard navigation for:

Category nav

Menu items

Modal open/close

Modal must trap focus and restore focus on close

Color contrast ≥ WCAG AA

6. Performance Rules

No heavy libraries

Lazy-load images

Use modern image formats when possible

JS bundle should stay small and readable

Lighthouse mobile performance target ≥ 90

7. Data Rules (menu.json)

Each menu item must support:

id

name

description

price OR variants

tags (V, VG, GF, N)

spice (0–3)

Optional: image, allergens, featured

No UI logic inside the JSON.

8. Maintainability Rules

Adding or removing menu items must not require JS changes

New categories auto-render

Code must be commented where logic is non-obvious

Avoid duplication in styles and JS

9. SEO & Metadata Rules

One <h1> per page

Meaningful <title> and meta description

Static OpenGraph tags

Restaurant info visible in footer

10. Non-Goals (Strict)

No ordering

No payments

No login

No admin panel
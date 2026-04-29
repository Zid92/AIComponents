# GenUI Project Guide

## Project Goal

GenUI converts natural language prompts into UI component code (`HTML + Tailwind`) and lets you iteratively edit generated output using additional instructions.

## Core Capabilities

- Prompt-to-component generation.
- Edit existing component using session-based refinement.
- Instant preview in browser.
- View generated HTML with syntax highlighting.
- Clear current work and start fresh.
- Explicit failure mode when model output is not usable.

## Typical Workflow

1. Write initial prompt in `Describe component`.
2. Click `Generate`.
3. Inspect preview and code.
4. Write update request in `Edit instruction`.
5. Click `Edit`.
6. Repeat until result is acceptable.
7. Click `Clear` to start a new component.

## Prompting Guidance

Use concrete requirements:

- Structure: what blocks must exist.
- Visual style: colors, spacing, typography, borders.
- Behavior: hover/focus/responsive expectations.
- Constraints: no external images/scripts, inline SVG for icons.

## Human-Friendly Prompt Examples

- `Сделай карточку тарифа Pro с ценой $29, списком фич и кнопкой Start free trial.`
- `Create a dashboard stats row with 3 KPI cards: Users, Revenue, Conversion.`
- `Сделай alert success с иконкой и кнопкой закрытия.`
- `Build a compact login form with clear labels and focus states.`

## Human-Friendly Edit Examples

- `Сделай компонент более компактным для mobile.`
- `Change palette to emerald and slate.`
- `Добавь более заметный hover на основной кнопке.`
- `Increase heading size and improve spacing hierarchy.`

## Strict AI Prompt Examples (High-Control)

### Strict Pricing Card (Pure HTML)

```text
Return ONLY a single valid HTML snippet (no JSON, no markdown, no explanation).
Use Tailwind utility classes only.

Create one pricing card component for plan "Pro" with this exact structure and styling:

Structure (top to bottom):
1) Top-right badge: text "Most popular"
2) Plan title: "Pro"
3) Price row: "$29/mo"
4) Feature list: exactly 5 bullet items
5) Primary CTA button: "Start free trial"
6) Helper text under button: short subtle line

Design requirements:
- Card container: max-w-sm, bg-slate-900, border-violet-500/50, rounded-2xl, shadow-violet glow.
- Hover on card and button.
- Strong typography hierarchy.

Hard constraints:
- No <html>/<head>/<body>
- No scripts
- No React/JSX
- No external images
- Inline SVG only for icons
```

### Strict Hero Section (Pure HTML)

```text
Return ONLY a single valid HTML snippet (no JSON, no markdown, no explanation).
Use Tailwind utility classes only.

Create a SaaS hero section with:
- dark container, border, rounded corners, large padding
- "New" badge
- heading + subheading
- exactly 2 CTA buttons
- hover states on both buttons
- responsive stacking for small screens
```

### Strict Alert (Pure HTML)

```text
Return ONLY a single valid HTML snippet (no JSON, no markdown, no explanation).
Use Tailwind utility classes only.

Create a success alert with:
- green-themed container (background + border)
- inline SVG check icon
- title + description
- close button with visible hover state
```

## Failure Handling

- If model output is invalid or not renderable, backend returns `422`.
- UI shows an error instead of fake fallback success.

## Run And Verify

### Start backend

```bash
dotnet run --project backend/GenUI.Api.csproj
```

### Start frontend

```bash
cd frontend
npm run dev
```

### Test commands

```bash
dotnet test backend/tests/GenUI.Api.Tests/GenUI.Api.Tests.csproj
cd frontend && npm run test && npm run build
```

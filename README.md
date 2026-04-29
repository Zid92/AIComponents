# GenUI

GenUI is a local UI component generator that turns text prompts into renderable HTML + Tailwind snippets, with live preview and iterative edits.

## Stack

- Backend: .NET 8 Web API
- Frontend: React + Tailwind + Vite
- AI: Ollama (`Randomblock1/nemotron-nano:8b` by default in backend service)

## What The App Provides

- Generate components from free-form prompts (`POST /api/generate`).
- Update previously generated component via edit instructions (`POST /api/edit` with `sessionId`).
- Live preview in `iframe` and syntax-highlighted HTML block.
- Clear/reset UI state to start a new component from scratch.
- Loading state while waiting for model response.
- Explicit validation errors (`422`) when model output is not usable.

## Installation

### 1) Prerequisites

- Windows/macOS/Linux with:
  - .NET 8 SDK
  - Node.js 18+
  - npm 9+
  - Ollama

### 2) Install AI model

1. Install Ollama and pull model:
   - `ollama pull Randomblock1/nemotron-nano:8b`

### 3) Install frontend dependencies

```bash
cd frontend
npm install
```

## Run Project

### Backend

```bash
dotnet run --project backend/GenUI.Api.csproj
```

Backend URL: `http://localhost:5000`

### Frontend

```bash
cd frontend
npm run dev
```

Frontend URL: `http://127.0.0.1:5173`

## How To Work With It

1. Enter component description in **Describe component**.
2. Click **Generate**.
3. Review preview + HTML block.
4. Enter refinement in **Edit instruction**.
5. Click **Edit** to update current component.
6. Click **Clear** to reset and start a new session.

## API

- `POST /api/generate`
  - body: `{ "userPrompt": "..." }`
  - success: `{ component_name, html, explanation, sessionId }`
- `POST /api/edit`
  - body: `{ "sessionId": "...", "editPrompt": "..." }`
  - success: `{ component_name, html, explanation, sessionId }`

### Error Behavior

- If model output is invalid/unusable, API returns `422` with `ProblemDetails`.
- Frontend displays error text instead of pretending success.

## Validation And Checks

### Backend

```bash
dotnet test backend/tests/GenUI.Api.Tests/GenUI.Api.Tests.csproj
```

### Frontend

```bash
cd frontend
npm run test
npm run build
```

## Git Push Preparation

This folder currently has no initialized git repository. To prepare and push:

```bash
cd c:\Users\User\source\repos\AIComponents
git init
git add .
git commit -m "Initialize GenUI project with docs and setup"
git branch -M main
git remote add origin <YOUR_REPO_URL>
git push -u origin main
```

If you already have a remote repo, skip `git init` and `git remote add`.

## More Docs

- Full project guide and prompt examples: `PROJECT_GUIDE.md`

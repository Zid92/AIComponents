import type { GeneratedComponent } from "../types";

const API_BASE = "http://localhost:5000/api";

async function request<T>(path: string, body: unknown): Promise<T> {
  const response = await fetch(`${API_BASE}${path}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(body)
  });

  if (!response.ok) {
    let message = `Request failed with status ${response.status}`;
    const text = await response.text();
    if (text) {
      try {
        const parsed = JSON.parse(text) as { title?: string; detail?: string };
        message = parsed.detail || parsed.title || text;
      } catch {
        message = text;
      }
    }

    throw new Error(message);
  }

  return (await response.json()) as T;
}

export async function generateComponent(userPrompt: string): Promise<GeneratedComponent> {
  return await request<GeneratedComponent>("/generate", { userPrompt });
}

export async function editComponent(sessionId: string, editPrompt: string): Promise<GeneratedComponent> {
  return await request<GeneratedComponent>("/edit", { sessionId, editPrompt });
}

import { useState } from "react";
import CodePane from "./components/CodePane";
import PreviewPane from "./components/PreviewPane";
import PromptForm from "./components/PromptForm";
import { editComponent, generateComponent } from "./services/api";
import type { GeneratedComponent } from "./types";

const emptyComponent: GeneratedComponent = {
  component_name: "",
  html: "",
  explanation: "",
  sessionId: ""
};

export default function App() {
  const [data, setData] = useState<GeneratedComponent>(emptyComponent);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  async function handleGenerate(prompt: string) {
    setLoading(true);
    setError("");
    try {
      setData(await generateComponent(prompt));
    } catch (e) {
      setError((e as Error).message);
    } finally {
      setLoading(false);
    }
  }

  async function handleEdit(prompt: string) {
    if (!data.sessionId) {
      return;
    }

    setLoading(true);
    setError("");
    try {
      setData(await editComponent(data.sessionId, prompt));
    } catch (e) {
      setError((e as Error).message);
    } finally {
      setLoading(false);
    }
  }

  function handleClear() {
    setData(emptyComponent);
    setError("");
  }

  return (
    <main className="mx-auto grid min-h-screen max-w-7xl gap-6 p-6 lg:grid-cols-3">
      <div className="space-y-4">
        <h1 className="text-2xl font-bold">GenUI</h1>
        <p className="text-sm text-slate-300">Generate Tailwind components with local Nemotron via Ollama.</p>
        {loading && (
          <div className="flex items-center gap-2 rounded-md border border-cyan-500/40 bg-cyan-500/10 p-2 text-sm text-cyan-200">
            <span className="h-3 w-3 animate-spin rounded-full border-2 border-cyan-300 border-t-transparent" />
            Waiting for AI response...
          </div>
        )}
        <PromptForm
          onGenerate={handleGenerate}
          onEdit={handleEdit}
          onClear={handleClear}
          canEdit={Boolean(data.sessionId)}
          loading={loading}
        />
        {error && <p className="rounded-md border border-rose-400/50 bg-rose-500/10 p-3 text-sm text-rose-300">{error}</p>}
      </div>
      <div className="lg:col-span-2 space-y-4">
        <h2 className="text-lg font-semibold">{data.component_name || "Preview"}</h2>
        <PreviewPane html={data.html} />
        <CodePane html={data.html} explanation={data.explanation} />
      </div>
    </main>
  );
}

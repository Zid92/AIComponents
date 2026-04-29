import { useState } from "react";

interface PromptFormProps {
  onGenerate: (prompt: string) => Promise<void>;
  onEdit: (prompt: string) => Promise<void>;
  onClear: () => void;
  canEdit: boolean;
  loading: boolean;
}

export default function PromptForm({ onGenerate, onEdit, onClear, canEdit, loading }: PromptFormProps) {
  const [prompt, setPrompt] = useState("");
  const [editPrompt, setEditPrompt] = useState("");

  return (
    <section className="space-y-4 rounded-xl border border-slate-700 bg-slate-900/80 p-4">
      <div>
        <label className="mb-2 block text-sm font-medium">Describe component</label>
        <textarea
          className="h-28 w-full rounded-md border border-slate-700 bg-slate-950 p-3 text-sm outline-none focus:border-cyan-400"
          value={prompt}
          onChange={(e) => setPrompt(e.target.value)}
          placeholder="Карточка товара в стиле ArmTech с неоновой синей рамкой"
        />
      </div>
      <button
        className="rounded-md bg-cyan-500 px-4 py-2 font-medium text-slate-900 disabled:opacity-50"
        onClick={() => onGenerate(prompt)}
        disabled={loading || !prompt.trim()}
      >
        {loading ? "Working..." : "Generate"}
      </button>

      <div>
        <label className="mb-2 block text-sm font-medium">Edit instruction</label>
        <input
          className="w-full rounded-md border border-slate-700 bg-slate-950 p-3 text-sm outline-none focus:border-emerald-400"
          value={editPrompt}
          onChange={(e) => setEditPrompt(e.target.value)}
          placeholder="А теперь сделай ее красной и чуть крупнее"
        />
      </div>
      <button
        className="rounded-md bg-emerald-500 px-4 py-2 font-medium text-slate-900 disabled:opacity-50"
        onClick={() => onEdit(editPrompt)}
        disabled={loading || !canEdit || !editPrompt.trim()}
      >
        {loading ? "Working..." : "Edit"}
      </button>
      <button
        className="rounded-md bg-slate-600 px-4 py-2 font-medium text-slate-100 disabled:opacity-50"
        onClick={() => {
          setPrompt("");
          setEditPrompt("");
          onClear();
        }}
        disabled={loading}
      >
        Clear
      </button>
    </section>
  );
}

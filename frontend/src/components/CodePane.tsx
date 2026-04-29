import { atomOneDark } from "react-syntax-highlighter/dist/esm/styles/hljs";
import { Light as SyntaxHighlighter } from "react-syntax-highlighter";

interface CodePaneProps {
  html: string;
  explanation: string;
}

export default function CodePane({ html, explanation }: CodePaneProps) {
  return (
    <section className="space-y-3 rounded-xl border border-slate-700 bg-slate-900/80 p-4">
      <h3 className="text-sm font-semibold uppercase tracking-wide text-slate-300">Generated HTML</h3>
      <SyntaxHighlighter language="html" style={atomOneDark} customStyle={{ borderRadius: "0.75rem" }}>
        {html || "<!-- Generated html appears here -->"}
      </SyntaxHighlighter>
      <p className="text-sm text-slate-300">{explanation || "Explanation appears here."}</p>
    </section>
  );
}

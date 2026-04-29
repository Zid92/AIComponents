import DOMPurify from "dompurify";

interface PreviewPaneProps {
  html: string;
}

export default function PreviewPane({ html }: PreviewPaneProps) {
  const safeHtml = DOMPurify.sanitize(html);
  const srcDoc = `
    <html>
      <head>
        <script src="https://cdn.tailwindcss.com"></script>
      </head>
      <body class="min-h-screen bg-slate-100 p-6 flex items-center justify-center">
        ${safeHtml}
      </body>
    </html>
  `;

  return (
    <section className="rounded-xl border border-slate-700 bg-white">
      <iframe title="preview" className="h-80 w-full rounded-xl" sandbox="allow-scripts" srcDoc={srcDoc} />
    </section>
  );
}

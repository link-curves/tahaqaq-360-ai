import type { Metadata } from "next";
import { plexArabic } from "../fonts";
import "../globals.css";

export const metadata: Metadata = { title: "Tahaqaq 360 — Admin", robots: { index: false } };

/** Admin shell: Arabic, right to left, never indexed by search engines. */
export default function AdminLayout({ children }: LayoutProps<"/admin">) {
  return (
    <html lang="ar" dir="rtl" className={`${plexArabic.variable} h-full antialiased`}>
      <body className="min-h-full flex flex-col bg-neutral-50 font-sans">{children}</body>
    </html>
  );
}

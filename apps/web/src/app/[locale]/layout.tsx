import type { Metadata } from "next";
import { notFound } from "next/navigation";
import { directionOf, isLocale, locales } from "@/lib/locales";
import { messages } from "@/lib/messages";
import { plexArabic } from "../fonts";
import "../globals.css";

/** Builds /ar and /en ahead of time. */
export function generateStaticParams() {
  return locales.map((locale) => ({ locale }));
}

export async function generateMetadata({ params }: LayoutProps<"/[locale]">): Promise<Metadata> {
  const { locale } = await params;
  const text = isLocale(locale) ? messages[locale] : messages.ar;
  return { title: text.siteName, description: text.tagline };
}

/** Public site shell: sets the language and the reading direction (right to left for Arabic). */
export default async function PublicLayout({ children, params }: LayoutProps<"/[locale]">) {
  const { locale } = await params;
  if (!isLocale(locale)) {
    notFound();
  }
  return (
    <html lang={locale} dir={directionOf(locale)} className={`${plexArabic.variable} h-full antialiased`}>
      <body className="min-h-full flex flex-col font-sans">{children}</body>
    </html>
  );
}

import Link from "next/link";
import { Suspense } from "react";
import { publicApi } from "@/lib/api";
import { isLocale, type Locale } from "@/lib/locales";
import { messages } from "@/lib/messages";

/** The verdict scale, read live from the .NET API (proves the public path works end to end). */
async function VerdictScale({ locale }: { locale: Locale }) {
  const { data, error } = await publicApi().GET("/api/v1/verdicts", { params: { query: { locale } } });
  if (error || !data) {
    return <p className="text-red-700">{messages[locale].apiUnavailable}</p>;
  }
  return (
    <ol className="grid gap-2 sm:grid-cols-2">
      {data.map((verdict) => (
        <li key={verdict.code} className="rounded-lg border border-neutral-200 p-3">
          <p className="font-semibold">{verdict.label}</p>
          <p className="text-sm text-neutral-600">{verdict.description}</p>
        </li>
      ))}
    </ol>
  );
}

/** Home page placeholder: name, tagline, language switch and the verdict scale. */
export default async function HomePage({ params }: PageProps<"/[locale]">) {
  const { locale: raw } = await params;
  const locale: Locale = isLocale(raw) ? raw : "ar";
  const text = messages[locale];
  return (
    <main className="mx-auto w-full max-w-3xl flex-1 p-6">
      <header className="mb-8 flex items-baseline justify-between gap-4">
        <div>
          <h1 className="text-3xl font-semibold">{text.siteName}</h1>
          <p className="text-neutral-600">{text.tagline}</p>
        </div>
        <Link href={locale === "ar" ? "/en" : "/ar"} className="text-sm underline">
          {text.otherLanguage}
        </Link>
      </header>
      <h2 className="mb-3 text-xl font-semibold">{text.verdictScaleTitle}</h2>
      <Suspense fallback={<p>{text.loading}</p>}>
        <VerdictScale locale={locale} />
      </Suspense>
    </main>
  );
}

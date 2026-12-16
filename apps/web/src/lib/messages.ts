import type { Locale } from "./locales";

/**
 * Every public-site UI string, in one place per language, so moving to a full
 * translation tool later is a copy, not a hunt through components.
 */
export const messages = {
  ar: {
    siteName: "تحقق 360",
    tagline: "منصة عربية لتدقيق المعلومات والتربية الإعلامية",
    verdictScaleTitle: "سلّم التقييم",
    loading: "جارٍ التحميل…",
    apiUnavailable: "تعذّر الاتصال بالخادم.",
    otherLanguage: "English",
  },
  en: {
    siteName: "Tahaqaq 360",
    tagline: "An Arabic-first fact-checking and media literacy platform",
    verdictScaleTitle: "Our verdict scale",
    loading: "Loading…",
    apiUnavailable: "Could not reach the server.",
    otherLanguage: "العربية",
  },
} satisfies Record<Locale, Record<string, string>>;

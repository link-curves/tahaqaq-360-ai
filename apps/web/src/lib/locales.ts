/** The languages the public site is published in. Arabic first: it is the default. */
export const locales = ["ar", "en"] as const;

/** One of the site languages, e.g. "ar". */
export type Locale = (typeof locales)[number];

/** True when the URL part is one of our languages, e.g. "en" yes, "fr" no. */
export function isLocale(value: string): value is Locale {
  return (locales as readonly string[]).includes(value);
}

/** Text direction for a language: Arabic reads right to left. */
export function directionOf(locale: Locale): "rtl" | "ltr" {
  return locale === "ar" ? "rtl" : "ltr";
}

import { IBM_Plex_Sans_Arabic } from "next/font/google";

/** One font that reads well in both Arabic and English. */
export const plexArabic = IBM_Plex_Sans_Arabic({
  subsets: ["arabic", "latin"],
  weight: ["400", "600"],
  variable: "--font-plex-arabic",
});

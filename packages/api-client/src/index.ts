import createClient from "openapi-fetch";
import type { components, paths } from "./schema";

/**
 * Creates a typed client for the Tahaqaq API.
 * Every URL, query parameter and answer shape is checked by TypeScript against the
 * API's OpenAPI file, so a backend change that breaks the frontend fails the build.
 *
 * Example: `await createApiClient(url).GET("/api/v1/verdicts", { params: { query: { locale: "en" } } })`
 */
export function createApiClient(baseUrl: string, accessToken?: string) {
  return createClient<paths>({
    baseUrl,
    headers: accessToken ? { Authorization: `Bearer ${accessToken}` } : undefined,
  });
}

/** One verdict, already in one language. */
export type Verdict = components["schemas"]["VerdictModel"];

/** The logged-in caller and their Tahaqaq roles. */
export type CurrentUser = components["schemas"]["CurrentUserModel"];

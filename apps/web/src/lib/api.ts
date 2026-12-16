import "server-only";
import { createApiClient } from "@tahaqaq/api-client";
import { getAccessToken } from "@/auth";

/** Address of the .NET API. Aspire sets it locally; hosting settings set it in production. */
function apiBaseUrl(): string {
  return process.env.API_BASE_URL ?? "http://localhost:5000";
}

/** A client for public endpoints (no login needed), e.g. the verdict scale. */
export function publicApi() {
  return createApiClient(apiBaseUrl());
}

/**
 * A client that calls the API as the logged-in user. The Keycloak ticket is read on the
 * server from the encrypted session cookie; it never reaches browser JavaScript.
 */
export async function userApi() {
  return createApiClient(apiBaseUrl(), await getAccessToken());
}

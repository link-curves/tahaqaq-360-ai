import NextAuth from "next-auth";
import type { JWT } from "next-auth/jwt";
import { getToken } from "next-auth/jwt";
import Keycloak from "next-auth/providers/keycloak";
import { headers } from "next/headers";

/** Staff roles allowed into /admin. The API checks the same roles again on every call. */
export const staffRoles = ["moderator", "admin", "super_admin"];

/** Reads the role list Keycloak adds to the ticket ("roles" claim). */
function rolesFromProfile(profile: unknown): string[] {
  const roles = (profile as { roles?: unknown } | undefined)?.roles;
  return Array.isArray(roles) ? roles.filter((role): role is string => typeof role === "string") : [];
}

/**
 * Swaps an expired Keycloak ticket for a fresh one (tickets live 5 minutes).
 * On failure the session is marked so the user is asked to log in again.
 */
async function refreshAccessToken(token: JWT): Promise<JWT> {
  const response = await fetch(`${process.env.AUTH_KEYCLOAK_ISSUER}/protocol/openid-connect/token`, {
    method: "POST",
    headers: { "Content-Type": "application/x-www-form-urlencoded" },
    body: new URLSearchParams({
      grant_type: "refresh_token",
      client_id: process.env.AUTH_KEYCLOAK_ID ?? "",
      client_secret: process.env.AUTH_KEYCLOAK_SECRET ?? "",
      refresh_token: token.refreshToken ?? "",
    }),
  });
  if (!response.ok) {
    return { ...token, error: "RefreshFailed" };
  }
  const fresh = (await response.json()) as { access_token: string; expires_in: number; refresh_token?: string };
  return {
    ...token,
    accessToken: fresh.access_token,
    expiresAt: Math.floor(Date.now() / 1000) + fresh.expires_in,
    refreshToken: fresh.refresh_token ?? token.refreshToken,
    error: undefined,
  };
}

export const { handlers, auth, signIn, signOut } = NextAuth({
  providers: [Keycloak],
  session: { strategy: "jwt" },
  callbacks: {
    // The session cookie (encrypted, http-only) keeps the Keycloak tickets.
    async jwt({ token, account, profile }) {
      if (account) {
        return {
          ...token,
          accessToken: account.access_token,
          refreshToken: account.refresh_token,
          expiresAt: account.expires_at,
          roles: rolesFromProfile(profile),
        };
      }
      if (token.expiresAt && Date.now() / 1000 < token.expiresAt - 30) {
        return token;
      }
      return refreshAccessToken(token);
    },
    // What pages see: name and roles only. The access ticket is deliberately left out.
    async session({ session, token }) {
      session.user.roles = token.roles ?? [];
      session.error = token.error;
      return session;
    },
  },
});

/** Reads the Keycloak access ticket on the server only, for calls to the .NET API. */
export async function getAccessToken(): Promise<string | undefined> {
  const token = await getToken({
    req: { headers: await headers() },
    secret: process.env.AUTH_SECRET,
    secureCookie: process.env.AUTH_URL?.startsWith("https://") ?? false,
  });
  return token?.accessToken;
}

declare module "next-auth" {
  interface Session {
    error?: string;
    user: { roles: string[] } & import("next-auth").DefaultSession["user"];
  }
}

declare module "next-auth/jwt" {
  interface JWT {
    accessToken?: string;
    refreshToken?: string;
    expiresAt?: number;
    roles?: string[];
    error?: string;
  }
}

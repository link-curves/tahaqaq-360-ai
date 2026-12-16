import { NextResponse } from "next/server";
import { auth, staffRoles } from "@/auth";

/**
 * Comfort check before /admin pages render: no login, go log in; logged in but not
 * staff, go home. This is not the lock: the .NET API checks the ticket and role on
 * every call, whatever this page shows.
 */
export const proxy = auth((request) => {
  const roles = request.auth?.user?.roles ?? [];
  if (!request.auth || request.auth.error) {
    const login = new URL("/api/auth/signin", request.nextUrl.origin);
    login.searchParams.set("callbackUrl", request.nextUrl.href);
    return NextResponse.redirect(login);
  }
  if (!roles.some((role) => staffRoles.includes(role))) {
    return NextResponse.redirect(new URL("/ar", request.nextUrl.origin));
  }
  return NextResponse.next();
});

export const config = {
  matcher: ["/admin/:path*"],
};

import type { ReactNode } from "react";
import { Navigate } from "react-router";
import { useSession } from "./SessionContext";

/** Redirects to sign-in when no session is active. Wraps every route past the sign-in screen. */
export function RequireSession({ children }: { children: ReactNode }) {
  const { session } = useSession();
  if (session === null) {
    return <Navigate to="/sign-in" replace />;
  }
  return children;
}

/**
 * Redirects away from the sign-in screen once a session exists — both right after a
 * successful sign-in and for a signed-in user who navigates back to `/sign-in` directly.
 */
export function RedirectIfSignedIn({ children }: { children: ReactNode }) {
  const { session } = useSession();
  if (session !== null) {
    return <Navigate to="/" replace />;
  }
  return children;
}

/**
 * Blocks a route the signed-in session lacks the scope for, identically to the route not
 * existing (FR-007) — it redirects home rather than showing a permission-denied page.
 */
export function RequireScopes({ scopes, children }: { scopes: string[]; children: ReactNode }) {
  const { hasScopes } = useSession();
  if (!hasScopes(...scopes)) {
    return <Navigate to="/" replace />;
  }
  return children;
}

/**
 * Renders its children only when the signed-in session holds every given scope; otherwise
 * renders nothing. Used to hide a single action control rather than an entire route (FR-006).
 */
export function Can({ scopes, children }: { scopes: string[]; children: ReactNode }) {
  const { hasScopes } = useSession();
  return hasScopes(...scopes) ? children : null;
}

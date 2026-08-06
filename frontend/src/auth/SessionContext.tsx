import { createContext, useCallback, useContext, useEffect, useMemo, useState } from "react";
import type { ReactNode } from "react";
import { apiClient, setAuthToken, setUnauthenticatedHandler } from "@/api/client";
import { resolveRoleToken, type Role } from "./roles";

/** The signed-in role and the profile/scopes resolved for it from `GET /api/v1/me`. */
export interface Session {
  role: Role;
  token: string;
  userId: string;
  displayName: string;
  department: string;
  employeeId: string | null;
  scopes: string[];
}

interface CurrentUserResponse {
  userId: string;
  displayName: string;
  department: string;
  employeeId: string | null;
  scopes: string[];
  isSimulated: boolean;
}

const STORAGE_KEY = "skillmatrix.session";

function readStoredSession(): Session | null {
  const raw = sessionStorage.getItem(STORAGE_KEY);
  if (raw === null) {
    return null;
  }
  try {
    return JSON.parse(raw) as Session;
  } catch {
    return null;
  }
}

interface SessionContextValue {
  session: Session | null;
  isSigningIn: boolean;
  signInError: string | null;
  signIn: (role: Role) => Promise<void>;
  signOut: () => void;
  /** Returns whether the session holds every scope in the given list. */
  hasScopes: (...scopes: string[]) => boolean;
}

const SessionContext = createContext<SessionContextValue | null>(null);

/** Provides the signed-in session to the whole application, restoring it from storage on load. */
export function SessionProvider({ children }: { children: ReactNode }) {
  // The token is set synchronously here, during the initializer, rather than in a useEffect —
  // an effect runs after children have already mounted, and a child's data query can fire its
  // request in that window with no token yet attached, drawing a spurious Unauthenticated
  // response that then signs the user back out.
  const [session, setSession] = useState<Session | null>(() => {
    const restored = readStoredSession();
    setAuthToken(restored?.token ?? null);
    return restored;
  });
  const [isSigningIn, setIsSigningIn] = useState(false);
  const [signInError, setSignInError] = useState<string | null>(null);

  useEffect(() => {
    setAuthToken(session?.token ?? null);
  }, [session]);

  const signOut = useCallback(() => {
    sessionStorage.removeItem(STORAGE_KEY);
    setAuthToken(null);
    setSession(null);
  }, []);

  useEffect(() => {
    setUnauthenticatedHandler(signOut);
    return () => setUnauthenticatedHandler(null);
  }, [signOut]);

  const signIn = useCallback(async (role: Role) => {
    const token = resolveRoleToken(role);
    if (token === undefined || token.length === 0) {
      setSignInError("page.signIn.missingToken");
      return;
    }

    setIsSigningIn(true);
    setSignInError(null);
    setAuthToken(token);

    try {
      const me = await apiClient.get<CurrentUserResponse>("/api/v1/me");
      if (me === null) {
        setSignInError("page.signIn.error");
        setAuthToken(null);
        return;
      }

      const nextSession: Session = {
        role,
        token,
        userId: me.userId,
        displayName: me.displayName,
        department: me.department,
        employeeId: me.employeeId,
        scopes: me.scopes,
      };

      sessionStorage.setItem(STORAGE_KEY, JSON.stringify(nextSession));
      setSession(nextSession);
    } catch {
      setAuthToken(null);
      setSignInError("page.signIn.error");
    } finally {
      setIsSigningIn(false);
    }
  }, []);

  const hasScopes = useCallback(
    (...scopes: string[]) => scopes.every((scope) => session?.scopes.includes(scope) ?? false),
    [session],
  );

  const value = useMemo(
    () => ({ session, isSigningIn, signInError, signIn, signOut, hasScopes }),
    [session, isSigningIn, signInError, signIn, signOut, hasScopes],
  );

  return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>;
}

/** Reads the current session context. Throws when used outside a `SessionProvider`. */
export function useSession(): SessionContextValue {
  const value = useContext(SessionContext);
  if (value === null) {
    throw new Error("useSession must be used within a SessionProvider");
  }
  return value;
}

import { type Envelope, ResponseCode } from "./envelope";
import type { FieldError } from "./envelope";

/** One record that stands in the way of a blocked deactivation or deletion. */
export interface BlockingReference {
  entityType: string;
  count: number;
}

/** Thrown for any envelope whose response code is not a success code. */
export class ApiError extends Error {
  readonly responseCode: ResponseCode;
  readonly errors: FieldError[] | null;
  readonly data: unknown;

  constructor(responseCode: ResponseCode, message: string, errors: FieldError[] | null, data: unknown) {
    super(message);
    this.responseCode = responseCode;
    this.errors = errors;
    this.data = data;
  }

  /** The blocking references a business-rule refusal carries, when it carries any. */
  get blockingReferences(): BlockingReference[] | null {
    const data = this.data as { blockingReferences?: BlockingReference[] } | null;
    return data?.blockingReferences ?? null;
  }
}

const SUCCESS_CODES = new Set([
  ResponseCode.Success,
  ResponseCode.Created,
  ResponseCode.Accepted,
  ResponseCode.NoContent,
]);

let authToken: string | null = null;
let onUnauthenticated: (() => void) | null = null;

/** Sets the bearer token presented on every subsequent request, or clears it when null. */
export function setAuthToken(token: string | null): void {
  authToken = token;
}

/** Registers the callback invoked when any response carries an `Unauthenticated` outcome. */
export function setUnauthenticatedHandler(handler: (() => void) | null): void {
  onUnauthenticated = handler;
}

const baseUrl = import.meta.env.VITE_API_BASE_URL as string;

/** Builds a query string from a parameter bag, skipping undefined and null values. */
export function toQueryString<T extends object>(params: T): string {
  const search = new URLSearchParams();
  for (const [key, value] of Object.entries(params) as Array<[string, string | number | boolean | undefined | null]>) {
    if (value !== undefined && value !== null) {
      search.set(key, String(value));
    }
  }
  const query = search.toString();
  return query.length > 0 ? `?${query}` : "";
}

async function request<T>(path: string, init?: RequestInit): Promise<T | null> {
  const headers = new Headers(init?.headers);
  headers.set("Accept", "application/json");
  if (init?.body !== undefined) {
    headers.set("Content-Type", "application/json");
  }
  if (authToken !== null) {
    headers.set("Authorization", `Bearer ${authToken}`);
  }

  const response = await fetch(`${baseUrl}${path}`, { ...init, headers });
  // A 204 (hard-delete success) carries no body per HTTP semantics, even though the backend's
  // envelope conceptually has one — `response.json()` throws on an empty body, so read as text
  // first and only parse when there is something to parse.
  const rawBody = await response.text();
  const envelope: Envelope<T> =
    rawBody.length > 0
      ? (JSON.parse(rawBody) as Envelope<T>)
      : { responseCode: ResponseCode.NoContent, message: "response.noContent", data: null, errors: null };

  if (envelope.responseCode === ResponseCode.Unauthenticated) {
    onUnauthenticated?.();
  }

  if (!SUCCESS_CODES.has(envelope.responseCode)) {
    throw new ApiError(envelope.responseCode, envelope.message, envelope.errors, envelope.data);
  }

  return envelope.data;
}

export const apiClient = {
  get: <T>(path: string) => request<T>(path, { method: "GET" }),
  post: <T>(path: string, body?: unknown) =>
    request<T>(path, { method: "POST", body: body === undefined ? undefined : JSON.stringify(body) }),
  put: <T>(path: string, body?: unknown) =>
    request<T>(path, { method: "PUT", body: body === undefined ? undefined : JSON.stringify(body) }),
  /** A hard delete carries no body; the row version travels in the `If-Match` header instead. */
  delete: <T>(path: string, rowVersion: string) =>
    request<T>(path, { method: "DELETE", headers: { "If-Match": rowVersion } }),
};

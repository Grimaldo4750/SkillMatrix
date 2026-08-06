/** The stable, never-renumbered response codes every API envelope carries (Principle VII). */
export enum ResponseCode {
  Success = 0,
  Created = 1,
  Accepted = 2,
  NoContent = 3,
  ValidationFailed = 100,
  Unauthenticated = 101,
  Forbidden = 102,
  NotFound = 103,
  Conflict = 104,
  BusinessRuleViolation = 105,
  RateLimited = 106,
  UnexpectedError = 500,
  DependencyUnavailable = 501,
}

/** One field-level error, carrying a translation key rather than a human-readable sentence. */
export interface FieldError {
  field: string;
  message: string;
}

/** The uniform response shape every endpoint returns, success and failure alike. */
export interface Envelope<T> {
  responseCode: ResponseCode;
  message: string;
  data: T | null;
  errors: FieldError[] | null;
}

/** One page of a paged list response's `data`. */
export interface Page<T> {
  items: T[];
  totalCount: number;
  pageIndex: number;
  pageSize: number;
}

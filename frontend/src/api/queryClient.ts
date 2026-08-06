import { QueryClient } from "@tanstack/react-query";
import { ApiError } from "./client";
import { ResponseCode } from "./envelope";

/** The shared TanStack Query client every screen's data fetching and caching goes through. */
export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: (failureCount, error) => {
        if (error instanceof ApiError && error.responseCode === ResponseCode.Unauthenticated) {
          return false;
        }
        return failureCount < 2;
      },
      staleTime: 30_000,
    },
    mutations: {
      retry: false,
    },
  },
});

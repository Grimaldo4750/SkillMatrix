import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { apiClient, toQueryString } from "@/api/client";
import type { Page } from "@/api/envelope";
import type { ReasonedRequest } from "@/lib/catalogSchema";

export interface CatalogListParams {
  pageIndex?: number;
  pageSize?: number;
  search?: string;
  isActive?: boolean;
  parentId?: string;
  sortBy?: string;
  sortDirection?: "asc" | "desc";
}

/**
 * Builds the uniform set of list/read/create/update/deactivate/activate/delete hooks for one
 * catalog resource, matching the seven operations in
 * `001-training-backend-foundation/contracts/catalog-operations.md`. Every resource's screens
 * consume this instead of hand-writing the same TanStack Query wiring 25 times.
 */
export function createCatalogQueries<TEntity, TCreate, TUpdate>(resourcePath: string, queryKey: string) {
  function useList(params: CatalogListParams) {
    return useQuery({
      queryKey: [queryKey, "list", params],
      queryFn: () => apiClient.get<Page<TEntity>>(`/api/v1/${resourcePath}${toQueryString(params)}`),
    });
  }

  function useById(id: string | undefined) {
    return useQuery({
      queryKey: [queryKey, "byId", id],
      queryFn: () => apiClient.get<TEntity>(`/api/v1/${resourcePath}/${id}`),
      enabled: id !== undefined,
    });
  }

  function useCreate() {
    const client = useQueryClient();
    return useMutation({
      mutationFn: (body: TCreate) => apiClient.post<TEntity>(`/api/v1/${resourcePath}`, body),
      onSuccess: () => void client.invalidateQueries({ queryKey: [queryKey, "list"] }),
    });
  }

  function useUpdate() {
    const client = useQueryClient();
    return useMutation({
      mutationFn: ({ id, body }: { id: string; body: TUpdate }) =>
        apiClient.put<TEntity>(`/api/v1/${resourcePath}/${id}`, body),
      onSuccess: (_data, variables) => {
        void client.invalidateQueries({ queryKey: [queryKey, "list"] });
        void client.invalidateQueries({ queryKey: [queryKey, "byId", variables.id] });
      },
    });
  }

  function useDeactivate() {
    const client = useQueryClient();
    return useMutation({
      mutationFn: ({ id, body }: { id: string; body: ReasonedRequest }) =>
        apiClient.post<TEntity>(`/api/v1/${resourcePath}/${id}/deactivate`, body),
      onSuccess: (_data, variables) => {
        void client.invalidateQueries({ queryKey: [queryKey, "list"] });
        void client.invalidateQueries({ queryKey: [queryKey, "byId", variables.id] });
      },
    });
  }

  function useActivate() {
    const client = useQueryClient();
    return useMutation({
      mutationFn: ({ id, body }: { id: string; body: ReasonedRequest }) =>
        apiClient.post<TEntity>(`/api/v1/${resourcePath}/${id}/activate`, body),
      onSuccess: (_data, variables) => {
        void client.invalidateQueries({ queryKey: [queryKey, "list"] });
        void client.invalidateQueries({ queryKey: [queryKey, "byId", variables.id] });
      },
    });
  }

  function useDelete() {
    const client = useQueryClient();
    return useMutation({
      mutationFn: ({ id, rowVersion }: { id: string; rowVersion: string }) =>
        apiClient.delete<void>(`/api/v1/${resourcePath}/${id}`, rowVersion),
      onSuccess: () => void client.invalidateQueries({ queryKey: [queryKey, "list"] }),
    });
  }

  return { useList, useById, useCreate, useUpdate, useDeactivate, useActivate, useDelete };
}

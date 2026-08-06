import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { apiClient, toQueryString } from "@/api/client";
import type { Page } from "@/api/envelope";
import type { CatalogListParams } from "@/lib/catalog/createCatalogQueries";
import type { ReasonedRequest } from "@/lib/catalogSchema";
import type { ThematicArea, UpdateThematicAreaInput } from "./thematicAreas.schema";

const QUERY_KEY = "thematicAreas";

/**
 * The official STPS thematic-area catalog: list/read/edit-label/deactivate/activate only —
 * no create, no delete, since the official list is closed by law (FR-019).
 */
export function useThematicAreas(params: CatalogListParams) {
  return useQuery({
    queryKey: [QUERY_KEY, "list", params],
    queryFn: () => apiClient.get<Page<ThematicArea>>(`/api/v1/thematic-areas${toQueryString(params)}`),
  });
}

export function useThematicAreaById(id: string | undefined) {
  return useQuery({
    queryKey: [QUERY_KEY, "byId", id],
    queryFn: () => apiClient.get<ThematicArea>(`/api/v1/thematic-areas/${id}`),
    enabled: id !== undefined,
  });
}

export function useUpdateThematicArea() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: UpdateThematicAreaInput }) =>
      apiClient.put<ThematicArea>(`/api/v1/thematic-areas/${id}`, body),
    onSuccess: (_data, variables) => {
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "list"] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "byId", variables.id] });
    },
  });
}

export function useDeactivateThematicArea() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: ReasonedRequest }) =>
      apiClient.post<ThematicArea>(`/api/v1/thematic-areas/${id}/deactivate`, body),
    onSuccess: (_data, variables) => {
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "list"] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "byId", variables.id] });
    },
  });
}

export function useActivateThematicArea() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: ReasonedRequest }) =>
      apiClient.post<ThematicArea>(`/api/v1/thematic-areas/${id}/activate`, body),
    onSuccess: (_data, variables) => {
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "list"] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "byId", variables.id] });
    },
  });
}

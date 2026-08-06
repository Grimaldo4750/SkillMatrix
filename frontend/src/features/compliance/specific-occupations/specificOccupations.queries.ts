import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { apiClient, toQueryString } from "@/api/client";
import type { Page } from "@/api/envelope";
import type { CatalogListParams } from "@/lib/catalog/createCatalogQueries";
import type { ReasonedRequest } from "@/lib/catalogSchema";
import type { SpecificOccupation, UpdateSpecificOccupationInput } from "./specificOccupations.schema";

const QUERY_KEY = "specificOccupations";

/**
 * The official STPS specific-occupation catalog: list/read/edit-label/deactivate/activate only —
 * no create, no delete, since the official list is closed by law (FR-019).
 */
export function useSpecificOccupations(params: CatalogListParams) {
  return useQuery({
    queryKey: [QUERY_KEY, "list", params],
    queryFn: () => apiClient.get<Page<SpecificOccupation>>(`/api/v1/specific-occupations${toQueryString(params)}`),
  });
}

export function useSpecificOccupationById(id: string | undefined) {
  return useQuery({
    queryKey: [QUERY_KEY, "byId", id],
    queryFn: () => apiClient.get<SpecificOccupation>(`/api/v1/specific-occupations/${id}`),
    enabled: id !== undefined,
  });
}

export function useUpdateSpecificOccupation() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: UpdateSpecificOccupationInput }) =>
      apiClient.put<SpecificOccupation>(`/api/v1/specific-occupations/${id}`, body),
    onSuccess: (_data, variables) => {
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "list"] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "byId", variables.id] });
    },
  });
}

export function useDeactivateSpecificOccupation() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: ReasonedRequest }) =>
      apiClient.post<SpecificOccupation>(`/api/v1/specific-occupations/${id}/deactivate`, body),
    onSuccess: (_data, variables) => {
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "list"] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "byId", variables.id] });
    },
  });
}

export function useActivateSpecificOccupation() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: ReasonedRequest }) =>
      apiClient.post<SpecificOccupation>(`/api/v1/specific-occupations/${id}/activate`, body),
    onSuccess: (_data, variables) => {
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "list"] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "byId", variables.id] });
    },
  });
}

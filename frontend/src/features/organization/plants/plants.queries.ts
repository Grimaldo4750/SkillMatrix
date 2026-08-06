import { useQuery } from "@tanstack/react-query";
import { apiClient } from "@/api/client";
import { createCatalogQueries } from "@/lib/catalog/createCatalogQueries";
import type { Plant, PlantFormValues, PlantObligations, UpdatePlantInput } from "./plants.schema";

export const plantQueries = createCatalogQueries<Plant, PlantFormValues, UpdatePlantInput>("plants", "plants");

/** The plant's current legal obligation set (FR-011). */
export function usePlantObligations(id: string | undefined) {
  return useQuery({
    queryKey: ["plants", "obligations", id],
    queryFn: () => apiClient.get<PlantObligations>(`/api/v1/plants/${id}/obligations`),
    enabled: id !== undefined,
  });
}

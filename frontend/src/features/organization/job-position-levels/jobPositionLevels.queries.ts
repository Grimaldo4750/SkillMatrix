import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { apiClient, toQueryString } from "@/api/client";
import type { Page } from "@/api/envelope";
import type { ReasonedRequest } from "@/lib/catalogSchema";
import type {
  JobPositionLevel,
  JobPositionLevelFormValues,
  UpdateJobPositionLevelInput,
} from "./jobPositionLevels.schema";

const QUERY_KEY = "jobPositionLevels";

function levelsPath(jobPositionId: string) {
  return `/api/v1/job-positions/${jobPositionId}/levels`;
}

/**
 * The levels of one job position — a nested resource, never listed globally. The endpoint
 * follows the same paged-list shape as every catalog list; a job position rarely has more than
 * a handful of levels, so a single large page is fetched and shown without a pager control.
 */
export function useJobPositionLevels(jobPositionId: string) {
  return useQuery({
    queryKey: [QUERY_KEY, jobPositionId],
    queryFn: () =>
      apiClient.get<Page<JobPositionLevel>>(
        `${levelsPath(jobPositionId)}${toQueryString({ pageIndex: 0, pageSize: 200 })}`,
      ),
    enabled: jobPositionId.length > 0,
  });
}

export function useCreateJobPositionLevel(jobPositionId: string) {
  const client = useQueryClient();
  return useMutation({
    mutationFn: (body: JobPositionLevelFormValues) => apiClient.post<JobPositionLevel>(levelsPath(jobPositionId), body),
    onSuccess: () => void client.invalidateQueries({ queryKey: [QUERY_KEY, jobPositionId] }),
  });
}

export function useUpdateJobPositionLevel(jobPositionId: string) {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: UpdateJobPositionLevelInput }) =>
      apiClient.put<JobPositionLevel>(`${levelsPath(jobPositionId)}/${id}`, body),
    onSuccess: () => void client.invalidateQueries({ queryKey: [QUERY_KEY, jobPositionId] }),
  });
}

export function useDeactivateJobPositionLevel(jobPositionId: string) {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: ReasonedRequest }) =>
      apiClient.post<JobPositionLevel>(`${levelsPath(jobPositionId)}/${id}/deactivate`, body),
    onSuccess: () => void client.invalidateQueries({ queryKey: [QUERY_KEY, jobPositionId] }),
  });
}

export function useActivateJobPositionLevel(jobPositionId: string) {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: ReasonedRequest }) =>
      apiClient.post<JobPositionLevel>(`${levelsPath(jobPositionId)}/${id}/activate`, body),
    onSuccess: () => void client.invalidateQueries({ queryKey: [QUERY_KEY, jobPositionId] }),
  });
}

export function useDeleteJobPositionLevel(jobPositionId: string) {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, rowVersion }: { id: string; rowVersion: string }) =>
      apiClient.delete<void>(`${levelsPath(jobPositionId)}/${id}`, rowVersion),
    onSuccess: () => void client.invalidateQueries({ queryKey: [QUERY_KEY, jobPositionId] }),
  });
}

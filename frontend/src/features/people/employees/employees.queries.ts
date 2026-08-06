import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { apiClient, toQueryString } from "@/api/client";
import type { Page } from "@/api/envelope";
import type { CatalogListParams } from "@/lib/catalog/createCatalogQueries";
import type { ReasonedRequest } from "@/lib/catalogSchema";
import type {
  Employee,
  EmployeeAssignment,
  EmployeeFormValues,
  TerminateFormValues,
  UpdateEmployeeInput,
} from "./employees.schema";

const QUERY_KEY = "employees";

export function useEmployees(params: CatalogListParams) {
  return useQuery({
    queryKey: [QUERY_KEY, "list", params],
    queryFn: () => apiClient.get<Page<Employee>>(`/api/v1/employees${toQueryString(params)}`),
  });
}

export function useEmployeeById(id: string | undefined) {
  return useQuery({
    queryKey: [QUERY_KEY, "byId", id],
    queryFn: () => apiClient.get<Employee>(`/api/v1/employees/${id}`),
    enabled: id !== undefined,
  });
}

export function useEmployeeAssignments(id: string | undefined) {
  return useQuery({
    queryKey: [QUERY_KEY, "assignments", id],
    queryFn: () => apiClient.get<EmployeeAssignment[]>(`/api/v1/employees/${id}/assignments`),
    enabled: id !== undefined,
  });
}

export function useCreateEmployee() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: (body: EmployeeFormValues) => apiClient.post<Employee>("/api/v1/employees", body),
    onSuccess: () => void client.invalidateQueries({ queryKey: [QUERY_KEY, "list"] }),
  });
}

export function useUpdateEmployee() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: UpdateEmployeeInput }) =>
      apiClient.put<Employee>(`/api/v1/employees/${id}`, body),
    onSuccess: (_data, variables) => {
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "list"] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "byId", variables.id] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "assignments", variables.id] });
    },
  });
}

export function useDeactivateEmployee() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: ReasonedRequest }) =>
      apiClient.post<Employee>(`/api/v1/employees/${id}/deactivate`, body),
    onSuccess: (_data, variables) => {
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "list"] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "byId", variables.id] });
    },
  });
}

export function useActivateEmployee() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: ReasonedRequest }) =>
      apiClient.post<Employee>(`/api/v1/employees/${id}/activate`, body),
    onSuccess: (_data, variables) => {
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "list"] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "byId", variables.id] });
    },
  });
}

export function useTerminateEmployee() {
  const client = useQueryClient();
  return useMutation({
    mutationFn: ({ id, body }: { id: string; body: TerminateFormValues & { rowVersion: string } }) =>
      apiClient.post<Employee>(`/api/v1/employees/${id}/terminate`, body),
    onSuccess: (_data, variables) => {
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "list"] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "byId", variables.id] });
      void client.invalidateQueries({ queryKey: [QUERY_KEY, "assignments", variables.id] });
    },
  });
}

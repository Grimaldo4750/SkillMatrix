import { createCatalogQueries } from "@/lib/catalog/createCatalogQueries";
import type { Department, DepartmentFormValues, UpdateDepartmentInput } from "./departments.schema";

export const departmentQueries = createCatalogQueries<Department, DepartmentFormValues, UpdateDepartmentInput>("departments", "departments");

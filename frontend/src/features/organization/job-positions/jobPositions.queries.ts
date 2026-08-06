import { createCatalogQueries } from "@/lib/catalog/createCatalogQueries";
import type { JobPosition, JobPositionFormValues, UpdateJobPositionInput } from "./jobPositions.schema";

export const jobPositionQueries = createCatalogQueries<JobPosition, JobPositionFormValues, UpdateJobPositionInput>("job-positions", "jobPositions");

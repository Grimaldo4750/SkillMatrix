import { createCatalogQueries } from "@/lib/catalog/createCatalogQueries";
import type { Shift, ShiftFormValues, UpdateShiftInput } from "./shifts.schema";

export const shiftQueries = createCatalogQueries<Shift, ShiftFormValues, UpdateShiftInput>("shifts", "shifts");

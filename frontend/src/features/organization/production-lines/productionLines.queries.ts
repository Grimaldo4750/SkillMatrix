import { createCatalogQueries } from "@/lib/catalog/createCatalogQueries";
import type { ProductionLine, ProductionLineFormValues, UpdateProductionLineInput } from "./productionLines.schema";

export const productionLineQueries = createCatalogQueries<ProductionLine, ProductionLineFormValues, UpdateProductionLineInput>("production-lines", "productionLines");

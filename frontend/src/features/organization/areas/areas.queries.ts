import { createCatalogQueries } from "@/lib/catalog/createCatalogQueries";
import type { Area, AreaFormValues, UpdateAreaInput } from "./areas.schema";

export const areaQueries = createCatalogQueries<Area, AreaFormValues, UpdateAreaInput>("areas", "areas");

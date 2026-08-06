import { createCatalogQueries } from "@/lib/catalog/createCatalogQueries";
import type { SkillCategory, SkillCategoryFormValues, UpdateSkillCategoryInput } from "./skillCategories.schema";

export const skillCategoryQueries = createCatalogQueries<SkillCategory, SkillCategoryFormValues, UpdateSkillCategoryInput>(
  "skill-categories",
  "skillCategories",
);

import { z } from "zod";
import { catalogName } from "@/lib/catalogSchema";

/** A worker, as returned by the API. Current assignment fields live on `EmployeeAssignment`. */
export interface Employee {
  id: string;
  employeeNumber: string;
  firstName: string;
  paternalSurname: string;
  maternalSurname: string | null;
  curp: string;
  rfc: string;
  socialSecurityNumber: string;
  birthDate: string;
  hireDate: string;
  terminationDate: string | null;
  corporateEmail: string | null;
  isActive: boolean;
  createdOn: string;
  rowVersion: string;
}

export interface EmployeeAssignment {
  id: string;
  employeeId: string;
  jobPositionLevelId: string;
  productionLineId: string;
  shiftId: string;
  effectiveFrom: string;
  effectiveTo: string | null;
  changeReason: string | null;
  createdOn: string;
}

const dateOnly = z.string().regex(/^\d{4}-\d{2}-\d{2}$/);

export const employeeFormSchema = z.object({
  employeeNumber: z.string().trim().min(1).max(32),
  firstName: catalogName,
  paternalSurname: z.string().trim().min(1).max(200),
  maternalSurname: z.string().trim().max(200).optional(),
  // Exact CURP/RFC/SSN structure is validated by the backend; these are soft length hints only.
  curp: z.string().trim().length(18),
  rfc: z.string().trim().min(12).max(13),
  socialSecurityNumber: z.string().trim().length(11),
  birthDate: dateOnly,
  hireDate: dateOnly,
  // An empty field must resolve to `undefined`, not `""` — the backend's email-format check
  // rejects an empty string as an invalid email rather than treating it as "not supplied".
  corporateEmail: z.preprocess(
    (value) => (value === "" ? undefined : value),
    z.string().trim().email().optional(),
  ),
  jobPositionLevelId: z.string().min(1),
  productionLineId: z.string().min(1),
  shiftId: z.string().min(1),
});

/** The output shape after parsing — what is actually sent to the API. */
export type EmployeeFormValues = z.output<typeof employeeFormSchema>;

/** The form's own field types before parsing — what react-hook-form's inputs bind to. */
export type EmployeeFormInput = z.input<typeof employeeFormSchema>;

export interface UpdateEmployeeInput extends EmployeeFormValues {
  assignmentChangeReason?: string;
  rowVersion: string;
}

export const terminateFormSchema = z.object({
  terminationDate: dateOnly,
  reason: z.string().trim().min(5).max(500),
});

export type TerminateFormValues = z.infer<typeof terminateFormSchema>;

// One-off generator for the backend-emitted validation/error/response i18n keys.
// Run once during Foundational setup to seed both locale files from the ground-truth key list
// extracted from the backend source; not part of the shipped application.
import { writeFileSync, readFileSync } from "node:fs";
import { fileURLToPath } from "node:url";
import path from "node:path";

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const keysPath = path.join(__dirname, "backend-keys.txt");
const keys = readFileSync(keysPath, "utf8").trim().split("\n").filter(Boolean);

// Resource labels (en/es), keyed by the resource segment as it appears in the key.
const resource = {
  area: ["Area", "Área"],
  awarenessTopic: ["Awareness topic", "Tema de concientización"],
  catalog: ["Field", "Campo"],
  certificationType: ["Certification type", "Tipo de certificación"],
  course: ["Course", "Curso"],
  courseSkill: ["Course skill link", "Vínculo de curso y habilidad"],
  department: ["Department", "Departamento"],
  documentType: ["Document type", "Tipo de documento"],
  employee: ["Employee", "Empleado"],
  jobPosition: ["Job position", "Puesto"],
  jobPositionLevel: ["Job position level", "Nivel de puesto"],
  jobPositionRequirement: ["Job position requirement", "Requisito de puesto"],
  mixedCommission: ["Mixed Commission", "Comisión Mixta"],
  mixedCommissionMember: ["Mixed Commission member", "Integrante de la Comisión Mixta"],
  plant: ["Plant", "Planta"],
  productionLine: ["Production line", "Línea de producción"],
  riskImpactLevel: ["Risk impact level", "Nivel de impacto de riesgo"],
  riskProbabilityLevel: ["Risk probability level", "Nivel de probabilidad de riesgo"],
  riskThreshold: ["Risk threshold", "Umbral de riesgo"],
  shift: ["Shift", "Turno"],
  skill: ["Skill", "Habilidad"],
  skillCategory: ["Skill category", "Categoría de habilidad"],
  skillCoverageRequirement: ["Skill coverage requirement", "Requisito de cobertura de habilidad"],
  specificOccupation: ["Specific occupation", "Ocupación específica"],
  thematicArea: ["Thematic area", "Área temática"],
  trainingAgent: ["Training agent", "Agente capacitador"],
  officialCatalog: ["Official catalog", "Catálogo oficial"],
  identity: ["Session", "Sesión"],
};

// Field labels (en/es), keyed by the field segment as it appears in the key. Shared across
// resources where the field name repeats with the same meaning.
const field = {
  address: ["Address", "Dirección"],
  areaId: ["Area", "Área"],
  birthDate: ["Birth date", "Fecha de nacimiento"],
  code: ["Code", "Código"],
  colorToken: ["Color token", "Token de color"],
  corporateEmail: ["Corporate email", "Correo corporativo"],
  courseId: ["Course", "Curso"],
  curp: ["CURP", "CURP"],
  departmentId: ["Department", "Departamento"],
  description: ["Description", "Descripción"],
  durationHours: ["Duration in hours", "Duración en horas"],
  employeeId: ["Employee", "Empleado"],
  employeeNumber: ["Employee number", "Número de empleado"],
  englishLabel: ["Internal display label", "Etiqueta interna de presentación"],
  establishedOn: ["Established-on date", "Fecha de constitución"],
  firstName: ["First name", "Nombre(s)"],
  grantedProficiency: ["Granted proficiency", "Nivel de dominio otorgado"],
  hireDate: ["Hire date", "Fecha de contratación"],
  id: ["Identifier", "Identificador"],
  ifMatch: ["Version header", "Encabezado de versión"],
  issuerCategory: ["Issuer category", "Categoría del emisor"],
  jobPositionId: ["Job position", "Puesto"],
  jobPositionIds: ["Required job positions", "Puestos requeridos"],
  jobPositionLevelId: ["Job position level", "Nivel de puesto"],
  kind: ["Kind", "Tipo"],
  legalName: ["Legal name", "Razón social"],
  lineAndShift: ["Production line and shift combination", "Combinación de línea de producción y turno"],
  maternalSurname: ["Maternal surname", "Apellido materno"],
  memberFrom: ["Membership start date", "Fecha de inicio de membresía"],
  memberTo: ["Membership end date", "Fecha de fin de membresía"],
  minimumProficiency: ["Minimum proficiency", "Dominio mínimo"],
  minimumQualifiedHeadcount: ["Minimum qualified headcount", "Plantilla mínima calificada"],
  mixedCommissionId: ["Mixed Commission", "Comisión Mixta"],
  modality: ["Modality", "Modalidad"],
  name: ["Name", "Nombre"],
  ordinal: ["Ordinal", "Ordinal"],
  pageIndex: ["Page index", "Índice de página"],
  pageSize: ["Page size", "Tamaño de página"],
  parentId: ["Parent record", "Registro padre"],
  paternalSurname: ["Paternal surname", "Apellido paterno"],
  plantId: ["Plant", "Planta"],
  position: ["Officer position", "Cargo del integrante"],
  productionLineId: ["Production line", "Línea de producción"],
  reason: ["Reason", "Motivo"],
  registrationIdentifier: ["Registration identifier", "Identificador de registro"],
  registrationValidUntil: ["Registration valid-until date", "Fecha de vigencia del registro"],
  representedSide: ["Represented side", "Parte representada"],
  rfc: ["RFC", "RFC"],
  rowVersion: ["Version", "Versión"],
  shiftId: ["Shift", "Turno"],
  skillCategoryId: ["Skill category", "Categoría de habilidad"],
  skillId: ["Skill", "Habilidad"],
  socialSecurityNumber: ["Social security number", "Número de seguridad social"],
  sortBy: ["Sort field", "Campo de ordenamiento"],
  specificOccupationId: ["Specific occupation", "Ocupación específica"],
  stpsRegistrationNumber: ["STPS registration number", "Número de registro ante la STPS"],
  terminationDate: ["Termination date", "Fecha de terminación"],
  thematicAreaId: ["Thematic area", "Área temática"],
  thresholds: ["Threshold set", "Conjunto de umbrales"],
  timeZoneId: ["Time zone", "Zona horaria"],
  validFrom: ["Valid-from date", "Fecha de inicio de vigencia"],
  validTo: ["Valid-to date", "Fecha de fin de vigencia"],
  validityMonths: ["Validity in months", "Vigencia en meses"],
  coverageRequirements: ["Coverage requirements", "Requisitos de cobertura"],
};

// Explicit overrides for keys whose meaning does not fit a generic {field}+{rule} template.
const overrides = {
  "error.catalog.hasActiveDependents": [
    "This record cannot be removed because other active records depend on it.",
    "Este registro no puede eliminarse porque otros registros activos dependen de él.",
  ],
  "error.catalog.notFound": [
    "The requested record does not exist.",
    "El registro solicitado no existe.",
  ],
  "error.catalog.parentIsInactive": [
    "The chosen parent record is inactive.",
    "El registro padre elegido está inactivo.",
  ],
  "error.catalog.recordAlreadyActive": [
    "This record is already active.",
    "Este registro ya está activo.",
  ],
  "error.catalog.recordAlreadyInactive": [
    "This record is already inactive.",
    "Este registro ya está inactivo.",
  ],
  "error.catalog.regulatedRecordCannotBeHardDeleted": [
    "This record is legally regulated and can never be permanently deleted.",
    "Este registro está regulado legalmente y nunca puede eliminarse de forma permanente.",
  ],
  "error.catalog.rowVersionMismatch": [
    "This record changed elsewhere since it was last read. Reload it and try again.",
    "Este registro cambió en otro lugar desde la última lectura. Recárguelo e inténtelo de nuevo.",
  ],
  "error.employee.terminationDateBeforeHireDate": [
    "The termination date cannot be earlier than the hire date.",
    "La fecha de terminación no puede ser anterior a la fecha de contratación.",
  ],
  "error.identity.forbidden": [
    "Your current role does not have permission to perform this action.",
    "Su rol actual no tiene permiso para realizar esta acción.",
  ],
  "error.identity.unauthenticated": [
    "Your session is no longer valid. Please sign in again.",
    "Su sesión ya no es válida. Inicie sesión de nuevo.",
  ],
  "error.mixedCommission.anotherCommissionAlreadyActive": [
    "This plant already has another Mixed Commission formally active.",
    "Esta planta ya tiene otra Comisión Mixta formalmente activa.",
  ],
  "error.mixedCommission.notDraft": [
    "Only a Mixed Commission still in draft can be formally activated.",
    "Solo una Comisión Mixta que sigue en borrador puede activarse formalmente.",
  ],
  "error.mixedCommission.presidentAndSecretaryRequired": [
    "The Mixed Commission needs both a president and a secretary before it can be formally activated.",
    "La Comisión Mixta necesita tanto un presidente como un secretario antes de poder activarse formalmente.",
  ],
  "error.mixedCommission.representationNotBalanced": [
    "The Mixed Commission needs an equal number of worker and employer representatives before it can be formally activated.",
    "La Comisión Mixta necesita un número igual de representantes obreros y patronales antes de poder activarse formalmente.",
  ],
  "error.officialCatalog.officialFieldsAreImmutable": [
    "The official text of this catalog entry is fixed by law and cannot be edited; only its internal display label can change.",
    "El texto oficial de esta entrada del catálogo está fijado por ley y no puede editarse; solo su etiqueta interna de presentación puede cambiar.",
  ],
  "error.riskThreshold.overlappingScoreRange": [
    "The submitted threshold set has two ranges that overlap the same score.",
    "El conjunto de umbrales enviado tiene dos rangos que se traslapan en la misma puntuación.",
  ],
  "error.riskThreshold.uncoveredScoreRange": [
    "The submitted threshold set leaves at least one possible score uncovered.",
    "El conjunto de umbrales enviado deja al menos una puntuación posible sin cubrir.",
  ],
  "error.skill.criticalRequiresCoverageRequirement": [
    "A critical skill needs at least one coverage requirement.",
    "Una habilidad crítica necesita al menos un requisito de cobertura.",
  ],
  "error.skillCoverageRequirement.lastRequirementOnCriticalSkill": [
    "This is the only coverage requirement left on a critical skill and cannot be removed.",
    "Este es el único requisito de cobertura restante en una habilidad crítica y no puede eliminarse.",
  ],
  "error.unexpected": [
    "Something went wrong. Please try again.",
    "Algo salió mal. Inténtelo de nuevo.",
  ],
  "response.created": ["Created.", "Creado."],
  "response.noContent": ["Done.", "Listo."],
  "response.success": ["Success.", "Correcto."],
  "response.validationFailed": [
    "Some fields need attention.",
    "Algunos campos necesitan atención.",
  ],
  "validation.awarenessTopic.jobPositionIds.notFound": [
    "One or more required job positions do not exist or are inactive.",
    "Uno o más puestos requeridos no existen o están inactivos.",
  ],
  "validation.awarenessTopic.jobPositionIds.requiredWhenNotAppliesToAll": [
    "At least one job position is required unless this topic applies to every job position.",
    "Se requiere al menos un puesto, salvo que este tema aplique a todos los puestos.",
  ],
  "validation.catalog.ifMatch.malformed": [
    "The version header is not in a valid format.",
    "El encabezado de versión no tiene un formato válido.",
  ],
  "validation.catalog.ifMatch.required": [
    "The version header is required.",
    "El encabezado de versión es obligatorio.",
  ],
  "validation.catalog.reason.invalidLength": [
    "The reason must be between the allowed minimum and maximum length.",
    "El motivo debe tener una longitud entre el mínimo y el máximo permitidos.",
  ],
  "validation.catalog.sortBy.unknown": [
    "The sort field is not one of the supported fields.",
    "El campo de ordenamiento no es uno de los campos admitidos.",
  ],
  "validation.course.specificOccupationId.notFoundOrInactive": [
    "The specific occupation does not exist or is inactive.",
    "La ocupación específica no existe o está inactiva.",
  ],
  "validation.course.thematicAreaId.notFoundOrInactive": [
    "The thematic area does not exist or is inactive.",
    "El área temática no existe o está inactiva.",
  ],
  "validation.courseSkill.grantedProficiency.unknown": [
    "The granted proficiency is not one of the supported levels.",
    "El dominio otorgado no es uno de los niveles admitidos.",
  ],
  "validation.courseSkill.skillId.notUnique": [
    "This skill is already linked to the course.",
    "Esta habilidad ya está vinculada al curso.",
  ],
  "validation.employee.birthDate.mustBePast": [
    "The birth date must be in the past.",
    "La fecha de nacimiento debe ser anterior a hoy.",
  ],
  "validation.employee.corporateEmail.invalidFormat": [
    "The corporate email is not a valid email address.",
    "El correo corporativo no es una dirección de correo válida.",
  ],
  "validation.employee.hireDate.belowMinimumWorkingAge": [
    "The employee would be below the minimum working age as of the hire date.",
    "El empleado tendría una edad inferior a la mínima laboral en la fecha de contratación.",
  ],
  "validation.jobPositionLevel.ordinal.notUnique": [
    "This ordinal is already used by another level of the same job position.",
    "Este ordinal ya lo usa otro nivel del mismo puesto.",
  ],
  "validation.jobPositionRequirement.minimumProficiency.unknown": [
    "The minimum proficiency is not one of the supported levels.",
    "El dominio mínimo no es uno de los niveles admitidos.",
  ],
  "validation.jobPositionRequirement.skillId.notFoundOrInactive": [
    "The skill does not exist or is inactive.",
    "La habilidad no existe o está inactiva.",
  ],
  "validation.jobPositionRequirement.skillId.notUnique": [
    "This skill is already a requirement of the job position.",
    "Esta habilidad ya es un requisito del puesto.",
  ],
  "validation.mixedCommission.validTo.beforeValidFrom": [
    "The valid-to date cannot be earlier than the valid-from date.",
    "La fecha de fin de vigencia no puede ser anterior a la fecha de inicio de vigencia.",
  ],
  "validation.mixedCommissionMember.employeeId.overlappingMembership": [
    "This employee already holds an overlapping membership on this commission.",
    "Este empleado ya tiene una membresía traslapada en esta comisión.",
  ],
  "validation.mixedCommissionMember.memberTo.beforeMemberFrom": [
    "The membership end date cannot be earlier than the start date.",
    "La fecha de fin de membresía no puede ser anterior a la fecha de inicio.",
  ],
  "validation.mixedCommissionMember.position.unknown": [
    "The officer position is not one of the supported values.",
    "El cargo del integrante no es uno de los valores admitidos.",
  ],
  "validation.mixedCommissionMember.representedSide.unknown": [
    "The represented side is not one of the supported values.",
    "La parte representada no es uno de los valores admitidos.",
  ],
  "validation.plant.timeZoneId.unknown": [
    "The time zone is not a recognized IANA time zone.",
    "La zona horaria no es una zona horaria IANA reconocida.",
  ],
  "validation.riskThreshold.thresholds.invalidRange": [
    "The threshold set is not a complete, contiguous, non-overlapping cover of the score range.",
    "El conjunto de umbrales no cubre el rango de puntuación de forma completa, contigua y sin traslapes.",
  ],
  "validation.skill.coverageRequirements.duplicateLineAndShift": [
    "Two coverage requirements name the same production line and shift.",
    "Dos requisitos de cobertura nombran la misma línea de producción y turno.",
  ],
  "validation.skill.coverageRequirements.requiredWhenCritical": [
    "At least one coverage requirement is required because this skill is marked critical.",
    "Se requiere al menos un requisito de cobertura porque esta habilidad está marcada como crítica.",
  ],
  "validation.skill.validityMonths.mustBeNullWhenNotExpiring": [
    "The validity in months must be left empty when the skill does not expire.",
    "La vigencia en meses debe dejarse vacía cuando la habilidad no expira.",
  ],
  "validation.skill.validityMonths.requiredWhenExpires": [
    "The validity in months is required because this skill expires.",
    "La vigencia en meses es obligatoria porque esta habilidad expira.",
  ],
  "validation.skillCoverageRequirement.lineAndShift.notUnique": [
    "This production line and shift combination is already covered by another requirement on this skill.",
    "Esta combinación de línea de producción y turno ya está cubierta por otro requisito de esta habilidad.",
  ],
  "validation.trainingAgent.employeeId.forbiddenWhenExternal": [
    "The linked employee must be left empty for an external training agent.",
    "El empleado vinculado debe dejarse vacío para un agente capacitador externo.",
  ],
  "validation.trainingAgent.employeeId.requiredWhenInternal": [
    "The linked employee is required for an internal training agent.",
    "El empleado vinculado es obligatorio para un agente capacitador interno.",
  ],
  "validation.trainingAgent.kind.unknown": [
    "The kind is not one of the supported values.",
    "El tipo no es uno de los valores admitidos.",
  ],
  "validation.trainingAgent.legalName.forbiddenWhenInternal": [
    "The legal name must be left empty for an internal training agent.",
    "La razón social debe dejarse vacía para un agente capacitador interno.",
  ],
  "validation.trainingAgent.legalName.requiredWhenExternal": [
    "The legal name is required for an external training agent.",
    "La razón social es obligatoria para un agente capacitador externo.",
  ],
  "validation.trainingAgent.registrationValidUntil.forbiddenWhenInternal": [
    "The registration valid-until date must be left empty for an internal training agent.",
    "La fecha de vigencia del registro debe dejarse vacía para un agente capacitador interno.",
  ],
  "validation.trainingAgent.registrationValidUntil.requiredWhenExternal": [
    "The registration valid-until date is required for an external training agent.",
    "La fecha de vigencia del registro es obligatoria para un agente capacitador externo.",
  ],
  "validation.trainingAgent.rfc.forbiddenWhenInternal": [
    "The RFC must be left empty for an internal training agent.",
    "El RFC debe dejarse vacío para un agente capacitador interno.",
  ],
  "validation.trainingAgent.rfc.requiredWhenExternal": [
    "The RFC is required for an external training agent.",
    "El RFC es obligatorio para un agente capacitador externo.",
  ],
  "validation.trainingAgent.stpsRegistrationNumber.forbiddenWhenInternal": [
    "The STPS registration number must be left empty for an internal training agent.",
    "El número de registro ante la STPS debe dejarse vacío para un agente capacitador interno.",
  ],
  "validation.trainingAgent.stpsRegistrationNumber.requiredWhenExternal": [
    "The STPS registration number is required for an external training agent.",
    "El número de registro ante la STPS es obligatorio para un agente capacitador externo.",
  ],
};

// Generic templates for the regular {resource}.{field}.{rule} shape, keyed by rule.
const genericRule = {
  required: (f, r) => [`${f} is required.`, `${r === "es" ? "" : ""}`],
};

function template(fLabel, rule, locale) {
  const t = {
    required: {
      en: (f) => `${f} is required.`,
      es: (f) => `${f} es obligatorio.`,
    },
    maxLength: {
      en: (f) => `${f} exceeds the maximum length allowed.`,
      es: (f) => `${f} excede la longitud máxima permitida.`,
    },
    notUnique: {
      en: (f) => `${f} is already in use.`,
      es: (f) => `${f} ya está en uso.`,
    },
    notFound: {
      en: (f) => `${f} does not reference an existing record.`,
      es: (f) => `${f} no hace referencia a un registro existente.`,
    },
    unknown: {
      en: (f) => `${f} is not a recognized value.`,
      es: (f) => `${f} no es un valor reconocido.`,
    },
    mustBePositive: {
      en: (f) => `${f} must be greater than zero.`,
      es: (f) => `${f} debe ser mayor que cero.`,
    },
    invalidStructure: {
      en: (f) => `${f} is not in a valid format.`,
      es: (f) => `${f} no tiene un formato válido.`,
    },
    invalid: {
      en: (f) => `${f} is not valid.`,
      es: (f) => `${f} no es válido.`,
    },
  };
  return t[rule]?.[locale]?.(fLabel);
}

const enOut = {};
const esOut = {};

function setKey(target, dottedKey, value) {
  const parts = dottedKey.split(".");
  let node = target;
  for (let i = 0; i < parts.length - 1; i += 1) {
    node[parts[i]] ??= {};
    node = node[parts[i]];
  }
  node[parts[parts.length - 1]] = value;
}

const missing = [];

for (const key of keys) {
  if (overrides[key]) {
    setKey(enOut, key, overrides[key][0]);
    setKey(esOut, key, overrides[key][1]);
    continue;
  }

  const parts = key.split(".");
  // response.* has no field/rule split
  if (parts[0] === "response") {
    missing.push(key);
    continue;
  }

  const rule = parts[parts.length - 1];
  const fieldSeg = parts[parts.length - 2];
  const resourceSeg = parts[1];

  const fLabel = field[fieldSeg];
  const rLabel = resource[resourceSeg];
  if (!fLabel) {
    missing.push(`${key} (no field label for "${fieldSeg}")`);
    continue;
  }

  const en = template(fLabel[0], rule, "en");
  const es = template(fLabel[1], rule, "es");
  if (!en || !es) {
    missing.push(`${key} (no template for rule "${rule}")`);
    continue;
  }

  setKey(enOut, key, en);
  setKey(esOut, key, es);
}

if (missing.length > 0) {
  console.error("Missing overrides/templates for:", missing);
  process.exit(1);
}

writeFileSync(
  path.join(__dirname, "..", "src", "i18n", "generated", "en-US.backend.json"),
  JSON.stringify(enOut, null, 2) + "\n",
);
writeFileSync(
  path.join(__dirname, "..", "src", "i18n", "generated", "es-MX.backend.json"),
  JSON.stringify(esOut, null, 2) + "\n",
);

console.log(`Generated ${keys.length} keys.`);

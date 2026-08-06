/** The five role bundles the simulated identity scaffold configures (contracts/identity.md). */
export const ROLES = ["Employee", "Supervisor", "Evaluator", "TrainingAdmin", "SystemAdmin"] as const;

export type Role = (typeof ROLES)[number];

const ROLE_ENV_VAR: Record<Role, string> = {
  Employee: "VITE_SIMULATED_TOKEN_EMPLOYEE",
  Supervisor: "VITE_SIMULATED_TOKEN_SUPERVISOR",
  Evaluator: "VITE_SIMULATED_TOKEN_EVALUATOR",
  TrainingAdmin: "VITE_SIMULATED_TOKEN_TRAININGADMIN",
  SystemAdmin: "VITE_SIMULATED_TOKEN_SYSTEMADMIN",
};

/**
 * Resolves the bearer token configured for a role from the build's environment variables.
 * Never a literal token value in source, per Principle X and contracts/session.md.
 */
export function resolveRoleToken(role: Role): string | undefined {
  const env = import.meta.env as Record<string, string | undefined>;
  return env[ROLE_ENV_VAR[role]];
}

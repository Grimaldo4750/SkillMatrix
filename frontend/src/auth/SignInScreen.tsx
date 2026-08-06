import { useTranslation } from "react-i18next";
import { useSession } from "./SessionContext";
import { ROLES, type Role } from "./roles";
import { Button } from "@/components/ui/Button";

const ROLE_LABEL_KEY: Record<Role, string> = {
  Employee: "page.signIn.roleEmployee",
  Supervisor: "page.signIn.roleSupervisor",
  Evaluator: "page.signIn.roleEvaluator",
  TrainingAdmin: "page.signIn.roleTrainingAdmin",
  SystemAdmin: "page.signIn.roleSystemAdmin",
};

/**
 * The temporary sign-in screen: a role picker over the simulated identity scaffold, with no
 * password or token field (FR-001). Replaced in full when the real identity provider arrives.
 */
export function SignInScreen() {
  const { t } = useTranslation();
  const { signIn, isSigningIn, signInError } = useSession();

  return (
    <div className="flex min-h-screen items-center justify-center bg-canvas p-6">
      <div className="w-full max-w-sm rounded-2xl border border-subtle bg-surface p-8">
        <h1 className="text-title-1 text-primary">{t("page.signIn.appName")}</h1>
        <p className="mt-2 text-callout text-secondary">{t("page.signIn.subtitle")}</p>

        <div className="mt-6 flex flex-col gap-3">
          {ROLES.map((role) => (
            <Button
              key={role}
              variant="secondary"
              disabled={isSigningIn}
              onClick={() => void signIn(role)}
              className="justify-center"
            >
              {t(ROLE_LABEL_KEY[role])}
            </Button>
          ))}
        </div>

        {isSigningIn && <p className="mt-4 text-footnote text-secondary">{t("page.signIn.signingIn")}</p>}
        {signInError !== null && <p className="mt-4 text-footnote text-danger">{t(signInError)}</p>}
      </div>
    </div>
  );
}

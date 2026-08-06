import { useTranslation } from "react-i18next";
import { useSession } from "@/auth/SessionContext";
import { PageShell } from "@/components/layout/PageShell";
import { Button } from "@/components/ui/Button";

/** The placeholder landing page shown right after sign-in. */
export function HomePage() {
  const { t } = useTranslation();
  const { session, signOut } = useSession();

  return (
    <PageShell
      title={t("page.common.home")}
      subtitle={session !== null ? t("page.common.signedInAs", { name: session.displayName }) : undefined}
      actions={
        <Button variant="secondary" onClick={signOut}>
          {t("page.signIn.signOutButton")}
        </Button>
      }
    >
      <p className="text-callout text-secondary">{t("page.common.homeWelcome")}</p>
    </PageShell>
  );
}

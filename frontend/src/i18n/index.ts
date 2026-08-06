import i18n from "i18next";
import { initReactI18next } from "react-i18next";
import enUS from "./locales/en-US.json";
import esMX from "./locales/es-MX.json";

/** The application's two required locales; `en-US` is the default (Principle XI). */
export const SUPPORTED_LOCALES = ["en-US", "es-MX"] as const;
export type SupportedLocale = (typeof SUPPORTED_LOCALES)[number];

void i18n.use(initReactI18next).init({
  resources: {
    "en-US": { translation: enUS },
    "es-MX": { translation: esMX },
  },
  lng: "en-US",
  fallbackLng: "en-US",
  interpolation: { escapeValue: false },
});

export default i18n;

import { createI18n } from 'vue-i18n';
import en from './en';
import et from './et';

export type Locale = 'en' | 'et';

const STORAGE_KEY = 'locale';

function readStoredLocale(): Locale {
  const raw = localStorage.getItem(STORAGE_KEY);
  return raw === 'et' || raw === 'en' ? raw : 'en';
}

const i18n = createI18n({
  legacy: false,
  locale: readStoredLocale(),
  fallbackLocale: 'en',
  messages: { en, et },
});

export function setLocale(locale: Locale) {
  i18n.global.locale.value = locale;
  localStorage.setItem(STORAGE_KEY, locale);
  document.documentElement.lang = locale;
}

export default i18n;

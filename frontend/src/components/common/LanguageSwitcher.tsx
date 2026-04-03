import { useTranslation } from 'react-i18next';

export default function LanguageSwitcher() {
  const { i18n } = useTranslation();

  const toggle = () => {
    const newLang = i18n.language === 'tr' ? 'en' : 'tr';
    i18n.changeLanguage(newLang);
    localStorage.setItem('lang', newLang);
  };

  return (
    <button onClick={toggle} className="px-2 py-1 text-sm border rounded hover:bg-gray-100">
      {i18n.language === 'tr' ? 'EN' : 'TR'}
    </button>
  );
}

import { useTranslation } from 'react-i18next';
import { STATUS_MAP } from '../../types';

const STATUS_KEY_MAP: Record<number, string> = {
  0: 'status.draft',
  1: 'status.active',
  2: 'status.passive',
  3: 'status.expired',
};

interface StatusBadgeProps {
  status: number;
}

export default function StatusBadge({ status }: StatusBadgeProps) {
  const { t } = useTranslation();
  const info = STATUS_MAP[status] || { label: 'Bilinmiyor', color: 'bg-gray-100 text-gray-800' };
  const label = STATUS_KEY_MAP[status] ? t(STATUS_KEY_MAP[status]) : info.label;

  return (
    <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${info.color}`}>
      {label}
    </span>
  );
}

import type { TFunction } from 'i18next';
import { ApiError } from './http';

/** One readable line for an error, in the current language. Field errors are shown next to their fields instead. */
export function errorText(error: unknown, t: TFunction, d: (v: string | number) => string): string {
  if (!(error instanceof ApiError)) return t('errors.generic');
  switch (error.code) {
    case 'network':
      return t('errors.network');
    case 'rate_limited':
      return t('errors.rateLimited', { seconds: d(error.problem?.retryAfter ?? 60) });
    case 'account_blocked':
      return t('errors.accountBlocked');
    case 'file_too_large':
      return t('errors.fileTooLarge');
    case 'file_type_not_allowed':
      return t('errors.fileType');
    case 'limit_reached':
      return t('errors.uploadLimit');
    default:
      return error.problem?.title ?? t('errors.generic');
  }
}

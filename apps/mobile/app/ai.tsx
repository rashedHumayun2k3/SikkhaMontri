import { PageScreen } from '@/components/shell/PageScreen';
import { Card } from '@/components/ui/Card';
import { EmptyState } from '@/components/ui/States';
import { useI18n } from '@/i18n';

/** Placeholder until its milestone (see docs/BUILD_PLAN.md). */
export default function AiTab() {
  const { t } = useI18n();
  return (
    <PageScreen title={t('tabs.aiFull')} fallbackHref="/home">
      <Card>
        <EmptyState icon="sparkles-outline" title={t('common.comingSoon')} text={t('placeholder.aiText')} />
      </Card>
    </PageScreen>
  );
}

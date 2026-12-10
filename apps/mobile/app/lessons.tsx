import { PageScreen } from '@/components/shell/PageScreen';
import { Card } from '@/components/ui/Card';
import { EmptyState } from '@/components/ui/States';
import { useI18n } from '@/i18n';

/** Placeholder until its milestone (see docs/BUILD_PLAN.md). */
export default function LessonsTab() {
  const { t } = useI18n();
  return (
    <PageScreen title={t('tabs.lessons')} fallbackHref="/home">
      <Card>
        <EmptyState icon="play-circle-outline" title={t('common.comingSoon')} text={t('placeholder.lessonsText')} />
      </Card>
    </PageScreen>
  );
}

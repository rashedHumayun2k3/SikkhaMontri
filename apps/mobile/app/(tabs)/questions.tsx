import { Screen } from '@/components/shell/Screen';
import { Card } from '@/components/ui/Card';
import { EmptyState } from '@/components/ui/States';
import { useI18n } from '@/i18n';

/** Placeholder until its milestone (see docs/BUILD_PLAN.md). */
export default function QuestionsTab() {
  const { t } = useI18n();
  return (
    <Screen title={t('tabs.questions')}>
      <Card>
        <EmptyState icon="library-outline" title={t('common.comingSoon')} text={t('placeholder.questionsText')} />
      </Card>
    </Screen>
  );
}

import { useLocalSearchParams, useRouter } from 'expo-router';
import { useEffect, useState } from 'react';
import { MockBuilderBar, MockBuilderBody, useMockBuilder } from '@/components/exam/MockBuilder';
import { PracticeList } from '@/components/exam/PracticeList';
import { SubjectGrid } from '@/components/exam/SubjectGrid';
import { Screen } from '@/components/shell/Screen';
import { Card } from '@/components/ui/Card';
import { EmptyState } from '@/components/ui/States';
import { UnderlineTabs } from '@/components/ui/UnderlineTabs';
import { useI18n } from '@/i18n';
import { useAuth } from '@/store/auth';

type Mode = 'mock' | 'practice';

/**
 * Exam tab: "মক পরীক্ষা | দ্রুত প্র্যাকটিস" tabs on top, then a "By subject" grid. Picking a subject opens the mock builder
 * (mockup 09) or the quick-practice list (mockup 10) for it. `?mode=practice` / `?mode=mock` and `?subject=` come from Home.
 */
export default function ExamTab() {
  const { t } = useI18n();
  const router = useRouter();
  const params = useLocalSearchParams<{ mode?: string; subject?: string }>();
  const [mode, setMode] = useState<Mode>(params.mode === 'practice' ? 'practice' : 'mock');
  const [practiceSubject, setPracticeSubject] = useState<string | undefined>(params.subject || undefined);
  const signedIn = useAuth((s) => s.status === 'signedIn');
  const leaveGuest = useAuth((s) => s.leaveGuest);
  const builder = useMockBuilder();

  // Home's buttons push ?mode=…; follow them when the tab is already mounted.
  useEffect(() => { if (params.mode === 'practice' || params.mode === 'mock') setMode(params.mode); }, [params.mode]);
  useEffect(() => { if (params.subject) setPracticeSubject(params.subject); }, [params.subject]);

  const header = (
    <UnderlineTabs<Mode> value={mode} onChange={setMode}
      options={[{ value: 'mock', label: t('exam.tabMock') }, { value: 'practice', label: t('exam.tabPractice') }]} />
  );

  if (!signedIn) {
    return (
      <Screen title={t('tabs.exam')} header={header}>
        <Card>
          <EmptyState icon="document-text-outline" title={t('exam.signInTitle')} text={t('exam.signInText')}
            action={{ title: t('common.signIn'), onPress: () => { leaveGuest(); router.replace('/login'); } }} />
        </Card>
      </Screen>
    );
  }

  const building = !!builder.subject || Object.keys(builder.scopes).length > 0;
  let body;
  if (mode === 'mock') body = building ? <MockBuilderBody b={builder} /> : <SubjectGrid onPick={builder.setSubject} />;
  else body = practiceSubject ? <PracticeList initialSubject={practiceSubject} /> : <SubjectGrid onPick={setPracticeSubject} />;

  return (
    <Screen title={t('tabs.exam')} header={header} footer={mode === 'mock' && building ? <MockBuilderBar b={builder} /> : undefined}>
      {body}
    </Screen>
  );
}

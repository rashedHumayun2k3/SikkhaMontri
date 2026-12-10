import { useRouter } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { ApiError } from '@/api/http';
import { errorText } from '@/api/errors';
import { useReportQuestion } from '@/api/questions';
import { useI18n } from '@/i18n';
import { useAuth } from '@/store/auth';
import { toast } from '@/store/toast';
import { useTheme } from '@/theme/ThemeProvider';
import { Button } from '../ui/Button';
import { Chip } from '../ui/Chip';
import { Sheet } from '../ui/Sheet';
import { TextField } from '../ui/TextField';
import { Txt } from '../ui/Txt';

/** Guests tapping bookmark, report or explanation: explain why and offer sign-in. */
export function SignInSheet({ open, onClose, reason }: { open: boolean; onClose: () => void; reason: string }) {
  const { t } = useI18n();
  const router = useRouter();
  const leaveGuest = useAuth((s) => s.leaveGuest);
  return (
    <Sheet open={open} onClose={onClose} title={t('qb.signInTitle')}
      footer={
        <View style={{ gap: 8 }}>
          <Button title={t('common.signIn')} block onPress={() => { onClose(); leaveGuest(); router.replace('/login'); }} />
          <Button title={t('qb.notNow')} variant="ghost" block onPress={onClose} />
        </View>
      }>
      <Txt color="text2">{reason}</Txt>
    </Sheet>
  );
}

/** Free daily limit used: what the limit is, when it resets, and (later, M8) an upgrade button. */
export function LimitSheet({ open, onClose, resetAt }: { open: boolean; onClose: () => void; resetAt?: string | null }) {
  const { t } = useI18n();
  return (
    <Sheet open={open} onClose={onClose} title={t('qb.limitTitle')}>
      <Txt color="text2">{t('qb.limitText')}</Txt>
      {resetAt ? <Txt size="sm" color="text3">{t('qb.limitReset')}</Txt> : null}
      <Button title={t('qb.premiumSoon')} variant="secondary" disabled block />
    </Sheet>
  );
}

const REASONS = ['wrong_answer', 'wrong_question', 'typo', 'explanation', 'other'] as const;

/** Report a question: one reason (required), a note (required for "other"). */
export function ReportSheet({ questionId, open, onClose }: { questionId: string; open: boolean; onClose: () => void }) {
  const { t, d } = useI18n();
  const { space } = useTheme();
  const [reason, setReason] = useState<(typeof REASONS)[number] | null>(null);
  const [note, setNote] = useState('');
  const report = useReportQuestion();
  const noteNeeded = reason === 'other' && !note.trim();

  const close = () => { onClose(); setReason(null); setNote(''); report.reset(); };
  const submit = () => {
    if (!reason || noteNeeded) return;
    report.mutate({ id: questionId, body: { reason, note: note.trim() || null } }, {
      onSuccess: () => { close(); toast(t('qb.reportSent'), 'success'); },
    });
  };
  const fieldError = report.error instanceof ApiError && report.error.code === 'validation_failed' ? t('qb.reportInvalid') : null;

  return (
    <Sheet open={open} onClose={close} title={t('qb.reportTitle')}
      footer={
        <View style={{ gap: 8 }}>
          <Button title={t('qb.reportSend')} block onPress={submit} disabled={!reason || noteNeeded} loading={report.isPending} />
          <Button title={t('qb.cancel')} variant="ghost" block onPress={close} />
        </View>
      }>
      <Txt size="sm" color="text2">{t('qb.reportWhat')}</Txt>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: space.sm }}>
        {REASONS.map((r) => <Chip key={r} label={t(`qb.reason.${r}`)} selected={reason === r} onPress={() => setReason(r)} />)}
      </View>
      <TextField label={reason === 'other' ? t('qb.noteRequired') : t('qb.noteOptional')} value={note} onChangeText={setNote}
        placeholder={t('qb.notePlaceholder')} maxLength={500} multiline style={{ minHeight: 44 }} />
      {note.length > 400 ? <Txt size="xs" color="text3">{d(`${note.length}/500`)}</Txt> : null}
      {report.isError ? <Txt size="sm" color="danger">{fieldError ?? errorText(report.error, t, d)}</Txt> : null}
    </Sheet>
  );
}

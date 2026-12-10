import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen } from '@testing-library/react-native';
import type { QuestionDto } from '@sikkhamontri/api-client';
import { SafeAreaProvider } from 'react-native-safe-area-context';
import '@/i18n';
import { ThemeProvider } from '@/theme/ThemeProvider';
import { QuestionCard } from './QuestionCard';

jest.mock('expo-router', () => ({ useRouter: () => ({ replace: jest.fn(), push: jest.fn() }) }));

const mcq: QuestionDto = {
  id: 'q_test0001', type: 'mcq', version: 1, body: 'নিচের কোনটি ভেক্টর রাশি?', stimulus: null, stimulusOrder: null,
  options: [
    { label: 'ka', body: 'ভর', isCorrect: false },
    { label: 'kha', body: 'সময়', isCorrect: false },
    { label: 'ga', body: 'সরণ', isCorrect: true },
    { label: 'gha', body: 'তাপমাত্রা', isCorrect: false },
  ],
  statements: [], cqParts: [], answer: null, difficulty: 1, marks: 1,
  subject: { id: 'phys', nameBn: 'পদার্থবিজ্ঞান', nameEn: 'Physics' }, chapter: null, topic: null, standards: [],
  sources: [{ paperId: 'sp_1', label: 'ঢাকা ২০২৫' }], explanation: null, isBookmarked: null,
};

const wrap = (ui: React.ReactElement) =>
  render(
    <SafeAreaProvider initialMetrics={{ frame: { x: 0, y: 0, width: 390, height: 800 }, insets: { top: 0, left: 0, right: 0, bottom: 0 } }}>
      <QueryClientProvider client={new QueryClient()}><ThemeProvider>{ui}</ThemeProvider></QueryClientProvider>
    </SafeAreaProvider>,
  );

describe('QuestionCard (read mode)', () => {
  it('hides the answer until an option is tapped, then marks right and wrong', () => {
    wrap(<QuestionCard question={mcq} no={1} />);
    expect(screen.getByText('প্রশ্ন ১')).toBeTruthy();
    expect(screen.getByText('ঢাকা ২০২৫')).toBeTruthy();
    expect(screen.queryByText(/সঠিক উত্তর \(গ\)/)).toBeNull();

    fireEvent.press(screen.getByLabelText(/অপশন ক/));
    expect(screen.getByText('ভুল হয়েছে। সঠিক উত্তর (গ)')).toBeTruthy();
    expect(screen.getByLabelText(/অপশন গ\. সঠিক উত্তর/)).toBeTruthy();
  });

  it('praises a right answer', () => {
    wrap(<QuestionCard question={mcq} no={2} />);
    fireEvent.press(screen.getByLabelText(/অপশন গ/));
    expect(screen.getByText('সঠিক! দারুণ হয়েছে।')).toBeTruthy();
  });
});

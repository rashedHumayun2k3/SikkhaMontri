import { act, fireEvent, render, renderHook, screen } from '@testing-library/react-native';
import type { ExamQuestionDto } from '@sikkhamontri/api-client';
import '@/i18n';
import { useCountdown } from '@/features/exam/useExamSession';
import { ThemeProvider } from '@/theme/ThemeProvider';
import { NumberStepper, StepHeader } from './Controls';
import { ExamQuestion, Palette, TimerPill } from './ExamParts';

const wrap = (ui: React.ReactElement) => render(<ThemeProvider>{ui}</ThemeProvider>);

const question: ExamQuestionDto = {
  id: 'q_1', type: 'mcq', body: 'নিচের কোনটি ভেক্টর রাশি?', stimulus: null, stimulusOrder: null,
  options: [
    { label: 'ka', body: 'ভর', isCorrect: null },
    { label: 'kha', body: 'সময়', isCorrect: null },
    { label: 'ga', body: 'সরণ', isCorrect: null },
    { label: 'gha', body: 'তাপমাত্রা', isCorrect: null },
  ],
  statements: [], cqParts: [], modelAnswer: null,
};

describe('exam parts', () => {
  it('timer shows Bangla mm:ss and nothing for untimed sittings', () => {
    const { rerender } = wrap(<TimerPill seconds={754} />);
    expect(screen.getByText('১২:৩৪')).toBeTruthy();
    rerender(<ThemeProvider><TimerPill seconds={null} /></ThemeProvider>);
    expect(screen.queryByText(/:/)).toBeNull();
  });

  it('question sends the chosen option', () => {
    const onChoose = jest.fn();
    wrap(<ExamQuestion question={question} no={7} onChoose={onChoose} />);
    expect(screen.getByText('৭.')).toBeTruthy();
    fireEvent.press(screen.getByText('সরণ'));
    expect(onChoose).toHaveBeenCalledWith('ga');
  });

  it('practice feedback names the correct option and locks the options', () => {
    const onChoose = jest.fn();
    wrap(<ExamQuestion question={question} no={1} selected="ka" onChoose={onChoose}
      feedback={{ questionId: 'q_1', selected: 'ka', isCorrect: false, correctOptions: ['ga'] }} />);
    expect(screen.getByText('ভুল — সঠিক উত্তর গ')).toBeTruthy();
    fireEvent.press(screen.getByText('সময়'));
    expect(onChoose).not.toHaveBeenCalled();
  });

  it('palette counts answered and skipped and jumps to a question', () => {
    const onJump = jest.fn();
    wrap(<Palette statuses={['answered', 'answered', 'skipped', 'left']} current={3} onJump={onJump} />);
    expect(screen.getByText('২ উত্তর · ১ স্কিপ')).toBeTruthy();
    fireEvent.press(screen.getByText('৩'));
    expect(onJump).toHaveBeenCalledWith(2);
  });
});

describe('builder controls', () => {
  it('stepper stays inside its range', () => {
    const onChange = jest.fn();
    wrap(<NumberStepper label="মোট প্রশ্ন" value={100} min={5} max={100} step={5} onChange={onChange} />);
    expect(screen.getByText('১০০')).toBeTruthy();
    fireEvent.press(screen.getByLabelText('মোট প্রশ্ন: কমাও'));
    expect(onChange).toHaveBeenCalledWith(95);
    expect(screen.getByLabelText('মোট প্রশ্ন: বাড়াও')).toBeDisabled();
  });

  it('only finished steps can be tapped', () => {
    const onStep = jest.fn();
    wrap(<StepHeader step={2} labels={['টপিক', 'মান', 'নিশ্চিত']} onStep={onStep} />);
    fireEvent.press(screen.getByText('নিশ্চিত'));
    expect(onStep).not.toHaveBeenCalled();
    fireEvent.press(screen.getByText('টপিক'));
    expect(onStep).toHaveBeenCalledWith(1);
  });
});

describe('useCountdown', () => {
  it('counts to the server deadline, not the phone clock', () => {
    jest.useFakeTimers();
    const now = Date.now();
    // The phone is 10 minutes behind the server; the deadline is 2 minutes from server time.
    const offset = 10 * 60_000;
    const serverNow = () => Date.now() + offset;
    const deadline = new Date(now + offset + 120_000).toISOString();
    const { result } = renderHook(() => useCountdown(deadline, serverNow));
    expect(result.current).toBe(120);
    act(() => { jest.advanceTimersByTime(30_000); });
    expect(result.current).toBe(90);
    jest.useRealTimers();
  });
});

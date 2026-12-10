import { act, fireEvent, render, screen } from '@testing-library/react-native';
import type { HomeDto, LeagueCardDto } from '@sikkhamontri/api-client';
import i18n from '@/i18n';
import { ThemeProvider } from '@/theme/ThemeProvider';
import { greetingKey, HeroCard, LeagueCard, RecentExams, ReportCard, SetupCard, StreakCard } from './HomeCards';

const wrap = (ui: React.ReactElement) => render(<ThemeProvider>{ui}</ThemeProvider>);
const HOUR = 60 * 60 * 1000;
// 2026-12-10 00:00 in Dhaka is 2026-12-09 18:00 UTC.
const dhakaMidnight = Date.UTC(2026, 11, 9, 18);

describe('greetingKey', () => {
  it('follows the hour in Bangladesh', () => {
    expect(greetingKey(dhakaMidnight + 7 * HOUR)).toBe('home.greetMorning');
    expect(greetingKey(dhakaMidnight + 13 * HOUR)).toBe('home.greetNoon');
    expect(greetingKey(dhakaMidnight + 19 * HOUR)).toBe('home.greetEvening');
    expect(greetingKey(dhakaMidnight + 23 * HOUR)).toBe('home.greetNight');
  });
});

describe('Home cards', () => {
  it('hero shows the daily goal in Bangla digits and starts practice', () => {
    const onPractice = jest.fn();
    wrap(<HeroCard name="রাফি আহমেদ" goal={{ target: 20, answered: 12, pointsToday: 9, bonus: 5, met: false }} onPractice={onPractice} onMock={jest.fn()} />);
    expect(screen.getByText('আজকের লক্ষ্য: ২০টি প্রশ্ন')).toBeTruthy();
    expect(screen.getByText('১২')).toBeTruthy();
    expect(screen.getByText('আর ৮টি প্রশ্ন করলে +৫ বোনাস পয়েন্ট')).toBeTruthy();
    fireEvent.press(screen.getByText('দ্রুত প্র্যাকটিস'));
    expect(onPractice).toHaveBeenCalled();
  });

  it('league shows points to promotion and marks the student as তুমি', () => {
    const league: LeagueCardDto = {
      unlocked: true, examsNeeded: 0, code: 'iron', nameBn: 'আয়রন লীগ', nameEn: 'Iron League', nextNameBn: 'ব্রোঞ্জ লীগ', nextNameEn: 'Bronze League', rank: 12, members: 30, weekPoints: 40,
      pointsToPromotion: 16, promoteCount: 10,
      rows: [
        { rank: 11, name: 'তানভীর হাসান', avatarUrl: null, points: 48, isMe: false },
        { rank: 12, name: 'রাফি আহমেদ', avatarUrl: null, points: 40, isMe: true },
      ],
    };
    wrap(<LeagueCard league={league} />);
    expect(screen.getByText('ব্রোঞ্জ লীগে যেতে আর ১৬ পয়েন্ট')).toBeTruthy();
    expect(screen.getByText('তুমি')).toBeTruthy();
    expect(screen.getByText('তানভীর হাসান')).toBeTruthy();
  });

  it('locked league and report say how many exams are needed', () => {
    wrap(<>
      <LeagueCard league={{ unlocked: false, examsNeeded: 1, code: 'iron', nameBn: 'আয়রন লীগ', nameEn: 'Iron League', nextNameBn: 'ব্রোঞ্জ লীগ', nextNameEn: 'Bronze League', rank: null, members: 0,
        weekPoints: 0, pointsToPromotion: 0, promoteCount: 10, rows: [] }} />
      <ReportCard report={{ unlocked: false, examsNeeded: 3, weakTopics: [] }} onPractice={jest.fn()} />
    </>);
    expect(screen.getByText('১টি পরীক্ষা দিলে লীগ খুলবে')).toBeTruthy();
    expect(screen.getByText('আরও ৩টি পরীক্ষা দিলে তোমার দুর্বল টপিক ও পরামর্শ তৈরি হবে')).toBeTruthy();
  });

  it('streak shows days, freezes and a week strip starting on Saturday', () => {
    const stats: HomeDto['stats'] = { totalPoints: 40, currentStreak: 12, longestStreak: 12, freezesLeft: 2, examsTaken: 9, activeToday: false };
    const week = ['active', 'active', 'frozen', 'active', 'today', 'upcoming', 'upcoming'].map((status, i) => ({ date: `2026-12-0${5 + i}`, status }));
    wrap(<StreakCard stats={stats} week={week} />);
    expect(screen.getByText('১২ দিন')).toBeTruthy();
    expect(screen.getByText('ফ্রিজ ২টি বাকি')).toBeTruthy();
    expect(screen.getByText('শ')).toBeTruthy();
    expect(screen.getByText('আজ অন্তত ১টি প্রশ্নের উত্তর দিলে স্ট্রিক বাড়বে')).toBeTruthy();
  });

  it('setup lists tasks with progress and hides when complete', () => {
    const tasks = [
      { code: 'profile', progress: 1, target: 1, done: true },
      { code: 'mocks', progress: 1, target: 2, done: false },
    ];
    const { rerender } = wrap(<SetupCard setup={{ percent: 50, tasks }} />);
    expect(screen.getByText('২টি মক পরীক্ষা দাও')).toBeTruthy();
    expect(screen.getByText('১/২')).toBeTruthy();
    rerender(<ThemeProvider><SetupCard setup={{ percent: 100, tasks }} /></ThemeProvider>);
    expect(screen.queryByText('সেটআপ সম্পূর্ণ করো')).toBeNull();
  });

  it('recent exams show score and an empty state that starts practice', () => {
    const onStart = jest.fn();
    const { rerender } = wrap(<RecentExams subjects={{ phys: { glyph: 'প', colour: 'indigo' } }} onOpen={jest.fn()} onStart={onStart} items={[{
      attemptId: 'at_1', kind: 'quick_practice', title: 'দ্রুত প্র্যাকটিস · ভেক্টর', heading: 'পদার্থবিজ্ঞান ১ম পত্র', detail: 'ভেক্টর', subjectCode: 'phys',
      submittedAt: new Date().toISOString(), correct: 5, wrong: 0, skipped: 0, questionCount: 5, score: 5, totalMarks: 5, accuracyPct: 100,
    }]} />);
    expect(screen.getByText('৫/৫')).toBeTruthy();
    expect(screen.getByText('ভেক্টর · আজ')).toBeTruthy();

    rerender(<ThemeProvider><RecentExams items={[]} subjects={{}} onOpen={jest.fn()} onStart={onStart} /></ThemeProvider>);
    fireEvent.press(screen.getByText('দ্রুত প্র্যাকটিস'));
    expect(onStart).toHaveBeenCalled();
  });
});

describe('Home cards in English', () => {
  afterEach(async () => { await act(async () => { await i18n.changeLanguage('bn'); }); });

  it('uses English text, 0-9 digits and the English league names', async () => {
    await act(async () => { await i18n.changeLanguage('en'); });
    const league: LeagueCardDto = {
      unlocked: true, examsNeeded: 0, code: 'iron', nameBn: 'আয়রন লীগ', nameEn: 'Iron League', nextNameBn: 'ব্রোঞ্জ লীগ', nextNameEn: 'Bronze League',
      rank: 12, members: 30, weekPoints: 40, pointsToPromotion: 16, promoteCount: 10,
      rows: [{ rank: 12, name: 'Rafi Ahmed', avatarUrl: null, points: 40, isMe: true }],
    };
    wrap(<>
      <HeroCard name="Rafi" goal={{ target: 20, answered: 12, pointsToday: 9, bonus: 5, met: false }} onPractice={jest.fn()} onMock={jest.fn()} />
      <LeagueCard league={league} />
    </>);
    expect(screen.getByText("Today's goal: 20 questions")).toBeTruthy();
    expect(screen.getByText('8 to go for +5 bonus points')).toBeTruthy();
    expect(screen.getByText('Iron League')).toBeTruthy();
    expect(screen.getByText('16 points to reach Bronze League')).toBeTruthy();
    expect(screen.getByText('You')).toBeTruthy();
  });
});

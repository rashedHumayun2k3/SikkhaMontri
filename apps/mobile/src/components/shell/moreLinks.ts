import type { Ionicons } from '@expo/vector-icons';
import type { ComponentProps } from 'react';

type IconName = ComponentProps<typeof Ionicons>['name'];

/**
 * Pages outside the five tabs, listed on the side rail from 900 px (on phones they are reached from Home's shortcuts and
 * the profile page). An entry without `href` is not built yet and shows "শীঘ্রই" / "Soon".
 */
export const MORE_LINKS: { label: string; icon: IconName; href?: string }[] = [
  { label: 'tabs.lessons', icon: 'play-circle-outline', href: '/lessons' },
  { label: 'tabs.aiFull', icon: 'sparkles-outline', href: '/ai' },
  { label: 'tabs.leaderboard', icon: 'trophy-outline' },
  { label: 'tabs.friends', icon: 'people-outline' },
  { label: 'tabs.premium', icon: 'diamond-outline' },
  { label: 'common.profile', icon: 'person-circle-outline', href: '/profile' },
];

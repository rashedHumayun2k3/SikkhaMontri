import { fireEvent, render, screen } from '@testing-library/react-native';
import { ThemeProvider } from '@/theme/ThemeProvider';
import { Button } from './Button';

const wrap = (ui: React.ReactElement) => render(<ThemeProvider>{ui}</ThemeProvider>);

describe('Button', () => {
  it('calls onPress', () => {
    const onPress = jest.fn();
    wrap(<Button title="OTP পাঠাও" onPress={onPress} />);
    fireEvent.press(screen.getByText('OTP পাঠাও'));
    expect(onPress).toHaveBeenCalledTimes(1);
  });

  it('blocks taps while loading', () => {
    const onPress = jest.fn();
    wrap(<Button title="Send" onPress={onPress} loading testID="btn" />);
    fireEvent.press(screen.getByTestId('btn'));
    expect(onPress).not.toHaveBeenCalled();
    expect(screen.queryByText('Send')).toBeNull();
  });
});

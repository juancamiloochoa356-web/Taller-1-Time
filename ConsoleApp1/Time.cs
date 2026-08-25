namespace ConsoleApp1
{
    public class Time
    {
        private int _hour;
        private int _minute;
        private int _second;
        private int _millisecond;
        public int Hour
        {
            get { return _hour; }
        }

        public int Minute
        {
            get { return _minute; }
        }

        public int Second
        {
            get { return _second; }
        }
        public int Millisecond
        {
            get { return _millisecond; }
        }
        public Time()
        {
            _hour = 0;
            _minute = 0;
            _second = 0;
            _millisecond = 0;
        }
        public Time(int hour)
        {
            if (!ValidHour(hour))
            {
                throw new Exception($"The hour: {hour}, is not valid.");
            }

            _hour = hour;
            _minute = 0;
            _second = 0;
            _millisecond = 0;
        }
        public Time(int hour, int minute)
        {
            if (!ValidHour(hour))
            {
                throw new Exception($"The hour: {hour}, is not valid.");
            }

            if (!ValidMinute(minute))
            {
                throw new Exception($"The minute: {minute}, is not valid.");
            }

            _hour = hour;
            _minute = minute;
            _second = 0;
            _millisecond = 0;
        }
        public Time(int hour, int minute, int second)
        {
            if (!ValidHour(hour))
            {
                throw new Exception($"The hour: {hour}, is not valid.");
            }

            if (!ValidMinute(minute))
            {
                throw new Exception($"The minute: {minute}, is not valid.");
            }

            if (!ValidSecond(second))
            {
                throw new Exception($"The second: {second}, is not valid.");
            }

            _hour = hour;
            _minute = minute;
            _second = second;
            _millisecond = 0;
        }
        public Time(int hour, int minute, int second, int millisecond)
        {
            if (!ValidHour(hour))
            {
                throw new Exception($"The hour: {hour}, is not valid.");
            }

            if (!ValidMinute(minute))
            {
                throw new Exception($"The minute: {minute}, is not valid.");
            }

            if (!ValidSecond(second))
            {
                throw new Exception($"The second: {second}, is not valid.");
            }

            if (!ValidMillisecond(millisecond))
            {
                throw new Exception($"The millisecond: {millisecond}, is not valid.");
            }

            _hour = hour;
            _minute = minute;
            _second = second;
            _millisecond = millisecond;
        }
        public override string ToString()
        {
            int hour12 = _hour % 12;

            if (hour12 == 0)
            {
                hour12 = 12;
            }

            string period = _hour < 12 ? "AM" : "PM";

            return $"{hour12:00}:{_minute:00}:{_second:00}.{_millisecond:000} {period}";
        }
        public long ToMilliseconds()
        {
            return (_hour * 60L * 60L * 1000L)
                 + (_minute * 60L * 1000L)
                 + (_second * 1000L)
                 + _millisecond;
        }
        public double ToSeconds()
        {
            return ToMilliseconds() / 1000.0;
        }
        public double ToMinutes()
        {
            return ToSeconds() / 60.0;
        }
        public Time Add(Time otherTime)
        {
            int millisecond = _millisecond + otherTime.Millisecond;
            int second = _second + otherTime.Second;
            int minute = _minute + otherTime.Minute;
            int hour = _hour + otherTime.Hour;

            if (millisecond >= 1000)
            {
                millisecond -= 1000;
                second++;
            }

            if (second >= 60)
            {
                second -= 60;
                minute++;
            }

            if (minute >= 60)
            {
                minute -= 60;
                hour++;
            }

            if (hour >= 24)
            {
                hour -= 24;
            }

            return new Time(hour, minute, second, millisecond);
        }
        public bool IsOtherDay(Time otherTime)
        {
            return ToMilliseconds() + otherTime.ToMilliseconds() >= 24L * 60L * 60L * 1000L;
        }
        private bool ValidHour(int hour)
        {
            return hour >= 0 && hour <= 23;
        }
        private bool ValidMinute(int minute)
        {
            return minute >= 0 && minute <= 59;
        }
        private bool ValidSecond(int second)
        {
            return second >= 0 && second <= 59;
        }
        private bool ValidMillisecond(int millisecond)
        {
            return millisecond >= 0 && millisecond <= 999;
        }
    }
}

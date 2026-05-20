// DecompilerFi decompiler from Assembly-CSharp.dll class: POSIX.Time
using System;

namespace POSIX
{
	public static class Time
	{
		private static readonly DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		public static int NowStamp
		{
			get
			{
				double totalSeconds = DateTime.UtcNow.Subtract(epoch).TotalSeconds;
				int num = (int)totalSeconds;
				if ((double)num > totalSeconds)
				{
					num--;
				}
				return num;
			}
		}

		public static double NowSeconds => DateTime.UtcNow.Subtract(epoch).TotalSeconds;

		public static TimeSpan NowSpan => DateTime.UtcNow.Subtract(epoch);

		public static TimeSpan ElapsedSince(int timeStamp)
		{
			return DateTime.UtcNow.Subtract(epoch.AddSeconds(timeStamp));
		}

		public static TimeSpan ElapsedSince(TimeSpan sinceEpoch)
		{
			return DateTime.UtcNow.Subtract(epoch.Add(sinceEpoch));
		}

		public static TimeSpan ElapsedSince(DateTime dateTime)
		{
			return DateTime.UtcNow.Subtract(dateTime.ToUniversalTime());
		}

		public static double ElapsedSecondsSince(int timeStamp)
		{
			return DateTime.UtcNow.Subtract(epoch.AddSeconds(timeStamp)).TotalSeconds;
		}

		public static double ElapsedSecondsSince(TimeSpan sinceEpoch)
		{
			return DateTime.UtcNow.Subtract(epoch.Add(sinceEpoch)).TotalSeconds;
		}

		public static double ElapsedSecondsSince(DateTime dateTime)
		{
			return DateTime.UtcNow.Subtract(dateTime.ToUniversalTime()).TotalSeconds;
		}

		public static int ElapsedStampSince(int timeStamp)
		{
			double totalSeconds = DateTime.UtcNow.Subtract(epoch.AddSeconds(timeStamp)).TotalSeconds;
			int num = (int)totalSeconds;
			if ((double)num > totalSeconds)
			{
				num--;
			}
			return num;
		}

		public static int ElapsedStampSince(TimeSpan sinceEpoch)
		{
			double totalSeconds = DateTime.UtcNow.Subtract(epoch.Add(sinceEpoch)).TotalSeconds;
			int num = (int)totalSeconds;
			if ((double)num > totalSeconds)
			{
				num--;
			}
			return num;
		}

		public static int ElapsedStampSince(DateTime dateTime)
		{
			double totalSeconds = DateTime.UtcNow.Subtract(dateTime.ToUniversalTime()).TotalSeconds;
			int num = (int)totalSeconds;
			if ((double)num > totalSeconds)
			{
				num--;
			}
			return num;
		}

		public static TimeSpan Elapsed(int timeStampStart, int timeStampEnd)
		{
			return TimeSpan.FromSeconds(timeStampEnd - timeStampStart);
		}

		public static TimeSpan Elapsed(TimeSpan sinceEpochStart, TimeSpan sinceEpochEnd)
		{
			return sinceEpochEnd.Subtract(sinceEpochStart);
		}

		public static TimeSpan Elapsed(DateTime dateTimeStart, DateTime dateTimeEnd)
		{
			return dateTimeEnd.ToUniversalTime().Subtract(dateTimeStart.ToUniversalTime());
		}

		public static double ElapsedSeconds(int timeStampStart, int timeStampEnd)
		{
			return TimeSpan.FromSeconds(timeStampEnd - timeStampStart).TotalSeconds;
		}

		public static double ElapsedSeconds(TimeSpan sinceEpochStart, TimeSpan sinceEpochEnd)
		{
			return sinceEpochEnd.Subtract(sinceEpochStart).TotalSeconds;
		}

		public static double ElapsedSeconds(DateTime dateTimeStart, DateTime dateTimeEnd)
		{
			return dateTimeEnd.ToUniversalTime().Subtract(dateTimeStart.ToUniversalTime()).TotalSeconds;
		}

		public static int ElapsedStamp(int timeStampStart, int timeStampEnd)
		{
			double totalSeconds = TimeSpan.FromSeconds(timeStampEnd - timeStampStart).TotalSeconds;
			int num = (int)totalSeconds;
			if ((double)num > totalSeconds)
			{
				num--;
			}
			return num;
		}

		public static int ElapsedStamp(TimeSpan sinceEpochStart, TimeSpan sinceEpochEnd)
		{
			double totalSeconds = sinceEpochEnd.Subtract(sinceEpochStart).TotalSeconds;
			int num = (int)totalSeconds;
			if ((double)num > totalSeconds)
			{
				num--;
			}
			return num;
		}

		public static int ElapsedStamp(DateTime dateTimeStart, DateTime dateTimeEnd)
		{
			double totalSeconds = dateTimeEnd.ToUniversalTime().Subtract(dateTimeStart.ToUniversalTime()).TotalSeconds;
			int num = (int)totalSeconds;
			if ((double)num > totalSeconds)
			{
				num--;
			}
			return num;
		}
	}
}

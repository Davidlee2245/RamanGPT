using System;
using System.Runtime.InteropServices;

namespace MS.Internal.Security.RightsManagement
{
	// Token: 0x0200007F RID: 127
	[StructLayout(LayoutKind.Sequential)]
	internal class SystemTime
	{
		// Token: 0x06000512 RID: 1298 RVA: 0x0003597C File Offset: 0x00033F7C
		internal SystemTime(DateTime dateTime)
		{
			this.Year = (ushort)dateTime.Year;
			this.Month = (ushort)dateTime.Month;
			this.DayOfWeek = (ushort)dateTime.DayOfWeek;
			this.Day = (ushort)dateTime.Day;
			this.Hour = (ushort)dateTime.Hour;
			this.Minute = (ushort)dateTime.Minute;
			this.Second = (ushort)dateTime.Second;
			this.Milliseconds = (ushort)dateTime.Millisecond;
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x000359FF File Offset: 0x00033FFF
		internal static uint Size
		{
			get
			{
				return 16U;
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00035A04 File Offset: 0x00034004
		internal SystemTime(byte[] dataBuffer)
		{
			this.Year = BitConverter.ToUInt16(dataBuffer, 0);
			this.Month = BitConverter.ToUInt16(dataBuffer, 2);
			this.DayOfWeek = BitConverter.ToUInt16(dataBuffer, 4);
			this.Day = BitConverter.ToUInt16(dataBuffer, 6);
			this.Hour = BitConverter.ToUInt16(dataBuffer, 8);
			this.Minute = BitConverter.ToUInt16(dataBuffer, 10);
			this.Second = BitConverter.ToUInt16(dataBuffer, 12);
			this.Milliseconds = BitConverter.ToUInt16(dataBuffer, 14);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00035A84 File Offset: 0x00034084
		internal DateTime GetDateTime(DateTime defaultValue)
		{
			if (this.Year == 0 && this.Month == 0 && this.Day == 0 && this.Hour == 0 && this.Minute == 0 && this.Second == 0 && this.Milliseconds == 0)
			{
				return defaultValue;
			}
			return new DateTime((int)this.Year, (int)this.Month, (int)this.Day, (int)this.Hour, (int)this.Minute, (int)this.Second, (int)this.Milliseconds);
		}

		// Token: 0x04000967 RID: 2407
		private ushort Year;

		// Token: 0x04000968 RID: 2408
		private ushort Month;

		// Token: 0x04000969 RID: 2409
		private ushort DayOfWeek;

		// Token: 0x0400096A RID: 2410
		private ushort Day;

		// Token: 0x0400096B RID: 2411
		private ushort Hour;

		// Token: 0x0400096C RID: 2412
		private ushort Minute;

		// Token: 0x0400096D RID: 2413
		private ushort Second;

		// Token: 0x0400096E RID: 2414
		private ushort Milliseconds;
	}
}

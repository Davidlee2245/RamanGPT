using System;
using System.Runtime.InteropServices;

namespace MS.Internal.Ink
{
	// Token: 0x02000327 RID: 807
	internal static class Native
	{
		// Token: 0x04001606 RID: 5638
		internal static readonly uint SizeOfInt = (uint)Marshal.SizeOf(typeof(int));

		// Token: 0x04001607 RID: 5639
		internal static readonly uint SizeOfUInt = (uint)Marshal.SizeOf(typeof(uint));

		// Token: 0x04001608 RID: 5640
		internal static readonly uint SizeOfUShort = (uint)Marshal.SizeOf(typeof(ushort));

		// Token: 0x04001609 RID: 5641
		internal static readonly uint SizeOfByte = (uint)Marshal.SizeOf(typeof(byte));

		// Token: 0x0400160A RID: 5642
		internal static readonly uint SizeOfFloat = (uint)Marshal.SizeOf(typeof(float));

		// Token: 0x0400160B RID: 5643
		internal static readonly uint SizeOfDouble = (uint)Marshal.SizeOf(typeof(double));

		// Token: 0x0400160C RID: 5644
		internal static readonly uint SizeOfGuid = (uint)Marshal.SizeOf(typeof(Guid));

		// Token: 0x0400160D RID: 5645
		internal static readonly uint SizeOfDecimal = (uint)Marshal.SizeOf(typeof(decimal));

		// Token: 0x0400160E RID: 5646
		internal const int BitsPerByte = 8;

		// Token: 0x0400160F RID: 5647
		internal const int BitsPerShort = 16;

		// Token: 0x04001610 RID: 5648
		internal const int BitsPerInt = 32;

		// Token: 0x04001611 RID: 5649
		internal const int BitsPerLong = 64;

		// Token: 0x04001612 RID: 5650
		internal const int MaxFloatToIntValue = 2147483583;
	}
}

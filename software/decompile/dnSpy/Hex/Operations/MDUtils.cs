using System;

namespace dnSpy.Hex.Operations
{
	// Token: 0x02000352 RID: 850
	internal static class MDUtils
	{
		// Token: 0x06001DD8 RID: 7640 RVA: 0x00074CC7 File Offset: 0x00072EC7
		public static int GetCompressedUInt32Length(uint value)
		{
			if (value <= 127U)
			{
				return 1;
			}
			if (value <= 16383U)
			{
				return 2;
			}
			if (value <= 536870911U)
			{
				return 4;
			}
			return -1;
		}

		// Token: 0x06001DD9 RID: 7641 RVA: 0x00074CE8 File Offset: 0x00072EE8
		public static void WriteCompressedUInt32(byte[] data, int index, uint value)
		{
			if (value <= 127U)
			{
				data[index] = (byte)value;
				return;
			}
			if (value <= 16383U)
			{
				data[index] = (byte)(value >> 8 | 128U);
				data[index + 1] = (byte)value;
				return;
			}
			if (value <= 536870911U)
			{
				data[index] = (byte)(value >> 24 | 192U);
				data[index + 1] = (byte)(value >> 16);
				data[index + 2] = (byte)(value >> 8);
				data[index + 3] = (byte)value;
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06001DDA RID: 7642 RVA: 0x00074D53 File Offset: 0x00072F53
		public static int Get7BitEncodedIntLength(uint value)
		{
			if (value <= 127U)
			{
				return 1;
			}
			if (value <= 16383U)
			{
				return 2;
			}
			if (value <= 2097151U)
			{
				return 3;
			}
			if (value <= 268435455U)
			{
				return 4;
			}
			return 5;
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x00074D7B File Offset: 0x00072F7B
		public static void Write7BitEncodedIntLength(byte[] data, int index, uint value)
		{
			while (value >= 128U)
			{
				data[index++] = (byte)(value | 128U);
				value >>= 7;
			}
			data[index] = (byte)value;
		}
	}
}

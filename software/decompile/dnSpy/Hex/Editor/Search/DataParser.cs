using System;
using System.Text;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x02000480 RID: 1152
	internal static class DataParser
	{
		// Token: 0x06002697 RID: 9879 RVA: 0x000A2B9C File Offset: 0x000A0D9C
		public static byte[] TryParseData(string text, HexDataKind dataKind, bool isBigEndian)
		{
			switch (dataKind)
			{
			case HexDataKind.Bytes:
				return DataParser.TryParseBytes(text);
			case HexDataKind.Utf8String:
				return DataParser.TryParseUtf8String(text);
			case HexDataKind.Utf16String:
				return DataParser.TryParseUtf16String(text, isBigEndian);
			case HexDataKind.Byte:
				return DataParser.TryParseByte(text);
			case HexDataKind.SByte:
				return DataParser.TryParseSByte(text);
			case HexDataKind.Int16:
				return DataParser.TryParseInt16(text, isBigEndian);
			case HexDataKind.UInt16:
				return DataParser.TryParseUInt16(text, isBigEndian);
			case HexDataKind.Int32:
				return DataParser.TryParseInt32(text, isBigEndian);
			case HexDataKind.UInt32:
				return DataParser.TryParseUInt32(text, isBigEndian);
			case HexDataKind.Int64:
				return DataParser.TryParseInt64(text, isBigEndian);
			case HexDataKind.UInt64:
				return DataParser.TryParseUInt64(text, isBigEndian);
			case HexDataKind.Single:
				return DataParser.TryParseSingle(text, isBigEndian);
			case HexDataKind.Double:
				return DataParser.TryParseDouble(text, isBigEndian);
			default:
				return null;
			}
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x000A2C4A File Offset: 0x000A0E4A
		private static byte[] TryParseBytes(string text)
		{
			return NumberParser.TryParseByteArray(text);
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x000A2C52 File Offset: 0x000A0E52
		private static byte[] TryParseUtf8String(string text)
		{
			return Encoding.UTF8.GetBytes(text);
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x000A2C5F File Offset: 0x000A0E5F
		private static byte[] TryParseUtf16String(string text, bool isBigEndian)
		{
			if (!isBigEndian)
			{
				return Encoding.Unicode.GetBytes(text);
			}
			return Encoding.BigEndianUnicode.GetBytes(text);
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x000A2C7C File Offset: 0x000A0E7C
		private static byte[] TryParseByte(string text)
		{
			ulong value;
			if (!NumberParser.TryParseUnsigned(text, 0UL, 255UL, out value))
			{
				return null;
			}
			return new byte[]
			{
				(byte)value
			};
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x000A2CA8 File Offset: 0x000A0EA8
		private static byte[] TryParseSByte(string text)
		{
			long value;
			if (!NumberParser.TryParseSigned(text, -128L, 127L, out value))
			{
				return null;
			}
			return new byte[]
			{
				(byte)value
			};
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x000A2CD4 File Offset: 0x000A0ED4
		private static byte[] TryParseInt16(string text, bool isBigEndian)
		{
			long value;
			if (!NumberParser.TryParseSigned(text, -32768L, 32767L, out value))
			{
				return null;
			}
			return DataParser.GetBytes((ushort)value, isBigEndian);
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x000A2D04 File Offset: 0x000A0F04
		private static byte[] TryParseUInt16(string text, bool isBigEndian)
		{
			ulong value;
			if (!NumberParser.TryParseUnsigned(text, 0UL, 65535UL, out value))
			{
				return null;
			}
			return DataParser.GetBytes((ushort)value, isBigEndian);
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x000A2D30 File Offset: 0x000A0F30
		private static byte[] TryParseInt32(string text, bool isBigEndian)
		{
			long value;
			if (!NumberParser.TryParseSigned(text, -2147483648L, 2147483647L, out value))
			{
				return null;
			}
			return DataParser.GetBytes((uint)value, isBigEndian);
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x000A2D60 File Offset: 0x000A0F60
		private static byte[] TryParseUInt32(string text, bool isBigEndian)
		{
			ulong value;
			if (!NumberParser.TryParseUnsigned(text, 0UL, (ulong)-1, out value))
			{
				return null;
			}
			return DataParser.GetBytes((uint)value, isBigEndian);
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x000A2D88 File Offset: 0x000A0F88
		private static byte[] TryParseInt64(string text, bool isBigEndian)
		{
			long value;
			if (!NumberParser.TryParseSigned(text, -9223372036854775808L, 9223372036854775807L, out value))
			{
				return null;
			}
			return DataParser.GetBytes((ulong)value, isBigEndian);
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x000A2DBC File Offset: 0x000A0FBC
		private static byte[] TryParseUInt64(string text, bool isBigEndian)
		{
			ulong value;
			if (!NumberParser.TryParseUnsigned(text, 0UL, 18446744073709551615UL, out value))
			{
				return null;
			}
			return DataParser.GetBytes(value, isBigEndian);
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x000A2DE0 File Offset: 0x000A0FE0
		private static byte[] TryParseSingle(string text, bool isBigEndian)
		{
			float value;
			if (!float.TryParse(text, out value))
			{
				return null;
			}
			return DataParser.GetBytes(value, isBigEndian);
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x000A2E00 File Offset: 0x000A1000
		private static byte[] TryParseDouble(string text, bool isBigEndian)
		{
			double value;
			if (!double.TryParse(text, out value))
			{
				return null;
			}
			return DataParser.GetBytes(value, isBigEndian);
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x000A2E20 File Offset: 0x000A1020
		private static byte[] GetBytes(ushort value, bool isBigEndian)
		{
			if (isBigEndian)
			{
				return new byte[]
				{
					(byte)(value >> 8),
					(byte)value
				};
			}
			return BitConverter.GetBytes(value);
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x000A2E3E File Offset: 0x000A103E
		private static byte[] GetBytes(uint value, bool isBigEndian)
		{
			if (isBigEndian)
			{
				return new byte[]
				{
					(byte)(value >> 24),
					(byte)(value >> 16),
					(byte)(value >> 8),
					(byte)value
				};
			}
			return BitConverter.GetBytes(value);
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000A2E6C File Offset: 0x000A106C
		private static byte[] GetBytes(ulong value, bool isBigEndian)
		{
			if (isBigEndian)
			{
				return new byte[]
				{
					(byte)(value >> 56),
					(byte)(value >> 48),
					(byte)(value >> 40),
					(byte)(value >> 32),
					(byte)(value >> 24),
					(byte)(value >> 16),
					(byte)(value >> 8),
					(byte)value
				};
			}
			return BitConverter.GetBytes(value);
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x000A2EC8 File Offset: 0x000A10C8
		private static byte[] GetBytes(float value, bool isBigEndian)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (isBigEndian)
			{
				return DataParser.GetBytes(BitConverter.ToUInt32(bytes, 0), isBigEndian);
			}
			return bytes;
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x000A2EF0 File Offset: 0x000A10F0
		private static byte[] GetBytes(double value, bool isBigEndian)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (isBigEndian)
			{
				return DataParser.GetBytes(BitConverter.ToUInt64(bytes, 0), isBigEndian);
			}
			return bytes;
		}
	}
}

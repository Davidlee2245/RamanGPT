using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200006A RID: 106
	internal static class HexConverter
	{
		// Token: 0x0600034F RID: 847 RVA: 0x0007AAA0 File Offset: 0x000796A0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void ToCharsBuffer(byte value, Span<char> buffer, int startingIndex = 0, HexConverter.Casing casing = HexConverter.Casing.Upper)
		{
			uint num = (uint)(((int)(value & 240) << 4) + (int)(value & 15) - 35209);
			uint num2 = (uint)(((-num & 28784U) >> 4) + num + (HexConverter.Casing)47545U | casing);
			*buffer[startingIndex + 1] = (char)(num2 & 255U);
			*buffer[startingIndex] = (char)(num2 >> 8);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0007AAF8 File Offset: 0x000796F8
		public unsafe static void EncodeToUtf16(ReadOnlySpan<byte> bytes, Span<char> chars, HexConverter.Casing casing = HexConverter.Casing.Upper)
		{
			for (int i = 0; i < bytes.Length; i++)
			{
				HexConverter.ToCharsBuffer(*bytes[i], chars, i * 2, casing);
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0007AB2A File Offset: 0x0007972A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static char ToCharUpper(int value)
		{
			value &= 15;
			value += 48;
			if (value > 57)
			{
				value += 7;
			}
			return (char)value;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0007AB44 File Offset: 0x00079744
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int FromChar(int c)
		{
			if (c < HexConverter.CharToHexLookup.Length)
			{
				return (int)(*HexConverter.CharToHexLookup[c]);
			}
			return 255;
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0007AB76 File Offset: 0x00079776
		public unsafe static ReadOnlySpan<byte> CharToHexLookup
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.21244F82B210125632917591768F6BF22EB6861F80C6C25A25BD26DFB580EA7B), 256);
			}
		}

		// Token: 0x0200006B RID: 107
		public enum Casing : uint
		{
			// Token: 0x04000176 RID: 374
			Upper,
			// Token: 0x04000177 RID: 375
			Lower = 8224U
		}
	}
}

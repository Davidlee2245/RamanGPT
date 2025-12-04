using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000007 RID: 7
	internal static class HexConverter
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00003FD0 File Offset: 0x000031D0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void ToCharsBuffer(byte value, Span<char> buffer, int startingIndex = 0, HexConverter.Casing casing = HexConverter.Casing.Upper)
		{
			uint num = (uint)(((int)(value & 240) << 4) + (int)(value & 15) - 35209);
			uint num2 = (uint)(((-num & 28784U) >> 4) + num + (HexConverter.Casing)47545U | casing);
			*buffer[startingIndex + 1] = (char)(num2 & 255U);
			*buffer[startingIndex] = (char)(num2 >> 8);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00004028 File Offset: 0x00003228
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static int FromChar(int c)
		{
			if (c < HexConverter.CharToHexLookup.Length)
			{
				return (int)(*HexConverter.CharToHexLookup[c]);
			}
			return 255;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000405A File Offset: 0x0000325A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool IsHexChar(int c)
		{
			return HexConverter.FromChar(c) != 255;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000406C File Offset: 0x0000326C
		public unsafe static ReadOnlySpan<byte> CharToHexLookup
		{
			get
			{
				return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.21244F82B210125632917591768F6BF22EB6861F80C6C25A25BD26DFB580EA7B), 256);
			}
		}

		// Token: 0x02000008 RID: 8
		public enum Casing : uint
		{
			// Token: 0x04000005 RID: 5
			Upper,
			// Token: 0x04000006 RID: 6
			Lower = 8224U
		}
	}
}

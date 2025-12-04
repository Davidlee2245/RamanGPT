using System;
using System.Runtime.InteropServices;
using System.Windows.Media.TextFormatting;

namespace MS.Internal
{
	// Token: 0x020000CF RID: 207
	internal static class Classification
	{
		// Token: 0x06000462 RID: 1122
		[DllImport("PresentationNative_cor3.dll")]
		internal static extern void MILGetClassificationTables(out Classification.RawClassificationTables ct);

		// Token: 0x06000463 RID: 1123 RVA: 0x000901A8 File Offset: 0x0008E7A8
		static Classification()
		{
			Classification.RawClassificationTables rawClassificationTables = default(Classification.RawClassificationTables);
			Classification.MILGetClassificationTables(out rawClassificationTables);
			Classification._unicodeClassTable = new SecurityCriticalData<IntPtr>(rawClassificationTables.UnicodeClasses);
			Classification._charAttributeTable = new SecurityCriticalData<IntPtr>(rawClassificationTables.CharacterAttributes);
			Classification._mirroredCharTable = new SecurityCriticalData<IntPtr>(rawClassificationTables.Mirroring);
			Classification._combiningMarksClassification = new SecurityCriticalData<Classification.CombiningMarksClassificationData>(rawClassificationTables.CombiningMarksClassification);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00090204 File Offset: 0x0008E804
		public unsafe static short GetUnicodeClassUTF16(char codepoint)
		{
			IntPtr intPtr = *(IntPtr*)Classification.UnicodeClassTable;
			Invariant.Assert((ulong)intPtr >= 472UL);
			short* ptr = *(intPtr + (IntPtr)(codepoint >> 8) * (IntPtr)sizeof(short*));
			if (ptr >= 472L)
			{
				return ptr[(IntPtr)(codepoint & 'ÿ')];
			}
			return ptr;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00090254 File Offset: 0x0008E854
		public unsafe static short GetUnicodeClass(int unicodeScalar)
		{
			Invariant.Assert(unicodeScalar >= 0 && unicodeScalar <= 1114111);
			short** ptr = *(IntPtr*)(Classification.UnicodeClassTable + (IntPtr)((unicodeScalar >> 16 & 255) % 17) * (IntPtr)sizeof(short**) / (IntPtr)sizeof(short**));
			if (ptr < 472L)
			{
				return ptr;
			}
			short* ptr2 = *(IntPtr*)(ptr + (IntPtr)((unicodeScalar & 65535) >> 8) * (IntPtr)sizeof(short*) / (IntPtr)sizeof(short*));
			if (ptr2 < 472L)
			{
				return ptr2;
			}
			return ptr2[unicodeScalar & 255];
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x000902D4 File Offset: 0x0008E8D4
		internal static int UnicodeScalar(CharacterBufferRange unicodeString, out int sizeofChar)
		{
			Invariant.Assert(unicodeString.CharacterBuffer != null && unicodeString.Length > 0);
			int num = (int)unicodeString[0];
			sizeofChar = 1;
			if (unicodeString.Length >= 2 && (num & 64512) == 55296 && (unicodeString[1] & 'ﰀ') == '\udc00')
			{
				num = ((num & 1023) << 10 | (int)(unicodeString[1] & 'Ͽ')) + 65536;
				sizeofChar++;
			}
			return num;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0009035C File Offset: 0x0008E95C
		public unsafe static bool IsCombining(int unicodeScalar)
		{
			byte itemClass = Classification.CharAttributeTable[Classification.GetUnicodeClass(unicodeScalar)].ItemClass;
			return itemClass == 7 || itemClass == 8 || Classification.IsIVS(unicodeScalar);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00090393 File Offset: 0x0008E993
		public unsafe static bool IsJoiner(int unicodeScalar)
		{
			return Classification.CharAttributeTable[Classification.GetUnicodeClass(unicodeScalar)].ItemClass == 10;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x000903B2 File Offset: 0x0008E9B2
		public static bool IsIVS(int unicodeScalar)
		{
			return unicodeScalar >= 917760 && unicodeScalar <= 917999;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000903CC File Offset: 0x0008E9CC
		public unsafe static int AdvanceUntilUTF16(CharacterBuffer charBuffer, int offsetToFirstChar, int stringLength, ushort mask, out ushort charFlags)
		{
			int i = offsetToFirstChar;
			int num = offsetToFirstChar + stringLength;
			charFlags = 0;
			while (i < num)
			{
				ushort flags = Classification.CharAttributeTable[Classification.GetUnicodeClassUTF16(charBuffer[i])].Flags;
				if ((flags & mask) != 0)
				{
					break;
				}
				charFlags |= flags;
				i++;
			}
			return i - offsetToFirstChar;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00090420 File Offset: 0x0008EA20
		public unsafe static int AdvanceWhile(CharacterBufferRange unicodeString, ItemClass itemClass)
		{
			int i = 0;
			int length = unicodeString.Length;
			int num = 0;
			while (i < length)
			{
				int unicodeScalar = Classification.UnicodeScalar(new CharacterBufferRange(unicodeString, i, length - i), out num);
				if (Classification.CharAttributeTable[Classification.GetUnicodeClass(unicodeScalar)].ItemClass != (byte)itemClass)
				{
					break;
				}
				i += num;
			}
			return i;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x00090474 File Offset: 0x0008EA74
		private unsafe static short*** UnicodeClassTable
		{
			get
			{
				return (short***)((void*)Classification._unicodeClassTable.Value);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x00090494 File Offset: 0x0008EA94
		private unsafe static CharacterAttribute* CharAttributeTable
		{
			get
			{
				return (CharacterAttribute*)((void*)Classification._charAttributeTable.Value);
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x000904B3 File Offset: 0x0008EAB3
		internal unsafe static CharacterAttribute CharAttributeOf(int charClass)
		{
			Invariant.Assert(charClass >= 0 && charClass < 472);
			return Classification.CharAttributeTable[charClass];
		}

		// Token: 0x04000512 RID: 1298
		private static readonly SecurityCriticalData<IntPtr> _unicodeClassTable;

		// Token: 0x04000513 RID: 1299
		private static readonly SecurityCriticalData<IntPtr> _charAttributeTable;

		// Token: 0x04000514 RID: 1300
		private static readonly SecurityCriticalData<IntPtr> _mirroredCharTable;

		// Token: 0x04000515 RID: 1301
		private static readonly SecurityCriticalData<Classification.CombiningMarksClassificationData> _combiningMarksClassification;

		// Token: 0x020000D2 RID: 210
		internal struct CombiningMarksClassificationData
		{
			// Token: 0x0400051C RID: 1308
			internal IntPtr CombiningCharsIndexes;

			// Token: 0x0400051D RID: 1309
			internal int CombiningCharsIndexesTableLength;

			// Token: 0x0400051E RID: 1310
			internal int CombiningCharsIndexesTableSegmentLength;

			// Token: 0x0400051F RID: 1311
			internal IntPtr CombiningMarkIndexes;

			// Token: 0x04000520 RID: 1312
			internal int CombiningMarkIndexesTableLength;

			// Token: 0x04000521 RID: 1313
			internal IntPtr CombinationChars;

			// Token: 0x04000522 RID: 1314
			internal int CombinationCharsBaseCount;

			// Token: 0x04000523 RID: 1315
			internal int CombinationCharsMarkCount;
		}

		// Token: 0x020000D3 RID: 211
		internal struct RawClassificationTables
		{
			// Token: 0x04000524 RID: 1316
			internal IntPtr UnicodeClasses;

			// Token: 0x04000525 RID: 1317
			internal IntPtr CharacterAttributes;

			// Token: 0x04000526 RID: 1318
			internal IntPtr Mirroring;

			// Token: 0x04000527 RID: 1319
			internal Classification.CombiningMarksClassificationData CombiningMarksClassification;
		}
	}
}

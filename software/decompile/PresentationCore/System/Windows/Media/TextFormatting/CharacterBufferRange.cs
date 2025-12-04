using System;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x020000D4 RID: 212
	public struct CharacterBufferRange : IEquatable<CharacterBufferRange>
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x000904DD File Offset: 0x0008EADD
		public CharacterBufferRange(char[] characterArray, int offsetToFirstChar, int characterLength)
		{
			this = new CharacterBufferRange(new CharacterBufferReference(characterArray, offsetToFirstChar), characterLength);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000904ED File Offset: 0x0008EAED
		public CharacterBufferRange(string characterString, int offsetToFirstChar, int characterLength)
		{
			this = new CharacterBufferRange(new CharacterBufferReference(characterString, offsetToFirstChar), characterLength);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x000904FD File Offset: 0x0008EAFD
		[CLSCompliant(false)]
		public unsafe CharacterBufferRange(char* unsafeCharacterString, int characterLength)
		{
			this = new CharacterBufferRange(new CharacterBufferReference(unsafeCharacterString, characterLength), characterLength);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00090510 File Offset: 0x0008EB10
		internal CharacterBufferRange(CharacterBufferReference characterBufferReference, int characterLength)
		{
			if (characterLength < 0)
			{
				throw new ArgumentOutOfRangeException("characterLength", SR.Get("ParameterCannotBeNegative"));
			}
			int num = (characterBufferReference.CharacterBuffer != null) ? (characterBufferReference.CharacterBuffer.Count - characterBufferReference.OffsetToFirstChar) : 0;
			if (characterLength > num)
			{
				throw new ArgumentOutOfRangeException("characterLength", SR.Get("ParameterCannotBeGreaterThan", new object[]
				{
					num
				}));
			}
			this._charBufferRef = characterBufferReference;
			this._length = characterLength;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0009058D File Offset: 0x0008EB8D
		internal CharacterBufferRange(CharacterBufferRange characterBufferRange, int offsetToFirstChar, int characterLength)
		{
			this = new CharacterBufferRange(characterBufferRange.CharacterBuffer, characterBufferRange.OffsetToFirstChar + offsetToFirstChar, characterLength);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x000905A6 File Offset: 0x0008EBA6
		internal CharacterBufferRange(string charString)
		{
			this = new CharacterBufferRange(new StringCharacterBuffer(charString), 0, charString.Length);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000905BB File Offset: 0x0008EBBB
		internal CharacterBufferRange(CharacterBuffer charBuffer, int offsetToFirstChar, int characterLength)
		{
			this = new CharacterBufferRange(new CharacterBufferReference(charBuffer, offsetToFirstChar), characterLength);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x000905CB File Offset: 0x0008EBCB
		internal CharacterBufferRange(TextRun textRun)
		{
			this._charBufferRef = textRun.CharacterBufferReference;
			this._length = textRun.Length;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000905E5 File Offset: 0x0008EBE5
		public override int GetHashCode()
		{
			return this._charBufferRef.GetHashCode() ^ this._length;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000905FF File Offset: 0x0008EBFF
		public override bool Equals(object obj)
		{
			return obj is CharacterBufferRange && this.Equals((CharacterBufferRange)obj);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00090617 File Offset: 0x0008EC17
		public bool Equals(CharacterBufferRange value)
		{
			return this._charBufferRef.Equals(value._charBufferRef) && this._length == value._length;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0009063C File Offset: 0x0008EC3C
		public static bool operator ==(CharacterBufferRange left, CharacterBufferRange right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00090646 File Offset: 0x0008EC46
		public static bool operator !=(CharacterBufferRange left, CharacterBufferRange right)
		{
			return !(left == right);
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00090652 File Offset: 0x0008EC52
		public CharacterBufferReference CharacterBufferReference
		{
			get
			{
				return this._charBufferRef;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0009065A File Offset: 0x0008EC5A
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00090664 File Offset: 0x0008EC64
		public static CharacterBufferRange Empty
		{
			get
			{
				return default(CharacterBufferRange);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0009067A File Offset: 0x0008EC7A
		internal bool IsEmpty
		{
			get
			{
				return this._charBufferRef.CharacterBuffer == null || this._length <= 0;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00090697 File Offset: 0x0008EC97
		internal CharacterBuffer CharacterBuffer
		{
			get
			{
				return this._charBufferRef.CharacterBuffer;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x000906A4 File Offset: 0x0008ECA4
		internal int OffsetToFirstChar
		{
			get
			{
				return this._charBufferRef.OffsetToFirstChar;
			}
		}

		// Token: 0x170000AC RID: 172
		internal char this[int index]
		{
			get
			{
				Invariant.Assert(index >= 0 && index < this._length);
				return this._charBufferRef.CharacterBuffer[this._charBufferRef.OffsetToFirstChar + index];
			}
		}

		// Token: 0x04000528 RID: 1320
		private CharacterBufferReference _charBufferRef;

		// Token: 0x04000529 RID: 1321
		private int _length;
	}
}

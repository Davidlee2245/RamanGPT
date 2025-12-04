using System;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000172 RID: 370
	public struct CharacterBufferReference : IEquatable<CharacterBufferReference>
	{
		// Token: 0x0600124F RID: 4687 RVA: 0x000B6B85 File Offset: 0x000B5185
		public CharacterBufferReference(char[] characterArray, int offsetToFirstChar)
		{
			this = new CharacterBufferReference(new CharArrayCharacterBuffer(characterArray), offsetToFirstChar);
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x000B6B94 File Offset: 0x000B5194
		public CharacterBufferReference(string characterString, int offsetToFirstChar)
		{
			this = new CharacterBufferReference(new StringCharacterBuffer(characterString), offsetToFirstChar);
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x000B6BA3 File Offset: 0x000B51A3
		[CLSCompliant(false)]
		public unsafe CharacterBufferReference(char* unsafeCharacterString, int characterLength)
		{
			this = new CharacterBufferReference(new UnsafeStringCharacterBuffer(unsafeCharacterString, characterLength), 0);
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x000B6BB4 File Offset: 0x000B51B4
		internal CharacterBufferReference(CharacterBuffer charBuffer, int offsetToFirstChar)
		{
			if (offsetToFirstChar < 0)
			{
				throw new ArgumentOutOfRangeException("offsetToFirstChar", SR.Get("ParameterCannotBeNegative"));
			}
			int num = (charBuffer == null) ? 0 : Math.Max(0, charBuffer.Count - 1);
			if (offsetToFirstChar > num)
			{
				throw new ArgumentOutOfRangeException("offsetToFirstChar", SR.Get("ParameterCannotBeGreaterThan", new object[]
				{
					num
				}));
			}
			this._charBuffer = charBuffer;
			this._offsetToFirstChar = offsetToFirstChar;
		}

		// Token: 0x06001253 RID: 4691 RVA: 0x000B6C25 File Offset: 0x000B5225
		public override int GetHashCode()
		{
			if (this._charBuffer == null)
			{
				return 0;
			}
			return this._charBuffer.GetHashCode() ^ this._offsetToFirstChar;
		}

		// Token: 0x06001254 RID: 4692 RVA: 0x000B6C43 File Offset: 0x000B5243
		public override bool Equals(object obj)
		{
			return obj is CharacterBufferReference && this.Equals((CharacterBufferReference)obj);
		}

		// Token: 0x06001255 RID: 4693 RVA: 0x000B6C5B File Offset: 0x000B525B
		public bool Equals(CharacterBufferReference value)
		{
			return this._charBuffer == value._charBuffer && this._offsetToFirstChar == value._offsetToFirstChar;
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x000B6C7B File Offset: 0x000B527B
		public static bool operator ==(CharacterBufferReference left, CharacterBufferReference right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001257 RID: 4695 RVA: 0x000B6C85 File Offset: 0x000B5285
		public static bool operator !=(CharacterBufferReference left, CharacterBufferReference right)
		{
			return !(left == right);
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06001258 RID: 4696 RVA: 0x000B6C91 File Offset: 0x000B5291
		internal CharacterBuffer CharacterBuffer
		{
			get
			{
				return this._charBuffer;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x000B6C99 File Offset: 0x000B5299
		internal int OffsetToFirstChar
		{
			get
			{
				return this._offsetToFirstChar;
			}
		}

		// Token: 0x04000CB0 RID: 3248
		private CharacterBuffer _charBuffer;

		// Token: 0x04000CB1 RID: 3249
		private int _offsetToFirstChar;
	}
}

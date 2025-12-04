using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x0200022D RID: 557
	public struct CharacterHit : IEquatable<CharacterHit>
	{
		// Token: 0x06001AFA RID: 6906 RVA: 0x000D847B File Offset: 0x000D6A7B
		public CharacterHit(int firstCharacterIndex, int trailingLength)
		{
			this._firstCharacterIndex = firstCharacterIndex;
			this._trailingLength = trailingLength;
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x000D848B File Offset: 0x000D6A8B
		public int FirstCharacterIndex
		{
			get
			{
				return this._firstCharacterIndex;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001AFC RID: 6908 RVA: 0x000D8493 File Offset: 0x000D6A93
		public int TrailingLength
		{
			get
			{
				return this._trailingLength;
			}
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x000D849B File Offset: 0x000D6A9B
		public static bool operator ==(CharacterHit left, CharacterHit right)
		{
			return left._firstCharacterIndex == right._firstCharacterIndex && left._trailingLength == right._trailingLength;
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x000D84BB File Offset: 0x000D6ABB
		public static bool operator !=(CharacterHit left, CharacterHit right)
		{
			return !(left == right);
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x000D84C7 File Offset: 0x000D6AC7
		public bool Equals(CharacterHit obj)
		{
			return this == obj;
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x000D84D5 File Offset: 0x000D6AD5
		public override bool Equals(object obj)
		{
			return obj is CharacterHit && this == (CharacterHit)obj;
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x000D84F2 File Offset: 0x000D6AF2
		public override int GetHashCode()
		{
			return this._firstCharacterIndex.GetHashCode() ^ this._trailingLength.GetHashCode();
		}

		// Token: 0x040010B1 RID: 4273
		private int _firstCharacterIndex;

		// Token: 0x040010B2 RID: 4274
		private int _trailingLength;
	}
}

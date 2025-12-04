using System;
using System.Windows.Media.TextFormatting;
using MS.Internal.Generic;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000240 RID: 576
	internal struct LexicalChunk
	{
		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06001B1C RID: 6940 RVA: 0x000D8662 File Offset: 0x000D6C62
		internal TextLexicalBreaks Breaks
		{
			get
			{
				return this._breaks;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06001B1D RID: 6941 RVA: 0x000D866A File Offset: 0x000D6C6A
		internal bool IsNoBreak
		{
			get
			{
				return this._breaks == null;
			}
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x000D8675 File Offset: 0x000D6C75
		internal LexicalChunk(TextLexicalBreaks breaks, SpanVector<int> ichVector)
		{
			Invariant.Assert(breaks != null);
			this._breaks = breaks;
			this._ichVector = ichVector;
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x000D8690 File Offset: 0x000D6C90
		internal int LSCPToCharacterIndex(int lsdcp)
		{
			if (this._ichVector.Count > 0)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				for (int i = 0; i < this._ichVector.Count; i++)
				{
					Span<int> span = this._ichVector[i];
					int value = span.Value;
					if (value > lsdcp)
					{
						return num - num2 + Math.Min(num2, lsdcp - num3);
					}
					num += span.Length;
					num2 = span.Length;
					num3 = value;
				}
				return num - num2 + Math.Min(num2, lsdcp - num3);
			}
			return lsdcp;
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x000D8718 File Offset: 0x000D6D18
		internal int CharacterIndexToLSCP(int ich)
		{
			if (this._ichVector.Count > 0)
			{
				SpanRider<int> spanRider = new SpanRider<int>(this._ichVector);
				spanRider.At(ich);
				return spanRider.CurrentValue + ich - spanRider.CurrentSpanStart;
			}
			return ich;
		}

		// Token: 0x04001113 RID: 4371
		private TextLexicalBreaks _breaks;

		// Token: 0x04001114 RID: 4372
		private SpanVector<int> _ichVector;
	}
}

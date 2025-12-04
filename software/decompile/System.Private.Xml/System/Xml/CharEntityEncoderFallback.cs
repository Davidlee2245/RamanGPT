using System;
using System.Text;

namespace System.Xml
{
	// Token: 0x0200010D RID: 269
	internal class CharEntityEncoderFallback : EncoderFallback
	{
		// Token: 0x06000C9C RID: 3228 RVA: 0x0009F66E File Offset: 0x0009E26E
		internal CharEntityEncoderFallback()
		{
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0009F676 File Offset: 0x0009E276
		public override EncoderFallbackBuffer CreateFallbackBuffer()
		{
			if (this._fallbackBuffer == null)
			{
				this._fallbackBuffer = new CharEntityEncoderFallbackBuffer(this);
			}
			return this._fallbackBuffer;
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0009F692 File Offset: 0x0009E292
		public override int MaxCharCount
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x1700055D RID: 1373
		// (set) Token: 0x06000C9F RID: 3231 RVA: 0x0009F696 File Offset: 0x0009E296
		internal int StartOffset
		{
			set
			{
				this._startOffset = value;
			}
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0009F69F File Offset: 0x0009E29F
		internal void Reset(int[] textContentMarks, int endMarkPos)
		{
			this._textContentMarks = textContentMarks;
			this._endMarkPos = endMarkPos;
			this._curMarkPos = 0;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0009F6B8 File Offset: 0x0009E2B8
		internal bool CanReplaceAt(int index)
		{
			int num = this._curMarkPos;
			int num2 = this._startOffset + index;
			while (num < this._endMarkPos && num2 >= this._textContentMarks[num + 1])
			{
				num++;
			}
			this._curMarkPos = num;
			return (num & 1) != 0;
		}

		// Token: 0x0400051A RID: 1306
		private CharEntityEncoderFallbackBuffer _fallbackBuffer;

		// Token: 0x0400051B RID: 1307
		private int[] _textContentMarks;

		// Token: 0x0400051C RID: 1308
		private int _endMarkPos;

		// Token: 0x0400051D RID: 1309
		private int _curMarkPos;

		// Token: 0x0400051E RID: 1310
		private int _startOffset;
	}
}

using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000233 RID: 563
	public sealed class TextRunBounds
	{
		// Token: 0x06001B06 RID: 6918 RVA: 0x000D8540 File Offset: 0x000D6B40
		internal TextRunBounds(Rect bounds, int cpFirst, int cpEnd, TextRun textRun)
		{
			this._cpFirst = cpFirst;
			this._cch = cpEnd - cpFirst;
			this._bounds = bounds;
			this._textRun = textRun;
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001B07 RID: 6919 RVA: 0x000D8567 File Offset: 0x000D6B67
		public int TextSourceCharacterIndex
		{
			get
			{
				return this._cpFirst;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001B08 RID: 6920 RVA: 0x000D856F File Offset: 0x000D6B6F
		public int Length
		{
			get
			{
				return this._cch;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001B09 RID: 6921 RVA: 0x000D8577 File Offset: 0x000D6B77
		public Rect Rectangle
		{
			get
			{
				return this._bounds;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001B0A RID: 6922 RVA: 0x000D857F File Offset: 0x000D6B7F
		public TextRun TextRun
		{
			get
			{
				return this._textRun;
			}
		}

		// Token: 0x040010DD RID: 4317
		private int _cpFirst;

		// Token: 0x040010DE RID: 4318
		private int _cch;

		// Token: 0x040010DF RID: 4319
		private Rect _bounds;

		// Token: 0x040010E0 RID: 4320
		private TextRun _textRun;
	}
}

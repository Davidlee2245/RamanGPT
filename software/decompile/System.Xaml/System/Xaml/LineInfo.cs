using System;

namespace System.Xaml
{
	// Token: 0x0200002A RID: 42
	internal class LineInfo
	{
		// Token: 0x06000167 RID: 359 RVA: 0x0001F233 File Offset: 0x0001E033
		internal LineInfo(int lineNumber, int linePosition)
		{
			this._lineNumber = lineNumber;
			this._linePosition = linePosition;
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0001F249 File Offset: 0x0001E049
		public int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0001F251 File Offset: 0x0001E051
		public int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		// Token: 0x040001AF RID: 431
		private int _lineNumber;

		// Token: 0x040001B0 RID: 432
		private int _linePosition;
	}
}

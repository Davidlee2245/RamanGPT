using System;

namespace System.Xml
{
	// Token: 0x020000E6 RID: 230
	internal struct LineInfo
	{
		// Token: 0x06000B35 RID: 2869 RVA: 0x0009AB2D File Offset: 0x0009972D
		public LineInfo(int lineNo, int linePos)
		{
			this.lineNo = lineNo;
			this.linePos = linePos;
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0009AB2D File Offset: 0x0009972D
		public void Set(int lineNo, int linePos)
		{
			this.lineNo = lineNo;
			this.linePos = linePos;
		}

		// Token: 0x040004AE RID: 1198
		internal int lineNo;

		// Token: 0x040004AF RID: 1199
		internal int linePos;
	}
}

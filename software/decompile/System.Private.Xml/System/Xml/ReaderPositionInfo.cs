using System;

namespace System.Xml
{
	// Token: 0x020000E4 RID: 228
	internal class ReaderPositionInfo : PositionInfo
	{
		// Token: 0x06000B2E RID: 2862 RVA: 0x0009AAF7 File Offset: 0x000996F7
		public ReaderPositionInfo(IXmlLineInfo lineInfo)
		{
			this._lineInfo = lineInfo;
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0009AB06 File Offset: 0x00099706
		public override bool HasLineInfo()
		{
			return this._lineInfo.HasLineInfo();
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x0009AB13 File Offset: 0x00099713
		public override int LineNumber
		{
			get
			{
				return this._lineInfo.LineNumber;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x0009AB20 File Offset: 0x00099720
		public override int LinePosition
		{
			get
			{
				return this._lineInfo.LinePosition;
			}
		}

		// Token: 0x040004AD RID: 1197
		private readonly IXmlLineInfo _lineInfo;
	}
}

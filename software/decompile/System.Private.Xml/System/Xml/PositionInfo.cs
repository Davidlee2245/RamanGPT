using System;

namespace System.Xml
{
	// Token: 0x020000E3 RID: 227
	internal class PositionInfo : IXmlLineInfo
	{
		// Token: 0x06000B29 RID: 2857 RVA: 0x00070238 File Offset: 0x0006EE38
		public virtual bool HasLineInfo()
		{
			return false;
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x00070238 File Offset: 0x0006EE38
		public virtual int LineNumber
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00070238 File Offset: 0x0006EE38
		public virtual int LinePosition
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0009AAD4 File Offset: 0x000996D4
		public static PositionInfo GetPositionInfo(object o)
		{
			IXmlLineInfo xmlLineInfo = o as IXmlLineInfo;
			if (xmlLineInfo != null)
			{
				return new ReaderPositionInfo(xmlLineInfo);
			}
			return new PositionInfo();
		}
	}
}

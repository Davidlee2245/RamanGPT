using System;

namespace System.Xml
{
	// Token: 0x0200013B RID: 315
	internal class XmlAsyncCheckReaderWithLineInfo : XmlAsyncCheckReader, IXmlLineInfo
	{
		// Token: 0x06000E15 RID: 3605 RVA: 0x000A32F2 File Offset: 0x000A1EF2
		public XmlAsyncCheckReaderWithLineInfo(XmlReader reader) : base(reader)
		{
			this._readerAsIXmlLineInfo = (IXmlLineInfo)reader;
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x000A3307 File Offset: 0x000A1F07
		public virtual bool HasLineInfo()
		{
			return this._readerAsIXmlLineInfo.HasLineInfo();
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x000A3314 File Offset: 0x000A1F14
		public virtual int LineNumber
		{
			get
			{
				return this._readerAsIXmlLineInfo.LineNumber;
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x000A3321 File Offset: 0x000A1F21
		public virtual int LinePosition
		{
			get
			{
				return this._readerAsIXmlLineInfo.LinePosition;
			}
		}

		// Token: 0x040005CE RID: 1486
		private readonly IXmlLineInfo _readerAsIXmlLineInfo;
	}
}

using System;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000525 RID: 1317
	internal class XmlDateTimeSortKey : XmlIntegerSortKey
	{
		// Token: 0x060033F9 RID: 13305 RVA: 0x00174C35 File Offset: 0x00173835
		public XmlDateTimeSortKey(DateTime value, XmlCollation collation) : base(value.Ticks, collation)
		{
		}
	}
}

using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000437 RID: 1079
	internal class Sort : XslNode
	{
		// Token: 0x06002BDC RID: 11228 RVA: 0x001519F4 File Offset: 0x001505F4
		public Sort(string select, string lang, string dataType, string order, string caseOrder, XslVersion xslVer) : base(XslNodeType.Sort, null, select, xslVer)
		{
			this.Lang = lang;
			this.DataType = dataType;
			this.Order = order;
			this.CaseOrder = caseOrder;
		}

		// Token: 0x040018DF RID: 6367
		public readonly string Lang;

		// Token: 0x040018E0 RID: 6368
		public readonly string DataType;

		// Token: 0x040018E1 RID: 6369
		public readonly string Order;

		// Token: 0x040018E2 RID: 6370
		public readonly string CaseOrder;
	}
}

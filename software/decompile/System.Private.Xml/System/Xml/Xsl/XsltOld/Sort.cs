using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200045F RID: 1119
	internal class Sort
	{
		// Token: 0x06002DA0 RID: 11680 RVA: 0x0015C36D File Offset: 0x0015AF6D
		public Sort(int sortkey, string xmllang, XmlDataType datatype, XmlSortOrder xmlorder, XmlCaseOrder xmlcaseorder)
		{
			this.select = sortkey;
			this.lang = xmllang;
			this.dataType = datatype;
			this.order = xmlorder;
			this.caseOrder = xmlcaseorder;
		}

		// Token: 0x04001995 RID: 6549
		internal int select;

		// Token: 0x04001996 RID: 6550
		internal string lang;

		// Token: 0x04001997 RID: 6551
		internal XmlDataType dataType;

		// Token: 0x04001998 RID: 6552
		internal XmlSortOrder order;

		// Token: 0x04001999 RID: 6553
		internal XmlCaseOrder caseOrder;
	}
}

using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000385 RID: 901
	public enum XmlSchemaForm
	{
		// Token: 0x040013F3 RID: 5107
		[XmlIgnore]
		None,
		// Token: 0x040013F4 RID: 5108
		[XmlEnum("qualified")]
		Qualified,
		// Token: 0x040013F5 RID: 5109
		[XmlEnum("unqualified")]
		Unqualified
	}
}

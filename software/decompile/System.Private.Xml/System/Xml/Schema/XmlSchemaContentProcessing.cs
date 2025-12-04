using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200036E RID: 878
	public enum XmlSchemaContentProcessing
	{
		// Token: 0x040013A9 RID: 5033
		[XmlIgnore]
		None,
		// Token: 0x040013AA RID: 5034
		[XmlEnum("skip")]
		Skip,
		// Token: 0x040013AB RID: 5035
		[XmlEnum("lax")]
		Lax,
		// Token: 0x040013AC RID: 5036
		[XmlEnum("strict")]
		Strict
	}
}

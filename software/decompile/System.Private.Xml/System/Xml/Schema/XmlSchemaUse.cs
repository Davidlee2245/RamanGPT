using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003AE RID: 942
	public enum XmlSchemaUse
	{
		// Token: 0x04001472 RID: 5234
		[XmlIgnore]
		None,
		// Token: 0x04001473 RID: 5235
		[XmlEnum("optional")]
		Optional,
		// Token: 0x04001474 RID: 5236
		[XmlEnum("prohibited")]
		Prohibited,
		// Token: 0x04001475 RID: 5237
		[XmlEnum("required")]
		Required
	}
}

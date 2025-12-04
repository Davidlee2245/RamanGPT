using System;

namespace System.Xml
{
	// Token: 0x02000137 RID: 311
	public enum ValidationType
	{
		// Token: 0x040005C2 RID: 1474
		None,
		// Token: 0x040005C3 RID: 1475
		[Obsolete("Validation type should be specified as DTD or Schema.")]
		Auto,
		// Token: 0x040005C4 RID: 1476
		DTD,
		// Token: 0x040005C5 RID: 1477
		[Obsolete("XDR Validation through XmlValidatingReader is obsoleted")]
		XDR,
		// Token: 0x040005C6 RID: 1478
		Schema
	}
}

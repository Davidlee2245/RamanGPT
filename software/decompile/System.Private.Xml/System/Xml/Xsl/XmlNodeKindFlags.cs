using System;

namespace System.Xml.Xsl
{
	// Token: 0x020003F0 RID: 1008
	[Flags]
	internal enum XmlNodeKindFlags
	{
		// Token: 0x040016B2 RID: 5810
		None = 0,
		// Token: 0x040016B3 RID: 5811
		Document = 1,
		// Token: 0x040016B4 RID: 5812
		Element = 2,
		// Token: 0x040016B5 RID: 5813
		Attribute = 4,
		// Token: 0x040016B6 RID: 5814
		Text = 8,
		// Token: 0x040016B7 RID: 5815
		Comment = 16,
		// Token: 0x040016B8 RID: 5816
		PI = 32,
		// Token: 0x040016B9 RID: 5817
		Namespace = 64,
		// Token: 0x040016BA RID: 5818
		Content = 58,
		// Token: 0x040016BB RID: 5819
		Any = 127
	}
}

using System;

namespace System.Xml.Xsl
{
	// Token: 0x02000401 RID: 1025
	[Flags]
	internal enum XslFlags
	{
		// Token: 0x04001730 RID: 5936
		None = 0,
		// Token: 0x04001731 RID: 5937
		String = 1,
		// Token: 0x04001732 RID: 5938
		Number = 2,
		// Token: 0x04001733 RID: 5939
		Boolean = 4,
		// Token: 0x04001734 RID: 5940
		Node = 8,
		// Token: 0x04001735 RID: 5941
		Nodeset = 16,
		// Token: 0x04001736 RID: 5942
		Rtf = 32,
		// Token: 0x04001737 RID: 5943
		TypeFilter = 63,
		// Token: 0x04001738 RID: 5944
		AnyType = 63,
		// Token: 0x04001739 RID: 5945
		Current = 256,
		// Token: 0x0400173A RID: 5946
		Position = 512,
		// Token: 0x0400173B RID: 5947
		Last = 1024,
		// Token: 0x0400173C RID: 5948
		FocusFilter = 1792,
		// Token: 0x0400173D RID: 5949
		FullFocus = 1792,
		// Token: 0x0400173E RID: 5950
		HasCalls = 4096,
		// Token: 0x0400173F RID: 5951
		MayBeDefault = 8192,
		// Token: 0x04001740 RID: 5952
		SideEffects = 16384,
		// Token: 0x04001741 RID: 5953
		Stop = 32768
	}
}

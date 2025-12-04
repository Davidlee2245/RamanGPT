using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200018C RID: 396
	public enum MetadataEvent
	{
		// Token: 0x040006D0 RID: 1744
		BeginCreateTables,
		// Token: 0x040006D1 RID: 1745
		AllocateTypeDefRids,
		// Token: 0x040006D2 RID: 1746
		AllocateMemberDefRids,
		// Token: 0x040006D3 RID: 1747
		MemberDefRidsAllocated,
		// Token: 0x040006D4 RID: 1748
		MemberDefsInitialized,
		// Token: 0x040006D5 RID: 1749
		BeforeSortTables,
		// Token: 0x040006D6 RID: 1750
		MostTablesSorted,
		// Token: 0x040006D7 RID: 1751
		MemberDefCustomAttributesWritten,
		// Token: 0x040006D8 RID: 1752
		BeginAddResources,
		// Token: 0x040006D9 RID: 1753
		EndAddResources,
		// Token: 0x040006DA RID: 1754
		BeginWriteMethodBodies,
		// Token: 0x040006DB RID: 1755
		EndWriteMethodBodies,
		// Token: 0x040006DC RID: 1756
		OnAllTablesSorted,
		// Token: 0x040006DD RID: 1757
		EndCreateTables
	}
}

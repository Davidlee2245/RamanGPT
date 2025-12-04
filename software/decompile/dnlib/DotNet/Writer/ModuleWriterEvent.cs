using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200019D RID: 413
	public enum ModuleWriterEvent
	{
		// Token: 0x0400075C RID: 1884
		Begin,
		// Token: 0x0400075D RID: 1885
		PESectionsCreated,
		// Token: 0x0400075E RID: 1886
		ChunksCreated,
		// Token: 0x0400075F RID: 1887
		ChunksAddedToSections,
		// Token: 0x04000760 RID: 1888
		MDBeginCreateTables,
		// Token: 0x04000761 RID: 1889
		MDAllocateTypeDefRids,
		// Token: 0x04000762 RID: 1890
		MDAllocateMemberDefRids,
		// Token: 0x04000763 RID: 1891
		MDMemberDefRidsAllocated,
		// Token: 0x04000764 RID: 1892
		MDMemberDefsInitialized,
		// Token: 0x04000765 RID: 1893
		MDBeforeSortTables,
		// Token: 0x04000766 RID: 1894
		MDMostTablesSorted,
		// Token: 0x04000767 RID: 1895
		MDMemberDefCustomAttributesWritten,
		// Token: 0x04000768 RID: 1896
		MDBeginAddResources,
		// Token: 0x04000769 RID: 1897
		MDEndAddResources,
		// Token: 0x0400076A RID: 1898
		MDBeginWriteMethodBodies,
		// Token: 0x0400076B RID: 1899
		MDEndWriteMethodBodies,
		// Token: 0x0400076C RID: 1900
		MDOnAllTablesSorted,
		// Token: 0x0400076D RID: 1901
		MDEndCreateTables,
		// Token: 0x0400076E RID: 1902
		BeginWritePdb,
		// Token: 0x0400076F RID: 1903
		EndWritePdb,
		// Token: 0x04000770 RID: 1904
		BeginCalculateRvasAndFileOffsets,
		// Token: 0x04000771 RID: 1905
		EndCalculateRvasAndFileOffsets,
		// Token: 0x04000772 RID: 1906
		BeginWriteChunks,
		// Token: 0x04000773 RID: 1907
		EndWriteChunks,
		// Token: 0x04000774 RID: 1908
		BeginStrongNameSign,
		// Token: 0x04000775 RID: 1909
		EndStrongNameSign,
		// Token: 0x04000776 RID: 1910
		BeginWritePEChecksum,
		// Token: 0x04000777 RID: 1911
		EndWritePEChecksum,
		// Token: 0x04000778 RID: 1912
		End
	}
}

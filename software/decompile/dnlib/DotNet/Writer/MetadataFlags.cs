using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000184 RID: 388
	[Flags]
	public enum MetadataFlags : uint
	{
		// Token: 0x0400065F RID: 1631
		PreserveTypeRefRids = 1U,
		// Token: 0x04000660 RID: 1632
		PreserveTypeDefRids = 2U,
		// Token: 0x04000661 RID: 1633
		PreserveFieldRids = 4U,
		// Token: 0x04000662 RID: 1634
		PreserveMethodRids = 8U,
		// Token: 0x04000663 RID: 1635
		PreserveParamRids = 16U,
		// Token: 0x04000664 RID: 1636
		PreserveMemberRefRids = 32U,
		// Token: 0x04000665 RID: 1637
		PreserveStandAloneSigRids = 64U,
		// Token: 0x04000666 RID: 1638
		PreserveEventRids = 128U,
		// Token: 0x04000667 RID: 1639
		PreservePropertyRids = 256U,
		// Token: 0x04000668 RID: 1640
		PreserveTypeSpecRids = 512U,
		// Token: 0x04000669 RID: 1641
		PreserveMethodSpecRids = 1024U,
		// Token: 0x0400066A RID: 1642
		PreserveAllMethodRids = 1064U,
		// Token: 0x0400066B RID: 1643
		PreserveRids = 2047U,
		// Token: 0x0400066C RID: 1644
		PreserveStringsOffsets = 2048U,
		// Token: 0x0400066D RID: 1645
		PreserveUSOffsets = 4096U,
		// Token: 0x0400066E RID: 1646
		PreserveBlobOffsets = 8192U,
		// Token: 0x0400066F RID: 1647
		PreserveExtraSignatureData = 16384U,
		// Token: 0x04000670 RID: 1648
		PreserveAll = 32767U,
		// Token: 0x04000671 RID: 1649
		KeepOldMaxStack = 32768U,
		// Token: 0x04000672 RID: 1650
		AlwaysCreateGuidHeap = 65536U,
		// Token: 0x04000673 RID: 1651
		AlwaysCreateStringsHeap = 131072U,
		// Token: 0x04000674 RID: 1652
		AlwaysCreateUSHeap = 262144U,
		// Token: 0x04000675 RID: 1653
		AlwaysCreateBlobHeap = 524288U,
		// Token: 0x04000676 RID: 1654
		RoslynSortInterfaceImpl = 1048576U,
		// Token: 0x04000677 RID: 1655
		NoMethodBodies = 2097152U,
		// Token: 0x04000678 RID: 1656
		NoDotNetResources = 4194304U,
		// Token: 0x04000679 RID: 1657
		NoFieldData = 8388608U,
		// Token: 0x0400067A RID: 1658
		OptimizeCustomAttributeSerializedTypeNames = 16777216U
	}
}

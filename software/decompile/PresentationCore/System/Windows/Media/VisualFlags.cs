using System;

namespace System.Windows.Media
{
	// Token: 0x020001E5 RID: 485
	[Flags]
	internal enum VisualFlags : uint
	{
		// Token: 0x04000E7C RID: 3708
		None = 0U,
		// Token: 0x04000E7D RID: 3709
		IsSubtreeDirtyForPrecompute = 1U,
		// Token: 0x04000E7E RID: 3710
		ShouldPostRender = 2U,
		// Token: 0x04000E7F RID: 3711
		IsUIElement = 4U,
		// Token: 0x04000E80 RID: 3712
		IsLayoutSuspended = 8U,
		// Token: 0x04000E81 RID: 3713
		IsVisualChildrenIterationInProgress = 16U,
		// Token: 0x04000E82 RID: 3714
		Are3DContentBoundsValid = 32U,
		// Token: 0x04000E83 RID: 3715
		FindCommonAncestor = 64U,
		// Token: 0x04000E84 RID: 3716
		IsLayoutIslandRoot = 128U,
		// Token: 0x04000E85 RID: 3717
		UseLayoutRounding = 256U,
		// Token: 0x04000E86 RID: 3718
		VisibilityCache_Visible = 512U,
		// Token: 0x04000E87 RID: 3719
		VisibilityCache_TakesSpace = 1024U,
		// Token: 0x04000E88 RID: 3720
		RegisteredForAncestorChanged = 2048U,
		// Token: 0x04000E89 RID: 3721
		SubTreeHoldsAncestorChanged = 4096U,
		// Token: 0x04000E8A RID: 3722
		NodeIsCyclicBrushRoot = 8192U,
		// Token: 0x04000E8B RID: 3723
		NodeHasEffect = 16384U,
		// Token: 0x04000E8C RID: 3724
		IsViewport3DVisual = 32768U,
		// Token: 0x04000E8D RID: 3725
		ReentrancyFlag = 65536U,
		// Token: 0x04000E8E RID: 3726
		HasChildren = 131072U,
		// Token: 0x04000E8F RID: 3727
		BitmapEffectEmulationDisabled = 262144U,
		// Token: 0x04000E90 RID: 3728
		DpiScaleFlag1 = 524288U,
		// Token: 0x04000E91 RID: 3729
		DpiScaleFlag2 = 1048576U,
		// Token: 0x04000E92 RID: 3730
		TreeLevelBit0 = 2097152U,
		// Token: 0x04000E93 RID: 3731
		TreeLevelBit1 = 4194304U,
		// Token: 0x04000E94 RID: 3732
		TreeLevelBit2 = 8388608U,
		// Token: 0x04000E95 RID: 3733
		TreeLevelBit3 = 16777216U,
		// Token: 0x04000E96 RID: 3734
		TreeLevelBit4 = 33554432U,
		// Token: 0x04000E97 RID: 3735
		TreeLevelBit5 = 67108864U,
		// Token: 0x04000E98 RID: 3736
		TreeLevelBit6 = 134217728U,
		// Token: 0x04000E99 RID: 3737
		TreeLevelBit7 = 268435456U,
		// Token: 0x04000E9A RID: 3738
		TreeLevelBit8 = 536870912U,
		// Token: 0x04000E9B RID: 3739
		TreeLevelBit9 = 1073741824U,
		// Token: 0x04000E9C RID: 3740
		TreeLevelBit10 = 2147483648U
	}
}

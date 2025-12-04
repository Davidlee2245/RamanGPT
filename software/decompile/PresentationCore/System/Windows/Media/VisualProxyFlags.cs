using System;

namespace System.Windows.Media
{
	// Token: 0x020001E6 RID: 486
	[Flags]
	internal enum VisualProxyFlags : uint
	{
		// Token: 0x04000E9E RID: 3742
		None = 0U,
		// Token: 0x04000E9F RID: 3743
		IsSubtreeDirtyForRender = 1U,
		// Token: 0x04000EA0 RID: 3744
		IsTransformDirty = 2U,
		// Token: 0x04000EA1 RID: 3745
		IsClipDirty = 4U,
		// Token: 0x04000EA2 RID: 3746
		IsContentDirty = 8U,
		// Token: 0x04000EA3 RID: 3747
		IsOpacityDirty = 16U,
		// Token: 0x04000EA4 RID: 3748
		IsOpacityMaskDirty = 32U,
		// Token: 0x04000EA5 RID: 3749
		IsOffsetDirty = 64U,
		// Token: 0x04000EA6 RID: 3750
		IsClearTypeHintDirty = 128U,
		// Token: 0x04000EA7 RID: 3751
		IsGuidelineCollectionDirty = 256U,
		// Token: 0x04000EA8 RID: 3752
		IsEdgeModeDirty = 512U,
		// Token: 0x04000EA9 RID: 3753
		IsContentConnected = 1024U,
		// Token: 0x04000EAA RID: 3754
		IsContentNodeConnected = 2048U,
		// Token: 0x04000EAB RID: 3755
		IsConnectedToParent = 4096U,
		// Token: 0x04000EAC RID: 3756
		Viewport3DVisual_IsCameraDirty = 8192U,
		// Token: 0x04000EAD RID: 3757
		Viewport3DVisual_IsViewportDirty = 16384U,
		// Token: 0x04000EAE RID: 3758
		IsBitmapScalingModeDirty = 32768U,
		// Token: 0x04000EAF RID: 3759
		IsDeleteResourceInProgress = 65536U,
		// Token: 0x04000EB0 RID: 3760
		IsChildrenZOrderDirty = 131072U,
		// Token: 0x04000EB1 RID: 3761
		IsEffectDirty = 262144U,
		// Token: 0x04000EB2 RID: 3762
		IsCacheModeDirty = 524288U,
		// Token: 0x04000EB3 RID: 3763
		IsScrollableAreaClipDirty = 1048576U,
		// Token: 0x04000EB4 RID: 3764
		IsTextRenderingModeDirty = 2097152U,
		// Token: 0x04000EB5 RID: 3765
		IsTextHintingModeDirty = 4194304U
	}
}

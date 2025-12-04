using System;

namespace System.Windows
{
	// Token: 0x0200039D RID: 925
	[Flags]
	internal enum CoreFlags : uint
	{
		// Token: 0x04001BE1 RID: 7137
		None = 0U,
		// Token: 0x04001BE2 RID: 7138
		SnapsToDevicePixelsCache = 1U,
		// Token: 0x04001BE3 RID: 7139
		ClipToBoundsCache = 2U,
		// Token: 0x04001BE4 RID: 7140
		MeasureDirty = 4U,
		// Token: 0x04001BE5 RID: 7141
		ArrangeDirty = 8U,
		// Token: 0x04001BE6 RID: 7142
		MeasureInProgress = 16U,
		// Token: 0x04001BE7 RID: 7143
		ArrangeInProgress = 32U,
		// Token: 0x04001BE8 RID: 7144
		NeverMeasured = 64U,
		// Token: 0x04001BE9 RID: 7145
		NeverArranged = 128U,
		// Token: 0x04001BEA RID: 7146
		MeasureDuringArrange = 256U,
		// Token: 0x04001BEB RID: 7147
		IsCollapsed = 512U,
		// Token: 0x04001BEC RID: 7148
		IsKeyboardFocusWithinCache = 1024U,
		// Token: 0x04001BED RID: 7149
		IsKeyboardFocusWithinChanged = 2048U,
		// Token: 0x04001BEE RID: 7150
		IsMouseOverCache = 4096U,
		// Token: 0x04001BEF RID: 7151
		IsMouseOverChanged = 8192U,
		// Token: 0x04001BF0 RID: 7152
		IsMouseCaptureWithinCache = 16384U,
		// Token: 0x04001BF1 RID: 7153
		IsMouseCaptureWithinChanged = 32768U,
		// Token: 0x04001BF2 RID: 7154
		IsStylusOverCache = 65536U,
		// Token: 0x04001BF3 RID: 7155
		IsStylusOverChanged = 131072U,
		// Token: 0x04001BF4 RID: 7156
		IsStylusCaptureWithinCache = 262144U,
		// Token: 0x04001BF5 RID: 7157
		IsStylusCaptureWithinChanged = 524288U,
		// Token: 0x04001BF6 RID: 7158
		HasAutomationPeer = 1048576U,
		// Token: 0x04001BF7 RID: 7159
		RenderingInvalidated = 2097152U,
		// Token: 0x04001BF8 RID: 7160
		IsVisibleCache = 4194304U,
		// Token: 0x04001BF9 RID: 7161
		AreTransformsClean = 8388608U,
		// Token: 0x04001BFA RID: 7162
		IsOpacitySuppressed = 16777216U,
		// Token: 0x04001BFB RID: 7163
		ExistsEventHandlersStore = 33554432U,
		// Token: 0x04001BFC RID: 7164
		TouchesOverCache = 67108864U,
		// Token: 0x04001BFD RID: 7165
		TouchesOverChanged = 134217728U,
		// Token: 0x04001BFE RID: 7166
		TouchesCapturedWithinCache = 268435456U,
		// Token: 0x04001BFF RID: 7167
		TouchesCapturedWithinChanged = 536870912U,
		// Token: 0x04001C00 RID: 7168
		TouchLeaveCache = 1073741824U,
		// Token: 0x04001C01 RID: 7169
		TouchEnterCache = 2147483648U
	}
}

using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200020C RID: 524
	internal enum Plsrun : uint
	{
		// Token: 0x04000F96 RID: 3990
		CloseAnchor,
		// Token: 0x04000F97 RID: 3991
		Reverse,
		// Token: 0x04000F98 RID: 3992
		FakeLineBreak,
		// Token: 0x04000F99 RID: 3993
		FormatAnchor,
		// Token: 0x04000F9A RID: 3994
		Hidden,
		// Token: 0x04000F9B RID: 3995
		Text,
		// Token: 0x04000F9C RID: 3996
		InlineObject,
		// Token: 0x04000F9D RID: 3997
		LineBreak,
		// Token: 0x04000F9E RID: 3998
		ParaBreak,
		// Token: 0x04000F9F RID: 3999
		Undefined = 2147483648U,
		// Token: 0x04000FA0 RID: 4000
		IsMarker = 1073741824U,
		// Token: 0x04000FA1 RID: 4001
		UseNewCharacterBuffer = 536870912U,
		// Token: 0x04000FA2 RID: 4002
		IsSymbol = 268435456U,
		// Token: 0x04000FA3 RID: 4003
		UnmaskAll = 268435455U
	}
}

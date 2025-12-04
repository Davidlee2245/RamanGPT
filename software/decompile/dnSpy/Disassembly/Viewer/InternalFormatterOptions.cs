using System;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x0200069D RID: 1693
	[Flags]
	internal enum InternalFormatterOptions : uint
	{
		// Token: 0x040013F0 RID: 5104
		None = 0U,
		// Token: 0x040013F1 RID: 5105
		EmptyLineBetweenBasicBlocks = 1U,
		// Token: 0x040013F2 RID: 5106
		InstructionAddresses = 2U,
		// Token: 0x040013F3 RID: 5107
		InstructionBytes = 4U,
		// Token: 0x040013F4 RID: 5108
		AddLabels = 8U,
		// Token: 0x040013F5 RID: 5109
		UppercaseHex = 16U
	}
}

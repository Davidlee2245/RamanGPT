using System;

namespace MS.Internal.Interop
{
	// Token: 0x0200009A RID: 154
	[Flags]
	internal enum SICHINT : uint
	{
		// Token: 0x04000A60 RID: 2656
		DISPLAY = 0U,
		// Token: 0x04000A61 RID: 2657
		ALLFIELDS = 2147483648U,
		// Token: 0x04000A62 RID: 2658
		CANONICAL = 268435456U,
		// Token: 0x04000A63 RID: 2659
		TEST_FILESYSPATH_IF_NOT_EQUAL = 536870912U
	}
}

using System;
using System.Runtime.InteropServices;

namespace System.Xml.Schema
{
	// Token: 0x02000349 RID: 841
	[StructLayout(LayoutKind.Explicit)]
	internal struct StateUnion
	{
		// Token: 0x040012BA RID: 4794
		[FieldOffset(0)]
		public int State;

		// Token: 0x040012BB RID: 4795
		[FieldOffset(0)]
		public int AllElementsRequired;

		// Token: 0x040012BC RID: 4796
		[FieldOffset(0)]
		public int CurPosIndex;

		// Token: 0x040012BD RID: 4797
		[FieldOffset(0)]
		public int NumberOfRunningPos;
	}
}

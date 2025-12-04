using System;

namespace System.Xml
{
	// Token: 0x02000132 RID: 306
	internal enum ElementProperties : uint
	{
		// Token: 0x040005A1 RID: 1441
		DEFAULT,
		// Token: 0x040005A2 RID: 1442
		URI_PARENT,
		// Token: 0x040005A3 RID: 1443
		BOOL_PARENT,
		// Token: 0x040005A4 RID: 1444
		NAME_PARENT = 4U,
		// Token: 0x040005A5 RID: 1445
		EMPTY = 8U,
		// Token: 0x040005A6 RID: 1446
		NO_ENTITIES = 16U,
		// Token: 0x040005A7 RID: 1447
		HEAD = 32U,
		// Token: 0x040005A8 RID: 1448
		BLOCK_WS = 64U,
		// Token: 0x040005A9 RID: 1449
		HAS_NS = 128U
	}
}

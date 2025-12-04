using System;

namespace MS.Internal.Interop
{
	// Token: 0x02000090 RID: 144
	[Flags]
	internal enum GPS
	{
		// Token: 0x040009FB RID: 2555
		DEFAULT = 0,
		// Token: 0x040009FC RID: 2556
		HANDLERPROPERTIESONLY = 1,
		// Token: 0x040009FD RID: 2557
		READWRITE = 2,
		// Token: 0x040009FE RID: 2558
		TEMPORARY = 4,
		// Token: 0x040009FF RID: 2559
		FASTPROPERTIESONLY = 8,
		// Token: 0x04000A00 RID: 2560
		OPENSLOWITEM = 16,
		// Token: 0x04000A01 RID: 2561
		DELAYCREATION = 32,
		// Token: 0x04000A02 RID: 2562
		BESTEFFORT = 64,
		// Token: 0x04000A03 RID: 2563
		NO_OPLOCK = 128,
		// Token: 0x04000A04 RID: 2564
		MASK_VALID = 255
	}
}

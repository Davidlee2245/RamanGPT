using System;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x0200002D RID: 45
	internal interface IPEType
	{
		// Token: 0x06000136 RID: 310
		RVA ToRVA(PEInfo peInfo, FileOffset offset);

		// Token: 0x06000137 RID: 311
		FileOffset ToFileOffset(PEInfo peInfo, RVA rva);
	}
}

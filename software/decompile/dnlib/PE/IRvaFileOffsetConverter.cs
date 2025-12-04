using System;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x02000029 RID: 41
	public interface IRvaFileOffsetConverter
	{
		// Token: 0x0600011D RID: 285
		RVA ToRVA(FileOffset offset);

		// Token: 0x0600011E RID: 286
		FileOffset ToFileOffset(RVA rva);
	}
}

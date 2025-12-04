using System;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000176 RID: 374
	internal interface IReuseChunk : IChunk
	{
		// Token: 0x060013EF RID: 5103
		bool CanReuse(RVA origRva, uint origSize);
	}
}

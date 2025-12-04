using System;

namespace dnlib.DotNet
{
	// Token: 0x02000051 RID: 81
	[Flags]
	public enum AssemblyNameComparerFlags
	{
		// Token: 0x04000170 RID: 368
		Name = 1,
		// Token: 0x04000171 RID: 369
		Version = 2,
		// Token: 0x04000172 RID: 370
		PublicKeyToken = 4,
		// Token: 0x04000173 RID: 371
		Culture = 8,
		// Token: 0x04000174 RID: 372
		ContentType = 16,
		// Token: 0x04000175 RID: 373
		All = 31
	}
}

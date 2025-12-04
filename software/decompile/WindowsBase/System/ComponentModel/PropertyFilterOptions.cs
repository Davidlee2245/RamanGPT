using System;

namespace System.ComponentModel
{
	// Token: 0x02000134 RID: 308
	[Flags]
	public enum PropertyFilterOptions
	{
		// Token: 0x04001150 RID: 4432
		None = 0,
		// Token: 0x04001151 RID: 4433
		Invalid = 1,
		// Token: 0x04001152 RID: 4434
		SetValues = 2,
		// Token: 0x04001153 RID: 4435
		UnsetValues = 4,
		// Token: 0x04001154 RID: 4436
		Valid = 8,
		// Token: 0x04001155 RID: 4437
		All = 15
	}
}

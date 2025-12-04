using System;

namespace System.Xml.Schema
{
	// Token: 0x020002DA RID: 730
	[Flags]
	internal enum RestrictionFlags
	{
		// Token: 0x0400102C RID: 4140
		Length = 1,
		// Token: 0x0400102D RID: 4141
		MinLength = 2,
		// Token: 0x0400102E RID: 4142
		MaxLength = 4,
		// Token: 0x0400102F RID: 4143
		Pattern = 8,
		// Token: 0x04001030 RID: 4144
		Enumeration = 16,
		// Token: 0x04001031 RID: 4145
		WhiteSpace = 32,
		// Token: 0x04001032 RID: 4146
		MaxInclusive = 64,
		// Token: 0x04001033 RID: 4147
		MaxExclusive = 128,
		// Token: 0x04001034 RID: 4148
		MinInclusive = 256,
		// Token: 0x04001035 RID: 4149
		MinExclusive = 512,
		// Token: 0x04001036 RID: 4150
		TotalDigits = 1024,
		// Token: 0x04001037 RID: 4151
		FractionDigits = 2048
	}
}

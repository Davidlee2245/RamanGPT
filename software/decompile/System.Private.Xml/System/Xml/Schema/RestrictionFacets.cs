using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002DC RID: 732
	internal class RestrictionFacets
	{
		// Token: 0x0400103C RID: 4156
		internal int Length;

		// Token: 0x0400103D RID: 4157
		internal int MinLength;

		// Token: 0x0400103E RID: 4158
		internal int MaxLength;

		// Token: 0x0400103F RID: 4159
		internal ArrayList Patterns;

		// Token: 0x04001040 RID: 4160
		internal ArrayList Enumeration;

		// Token: 0x04001041 RID: 4161
		internal XmlSchemaWhiteSpace WhiteSpace;

		// Token: 0x04001042 RID: 4162
		internal object MaxInclusive;

		// Token: 0x04001043 RID: 4163
		internal object MaxExclusive;

		// Token: 0x04001044 RID: 4164
		internal object MinInclusive;

		// Token: 0x04001045 RID: 4165
		internal object MinExclusive;

		// Token: 0x04001046 RID: 4166
		internal int TotalDigits;

		// Token: 0x04001047 RID: 4167
		internal int FractionDigits;

		// Token: 0x04001048 RID: 4168
		internal RestrictionFlags Flags;

		// Token: 0x04001049 RID: 4169
		internal RestrictionFlags FixedFlags;
	}
}

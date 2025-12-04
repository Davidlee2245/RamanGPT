using System;

namespace System.Xml
{
	// Token: 0x02000116 RID: 278
	internal interface IDtdDefaultAttributeInfo : IDtdAttributeInfo
	{
		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000CBF RID: 3263
		string DefaultValueExpanded { get; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000CC0 RID: 3264
		object DefaultValueTyped { get; }

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000CC1 RID: 3265
		int ValueLineNumber { get; }

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000CC2 RID: 3266
		int ValueLinePosition { get; }
	}
}

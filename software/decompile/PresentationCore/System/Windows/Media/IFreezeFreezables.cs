using System;

namespace System.Windows.Media
{
	// Token: 0x020005E3 RID: 1507
	internal interface IFreezeFreezables
	{
		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06003CD7 RID: 15575
		bool FreezeFreezables { get; }

		// Token: 0x06003CD8 RID: 15576
		bool TryFreeze(string value, Freezable freezable);

		// Token: 0x06003CD9 RID: 15577
		Freezable TryGetFreezable(string value);
	}
}

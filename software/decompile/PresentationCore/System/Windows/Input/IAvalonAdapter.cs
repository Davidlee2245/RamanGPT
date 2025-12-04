using System;

namespace System.Windows.Input
{
	// Token: 0x02000482 RID: 1154
	internal interface IAvalonAdapter
	{
		// Token: 0x0600308C RID: 12428
		bool OnNoMoreTabStops(TraversalRequest request, ref bool ShouldCycle);
	}
}

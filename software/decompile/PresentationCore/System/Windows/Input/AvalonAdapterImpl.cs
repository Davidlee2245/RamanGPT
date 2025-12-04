using System;

namespace System.Windows.Input
{
	// Token: 0x02000483 RID: 1155
	internal class AvalonAdapterImpl : IAvalonAdapter
	{
		// Token: 0x0600308D RID: 12429 RVA: 0x000864F4 File Offset: 0x00084AF4
		bool IAvalonAdapter.OnNoMoreTabStops(TraversalRequest request, ref bool ShouldCycle)
		{
			return false;
		}
	}
}

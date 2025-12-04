using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x020005D8 RID: 1496
	internal interface ICyclicBrush
	{
		// Token: 0x06003C2F RID: 15407
		void FireOnChanged();

		// Token: 0x06003C30 RID: 15408
		void RenderForCyclicBrush(DUCE.Channel channel, bool skipChannelCheck);
	}
}

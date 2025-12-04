using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x020005A4 RID: 1444
	internal interface ICompositionTarget : IDisposable
	{
		// Token: 0x06003A0C RID: 14860
		void Render(bool inResize, DUCE.Channel channel);

		// Token: 0x06003A0D RID: 14861
		void AddRefOnChannel(DUCE.Channel channel, DUCE.Channel outOfBandChannel);

		// Token: 0x06003A0E RID: 14862
		void ReleaseOnChannel(DUCE.Channel channel, DUCE.Channel outOfBandChannel);
	}
}

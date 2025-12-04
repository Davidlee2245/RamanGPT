using System;
using System.Windows.Media;

namespace System.Windows.Input
{
	// Token: 0x0200045C RID: 1116
	internal interface IInputProvider
	{
		// Token: 0x06002F7A RID: 12154
		bool ProvidesInputForRootVisual(Visual v);

		// Token: 0x06002F7B RID: 12155
		void NotifyDeactivate();
	}
}

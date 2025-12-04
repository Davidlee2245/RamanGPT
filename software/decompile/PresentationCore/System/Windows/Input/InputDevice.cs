using System;
using System.Windows.Threading;

namespace System.Windows.Input
{
	// Token: 0x02000473 RID: 1139
	public abstract class InputDevice : DispatcherObject
	{
		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06003007 RID: 12295
		public abstract IInputElement Target { get; }

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06003008 RID: 12296
		public abstract PresentationSource ActiveSource { get; }
	}
}

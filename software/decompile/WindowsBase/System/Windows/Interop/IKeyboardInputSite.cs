using System;
using System.Windows.Input;

namespace System.Windows.Interop
{
	// Token: 0x02000176 RID: 374
	public interface IKeyboardInputSite
	{
		// Token: 0x06000E87 RID: 3719
		void Unregister();

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000E88 RID: 3720
		IKeyboardInputSink Sink { get; }

		// Token: 0x06000E89 RID: 3721
		bool OnNoMoreTabStops(TraversalRequest request);
	}
}

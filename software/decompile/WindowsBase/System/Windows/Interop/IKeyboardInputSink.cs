using System;
using System.Windows.Input;

namespace System.Windows.Interop
{
	// Token: 0x02000175 RID: 373
	public interface IKeyboardInputSink
	{
		// Token: 0x06000E7F RID: 3711
		IKeyboardInputSite RegisterKeyboardInputSink(IKeyboardInputSink sink);

		// Token: 0x06000E80 RID: 3712
		bool TranslateAccelerator(ref MSG msg, ModifierKeys modifiers);

		// Token: 0x06000E81 RID: 3713
		bool TabInto(TraversalRequest request);

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000E82 RID: 3714
		// (set) Token: 0x06000E83 RID: 3715
		IKeyboardInputSite KeyboardInputSite { get; set; }

		// Token: 0x06000E84 RID: 3716
		bool OnMnemonic(ref MSG msg, ModifierKeys modifiers);

		// Token: 0x06000E85 RID: 3717
		bool TranslateChar(ref MSG msg, ModifierKeys modifiers);

		// Token: 0x06000E86 RID: 3718
		bool HasFocusWithin();
	}
}

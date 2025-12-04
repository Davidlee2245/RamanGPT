using System;

namespace System.Windows.Input
{
	// Token: 0x020004E8 RID: 1256
	public abstract class InputGesture
	{
		// Token: 0x06003368 RID: 13160
		public abstract bool Matches(object targetElement, InputEventArgs inputEventArgs);
	}
}

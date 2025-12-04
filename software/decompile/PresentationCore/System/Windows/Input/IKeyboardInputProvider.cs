using System;

namespace System.Windows.Input
{
	// Token: 0x02000485 RID: 1157
	internal interface IKeyboardInputProvider : IInputProvider
	{
		// Token: 0x06003094 RID: 12436
		bool AcquireFocus(bool checkOnly);
	}
}

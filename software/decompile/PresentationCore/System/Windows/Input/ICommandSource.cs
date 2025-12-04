using System;

namespace System.Windows.Input
{
	// Token: 0x020004EF RID: 1263
	public interface ICommandSource
	{
		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x060033D9 RID: 13273
		ICommand Command { get; }

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x060033DA RID: 13274
		object CommandParameter { get; }

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x060033DB RID: 13275
		IInputElement CommandTarget { get; }
	}
}

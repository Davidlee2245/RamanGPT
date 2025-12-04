using System;

namespace System.Windows.Input
{
	// Token: 0x02000486 RID: 1158
	public interface IManipulator
	{
		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06003095 RID: 12437
		int Id { get; }

		// Token: 0x06003096 RID: 12438
		Point GetPosition(IInputElement relativeTo);

		// Token: 0x14000184 RID: 388
		// (add) Token: 0x06003097 RID: 12439
		// (remove) Token: 0x06003098 RID: 12440
		event EventHandler Updated;

		// Token: 0x06003099 RID: 12441
		void ManipulationEnded(bool cancel);
	}
}

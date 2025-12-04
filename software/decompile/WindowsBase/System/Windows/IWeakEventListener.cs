using System;

namespace System.Windows
{
	// Token: 0x02000166 RID: 358
	public interface IWeakEventListener
	{
		// Token: 0x06000DB8 RID: 3512
		bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e);
	}
}

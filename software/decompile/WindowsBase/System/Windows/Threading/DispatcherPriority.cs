using System;

namespace System.Windows.Threading
{
	// Token: 0x0200017C RID: 380
	public enum DispatcherPriority
	{
		// Token: 0x04001241 RID: 4673
		Invalid = -1,
		// Token: 0x04001242 RID: 4674
		Inactive,
		// Token: 0x04001243 RID: 4675
		SystemIdle,
		// Token: 0x04001244 RID: 4676
		ApplicationIdle,
		// Token: 0x04001245 RID: 4677
		ContextIdle,
		// Token: 0x04001246 RID: 4678
		Background,
		// Token: 0x04001247 RID: 4679
		Input,
		// Token: 0x04001248 RID: 4680
		Loaded,
		// Token: 0x04001249 RID: 4681
		Render,
		// Token: 0x0400124A RID: 4682
		DataBind,
		// Token: 0x0400124B RID: 4683
		Normal,
		// Token: 0x0400124C RID: 4684
		Send
	}
}

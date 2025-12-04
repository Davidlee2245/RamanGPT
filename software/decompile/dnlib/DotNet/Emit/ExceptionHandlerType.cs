using System;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002B3 RID: 691
	[Flags]
	public enum ExceptionHandlerType
	{
		// Token: 0x04000E25 RID: 3621
		Catch = 0,
		// Token: 0x04000E26 RID: 3622
		Filter = 1,
		// Token: 0x04000E27 RID: 3623
		Finally = 2,
		// Token: 0x04000E28 RID: 3624
		Fault = 4,
		// Token: 0x04000E29 RID: 3625
		Duplicated = 8
	}
}

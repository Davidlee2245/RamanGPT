using System;
using System.Runtime.InteropServices;

namespace MS.Internal
{
	// Token: 0x020000A0 RID: 160
	internal static class MILUpdateSystemParametersInfo
	{
		// Token: 0x060001BC RID: 444
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MILUpdateSystemParametersInfo")]
		internal static extern int Update();
	}
}

using System;
using System.Runtime.InteropServices;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000247 RID: 583
	[ComVisible(true)]
	[Guid("98ECEE1E-752D-11d3-8D56-00C04F680B2B")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface IPdbWriter
	{
		// Token: 0x06001C46 RID: 7238
		void _VtblGap1_4();

		// Token: 0x06001C47 RID: 7239
		void GetSignatureAge(out uint sig, out uint age);
	}
}

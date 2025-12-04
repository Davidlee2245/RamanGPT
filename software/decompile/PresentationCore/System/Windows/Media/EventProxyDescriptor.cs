using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x02000632 RID: 1586
	internal struct EventProxyDescriptor
	{
		// Token: 0x06003F62 RID: 16226 RVA: 0x0015F020 File Offset: 0x0015D620
		internal static void StaticDispose(ref EventProxyDescriptor pEPD)
		{
			EventProxyWrapper eventProxyWrapper = (EventProxyWrapper)pEPD.m_handle.Target;
			GCHandle handle = pEPD.m_handle;
			handle.Free();
		}

		// Token: 0x04002899 RID: 10393
		internal EventProxyDescriptor.Dispose pfnDispose;

		// Token: 0x0400289A RID: 10394
		internal EventProxyDescriptor.RaiseEvent pfnRaiseEvent;

		// Token: 0x0400289B RID: 10395
		internal GCHandle m_handle;

		// Token: 0x02000633 RID: 1587
		// (Invoke) Token: 0x06003F64 RID: 16228
		internal delegate void Dispose(ref EventProxyDescriptor pEPD);

		// Token: 0x02000634 RID: 1588
		// (Invoke) Token: 0x06003F68 RID: 16232
		internal delegate int RaiseEvent(ref EventProxyDescriptor pEPD, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] byte[] buffer, uint cb);
	}
}

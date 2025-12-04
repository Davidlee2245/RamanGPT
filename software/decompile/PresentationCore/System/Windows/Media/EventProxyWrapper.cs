using System;
using System.Runtime.InteropServices;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x02000635 RID: 1589
	internal class EventProxyWrapper
	{
		// Token: 0x06003F6B RID: 16235 RVA: 0x0015F04C File Offset: 0x0015D64C
		private EventProxyWrapper(IInvokable invokable)
		{
			this.target = new WeakReference(invokable);
		}

		// Token: 0x06003F6C RID: 16236 RVA: 0x0015F060 File Offset: 0x0015D660
		private void Verify()
		{
			if (this.target == null)
			{
				throw new ObjectDisposedException("EventProxyWrapper");
			}
		}

		// Token: 0x06003F6D RID: 16237 RVA: 0x0015F078 File Offset: 0x0015D678
		public int RaiseEvent(byte[] buffer, uint cb)
		{
			try
			{
				this.Verify();
				IInvokable invokable = (IInvokable)this.target.Target;
				if (invokable == null)
				{
					return -2147024890;
				}
				invokable.RaiseEvent(buffer, (int)cb);
			}
			catch (Exception e)
			{
				return Marshal.GetHRForException(e);
			}
			return 0;
		}

		// Token: 0x06003F6E RID: 16238 RVA: 0x0015F0D0 File Offset: 0x0015D6D0
		internal static EventProxyWrapper FromEPD(ref EventProxyDescriptor epd)
		{
			GCHandle handle = epd.m_handle;
			return (EventProxyWrapper)handle.Target;
		}

		// Token: 0x06003F6F RID: 16239 RVA: 0x0015F0F0 File Offset: 0x0015D6F0
		internal static int RaiseEvent(ref EventProxyDescriptor pEPD, byte[] buffer, uint cb)
		{
			EventProxyWrapper eventProxyWrapper = EventProxyWrapper.FromEPD(ref pEPD);
			if (eventProxyWrapper != null)
			{
				return eventProxyWrapper.RaiseEvent(buffer, cb);
			}
			return -2147024890;
		}

		// Token: 0x06003F70 RID: 16240 RVA: 0x0015F118 File Offset: 0x0015D718
		internal static SafeMILHandle CreateEventProxyWrapper(IInvokable invokable)
		{
			if (invokable == null)
			{
				throw new ArgumentNullException("invokable");
			}
			SafeMILHandle result = null;
			EventProxyWrapper value = new EventProxyWrapper(invokable);
			EventProxyDescriptor eventProxyDescriptor = default(EventProxyDescriptor);
			eventProxyDescriptor.pfnDispose = EventProxyStaticPtrs.pfnDispose;
			eventProxyDescriptor.pfnRaiseEvent = EventProxyStaticPtrs.pfnRaiseEvent;
			eventProxyDescriptor.m_handle = GCHandle.Alloc(value, GCHandleType.Normal);
			HRESULT.Check(EventProxyWrapper.MILCreateEventProxy(ref eventProxyDescriptor, out result));
			return result;
		}

		// Token: 0x06003F71 RID: 16241
		[DllImport("wpfgfx_cor3.dll")]
		private static extern int MILCreateEventProxy(ref EventProxyDescriptor pEPD, out SafeMILHandle ppEventProxy);

		// Token: 0x0400289C RID: 10396
		private WeakReference target;
	}
}

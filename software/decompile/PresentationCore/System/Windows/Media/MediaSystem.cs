using System;
using System.Collections;
using System.Windows.Media.Composition;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Composition;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020005A5 RID: 1445
	internal static class MediaSystem
	{
		// Token: 0x06003A0F RID: 14863 RVA: 0x0014EE50 File Offset: 0x0014D450
		public static bool Startup(MediaContext mc)
		{
			HRESULT.Check(UnsafeNativeMethods.MilCoreApi.MilVersionCheck(Version.MilSdkVersion));
			using (CompositionEngineLock.Acquire())
			{
				MediaSystem._mediaContexts.Add(mc);
				if (MediaSystem.s_refCount == 0)
				{
					HRESULT.Check(SafeNativeMethods.MilCompositionEngine_InitializePartitionManager(0));
					MediaSystem.s_forceSoftareForGraphicsStreamMagnifier = UnsafeNativeMethods.MilCoreApi.WgxConnection_ShouldForceSoftwareForGraphicsStreamClient();
					MediaSystem.ConnectTransport();
					MediaSystem.ReadAnimationSmoothingSetting();
				}
				MediaSystem.s_refCount++;
			}
			return true;
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x0014EED4 File Offset: 0x0014D4D4
		internal static bool ConnectChannels(MediaContext mc)
		{
			bool result = false;
			using (CompositionEngineLock.Acquire())
			{
				if (MediaSystem.IsTransportConnected)
				{
					mc.CreateChannels();
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x00087B63 File Offset: 0x00086163
		private static void ReadAnimationSmoothingSetting()
		{
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x0014EF1C File Offset: 0x0014D51C
		internal static void Shutdown(MediaContext mc)
		{
			using (CompositionEngineLock.Acquire())
			{
				MediaSystem._mediaContexts.Remove(mc);
				MediaSystem.s_refCount--;
				if (MediaSystem.s_refCount == 0)
				{
					if (MediaSystem.IsTransportConnected)
					{
						MediaSystem.DisconnectTransport();
					}
					HRESULT.Check(SafeNativeMethods.MilCompositionEngine_DeinitializePartitionManager());
				}
			}
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x0014EF84 File Offset: 0x0014D584
		internal static void NotifyRedirectionEnvironmentChanged()
		{
			using (CompositionEngineLock.Acquire())
			{
				MediaSystem.s_forceSoftareForGraphicsStreamMagnifier = UnsafeNativeMethods.MilCoreApi.WgxConnection_ShouldForceSoftwareForGraphicsStreamClient();
				foreach (object obj in MediaSystem._mediaContexts)
				{
					((MediaContext)obj).PostInvalidateRenderMode();
				}
			}
		}

		// Token: 0x06003A14 RID: 14868 RVA: 0x0014F004 File Offset: 0x0014D604
		private static void ConnectTransport()
		{
			if (MediaSystem.IsTransportConnected)
			{
				throw new InvalidOperationException(SR.Get("MediaSystem_OutOfOrderConnectOrDisconnect"));
			}
			HRESULT.Check(UnsafeNativeMethods.MilCoreApi.WgxConnection_Create(false, out MediaSystem.s_pConnection));
			MediaSystem.s_serviceChannel = new DUCE.Channel(null, false, MediaSystem.s_pConnection, false);
			MediaSystem.IsTransportConnected = true;
		}

		// Token: 0x06003A15 RID: 14869 RVA: 0x0014F050 File Offset: 0x0014D650
		private static void DisconnectTransport()
		{
			if (!MediaSystem.IsTransportConnected)
			{
				return;
			}
			MediaSystem.s_serviceChannel.Close();
			HRESULT.Check(UnsafeNativeMethods.MilCoreApi.WgxConnection_Disconnect(MediaSystem.s_pConnection));
			MediaSystem.s_serviceChannel = null;
			MediaSystem.s_pConnection = IntPtr.Zero;
			MediaSystem.IsTransportConnected = false;
		}

		// Token: 0x06003A16 RID: 14870 RVA: 0x0014F089 File Offset: 0x0014D689
		internal static void AssertSameContext(DispatcherObject reference, DispatcherObject other)
		{
			if (other != null && reference.Dispatcher != null && other.Dispatcher != null && reference.Dispatcher != other.Dispatcher)
			{
				throw new ArgumentException(SR.Get("MediaSystem_ApiInvalidContext"));
			}
		}

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x06003A17 RID: 14871 RVA: 0x0014F0BC File Offset: 0x0014D6BC
		// (set) Token: 0x06003A18 RID: 14872 RVA: 0x0014F0C3 File Offset: 0x0014D6C3
		internal static bool IsTransportConnected
		{
			get
			{
				return MediaSystem.s_isConnected;
			}
			set
			{
				MediaSystem.s_isConnected = value;
			}
		}

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x06003A19 RID: 14873 RVA: 0x0014F0CC File Offset: 0x0014D6CC
		internal static bool ForceSoftwareRendering
		{
			get
			{
				bool result;
				using (CompositionEngineLock.Acquire())
				{
					result = MediaSystem.s_forceSoftareForGraphicsStreamMagnifier;
				}
				return result;
			}
		}

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06003A1A RID: 14874 RVA: 0x0014F108 File Offset: 0x0014D708
		internal static DUCE.Channel ServiceChannel
		{
			get
			{
				return MediaSystem.s_serviceChannel;
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06003A1B RID: 14875 RVA: 0x0014F10F File Offset: 0x0014D70F
		internal static IntPtr Connection
		{
			get
			{
				return MediaSystem.s_pConnection;
			}
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06003A1C RID: 14876 RVA: 0x0014F116 File Offset: 0x0014D716
		internal static bool AnimationSmoothing
		{
			get
			{
				return MediaSystem.s_animationSmoothing;
			}
		}

		// Token: 0x04002627 RID: 9767
		private static int s_refCount = 0;

		// Token: 0x04002628 RID: 9768
		private static ArrayList _mediaContexts = new ArrayList();

		// Token: 0x04002629 RID: 9769
		private static bool s_isConnected = false;

		// Token: 0x0400262A RID: 9770
		private static DUCE.Channel s_serviceChannel;

		// Token: 0x0400262B RID: 9771
		private static bool s_animationSmoothing = true;

		// Token: 0x0400262C RID: 9772
		private static IntPtr s_pConnection;

		// Token: 0x0400262D RID: 9773
		private static bool s_forceSoftareForGraphicsStreamMagnifier;
	}
}

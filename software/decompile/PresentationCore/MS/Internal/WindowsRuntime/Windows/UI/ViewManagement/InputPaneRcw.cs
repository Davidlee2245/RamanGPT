using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MS.Internal.WindowsRuntime.Windows.UI.ViewManagement
{
	// Token: 0x0200012F RID: 303
	internal static class InputPaneRcw
	{
		// Token: 0x06000FA8 RID: 4008 RVA: 0x000AE4F0 File Offset: 0x000ACAF0
		public static object GetInputPaneActivationFactory()
		{
			IntPtr zero = IntPtr.Zero;
			Marshal.ThrowExceptionForHR(NativeMethods.WindowsCreateString("Windows.UI.ViewManagement.InputPane", "Windows.UI.ViewManagement.InputPane".Length, out zero));
			object result;
			try
			{
				Guid iid_IActivationFactory = InputPaneRcw.IID_IActivationFactory;
				object obj;
				Marshal.ThrowExceptionForHR(NativeMethods.RoGetActivationFactory(zero, ref iid_IActivationFactory, out obj));
				result = obj;
			}
			finally
			{
				Marshal.ThrowExceptionForHR(NativeMethods.WindowsDeleteString(zero));
			}
			return result;
		}

		// Token: 0x04000B59 RID: 2905
		private static readonly Guid IID_IActivationFactory = Guid.Parse("00000035-0000-0000-C000-000000000046");

		// Token: 0x02000130 RID: 304
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("8A6B3F26-7090-4793-944C-C3F2CDE26276")]
		[ComImport]
		internal interface IInputPane2
		{
			// Token: 0x06000FAA RID: 4010
			[MethodImpl(MethodImplOptions.InternalCall)]
			void GetIids(out uint iidCount, [MarshalAs(UnmanagedType.LPStruct)] out Guid iids);

			// Token: 0x06000FAB RID: 4011
			[MethodImpl(MethodImplOptions.InternalCall)]
			void GetRuntimeClassName([MarshalAs(UnmanagedType.BStr)] out string className);

			// Token: 0x06000FAC RID: 4012
			[MethodImpl(MethodImplOptions.InternalCall)]
			void GetTrustLevel(out InputPaneRcw.TrustLevel TrustLevel);

			// Token: 0x06000FAD RID: 4013
			[MethodImpl(MethodImplOptions.InternalCall)]
			bool TryShow();

			// Token: 0x06000FAE RID: 4014
			[MethodImpl(MethodImplOptions.InternalCall)]
			bool TryHide();
		}

		// Token: 0x02000131 RID: 305
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("75CF2C57-9195-4931-8332-F0B409E916AF")]
		[ComImport]
		internal interface IInputPaneInterop
		{
			// Token: 0x06000FAF RID: 4015
			[MethodImpl(MethodImplOptions.InternalCall)]
			void GetIids(out uint iidCount, [MarshalAs(UnmanagedType.LPStruct)] out Guid iids);

			// Token: 0x06000FB0 RID: 4016
			[MethodImpl(MethodImplOptions.InternalCall)]
			void GetRuntimeClassName([MarshalAs(UnmanagedType.BStr)] out string className);

			// Token: 0x06000FB1 RID: 4017
			[MethodImpl(MethodImplOptions.InternalCall)]
			void GetTrustLevel(out InputPaneRcw.TrustLevel TrustLevel);

			// Token: 0x06000FB2 RID: 4018
			[MethodImpl(MethodImplOptions.InternalCall)]
			InputPaneRcw.IInputPane2 GetForWindow([In] IntPtr appWindow, [In] ref Guid riid);
		}

		// Token: 0x02000132 RID: 306
		internal enum TrustLevel
		{
			// Token: 0x04000B5B RID: 2907
			BaseTrust,
			// Token: 0x04000B5C RID: 2908
			PartialTrust,
			// Token: 0x04000B5D RID: 2909
			FullTrust
		}
	}
}

using System;
using System.Runtime.InteropServices;

namespace MS.Internal.WindowsBase.Interop
{
	// Token: 0x020000FD RID: 253
	internal static class OSVersionHelper
	{
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00041857 File Offset: 0x0003FE57
		// (set) Token: 0x06000828 RID: 2088 RVA: 0x0004185E File Offset: 0x0003FE5E
		internal static bool IsOsWindows10RS5OrGreater { get; set; } = OSVersionHelper.IsWindows10RS5OrGreater();

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x00041866 File Offset: 0x0003FE66
		// (set) Token: 0x0600082A RID: 2090 RVA: 0x0004186D File Offset: 0x0003FE6D
		internal static bool IsOsWindows10RS3OrGreater { get; set; } = OSVersionHelper.IsWindows10RS3OrGreater();

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x00041875 File Offset: 0x0003FE75
		// (set) Token: 0x0600082C RID: 2092 RVA: 0x0004187C File Offset: 0x0003FE7C
		internal static bool IsOsWindows10RS2OrGreater { get; set; } = OSVersionHelper.IsWindows10RS2OrGreater();

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x00041884 File Offset: 0x0003FE84
		// (set) Token: 0x0600082E RID: 2094 RVA: 0x0004188B File Offset: 0x0003FE8B
		internal static bool IsOsWindows10RS1OrGreater { get; set; } = OSVersionHelper.IsWindows10RS1OrGreater();

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x00041893 File Offset: 0x0003FE93
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x0004189A File Offset: 0x0003FE9A
		internal static bool IsOsWindows10TH2OrGreater { get; set; } = OSVersionHelper.IsWindows10TH2OrGreater();

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x000418A2 File Offset: 0x0003FEA2
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x000418A9 File Offset: 0x0003FEA9
		internal static bool IsOsWindows10TH1OrGreater { get; set; } = OSVersionHelper.IsWindows10TH1OrGreater();

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x000418B1 File Offset: 0x0003FEB1
		// (set) Token: 0x06000834 RID: 2100 RVA: 0x000418B8 File Offset: 0x0003FEB8
		internal static bool IsOsWindows10OrGreater { get; set; } = OSVersionHelper.IsWindows10OrGreater();

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x000418C0 File Offset: 0x0003FEC0
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x000418C7 File Offset: 0x0003FEC7
		internal static bool IsOsWindows8Point1OrGreater { get; set; } = OSVersionHelper.IsWindows8Point1OrGreater();

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x000418CF File Offset: 0x0003FECF
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x000418D6 File Offset: 0x0003FED6
		internal static bool IsOsWindows8OrGreater { get; set; } = OSVersionHelper.IsWindows8OrGreater();

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x000418DE File Offset: 0x0003FEDE
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x000418E5 File Offset: 0x0003FEE5
		internal static bool IsOsWindows7SP1OrGreater { get; set; } = OSVersionHelper.IsWindows7SP1OrGreater();

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x000418ED File Offset: 0x0003FEED
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x000418F4 File Offset: 0x0003FEF4
		internal static bool IsOsWindows7OrGreater { get; set; } = OSVersionHelper.IsWindows7OrGreater();

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x000418FC File Offset: 0x0003FEFC
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x00041903 File Offset: 0x0003FF03
		internal static bool IsOsWindowsVistaSP2OrGreater { get; set; } = OSVersionHelper.IsWindowsVistaSP2OrGreater();

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x0004190B File Offset: 0x0003FF0B
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x00041912 File Offset: 0x0003FF12
		internal static bool IsOsWindowsVistaSP1OrGreater { get; set; } = OSVersionHelper.IsWindowsVistaSP1OrGreater();

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x0004191A File Offset: 0x0003FF1A
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x00041921 File Offset: 0x0003FF21
		internal static bool IsOsWindowsVistaOrGreater { get; set; } = OSVersionHelper.IsWindowsVistaOrGreater();

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x00041929 File Offset: 0x0003FF29
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x00041930 File Offset: 0x0003FF30
		internal static bool IsOsWindowsXPSP3OrGreater { get; set; } = OSVersionHelper.IsWindowsXPSP3OrGreater();

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x00041938 File Offset: 0x0003FF38
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x0004193F File Offset: 0x0003FF3F
		internal static bool IsOsWindowsXPSP2OrGreater { get; set; } = OSVersionHelper.IsWindowsXPSP2OrGreater();

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x00041947 File Offset: 0x0003FF47
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x0004194E File Offset: 0x0003FF4E
		internal static bool IsOsWindowsXPSP1OrGreater { get; set; } = OSVersionHelper.IsWindowsXPSP1OrGreater();

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x00041956 File Offset: 0x0003FF56
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x0004195D File Offset: 0x0003FF5D
		internal static bool IsOsWindowsXPOrGreater { get; set; } = OSVersionHelper.IsWindowsXPOrGreater();

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00041965 File Offset: 0x0003FF65
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x0004196C File Offset: 0x0003FF6C
		internal static bool IsOsWindowsServer { get; set; } = OSVersionHelper.IsWindowsServer();

		// Token: 0x0600084E RID: 2126
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10RS5OrGreater();

		// Token: 0x0600084F RID: 2127
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10RS3OrGreater();

		// Token: 0x06000850 RID: 2128
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10RS2OrGreater();

		// Token: 0x06000851 RID: 2129
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10RS1OrGreater();

		// Token: 0x06000852 RID: 2130
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10TH2OrGreater();

		// Token: 0x06000853 RID: 2131
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10TH1OrGreater();

		// Token: 0x06000854 RID: 2132
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10OrGreater();

		// Token: 0x06000855 RID: 2133
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows8Point1OrGreater();

		// Token: 0x06000856 RID: 2134
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows8OrGreater();

		// Token: 0x06000857 RID: 2135
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows7SP1OrGreater();

		// Token: 0x06000858 RID: 2136
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows7OrGreater();

		// Token: 0x06000859 RID: 2137
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsVistaSP2OrGreater();

		// Token: 0x0600085A RID: 2138
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsVistaSP1OrGreater();

		// Token: 0x0600085B RID: 2139
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsVistaOrGreater();

		// Token: 0x0600085C RID: 2140
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsXPSP3OrGreater();

		// Token: 0x0600085D RID: 2141
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsXPSP2OrGreater();

		// Token: 0x0600085E RID: 2142
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsXPSP1OrGreater();

		// Token: 0x0600085F RID: 2143
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsXPOrGreater();

		// Token: 0x06000860 RID: 2144
		[DllImport("PresentationNative_cor3.dll", CallingConvention = 2)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsServer();

		// Token: 0x06000861 RID: 2145 RVA: 0x00041A40 File Offset: 0x00040040
		internal static bool IsOsVersionOrGreater(OperatingSystemVersion osVer)
		{
			switch (osVer)
			{
			case OperatingSystemVersion.WindowsXPSP2:
				return OSVersionHelper.IsOsWindowsXPSP2OrGreater;
			case OperatingSystemVersion.WindowsXPSP3:
				return OSVersionHelper.IsOsWindowsXPSP3OrGreater;
			case OperatingSystemVersion.WindowsVista:
				return OSVersionHelper.IsOsWindowsVistaOrGreater;
			case OperatingSystemVersion.WindowsVistaSP1:
				return OSVersionHelper.IsOsWindowsVistaSP1OrGreater;
			case OperatingSystemVersion.WindowsVistaSP2:
				return OSVersionHelper.IsOsWindowsVistaSP2OrGreater;
			case OperatingSystemVersion.Windows7:
				return OSVersionHelper.IsOsWindows7OrGreater;
			case OperatingSystemVersion.Windows7SP1:
				return OSVersionHelper.IsOsWindows7SP1OrGreater;
			case OperatingSystemVersion.Windows8:
				return OSVersionHelper.IsOsWindows8OrGreater;
			case OperatingSystemVersion.Windows8Point1:
				return OSVersionHelper.IsOsWindows8Point1OrGreater;
			case OperatingSystemVersion.Windows10:
				return OSVersionHelper.IsOsWindows10OrGreater;
			case OperatingSystemVersion.Windows10TH2:
				return OSVersionHelper.IsOsWindows10TH2OrGreater;
			case OperatingSystemVersion.Windows10RS1:
				return OSVersionHelper.IsOsWindows10RS1OrGreater;
			case OperatingSystemVersion.Windows10RS2:
				return OSVersionHelper.IsOsWindows10RS2OrGreater;
			case OperatingSystemVersion.Windows10RS3:
				return OSVersionHelper.IsOsWindows10RS3OrGreater;
			case OperatingSystemVersion.Windows10RS5:
				return OSVersionHelper.IsOsWindows10RS5OrGreater;
			default:
				throw new ArgumentException(string.Format("{0} is not a valid OS!", osVer.ToString()), "osVer");
			}
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00041B0C File Offset: 0x0004010C
		internal static OperatingSystemVersion GetOsVersion()
		{
			if (OSVersionHelper.IsOsWindows10RS5OrGreater)
			{
				return OperatingSystemVersion.Windows10RS5;
			}
			if (OSVersionHelper.IsOsWindows10RS3OrGreater)
			{
				return OperatingSystemVersion.Windows10RS3;
			}
			if (OSVersionHelper.IsOsWindows10RS2OrGreater)
			{
				return OperatingSystemVersion.Windows10RS2;
			}
			if (OSVersionHelper.IsOsWindows10RS1OrGreater)
			{
				return OperatingSystemVersion.Windows10RS1;
			}
			if (OSVersionHelper.IsOsWindows10TH2OrGreater)
			{
				return OperatingSystemVersion.Windows10TH2;
			}
			if (OSVersionHelper.IsOsWindows10OrGreater)
			{
				return OperatingSystemVersion.Windows10;
			}
			if (OSVersionHelper.IsOsWindows8Point1OrGreater)
			{
				return OperatingSystemVersion.Windows8Point1;
			}
			if (OSVersionHelper.IsOsWindows8OrGreater)
			{
				return OperatingSystemVersion.Windows8;
			}
			if (OSVersionHelper.IsOsWindows7SP1OrGreater)
			{
				return OperatingSystemVersion.Windows7SP1;
			}
			if (OSVersionHelper.IsOsWindows7OrGreater)
			{
				return OperatingSystemVersion.Windows7;
			}
			if (OSVersionHelper.IsOsWindowsVistaSP2OrGreater)
			{
				return OperatingSystemVersion.WindowsVistaSP2;
			}
			if (OSVersionHelper.IsOsWindowsVistaSP1OrGreater)
			{
				return OperatingSystemVersion.WindowsVistaSP1;
			}
			if (OSVersionHelper.IsOsWindowsVistaOrGreater)
			{
				return OperatingSystemVersion.WindowsVista;
			}
			if (OSVersionHelper.IsOsWindowsXPSP3OrGreater)
			{
				return OperatingSystemVersion.WindowsXPSP3;
			}
			if (OSVersionHelper.IsOsWindowsXPSP2OrGreater)
			{
				return OperatingSystemVersion.WindowsXPSP2;
			}
			throw new Exception("OSVersionHelper.GetOsVersion Could not detect OS!");
		}
	}
}

using System;
using System.Runtime.InteropServices;

namespace System.Windows.Interop
{
	// Token: 0x02000083 RID: 131
	internal static class OSVersionHelper
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00086601 File Offset: 0x00084C01
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00086608 File Offset: 0x00084C08
		internal static bool IsOsWindows10RS5OrGreater { get; set; } = OSVersionHelper.IsWindows10RS5OrGreater();

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00086610 File Offset: 0x00084C10
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00086617 File Offset: 0x00084C17
		internal static bool IsOsWindows10RS3OrGreater { get; set; } = OSVersionHelper.IsWindows10RS3OrGreater();

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0008661F File Offset: 0x00084C1F
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00086626 File Offset: 0x00084C26
		internal static bool IsOsWindows10RS2OrGreater { get; set; } = OSVersionHelper.IsWindows10RS2OrGreater();

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600014F RID: 335 RVA: 0x0008662E File Offset: 0x00084C2E
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00086635 File Offset: 0x00084C35
		internal static bool IsOsWindows10RS1OrGreater { get; set; } = OSVersionHelper.IsWindows10RS1OrGreater();

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0008663D File Offset: 0x00084C3D
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00086644 File Offset: 0x00084C44
		internal static bool IsOsWindows10TH2OrGreater { get; set; } = OSVersionHelper.IsWindows10TH2OrGreater();

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0008664C File Offset: 0x00084C4C
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00086653 File Offset: 0x00084C53
		internal static bool IsOsWindows10TH1OrGreater { get; set; } = OSVersionHelper.IsWindows10TH1OrGreater();

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0008665B File Offset: 0x00084C5B
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00086662 File Offset: 0x00084C62
		internal static bool IsOsWindows10OrGreater { get; set; } = OSVersionHelper.IsWindows10OrGreater();

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0008666A File Offset: 0x00084C6A
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00086671 File Offset: 0x00084C71
		internal static bool IsOsWindows8Point1OrGreater { get; set; } = OSVersionHelper.IsWindows8Point1OrGreater();

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00086679 File Offset: 0x00084C79
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00086680 File Offset: 0x00084C80
		internal static bool IsOsWindows8OrGreater { get; set; } = OSVersionHelper.IsWindows8OrGreater();

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00086688 File Offset: 0x00084C88
		// (set) Token: 0x0600015C RID: 348 RVA: 0x0008668F File Offset: 0x00084C8F
		internal static bool IsOsWindows7SP1OrGreater { get; set; } = OSVersionHelper.IsWindows7SP1OrGreater();

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00086697 File Offset: 0x00084C97
		// (set) Token: 0x0600015E RID: 350 RVA: 0x0008669E File Offset: 0x00084C9E
		internal static bool IsOsWindows7OrGreater { get; set; } = OSVersionHelper.IsWindows7OrGreater();

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600015F RID: 351 RVA: 0x000866A6 File Offset: 0x00084CA6
		// (set) Token: 0x06000160 RID: 352 RVA: 0x000866AD File Offset: 0x00084CAD
		internal static bool IsOsWindowsVistaSP2OrGreater { get; set; } = OSVersionHelper.IsWindowsVistaSP2OrGreater();

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000161 RID: 353 RVA: 0x000866B5 File Offset: 0x00084CB5
		// (set) Token: 0x06000162 RID: 354 RVA: 0x000866BC File Offset: 0x00084CBC
		internal static bool IsOsWindowsVistaSP1OrGreater { get; set; } = OSVersionHelper.IsWindowsVistaSP1OrGreater();

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000163 RID: 355 RVA: 0x000866C4 File Offset: 0x00084CC4
		// (set) Token: 0x06000164 RID: 356 RVA: 0x000866CB File Offset: 0x00084CCB
		internal static bool IsOsWindowsVistaOrGreater { get; set; } = OSVersionHelper.IsWindowsVistaOrGreater();

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000165 RID: 357 RVA: 0x000866D3 File Offset: 0x00084CD3
		// (set) Token: 0x06000166 RID: 358 RVA: 0x000866DA File Offset: 0x00084CDA
		internal static bool IsOsWindowsXPSP3OrGreater { get; set; } = OSVersionHelper.IsWindowsXPSP3OrGreater();

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000167 RID: 359 RVA: 0x000866E2 File Offset: 0x00084CE2
		// (set) Token: 0x06000168 RID: 360 RVA: 0x000866E9 File Offset: 0x00084CE9
		internal static bool IsOsWindowsXPSP2OrGreater { get; set; } = OSVersionHelper.IsWindowsXPSP2OrGreater();

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000866F1 File Offset: 0x00084CF1
		// (set) Token: 0x0600016A RID: 362 RVA: 0x000866F8 File Offset: 0x00084CF8
		internal static bool IsOsWindowsXPSP1OrGreater { get; set; } = OSVersionHelper.IsWindowsXPSP1OrGreater();

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00086700 File Offset: 0x00084D00
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00086707 File Offset: 0x00084D07
		internal static bool IsOsWindowsXPOrGreater { get; set; } = OSVersionHelper.IsWindowsXPOrGreater();

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0008670F File Offset: 0x00084D0F
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00086716 File Offset: 0x00084D16
		internal static bool IsOsWindowsServer { get; set; } = OSVersionHelper.IsWindowsServer();

		// Token: 0x06000170 RID: 368
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10RS5OrGreater();

		// Token: 0x06000171 RID: 369
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10RS3OrGreater();

		// Token: 0x06000172 RID: 370
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10RS2OrGreater();

		// Token: 0x06000173 RID: 371
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10RS1OrGreater();

		// Token: 0x06000174 RID: 372
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10TH2OrGreater();

		// Token: 0x06000175 RID: 373
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10TH1OrGreater();

		// Token: 0x06000176 RID: 374
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows10OrGreater();

		// Token: 0x06000177 RID: 375
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows8Point1OrGreater();

		// Token: 0x06000178 RID: 376
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows8OrGreater();

		// Token: 0x06000179 RID: 377
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows7SP1OrGreater();

		// Token: 0x0600017A RID: 378
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindows7OrGreater();

		// Token: 0x0600017B RID: 379
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsVistaSP2OrGreater();

		// Token: 0x0600017C RID: 380
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsVistaSP1OrGreater();

		// Token: 0x0600017D RID: 381
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsVistaOrGreater();

		// Token: 0x0600017E RID: 382
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsXPSP3OrGreater();

		// Token: 0x0600017F RID: 383
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsXPSP2OrGreater();

		// Token: 0x06000180 RID: 384
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsXPSP1OrGreater();

		// Token: 0x06000181 RID: 385
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsXPOrGreater();

		// Token: 0x06000182 RID: 386
		[DllImport("PresentationNative_cor3.dll", CallingConvention = CallingConvention.Cdecl)]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool IsWindowsServer();

		// Token: 0x06000183 RID: 387 RVA: 0x000867EC File Offset: 0x00084DEC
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

		// Token: 0x06000184 RID: 388 RVA: 0x000868B8 File Offset: 0x00084EB8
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

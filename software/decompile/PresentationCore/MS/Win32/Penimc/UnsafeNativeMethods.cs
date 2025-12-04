using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace MS.Win32.Penimc
{
	// Token: 0x02000080 RID: 128
	internal static class UnsafeNativeMethods
	{
		// Token: 0x06000122 RID: 290
		[DllImport("PenIMC_cor3.dll", CharSet = CharSet.Auto)]
		internal static extern IntPtr RegisterDllForSxSCOM();

		// Token: 0x06000123 RID: 291 RVA: 0x0008627C File Offset: 0x0008487C
		internal static void EnsurePenImcClassesActivated()
		{
			if (UnsafeNativeMethods._pimcActCtxCookie == IntPtr.Zero && (UnsafeNativeMethods._pimcActCtxCookie = UnsafeNativeMethods.RegisterDllForSxSCOM()) == IntPtr.Zero)
			{
				throw new InvalidOperationException(SR.Get("PenImcSxSRegistrationFailed", new object[]
				{
					"PenIMC_cor3.dll"
				}));
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000862CF File Offset: 0x000848CF
		internal static void DeactivatePenImcClasses()
		{
			if (UnsafeNativeMethods._pimcActCtxCookie != IntPtr.Zero && UnsafeNativeMethods.DeactivateActCtx(0, UnsafeNativeMethods._pimcActCtxCookie))
			{
				UnsafeNativeMethods._pimcActCtxCookie = IntPtr.Zero;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000125 RID: 293 RVA: 0x000862F9 File Offset: 0x000848F9
		internal static IPimcManager3 PimcManager
		{
			get
			{
				if (UnsafeNativeMethods._pimcManagerThreadStatic == null)
				{
					UnsafeNativeMethods._pimcManagerThreadStatic = UnsafeNativeMethods.CreatePimcManager();
				}
				return UnsafeNativeMethods._pimcManagerThreadStatic;
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00086314 File Offset: 0x00084914
		private static IPimcManager3 CreatePimcManager()
		{
			Guid guid = Guid.Parse("DB88ADFD-BEC7-47B8-A6B5-58CA3DA2B8D6");
			Guid guid2 = Guid.Parse("BD2C38C2-E064-41D0-A999-940F526219C2");
			return (IPimcManager3)UnsafeNativeMethods.CoCreateInstance(ref guid, null, 1, ref guid2);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00086347 File Offset: 0x00084947
		internal static void CheckedLockWispObjectFromGit(uint gitKey)
		{
			if (OSVersionHelper.IsOsWindows8OrGreater && !UnsafeNativeMethods.LockWispObjectFromGit(gitKey))
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0008635E File Offset: 0x0008495E
		internal static void CheckedUnlockWispObjectFromGit(uint gitKey)
		{
			if (OSVersionHelper.IsOsWindows8OrGreater && !UnsafeNativeMethods.UnlockWispObjectFromGit(gitKey))
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00086378 File Offset: 0x00084978
		private static void ReleaseManagerExternalLockImpl(IPimcManager3 manager)
		{
			IPimcTablet3 pimcTablet = null;
			manager.GetTablet(4294958765U, out pimcTablet);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00086394 File Offset: 0x00084994
		internal static void ReleaseManagerExternalLock()
		{
			if (UnsafeNativeMethods._pimcManagerThreadStatic != null)
			{
				UnsafeNativeMethods.ReleaseManagerExternalLockImpl(UnsafeNativeMethods._pimcManagerThreadStatic);
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000863A8 File Offset: 0x000849A8
		internal static void SetWispManagerKey(IPimcTablet3 tablet)
		{
			uint num = UnsafeNativeMethods.QueryWispKeyFromTablet(-3, tablet);
			Invariant.Assert(UnsafeNativeMethods._wispManagerKey == null || UnsafeNativeMethods._wispManagerKey.Value == num);
			UnsafeNativeMethods._wispManagerKey = new uint?(num);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000863EA File Offset: 0x000849EA
		internal static void LockWispManager()
		{
			if (!UnsafeNativeMethods._wispManagerLocked && UnsafeNativeMethods._wispManagerKey != null)
			{
				UnsafeNativeMethods.CheckedLockWispObjectFromGit(UnsafeNativeMethods._wispManagerKey.Value);
				UnsafeNativeMethods._wispManagerLocked = true;
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00086414 File Offset: 0x00084A14
		internal static void UnlockWispManager()
		{
			if (UnsafeNativeMethods._wispManagerLocked && UnsafeNativeMethods._wispManagerKey != null)
			{
				UnsafeNativeMethods.CheckedUnlockWispObjectFromGit(UnsafeNativeMethods._wispManagerKey.Value);
				UnsafeNativeMethods._wispManagerLocked = false;
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00086440 File Offset: 0x00084A40
		internal static void AcquireTabletExternalLock(IPimcTablet3 tablet)
		{
			int num = 0;
			tablet.GetCursorButtonCount(-4, out num);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0008645C File Offset: 0x00084A5C
		internal static void ReleaseTabletExternalLock(IPimcTablet3 tablet)
		{
			int num = 0;
			tablet.GetCursorButtonCount(-1, out num);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00086474 File Offset: 0x00084A74
		private static uint QueryWispKeyFromTablet(int keyType, IPimcTablet3 tablet)
		{
			int num = 0;
			tablet.GetCursorButtonCount(keyType, out num);
			if (num == 0)
			{
				throw new InvalidOperationException();
			}
			return (uint)num;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00086496 File Offset: 0x00084A96
		internal static uint QueryWispTabletKey(IPimcTablet3 tablet)
		{
			return UnsafeNativeMethods.QueryWispKeyFromTablet(-2, tablet);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000864A0 File Offset: 0x00084AA0
		internal static uint QueryWispContextKey(IPimcContext3 context)
		{
			int num = 0;
			Guid empty = Guid.Empty;
			int num2 = 0;
			int num3 = 0;
			float num4 = 0f;
			context.GetPacketPropertyInfo(-1, out empty, out num, out num2, out num3, out num4);
			if (num == 0)
			{
				throw new InvalidOperationException();
			}
			return (uint)num;
		}

		// Token: 0x06000133 RID: 307
		[DllImport("PenIMC_cor3.dll", CharSet = CharSet.Auto)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool GetPenEvent(IntPtr commHandle, IntPtr handleReset, out int evt, out int stylusPointerId, out int cPackets, out int cbPacket, out IntPtr pPackets);

		// Token: 0x06000134 RID: 308
		[DllImport("PenIMC_cor3.dll", CharSet = CharSet.Auto)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool GetPenEventMultiple(int cCommHandles, IntPtr[] commHandles, IntPtr handleReset, out int iHandle, out int evt, out int stylusPointerId, out int cPackets, out int cbPacket, out IntPtr pPackets);

		// Token: 0x06000135 RID: 309
		[DllImport("PenIMC_cor3.dll", CharSet = CharSet.Auto)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool GetLastSystemEventData(IntPtr commHandle, out int evt, out int modifier, out int key, out int x, out int y, out int cursorMode, out int buttonState);

		// Token: 0x06000136 RID: 310
		[DllImport("PenIMC_cor3.dll", CharSet = CharSet.Auto)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool CreateResetEvent(out IntPtr handle);

		// Token: 0x06000137 RID: 311
		[DllImport("PenIMC_cor3.dll", CharSet = CharSet.Auto)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool DestroyResetEvent(IntPtr handle);

		// Token: 0x06000138 RID: 312
		[DllImport("PenIMC_cor3.dll", CharSet = CharSet.Auto)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool RaiseResetEvent(IntPtr handle);

		// Token: 0x06000139 RID: 313
		[DllImport("PenIMC_cor3.dll", CharSet = CharSet.Auto)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool LockWispObjectFromGit(uint gitKey);

		// Token: 0x0600013A RID: 314
		[DllImport("PenIMC_cor3.dll", CharSet = CharSet.Auto)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool UnlockWispObjectFromGit(uint gitKey);

		// Token: 0x0600013B RID: 315
		[DllImport("ole32.dll", ExactSpelling = true, PreserveSig = false)]
		[return: MarshalAs(UnmanagedType.Interface)]
		private static extern object CoCreateInstance([In] ref Guid clsid, [MarshalAs(UnmanagedType.Interface)] object punkOuter, int context, [In] ref Guid iid);

		// Token: 0x0600013C RID: 316
		[DllImport("kernel32.dll", ExactSpelling = true, PreserveSig = false)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool DeactivateActCtx(int flags, IntPtr activationCtxCookie);

		// Token: 0x040001E9 RID: 489
		private const uint ReleaseManagerExt = 4294958765U;

		// Token: 0x040001EA RID: 490
		private const int ReleaseTabletExt = -1;

		// Token: 0x040001EB RID: 491
		private const int GetWispTabletKey = -2;

		// Token: 0x040001EC RID: 492
		private const int GetWispManagerKey = -3;

		// Token: 0x040001ED RID: 493
		private const int LockTabletExt = -4;

		// Token: 0x040001EE RID: 494
		private const int GetWispContextKey = -1;

		// Token: 0x040001EF RID: 495
		[ThreadStatic]
		private static uint? _wispManagerKey;

		// Token: 0x040001F0 RID: 496
		[ThreadStatic]
		private static bool _wispManagerLocked = false;

		// Token: 0x040001F1 RID: 497
		[ThreadStatic]
		private static IPimcManager3 _pimcManagerThreadStatic;

		// Token: 0x040001F2 RID: 498
		[ThreadStatic]
		private static IntPtr _pimcActCtxCookie = IntPtr.Zero;
	}
}

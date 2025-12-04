using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using MS.Win32;

namespace MS.Utility
{
	// Token: 0x02000010 RID: 16
	internal class DpiAwarenessContextHandle : SafeHandle, IEquatable<IntPtr>, IEquatable<DpiAwarenessContextHandle>, IEquatable<DpiAwarenessContextValue>
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x000252A8 File Offset: 0x000238A8
		static DpiAwarenessContextHandle()
		{
			DpiAwarenessContextHandle.DPI_AWARENESS_CONTEXT_UNAWARE = new DpiAwarenessContextHandle(DpiAwarenessContextHandle.WellKnownContextValues[DpiAwarenessContextValue.Unaware]);
			DpiAwarenessContextHandle.DPI_AWARENESS_CONTEXT_SYSTEM_AWARE = new DpiAwarenessContextHandle(DpiAwarenessContextHandle.WellKnownContextValues[DpiAwarenessContextValue.SystemAware]);
			DpiAwarenessContextHandle.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE = new DpiAwarenessContextHandle(DpiAwarenessContextHandle.WellKnownContextValues[DpiAwarenessContextValue.PerMonitorAware]);
			DpiAwarenessContextHandle.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new DpiAwarenessContextHandle(DpiAwarenessContextHandle.WellKnownContextValues[DpiAwarenessContextValue.PerMonitorAwareVersion2]);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00025350 File Offset: 0x00023950
		internal DpiAwarenessContextHandle() : base(IntPtr.Zero, false)
		{
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0002535E File Offset: 0x0002395E
		internal DpiAwarenessContextHandle(DpiAwarenessContextValue dpiAwarenessContextValue) : base(DpiAwarenessContextHandle.WellKnownContextValues[dpiAwarenessContextValue], false)
		{
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00025372 File Offset: 0x00023972
		internal DpiAwarenessContextHandle(IntPtr dpiContext) : base(dpiContext, false)
		{
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00025372 File Offset: 0x00023972
		protected DpiAwarenessContextHandle(IntPtr invalidHandleValue, bool ownsHandle) : base(invalidHandleValue, false)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x0002537C File Offset: 0x0002397C
		public override bool IsInvalid
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0002537F File Offset: 0x0002397F
		internal static DpiAwarenessContextHandle DPI_AWARENESS_CONTEXT_UNAWARE { get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00025386 File Offset: 0x00023986
		internal static DpiAwarenessContextHandle DPI_AWARENESS_CONTEXT_SYSTEM_AWARE { get; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0002538D File Offset: 0x0002398D
		internal static DpiAwarenessContextHandle DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE { get; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00025394 File Offset: 0x00023994
		internal static DpiAwarenessContextHandle DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0002539B File Offset: 0x0002399B
		private static Dictionary<DpiAwarenessContextValue, IntPtr> WellKnownContextValues { get; } = new Dictionary<DpiAwarenessContextValue, IntPtr>
		{
			{
				DpiAwarenessContextValue.Unaware,
				new IntPtr(-1)
			},
			{
				DpiAwarenessContextValue.SystemAware,
				new IntPtr(-2)
			},
			{
				DpiAwarenessContextValue.PerMonitorAware,
				new IntPtr(-3)
			},
			{
				DpiAwarenessContextValue.PerMonitorAwareVersion2,
				new IntPtr(-4)
			}
		};

		// Token: 0x060001BE RID: 446 RVA: 0x000253A4 File Offset: 0x000239A4
		public static explicit operator DpiAwarenessContextValue(DpiAwarenessContextHandle dpiAwarenessContextHandle)
		{
			foreach (object obj in Enum.GetValues(typeof(DpiAwarenessContextValue)))
			{
				DpiAwarenessContextValue dpiAwarenessContextValue = (DpiAwarenessContextValue)obj;
				if (dpiAwarenessContextValue != DpiAwarenessContextValue.Invalid && dpiAwarenessContextHandle.Equals(dpiAwarenessContextValue))
				{
					return dpiAwarenessContextValue;
				}
			}
			return DpiAwarenessContextValue.Invalid;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00025414 File Offset: 0x00023A14
		public bool Equals(DpiAwarenessContextHandle dpiContextHandle)
		{
			return SafeNativeMethods.AreDpiAwarenessContextsEqual(base.DangerousGetHandle(), dpiContextHandle.DangerousGetHandle());
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00025427 File Offset: 0x00023A27
		public bool Equals(IntPtr dpiContext)
		{
			return DpiAwarenessContextHandle.DpiUtil.AreDpiAwarenessContextsEqual(base.DangerousGetHandle(), dpiContext);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00025435 File Offset: 0x00023A35
		public bool Equals(DpiAwarenessContextValue dpiContextEnumValue)
		{
			return this.Equals(DpiAwarenessContextHandle.WellKnownContextValues[dpiContextEnumValue]);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00025448 File Offset: 0x00023A48
		public override bool Equals(object obj)
		{
			if (obj is IntPtr)
			{
				return this.Equals((IntPtr)obj);
			}
			if (obj is DpiAwarenessContextHandle)
			{
				return this.Equals((DpiAwarenessContextHandle)obj);
			}
			if (obj is DpiAwarenessContextValue)
			{
				return this.Equals((DpiAwarenessContextValue)obj);
			}
			return base.Equals(obj);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0002549C File Offset: 0x00023A9C
		public override int GetHashCode()
		{
			return ((DpiAwarenessContextValue)this).GetHashCode();
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0002537C File Offset: 0x0002397C
		protected override bool ReleaseHandle()
		{
			return true;
		}

		// Token: 0x020002BD RID: 701
		private static class DpiUtil
		{
			// Token: 0x17000372 RID: 882
			// (get) Token: 0x06001505 RID: 5381 RVA: 0x0005F898 File Offset: 0x0005DE98
			// (set) Token: 0x06001506 RID: 5382 RVA: 0x0005F89F File Offset: 0x0005DE9F
			private static bool IsAreDpiAwarenessContextsEqualMethodSupported { get; set; } = true;

			// Token: 0x06001507 RID: 5383 RVA: 0x0005F8A8 File Offset: 0x0005DEA8
			internal static bool AreDpiAwarenessContextsEqual(IntPtr dpiContextA, IntPtr dpiContextB)
			{
				if (DpiAwarenessContextHandle.DpiUtil.IsAreDpiAwarenessContextsEqualMethodSupported)
				{
					try
					{
						return SafeNativeMethods.AreDpiAwarenessContextsEqual(dpiContextA, dpiContextB);
					}
					catch (Exception ex) when (ex is EntryPointNotFoundException || ex is MissingMethodException || ex is DllNotFoundException)
					{
						DpiAwarenessContextHandle.DpiUtil.IsAreDpiAwarenessContextsEqualMethodSupported = false;
					}
				}
				return DpiAwarenessContextHandle.DpiUtil.AreDpiAwarenessContextsTriviallyEqual(dpiContextA, dpiContextB);
			}

			// Token: 0x06001508 RID: 5384 RVA: 0x0005F918 File Offset: 0x0005DF18
			private static bool AreDpiAwarenessContextsTriviallyEqual(IntPtr dpiContextA, IntPtr dpiContextB)
			{
				return dpiContextA == dpiContextB;
			}
		}
	}
}

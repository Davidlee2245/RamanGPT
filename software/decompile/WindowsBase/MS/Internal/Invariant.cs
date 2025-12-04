using System;
using System.Diagnostics;
using Microsoft.Win32;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000030 RID: 48
	[FriendAccessAllowed]
	internal static class Invariant
	{
		// Token: 0x060002F3 RID: 755 RVA: 0x0002E35A File Offset: 0x0002C95A
		internal static void Assert(bool condition)
		{
			if (!condition)
			{
				Invariant.FailFast(null, null);
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0002E366 File Offset: 0x0002C966
		internal static void Assert(bool condition, string invariantMessage)
		{
			if (!condition)
			{
				Invariant.FailFast(invariantMessage, null);
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0002E372 File Offset: 0x0002C972
		internal static void Assert(bool condition, string invariantMessage, string detailMessage)
		{
			if (!condition)
			{
				Invariant.FailFast(invariantMessage, detailMessage);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x0002E37E File Offset: 0x0002C97E
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x0002E385 File Offset: 0x0002C985
		internal static bool Strict
		{
			get
			{
				return Invariant._strict;
			}
			set
			{
				Invariant._strict = value;
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0002E38D File Offset: 0x0002C98D
		private static void FailFast(string message, string detailMessage)
		{
			if (Invariant.IsDialogOverrideEnabled)
			{
				Debugger.Break();
			}
			Environment.FailFast(SR.Get("InvariantFailure"));
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0002E3AC File Offset: 0x0002C9AC
		private static bool IsDialogOverrideEnabled
		{
			get
			{
				bool flag = false;
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\.NETFramework");
				object value = registryKey.GetValue("DbgJITDebugLaunchSetting");
				string text = registryKey.GetValue("DbgManagedDebugger") as string;
				if (registryKey != null)
				{
					flag = (value is int && ((int)value & 2) != 0);
					if (flag)
					{
						flag = (text != null && text.Length > 0);
					}
				}
				return flag;
			}
		}

		// Token: 0x0400081F RID: 2079
		private static bool _strict = false;

		// Token: 0x04000820 RID: 2080
		private const bool _strictDefaultValue = false;
	}
}

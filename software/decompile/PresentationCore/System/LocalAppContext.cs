using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x020000D7 RID: 215
	internal class LocalAppContext
	{
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x000907C6 File Offset: 0x0008EDC6
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x000907CD File Offset: 0x0008EDCD
		private static bool DisableCaching { get; set; }

		// Token: 0x06000494 RID: 1172 RVA: 0x000907D5 File Offset: 0x0008EDD5
		static LocalAppContext()
		{
			LocalAppContext.s_canForwardCalls = LocalAppContext.SetupDelegate();
			AppContextDefaultValues.PopulateDefaultValues();
			LocalAppContext.DisableCaching = LocalAppContext.IsSwitchEnabled("TestSwitch.LocalAppContext.DisableCaching");
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0009080C File Offset: 0x0008EE0C
		public static bool IsSwitchEnabled(string switchName)
		{
			bool result;
			if (LocalAppContext.s_canForwardCalls && LocalAppContext.TryGetSwitchFromCentralAppContext(switchName, out result))
			{
				return result;
			}
			return LocalAppContext.IsSwitchEnabledLocal(switchName);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00090838 File Offset: 0x0008EE38
		private static bool IsSwitchEnabledLocal(string switchName)
		{
			Dictionary<string, bool> obj = LocalAppContext.s_switchMap;
			bool flag3;
			bool flag2;
			lock (obj)
			{
				flag2 = LocalAppContext.s_switchMap.TryGetValue(switchName, out flag3);
			}
			return flag2 && flag3;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00090888 File Offset: 0x0008EE88
		private static bool SetupDelegate()
		{
			Type type = typeof(object).Assembly.GetType("System.AppContext");
			if (type == null)
			{
				return false;
			}
			MethodInfo method = type.GetMethod("TryGetSwitch", BindingFlags.Static | BindingFlags.Public, null, new Type[]
			{
				typeof(string),
				typeof(bool).MakeByRefType()
			}, null);
			if (method == null)
			{
				return false;
			}
			LocalAppContext.TryGetSwitchFromCentralAppContext = (LocalAppContext.TryGetSwitchDelegate)Delegate.CreateDelegate(typeof(LocalAppContext.TryGetSwitchDelegate), method);
			return true;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00090915 File Offset: 0x0008EF15
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool GetCachedSwitchValue(string switchName, ref int switchValue)
		{
			return switchValue >= 0 && (switchValue > 0 || LocalAppContext.GetCachedSwitchValueInternal(switchName, ref switchValue));
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0009092C File Offset: 0x0008EF2C
		private static bool GetCachedSwitchValueInternal(string switchName, ref int switchValue)
		{
			if (LocalAppContext.DisableCaching)
			{
				return LocalAppContext.IsSwitchEnabled(switchName);
			}
			bool flag = LocalAppContext.IsSwitchEnabled(switchName);
			switchValue = (flag ? 1 : -1);
			return flag;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00090958 File Offset: 0x0008EF58
		internal static void DefineSwitchDefault(string switchName, bool initialValue)
		{
			LocalAppContext.s_switchMap[switchName] = initialValue;
		}

		// Token: 0x04000550 RID: 1360
		private static LocalAppContext.TryGetSwitchDelegate TryGetSwitchFromCentralAppContext;

		// Token: 0x04000551 RID: 1361
		private static bool s_canForwardCalls;

		// Token: 0x04000552 RID: 1362
		private static Dictionary<string, bool> s_switchMap = new Dictionary<string, bool>();

		// Token: 0x04000553 RID: 1363
		private static readonly object s_syncLock = new object();

		// Token: 0x02000395 RID: 917
		// (Invoke) Token: 0x06002608 RID: 9736
		private delegate bool TryGetSwitchDelegate(string switchName, out bool value);
	}
}

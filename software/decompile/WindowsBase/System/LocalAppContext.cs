using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000100 RID: 256
	internal class LocalAppContext
	{
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x00041E62 File Offset: 0x00040462
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x00041E69 File Offset: 0x00040469
		private static bool DisableCaching { get; set; }

		// Token: 0x0600086B RID: 2155 RVA: 0x00041E71 File Offset: 0x00040471
		static LocalAppContext()
		{
			LocalAppContext.s_canForwardCalls = LocalAppContext.SetupDelegate();
			AppContextDefaultValues.PopulateDefaultValues();
			LocalAppContext.DisableCaching = LocalAppContext.IsSwitchEnabled("TestSwitch.LocalAppContext.DisableCaching");
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00041EA8 File Offset: 0x000404A8
		public static bool IsSwitchEnabled(string switchName)
		{
			bool result;
			if (LocalAppContext.s_canForwardCalls && LocalAppContext.TryGetSwitchFromCentralAppContext(switchName, out result))
			{
				return result;
			}
			return LocalAppContext.IsSwitchEnabledLocal(switchName);
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00041ED4 File Offset: 0x000404D4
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

		// Token: 0x0600086E RID: 2158 RVA: 0x00041F24 File Offset: 0x00040524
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

		// Token: 0x0600086F RID: 2159 RVA: 0x00041FB1 File Offset: 0x000405B1
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool GetCachedSwitchValue(string switchName, ref int switchValue)
		{
			return switchValue >= 0 && (switchValue > 0 || LocalAppContext.GetCachedSwitchValueInternal(switchName, ref switchValue));
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00041FC8 File Offset: 0x000405C8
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

		// Token: 0x06000871 RID: 2161 RVA: 0x00041FF4 File Offset: 0x000405F4
		internal static void DefineSwitchDefault(string switchName, bool initialValue)
		{
			LocalAppContext.s_switchMap[switchName] = initialValue;
		}

		// Token: 0x04000FF8 RID: 4088
		private static LocalAppContext.TryGetSwitchDelegate TryGetSwitchFromCentralAppContext;

		// Token: 0x04000FF9 RID: 4089
		private static bool s_canForwardCalls;

		// Token: 0x04000FFA RID: 4090
		private static Dictionary<string, bool> s_switchMap = new Dictionary<string, bool>();

		// Token: 0x04000FFB RID: 4091
		private static readonly object s_syncLock = new object();

		// Token: 0x020002FD RID: 765
		// (Invoke) Token: 0x0600165A RID: 5722
		private delegate bool TryGetSwitchDelegate(string switchName, out bool value);
	}
}

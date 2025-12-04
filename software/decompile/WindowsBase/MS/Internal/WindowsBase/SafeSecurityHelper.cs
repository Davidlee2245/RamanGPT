using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows.Markup;

namespace MS.Internal.WindowsBase
{
	// Token: 0x020000F7 RID: 247
	internal static class SafeSecurityHelper
	{
		// Token: 0x06000800 RID: 2048 RVA: 0x00041474 File Offset: 0x0003FA74
		internal static Assembly GetLoadedAssembly(AssemblyName assemblyName)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			Version version = assemblyName.Version;
			CultureInfo cultureInfo = assemblyName.CultureInfo;
			byte[] publicKeyToken = assemblyName.GetPublicKeyToken();
			for (int i = assemblies.Length - 1; i >= 0; i--)
			{
				AssemblyName assemblyName2 = SafeSecurityHelper.GetAssemblyName(assemblies[i]);
				Version version2 = assemblyName2.Version;
				CultureInfo cultureInfo2 = assemblyName2.CultureInfo;
				byte[] publicKeyToken2 = assemblyName2.GetPublicKeyToken();
				if (string.Compare(assemblyName2.Name, assemblyName.Name, true, TypeConverterHelper.InvariantEnglishUS) == 0 && (version == null || version.Equals(version2)) && (cultureInfo == null || cultureInfo.Equals(cultureInfo2)) && (publicKeyToken == null || SafeSecurityHelper.IsSameKeyToken(publicKeyToken, publicKeyToken2)))
				{
					return assemblies[i];
				}
			}
			return null;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00041524 File Offset: 0x0003FB24
		private static AssemblyName GetAssemblyName(Assembly assembly)
		{
			object key = assembly.IsDynamic ? new WeakRefKey(assembly) : assembly;
			object obj = SafeSecurityHelper.syncObject;
			AssemblyName result;
			lock (obj)
			{
				AssemblyName assemblyName;
				if (SafeSecurityHelper._assemblies == null)
				{
					SafeSecurityHelper._assemblies = new Dictionary<object, AssemblyName>();
				}
				else if (SafeSecurityHelper._assemblies.TryGetValue(key, out assemblyName))
				{
					return assemblyName;
				}
				assemblyName = new AssemblyName(assembly.FullName);
				SafeSecurityHelper._assemblies.Add(key, assemblyName);
				if (assembly.IsDynamic && !SafeSecurityHelper._isGCCallbackPending)
				{
					GCNotificationToken.RegisterCallback(SafeSecurityHelper._cleanupCollectedAssemblies, null);
					SafeSecurityHelper._isGCCallbackPending = true;
				}
				result = assemblyName;
			}
			return result;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x000415D4 File Offset: 0x0003FBD4
		private static void CleanupCollectedAssemblies(object state)
		{
			bool flag = false;
			List<object> list = null;
			object obj = SafeSecurityHelper.syncObject;
			lock (obj)
			{
				foreach (object obj2 in SafeSecurityHelper._assemblies.Keys)
				{
					WeakReference weakReference = obj2 as WeakReference;
					if (weakReference != null)
					{
						if (weakReference.IsAlive)
						{
							flag = true;
						}
						else
						{
							if (list == null)
							{
								list = new List<object>();
							}
							list.Add(obj2);
						}
					}
				}
				if (list != null)
				{
					foreach (object key in list)
					{
						SafeSecurityHelper._assemblies.Remove(key);
					}
				}
				if (flag)
				{
					GCNotificationToken.RegisterCallback(SafeSecurityHelper._cleanupCollectedAssemblies, null);
				}
				else
				{
					SafeSecurityHelper._isGCCallbackPending = false;
				}
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x000416DC File Offset: 0x0003FCDC
		private static bool IsSameKeyToken(byte[] reqKeyToken, byte[] curKeyToken)
		{
			bool result = false;
			if (reqKeyToken == null && curKeyToken == null)
			{
				result = true;
			}
			else if (reqKeyToken != null && curKeyToken != null && reqKeyToken.Length == curKeyToken.Length)
			{
				result = true;
				for (int i = 0; i < reqKeyToken.Length; i++)
				{
					if (reqKeyToken[i] != curKeyToken[i])
					{
						result = false;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x04000D97 RID: 3479
		private static Dictionary<object, AssemblyName> _assemblies;

		// Token: 0x04000D98 RID: 3480
		private static object syncObject = new object();

		// Token: 0x04000D99 RID: 3481
		private static bool _isGCCallbackPending;

		// Token: 0x04000D9A RID: 3482
		private static readonly WaitCallback _cleanupCollectedAssemblies = new WaitCallback(SafeSecurityHelper.CleanupCollectedAssemblies);

		// Token: 0x04000D9B RID: 3483
		internal const string IMAGE = "image";
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Threading;

namespace System.Xaml
{
	// Token: 0x02000055 RID: 85
	internal static class SafeSecurityHelper
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x00028C58 File Offset: 0x00027A58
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

		// Token: 0x06000422 RID: 1058 RVA: 0x00028D08 File Offset: 0x00027B08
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

		// Token: 0x06000423 RID: 1059 RVA: 0x00028DB8 File Offset: 0x00027BB8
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

		// Token: 0x06000424 RID: 1060 RVA: 0x00028EC0 File Offset: 0x00027CC0
		internal static bool IsSameKeyToken(byte[] reqKeyToken, byte[] curKeyToken)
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

		// Token: 0x040002A3 RID: 675
		private static Dictionary<object, AssemblyName> _assemblies;

		// Token: 0x040002A4 RID: 676
		private static object syncObject = new object();

		// Token: 0x040002A5 RID: 677
		private static bool _isGCCallbackPending;

		// Token: 0x040002A6 RID: 678
		private static readonly WaitCallback _cleanupCollectedAssemblies = new WaitCallback(SafeSecurityHelper.CleanupCollectedAssemblies);

		// Token: 0x040002A7 RID: 679
		internal const string IMAGE = "image";
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using Microsoft.Win32;
using MS.Internal.WindowsBase;
using MS.Win32;

namespace MS.Internal.PresentationCore
{
	// Token: 0x020001B5 RID: 437
	internal static class SafeSecurityHelper
	{
		// Token: 0x06001462 RID: 5218 RVA: 0x000BD6FC File Offset: 0x000BBCFC
		internal static void TransformLocalRectToScreen(HandleRef hwnd, ref NativeMethods.RECT rcWindowCoords)
		{
			bool flag = NativeMethodsSetLastError.MapWindowPoints(hwnd, new HandleRef(null, IntPtr.Zero), ref rcWindowCoords, 2) != 0;
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (!flag && lastWin32Error != 0)
			{
				throw new Win32Exception(lastWin32Error);
			}
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x000BD730 File Offset: 0x000BBD30
		internal static string GetAssemblyPartialName(Assembly assembly)
		{
			string name = new AssemblyName(assembly.FullName).Name;
			if (name == null)
			{
				return string.Empty;
			}
			return name;
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x000BD758 File Offset: 0x000BBD58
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

		// Token: 0x06001465 RID: 5221 RVA: 0x000BD808 File Offset: 0x000BBE08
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

		// Token: 0x06001466 RID: 5222 RVA: 0x000BD8B8 File Offset: 0x000BBEB8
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

		// Token: 0x06001467 RID: 5223 RVA: 0x000BD9C0 File Offset: 0x000BBFC0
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

		// Token: 0x06001468 RID: 5224 RVA: 0x000BDA04 File Offset: 0x000BC004
		internal static bool IsFeatureDisabled(SafeSecurityHelper.KeyToRead key)
		{
			bool flag = false;
			switch (key)
			{
			case SafeSecurityHelper.KeyToRead.WebBrowserDisable:
			{
				string name = "WebBrowserDisallow";
				goto IL_76;
			}
			case SafeSecurityHelper.KeyToRead.MediaAudioDisable:
			{
				string name = "MediaAudioDisallow";
				goto IL_76;
			}
			case (SafeSecurityHelper.KeyToRead)3:
			case (SafeSecurityHelper.KeyToRead)5:
			case (SafeSecurityHelper.KeyToRead)7:
				break;
			case SafeSecurityHelper.KeyToRead.MediaVideoDisable:
			{
				string name = "MediaVideoDisallow";
				goto IL_76;
			}
			case SafeSecurityHelper.KeyToRead.MediaAudioOrVideoDisable:
			{
				string name = "MediaAudioDisallow";
				goto IL_76;
			}
			case SafeSecurityHelper.KeyToRead.MediaImageDisable:
			{
				string name = "MediaImageDisallow";
				goto IL_76;
			}
			default:
				if (key == SafeSecurityHelper.KeyToRead.ScriptInteropDisable)
				{
					string name = "ScriptInteropDisallow";
					goto IL_76;
				}
				break;
			}
			throw new ArgumentException(key.ToString());
			IL_76:
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\.NETFramework\\Windows Presentation Foundation\\Features");
			if (registryKey != null)
			{
				string name;
				object value = registryKey.GetValue(name);
				if (value is int && (int)value == 1)
				{
					flag = true;
				}
				if (!flag && key == SafeSecurityHelper.KeyToRead.MediaAudioOrVideoDisable)
				{
					name = "MediaVideoDisallow";
					value = registryKey.GetValue(name);
					if (value is int && (int)value == 1)
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x000BDAEA File Offset: 0x000BC0EA
		internal static CultureInfo GetCultureInfoByIetfLanguageTag(string languageTag)
		{
			return CultureInfo.GetCultureInfoByIetfLanguageTag(languageTag);
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x000BDAF2 File Offset: 0x000BC0F2
		internal static bool IsConnectedToPresentationSource(Visual visual)
		{
			return PresentationSource.CriticalFromVisual(visual) != null;
		}

		// Token: 0x04000DCB RID: 3531
		private static Dictionary<object, AssemblyName> _assemblies;

		// Token: 0x04000DCC RID: 3532
		private static object syncObject = new object();

		// Token: 0x04000DCD RID: 3533
		private static bool _isGCCallbackPending;

		// Token: 0x04000DCE RID: 3534
		private static readonly WaitCallback _cleanupCollectedAssemblies = new WaitCallback(SafeSecurityHelper.CleanupCollectedAssemblies);

		// Token: 0x04000DCF RID: 3535
		internal const string IMAGE = "image";

		// Token: 0x0200038C RID: 908
		internal enum KeyToRead
		{
			// Token: 0x04001BBB RID: 7099
			WebBrowserDisable = 1,
			// Token: 0x04001BBC RID: 7100
			MediaAudioDisable,
			// Token: 0x04001BBD RID: 7101
			MediaVideoDisable = 4,
			// Token: 0x04001BBE RID: 7102
			MediaImageDisable = 8,
			// Token: 0x04001BBF RID: 7103
			MediaAudioOrVideoDisable = 6,
			// Token: 0x04001BC0 RID: 7104
			ScriptInteropDisable = 16
		}
	}
}

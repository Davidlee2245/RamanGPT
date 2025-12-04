using System;
using Microsoft.Win32;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000033 RID: 51
	[FriendAccessAllowed]
	internal static class RegistryKeys
	{
		// Token: 0x060002FD RID: 765 RVA: 0x0002E968 File Offset: 0x0002CF68
		internal static bool ReadLocalMachineBool(string key, string valueName)
		{
			object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\" + key, valueName, null);
			return value is int && (int)value != 0;
		}

		// Token: 0x04000826 RID: 2086
		internal const string WPF = "Software\\Microsoft\\.NETFramework\\Windows Presentation Foundation";

		// Token: 0x04000827 RID: 2087
		internal const string WPF_Features = "Software\\Microsoft\\.NETFramework\\Windows Presentation Foundation\\Features";

		// Token: 0x04000828 RID: 2088
		internal const string value_MediaImageDisallow = "MediaImageDisallow";

		// Token: 0x04000829 RID: 2089
		internal const string value_MediaVideoDisallow = "MediaVideoDisallow";

		// Token: 0x0400082A RID: 2090
		internal const string value_MediaAudioDisallow = "MediaAudioDisallow";

		// Token: 0x0400082B RID: 2091
		internal const string value_WebBrowserDisallow = "WebBrowserDisallow";

		// Token: 0x0400082C RID: 2092
		internal const string value_ScriptInteropDisallow = "ScriptInteropDisallow";

		// Token: 0x0400082D RID: 2093
		internal const string value_AutomationWeakReferenceDisallow = "AutomationWeakReferenceDisallow";

		// Token: 0x0400082E RID: 2094
		internal const string WPF_Hosting = "Software\\Microsoft\\.NETFramework\\Windows Presentation Foundation\\Hosting";

		// Token: 0x0400082F RID: 2095
		internal const string value_DisableXbapErrorPage = "DisableXbapErrorPage";

		// Token: 0x04000830 RID: 2096
		internal const string value_UnblockWebBrowserControl = "UnblockWebBrowserControl";

		// Token: 0x04000831 RID: 2097
		internal const string HKCU_XpsViewer = "HKEY_CURRENT_USER\\Software\\Microsoft\\XPSViewer";

		// Token: 0x04000832 RID: 2098
		internal const string value_IsolatedStorageUserQuota = "IsolatedStorageUserQuota";

		// Token: 0x04000833 RID: 2099
		internal const string HKLM_XpsViewerLocalServer32 = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Classes\\CLSID\\{7DDA204B-2097-47C9-8323-C40BB840AE44}\\LocalServer32";

		// Token: 0x04000834 RID: 2100
		internal const string HKLM_IetfLanguage = "HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Control\\Nls\\IetfLanguage";

		// Token: 0x04000835 RID: 2101
		internal const string FRAMEWORK_RegKey = "Software\\Microsoft\\Net Framework Setup\\NDP\\v4\\Client\\";

		// Token: 0x04000836 RID: 2102
		internal const string FRAMEWORK_RegKey_FullPath = "HKEY_LOCAL_MACHINE\\Software\\Microsoft\\Net Framework Setup\\NDP\\v4\\Client\\";

		// Token: 0x04000837 RID: 2103
		internal const string FRAMEWORK_InstallPath_RegValue = "InstallPath";
	}
}

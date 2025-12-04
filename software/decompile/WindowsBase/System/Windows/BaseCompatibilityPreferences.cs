using System;
using System.Collections.Specialized;
using System.Configuration;
using Microsoft.Win32;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x0200013E RID: 318
	public static class BaseCompatibilityPreferences
	{
		// Token: 0x06000B18 RID: 2840 RVA: 0x0004A874 File Offset: 0x00048E74
		static BaseCompatibilityPreferences()
		{
			NameValueCollection nameValueCollection = null;
			try
			{
				nameValueCollection = ConfigurationManager.AppSettings;
			}
			catch (ConfigurationErrorsException)
			{
			}
			if (nameValueCollection != null)
			{
				BaseCompatibilityPreferences.SetHandleDispatcherRequestProcessingFailureFromAppSettings(nameValueCollection);
			}
			BaseCompatibilityPreferences.SetMatchPackageSignatureMethodToPackagePartDigestMethod(nameValueCollection);
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x0004A8D0 File Offset: 0x00048ED0
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x0004A8D8 File Offset: 0x00048ED8
		public static bool ReuseDispatcherSynchronizationContextInstance
		{
			get
			{
				return BaseCompatibilityPreferences._reuseDispatcherSynchronizationContextInstance;
			}
			set
			{
				object lockObject = BaseCompatibilityPreferences._lockObject;
				lock (lockObject)
				{
					if (BaseCompatibilityPreferences._isSealed)
					{
						throw new InvalidOperationException(SR.Get("CompatibilityPreferencesSealed", new object[]
						{
							"ReuseDispatcherSynchronizationContextInstance",
							"BaseCompatibilityPreferences"
						}));
					}
					BaseCompatibilityPreferences._reuseDispatcherSynchronizationContextInstance = value;
				}
			}
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x0004A944 File Offset: 0x00048F44
		internal static bool GetReuseDispatcherSynchronizationContextInstance()
		{
			BaseCompatibilityPreferences.Seal();
			return BaseCompatibilityPreferences.ReuseDispatcherSynchronizationContextInstance;
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000B1C RID: 2844 RVA: 0x0004A950 File Offset: 0x00048F50
		// (set) Token: 0x06000B1D RID: 2845 RVA: 0x0004A958 File Offset: 0x00048F58
		public static bool FlowDispatcherSynchronizationContextPriority
		{
			get
			{
				return BaseCompatibilityPreferences._flowDispatcherSynchronizationContextPriority;
			}
			set
			{
				object lockObject = BaseCompatibilityPreferences._lockObject;
				lock (lockObject)
				{
					if (BaseCompatibilityPreferences._isSealed)
					{
						throw new InvalidOperationException(SR.Get("CompatibilityPreferencesSealed", new object[]
						{
							"FlowDispatcherSynchronizationContextPriority",
							"BaseCompatibilityPreferences"
						}));
					}
					BaseCompatibilityPreferences._flowDispatcherSynchronizationContextPriority = value;
				}
			}
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x0004A9C4 File Offset: 0x00048FC4
		internal static bool GetFlowDispatcherSynchronizationContextPriority()
		{
			BaseCompatibilityPreferences.Seal();
			return BaseCompatibilityPreferences.FlowDispatcherSynchronizationContextPriority;
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x0004A9D0 File Offset: 0x00048FD0
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x0004A9D8 File Offset: 0x00048FD8
		public static bool InlineDispatcherSynchronizationContextSend
		{
			get
			{
				return BaseCompatibilityPreferences._inlineDispatcherSynchronizationContextSend;
			}
			set
			{
				object lockObject = BaseCompatibilityPreferences._lockObject;
				lock (lockObject)
				{
					if (BaseCompatibilityPreferences._isSealed)
					{
						throw new InvalidOperationException(SR.Get("CompatibilityPreferencesSealed", new object[]
						{
							"InlineDispatcherSynchronizationContextSend",
							"BaseCompatibilityPreferences"
						}));
					}
					BaseCompatibilityPreferences._inlineDispatcherSynchronizationContextSend = value;
				}
			}
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x0004AA44 File Offset: 0x00049044
		internal static bool GetInlineDispatcherSynchronizationContextSend()
		{
			BaseCompatibilityPreferences.Seal();
			return BaseCompatibilityPreferences.InlineDispatcherSynchronizationContextSend;
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x0004AA50 File Offset: 0x00049050
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x0004AA57 File Offset: 0x00049057
		internal static bool MatchPackageSignatureMethodToPackagePartDigestMethod
		{
			get
			{
				return BaseCompatibilityPreferences._matchPackageSignatureMethodToPackagePartDigestMethod;
			}
			set
			{
				BaseCompatibilityPreferences._matchPackageSignatureMethodToPackagePartDigestMethod = value;
			}
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x0004AA5F File Offset: 0x0004905F
		private static void SetMatchPackageSignatureMethodToPackagePartDigestMethod(NameValueCollection appSettings)
		{
			if (appSettings == null || !BaseCompatibilityPreferences.SetMatchPackageSignatureMethodToPackagePartDigestMethodFromAppSettings(appSettings))
			{
				BaseCompatibilityPreferences.SetMatchPackageSignatureMethodToPackagePartDigestMethodFromRegistry();
			}
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x0004AA74 File Offset: 0x00049074
		private static bool SetMatchPackageSignatureMethodToPackagePartDigestMethodFromAppSettings(NameValueCollection appSettings)
		{
			bool matchPackageSignatureMethodToPackagePartDigestMethod;
			if (bool.TryParse(appSettings["MatchPackageSignatureMethodToPackagePartDigestMethod"], out matchPackageSignatureMethodToPackagePartDigestMethod))
			{
				BaseCompatibilityPreferences.MatchPackageSignatureMethodToPackagePartDigestMethod = matchPackageSignatureMethodToPackagePartDigestMethod;
				return true;
			}
			return false;
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0004AAA0 File Offset: 0x000490A0
		private static void SetMatchPackageSignatureMethodToPackagePartDigestMethodFromRegistry()
		{
			try
			{
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Avalon.Packaging\\", RegistryKeyPermissionCheck.ReadSubTree))
				{
					if (registryKey != null && registryKey.GetValueKind("MatchPackageSignatureMethodToPackagePartDigestMethod") == RegistryValueKind.DWord)
					{
						object value = registryKey.GetValue("MatchPackageSignatureMethodToPackagePartDigestMethod");
						if (value != null)
						{
							BaseCompatibilityPreferences.MatchPackageSignatureMethodToPackagePartDigestMethod = ((int)value == 1);
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x0004AB1C File Offset: 0x0004911C
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x0004AB23 File Offset: 0x00049123
		public static BaseCompatibilityPreferences.HandleDispatcherRequestProcessingFailureOptions HandleDispatcherRequestProcessingFailure
		{
			get
			{
				return BaseCompatibilityPreferences._handleDispatcherRequestProcessingFailure;
			}
			set
			{
				BaseCompatibilityPreferences._handleDispatcherRequestProcessingFailure = value;
			}
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0004AB2C File Offset: 0x0004912C
		private static void SetHandleDispatcherRequestProcessingFailureFromAppSettings(NameValueCollection appSettings)
		{
			BaseCompatibilityPreferences.HandleDispatcherRequestProcessingFailureOptions handleDispatcherRequestProcessingFailure;
			if (Enum.TryParse<BaseCompatibilityPreferences.HandleDispatcherRequestProcessingFailureOptions>(appSettings["HandleDispatcherRequestProcessingFailure"], true, out handleDispatcherRequestProcessingFailure))
			{
				BaseCompatibilityPreferences.HandleDispatcherRequestProcessingFailure = handleDispatcherRequestProcessingFailure;
			}
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0004AB54 File Offset: 0x00049154
		private static void Seal()
		{
			if (!BaseCompatibilityPreferences._isSealed)
			{
				object lockObject = BaseCompatibilityPreferences._lockObject;
				lock (lockObject)
				{
					BaseCompatibilityPreferences._isSealed = true;
				}
			}
		}

		// Token: 0x04001171 RID: 4465
		private static bool _reuseDispatcherSynchronizationContextInstance = false;

		// Token: 0x04001172 RID: 4466
		private static bool _flowDispatcherSynchronizationContextPriority = true;

		// Token: 0x04001173 RID: 4467
		private static bool _inlineDispatcherSynchronizationContextSend = true;

		// Token: 0x04001174 RID: 4468
		private static bool _matchPackageSignatureMethodToPackagePartDigestMethod = true;

		// Token: 0x04001175 RID: 4469
		private const string WpfPackagingKey = "HKEY_CURRENT_USER\\Software\\Microsoft\\Avalon.Packaging\\";

		// Token: 0x04001176 RID: 4470
		private const string WpfPackagingSubKeyPath = "Software\\Microsoft\\Avalon.Packaging\\";

		// Token: 0x04001177 RID: 4471
		private const string MatchPackageSignatureMethodToPackagePartDigestMethodValue = "MatchPackageSignatureMethodToPackagePartDigestMethod";

		// Token: 0x04001178 RID: 4472
		private static BaseCompatibilityPreferences.HandleDispatcherRequestProcessingFailureOptions _handleDispatcherRequestProcessingFailure;

		// Token: 0x04001179 RID: 4473
		private static bool _isSealed;

		// Token: 0x0400117A RID: 4474
		private static object _lockObject = new object();

		// Token: 0x02000311 RID: 785
		public enum HandleDispatcherRequestProcessingFailureOptions
		{
			// Token: 0x04001A01 RID: 6657
			Continue,
			// Token: 0x04001A02 RID: 6658
			Throw,
			// Token: 0x04001A03 RID: 6659
			Reset
		}
	}
}

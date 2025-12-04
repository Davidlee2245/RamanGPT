using System;
using System.Reflection;
using System.Windows;

namespace System
{
	// Token: 0x020000FF RID: 255
	internal static class AppContextDefaultValues
	{
		// Token: 0x06000863 RID: 2147 RVA: 0x00041BB0 File Offset: 0x000401B0
		public static void PopulateDefaultValues()
		{
			string platformIdentifier;
			string profile;
			int version;
			AppContextDefaultValues.ParseTargetFrameworkName(out platformIdentifier, out profile, out version);
			AppContextDefaultValues.PopulateDefaultValuesPartial(platformIdentifier, profile, version);
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00041BD0 File Offset: 0x000401D0
		private static void ParseTargetFrameworkName(out string identifier, out string profile, out int version)
		{
			string text = AppContextDefaultValues.GetTargetFrameworkMoniker();
			if (text == null)
			{
				text = ".NETCoreApp,Version=v3.0";
			}
			if (!AppContextDefaultValues.TryParseFrameworkName(text, out identifier, out version, out profile))
			{
				identifier = string.Empty;
			}
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00041C00 File Offset: 0x00040200
		private static string GetTargetFrameworkMoniker()
		{
			string result;
			try
			{
				PropertyInfo property = typeof(AppDomain).GetProperty("SetupInformation");
				object obj = (property != null) ? property.GetValue(AppDomain.CurrentDomain) : null;
				Type type = Type.GetType("System.AppDomainSetup");
				PropertyInfo propertyInfo = (type != null) ? type.GetProperty("TargetFrameworkName") : null;
				result = ((obj != null) ? (((propertyInfo != null) ? propertyInfo.GetValue(obj) : null) as string) : null);
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00041C80 File Offset: 0x00040280
		private static bool TryParseFrameworkName(string frameworkName, out string identifier, out int version, out string profile)
		{
			string empty;
			profile = (empty = string.Empty);
			identifier = empty;
			version = 0;
			if (frameworkName == null || frameworkName.Length == 0)
			{
				return false;
			}
			string[] array = frameworkName.Split(',', StringSplitOptions.None);
			version = 0;
			if (array.Length < 2 || array.Length > 3)
			{
				return false;
			}
			identifier = array[0].Trim();
			if (identifier.Length == 0)
			{
				return false;
			}
			bool result = false;
			profile = null;
			for (int i = 1; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('=', StringSplitOptions.None);
				if (array2.Length != 2)
				{
					return false;
				}
				string text = array2[0].Trim();
				string text2 = array2[1].Trim();
				if (text.Equals("Version", StringComparison.OrdinalIgnoreCase))
				{
					result = true;
					if (text2.Length > 0 && (text2[0] == 'v' || text2[0] == 'V'))
					{
						text2 = text2.Substring(1);
					}
					Version version2 = new Version(text2);
					version = version2.Major * 10000;
					if (version2.Minor > 0)
					{
						version += version2.Minor * 100;
					}
					if (version2.Build > 0)
					{
						version += version2.Build;
					}
				}
				else
				{
					if (!text.Equals("Profile", StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					if (!string.IsNullOrEmpty(text2))
					{
						profile = text2;
					}
				}
			}
			return result;
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00041DCC File Offset: 0x000403CC
		private static void PopulateDefaultValuesPartial(string platformIdentifier, string profile, int version)
		{
			if (!(platformIdentifier == ".NETFramework"))
			{
				if (platformIdentifier == ".NETCoreApp")
				{
					AppContextDefaultValues.InitializeNetFxSwitchDefaultsForNetCoreRuntime();
				}
			}
			else
			{
				if (version <= 40502)
				{
					LocalAppContext.DefineSwitchDefault("Switch.MS.Internal.DoNotUseCulturePreservingDispatcherOperations", true);
				}
				if (version <= 40700)
				{
					LocalAppContext.DefineSwitchDefault("Switch.MS.Internal.UseSha1AsDefaultHashAlgorithmForDigitalSignatures", true);
				}
			}
			AccessibilitySwitches.SetSwitchDefaults(platformIdentifier, version);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00041E29 File Offset: 0x00040429
		private static void InitializeNetFxSwitchDefaultsForNetCoreRuntime()
		{
			LocalAppContext.DefineSwitchDefault("Switch.MS.Internal.DoNotUseCulturePreservingDispatcherOperations", false);
			LocalAppContext.DefineSwitchDefault("Switch.MS.Internal.UseSha1AsDefaultHashAlgorithmForDigitalSignatures", false);
			LocalAppContext.DefineSwitchDefault("Switch.MS.Internal.DoNotInvokeInWeakEventTableShutdownListener", false);
			LocalAppContext.DefineSwitchDefault("Switch.MS.Internal.EnableCleanupSchedulingImprovements", false);
			LocalAppContext.DefineSwitchDefault("Switch.MS.Internal.EnableWeakEventMemoryImprovements", false);
		}
	}
}

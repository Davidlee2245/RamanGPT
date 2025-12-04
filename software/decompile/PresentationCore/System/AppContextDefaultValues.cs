using System;
using System.Reflection;

namespace System
{
	// Token: 0x02000396 RID: 918
	internal static class AppContextDefaultValues
	{
		// Token: 0x0600260B RID: 9739 RVA: 0x00109A48 File Offset: 0x00108048
		public static void PopulateDefaultValues()
		{
			string platformIdentifier;
			string profile;
			int version;
			AppContextDefaultValues.ParseTargetFrameworkName(out platformIdentifier, out profile, out version);
			AppContextDefaultValues.PopulateDefaultValuesPartial(platformIdentifier, profile, version);
		}

		// Token: 0x0600260C RID: 9740 RVA: 0x00109A68 File Offset: 0x00108068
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

		// Token: 0x0600260D RID: 9741 RVA: 0x00109A98 File Offset: 0x00108098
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

		// Token: 0x0600260E RID: 9742 RVA: 0x00109B18 File Offset: 0x00108118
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

		// Token: 0x0600260F RID: 9743 RVA: 0x00109C64 File Offset: 0x00108264
		private static void PopulateDefaultValuesPartial(string platformIdentifier, string profile, int version)
		{
			if (!(platformIdentifier == ".NETFramework"))
			{
				if (!(platformIdentifier == ".NETCoreApp"))
				{
					return;
				}
				AppContextDefaultValues.InitializeNetFxSwitchDefaultsForNetCoreRuntime();
			}
			else
			{
				if (version <= 40601)
				{
					LocalAppContext.DefineSwitchDefault("Switch.System.Windows.DoNotScaleForDpiChanges", true);
				}
				if (version <= 40602)
				{
					LocalAppContext.DefineSwitchDefault("Switch.System.Windows.Media.ImageSourceConverter.OverrideExceptionWithNullReferenceException", true);
				}
				if (version <= 40702)
				{
					LocalAppContext.DefineSwitchDefault("Switch.System.Windows.DoNotUsePresentationDpiCapabilityTier2OrGreater", true);
					return;
				}
			}
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x00109CCC File Offset: 0x001082CC
		private static void InitializeNetFxSwitchDefaultsForNetCoreRuntime()
		{
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.DoNotScaleForDpiChanges", false);
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.Media.ImageSourceConverter.OverrideExceptionWithNullReferenceException", false);
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.DoNotUsePresentationDpiCapabilityTier2OrGreater", false);
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.Input.Stylus.DisableStylusAndTouchSupport", false);
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.Input.Stylus.EnablePointerSupport", false);
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.Diagnostics.DisableDiagnostics", false);
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.Diagnostics.AllowChangesDuringVisualTreeChanged", false);
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.Input.Stylus.DisableImplicitTouchKeyboardInvocation", false);
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.Media.ShouldRenderEvenWhenNoDisplayDevicesAreAvailable", false);
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.Media.ShouldNotRenderInNonInteractiveWindowStation", false);
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.DoNotUsePresentationDpiCapabilityTier3OrGreater", false);
			LocalAppContext.DefineSwitchDefault("Switch.System.Windows.AllowExternalProcessToBlockAccessToTemporaryFiles", false);
		}
	}
}

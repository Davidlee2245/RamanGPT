using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Threading;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x0200013A RID: 314
	internal static class AccessibilitySwitches
	{
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0004A3B9 File Offset: 0x000489B9
		public static bool UseNetFx47CompatibleAccessibilityFeatures
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.UseLegacyAccessibilityFeatures", ref AccessibilitySwitches._useLegacyAccessibilityFeatures);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x0004A3CA File Offset: 0x000489CA
		public static bool UseNetFx471CompatibleAccessibilityFeatures
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.UseLegacyAccessibilityFeatures.2", ref AccessibilitySwitches._useLegacyAccessibilityFeatures2);
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x0004A3DB File Offset: 0x000489DB
		public static bool UseNetFx472CompatibleAccessibilityFeatures
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.UseLegacyAccessibilityFeatures.3", ref AccessibilitySwitches._useLegacyAccessibilityFeatures3);
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x0004A3EC File Offset: 0x000489EC
		public static bool UseLegacyToolTipDisplay
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.UseLegacyToolTipDisplay", ref AccessibilitySwitches._UseLegacyToolTipDisplay);
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x0004A3FD File Offset: 0x000489FD
		public static bool ItemsControlDoesNotSupportAutomation
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.Controls.ItemsControlDoesNotSupportAutomation", ref AccessibilitySwitches._ItemsControlDoesNotSupportAutomation);
			}
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0004A410 File Offset: 0x00048A10
		internal static void SetSwitchDefaults(string platformIdentifier, int targetFrameworkVersion)
		{
			if (!(platformIdentifier == ".NETFramework"))
			{
				if (!(platformIdentifier == ".NETCoreApp"))
				{
					return;
				}
				LocalAppContext.DefineSwitchDefault("Switch.UseLegacyAccessibilityFeatures", false);
				LocalAppContext.DefineSwitchDefault("Switch.UseLegacyAccessibilityFeatures.2", false);
				LocalAppContext.DefineSwitchDefault("Switch.UseLegacyAccessibilityFeatures.3", false);
				LocalAppContext.DefineSwitchDefault("Switch.UseLegacyToolTipDisplay", false);
				LocalAppContext.DefineSwitchDefault("Switch.System.Windows.Controls.ItemsControlDoesNotSupportAutomation", false);
			}
			else if (Interlocked.CompareExchange(ref AccessibilitySwitches.s_DefaultsSet, 1, 0) == 0)
			{
				if (targetFrameworkVersion <= 40700)
				{
					LocalAppContext.DefineSwitchDefault("Switch.UseLegacyAccessibilityFeatures", true);
				}
				if (targetFrameworkVersion <= 40701)
				{
					LocalAppContext.DefineSwitchDefault("Switch.UseLegacyAccessibilityFeatures.2", true);
				}
				if (targetFrameworkVersion <= 40702)
				{
					LocalAppContext.DefineSwitchDefault("Switch.UseLegacyAccessibilityFeatures.3", true);
					LocalAppContext.DefineSwitchDefault("Switch.UseLegacyToolTipDisplay", true);
					LocalAppContext.DefineSwitchDefault("Switch.System.Windows.Controls.ItemsControlDoesNotSupportAutomation", true);
					return;
				}
			}
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0004A4D0 File Offset: 0x00048AD0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void VerifySwitches(Dispatcher dispatcher)
		{
			if (Interlocked.CompareExchange(ref AccessibilitySwitches.s_SwitchesVerified, 1, 0) == 0)
			{
				IEnumerable<bool> enumerable = from x in (from x in typeof(AccessibilitySwitches).GetProperties(BindingFlags.Static | BindingFlags.Public)
				where x.Name.EndsWith("CompatibleAccessibilityFeatures")
				select x).OrderBy((PropertyInfo x) => x.Name.Remove(x.Name.IndexOf("CompatibleAccessibilityFeatures", 0)), StringComparer.OrdinalIgnoreCase)
				select (bool)x.GetValue(null);
				bool? flag = null;
				bool flag2 = false;
				foreach (bool flag3 in enumerable)
				{
					bool flag6;
					if (!flag3)
					{
						bool? flag4 = flag;
						bool flag5 = true;
						flag6 = (flag4.GetValueOrDefault() == flag5 & flag4 != null);
					}
					else
					{
						flag6 = false;
					}
					if (flag2 = flag6)
					{
						break;
					}
					flag = new bool?(flag3);
				}
				if (flag2)
				{
					AccessibilitySwitches.DispatchOnError(dispatcher, SR.Get("CombinationOfAccessibilitySwitchesNotSupported"));
				}
				AccessibilitySwitches.VerifyDependencies(dispatcher);
			}
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0004A5F4 File Offset: 0x00048BF4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static void VerifyDependencies(Dispatcher dispatcher)
		{
			if (!AccessibilitySwitches.UseLegacyToolTipDisplay && AccessibilitySwitches.UseNetFx472CompatibleAccessibilityFeatures)
			{
				AccessibilitySwitches.DispatchOnError(dispatcher, string.Format(SR.Get("AccessibilitySwitchDependencyNotSatisfied"), "Switch.UseLegacyToolTipDisplay", "Switch.UseLegacyAccessibilityFeatures.3", 3));
			}
			if (!AccessibilitySwitches.ItemsControlDoesNotSupportAutomation && AccessibilitySwitches.UseNetFx472CompatibleAccessibilityFeatures)
			{
				AccessibilitySwitches.DispatchOnError(dispatcher, string.Format(SR.Get("AccessibilitySwitchDependencyNotSatisfied"), "Switch.System.Windows.Controls.ItemsControlDoesNotSupportAutomation", "Switch.UseLegacyAccessibilityFeatures.3", 3));
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0004A668 File Offset: 0x00048C68
		private static void DispatchOnError(Dispatcher dispatcher, string message)
		{
			dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(delegate()
			{
				AccessibilitySwitches.WriteEventAndThrow(message);
			}));
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0004A698 File Offset: 0x00048C98
		private static void WriteEventAndThrow(string message)
		{
			NotSupportedException ex = new NotSupportedException(message);
			if (EventLog.SourceExists(".NET Runtime"))
			{
				EventLog.WriteEntry(".NET Runtime", Process.GetCurrentProcess().ProcessName + Environment.NewLine + ex.ToString(), EventLogEntryType.Error, 1023);
			}
			throw ex;
		}

		// Token: 0x0400115F RID: 4447
		private const int EventId = 1023;

		// Token: 0x04001160 RID: 4448
		private const string EventSource = ".NET Runtime";

		// Token: 0x04001161 RID: 4449
		private static int s_DefaultsSet;

		// Token: 0x04001162 RID: 4450
		private static int s_SwitchesVerified;

		// Token: 0x04001163 RID: 4451
		internal const string UseLegacyAccessibilityFeaturesSwitchName = "Switch.UseLegacyAccessibilityFeatures";

		// Token: 0x04001164 RID: 4452
		private static int _useLegacyAccessibilityFeatures;

		// Token: 0x04001165 RID: 4453
		internal const string UseLegacyAccessibilityFeatures2SwitchName = "Switch.UseLegacyAccessibilityFeatures.2";

		// Token: 0x04001166 RID: 4454
		private static int _useLegacyAccessibilityFeatures2;

		// Token: 0x04001167 RID: 4455
		internal const string UseLegacyAccessibilityFeatures3SwitchName = "Switch.UseLegacyAccessibilityFeatures.3";

		// Token: 0x04001168 RID: 4456
		private static int _useLegacyAccessibilityFeatures3;

		// Token: 0x04001169 RID: 4457
		internal const string UseLegacyToolTipDisplaySwitchName = "Switch.UseLegacyToolTipDisplay";

		// Token: 0x0400116A RID: 4458
		private static int _UseLegacyToolTipDisplay;

		// Token: 0x0400116B RID: 4459
		internal const string ItemsControlDoesNotSupportAutomationSwitchName = "Switch.System.Windows.Controls.ItemsControlDoesNotSupportAutomation";

		// Token: 0x0400116C RID: 4460
		private static int _ItemsControlDoesNotSupportAutomation;
	}
}

using System;
using System.Diagnostics;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Microsoft.Win32;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Diagnostics
{
	// Token: 0x02000570 RID: 1392
	public static class VisualDiagnostics
	{
		// Token: 0x14000197 RID: 407
		// (add) Token: 0x06003825 RID: 14373 RVA: 0x00149AB0 File Offset: 0x001480B0
		// (remove) Token: 0x06003826 RID: 14374 RVA: 0x00149AE4 File Offset: 0x001480E4
		private static event EventHandler<VisualTreeChangeEventArgs> s_visualTreeChanged;

		// Token: 0x14000198 RID: 408
		// (add) Token: 0x06003828 RID: 14376 RVA: 0x00149B26 File Offset: 0x00148126
		// (remove) Token: 0x06003829 RID: 14377 RVA: 0x00149B3B File Offset: 0x0014813B
		public static event EventHandler<VisualTreeChangeEventArgs> VisualTreeChanged
		{
			add
			{
				if (VisualDiagnostics.EnableHelper.IsVisualTreeChangeEnabled)
				{
					VisualDiagnostics.s_visualTreeChanged += value;
					VisualDiagnostics.s_HasVisualTreeChangedListeners = true;
				}
			}
			remove
			{
				VisualDiagnostics.s_visualTreeChanged -= value;
			}
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x00149B43 File Offset: 0x00148143
		public static void EnableVisualTreeChanged()
		{
			VisualDiagnostics.EnableHelper.EnableVisualTreeChanged();
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x00149B4A File Offset: 0x0014814A
		public static void DisableVisualTreeChanged()
		{
			VisualDiagnostics.EnableHelper.DisableVisualTreeChanged();
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x00149B51 File Offset: 0x00148151
		public static XamlSourceInfo GetXamlSourceInfo(object obj)
		{
			return XamlSourceInfoHelper.GetXamlSourceInfo(obj);
		}

		// Token: 0x0600382D RID: 14381 RVA: 0x00149B5C File Offset: 0x0014815C
		internal static void OnVisualChildChanged(DependencyObject parent, DependencyObject child, bool isAdded)
		{
			EventHandler<VisualTreeChangeEventArgs> eventHandler = VisualDiagnostics.s_visualTreeChanged;
			if (eventHandler != null && VisualDiagnostics.EnableHelper.IsVisualTreeChangeEnabled)
			{
				int num;
				VisualTreeChangeType visualTreeChangeType;
				if (isAdded)
				{
					num = VisualDiagnostics.GetChildIndex(parent, child);
					visualTreeChangeType = VisualTreeChangeType.Add;
				}
				else
				{
					num = -1;
					visualTreeChangeType = VisualTreeChangeType.Remove;
				}
				VisualDiagnostics.RaiseVisualTreeChangedEvent(eventHandler, new VisualTreeChangeEventArgs(parent, child, num, visualTreeChangeType), visualTreeChangeType == VisualTreeChangeType.Add && num == 0 && VisualTreeHelper.GetParent(parent) == null);
			}
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x00149BB0 File Offset: 0x001481B0
		private static void RaiseVisualTreeChangedEvent(EventHandler<VisualTreeChangeEventArgs> visualTreeChanged, VisualTreeChangeEventArgs args, bool isPotentialOuterChange)
		{
			bool flag = VisualDiagnostics.s_IsVisualTreeChangedInProgress;
			HwndSource hwndSource = VisualDiagnostics.s_ActiveHwndSource;
			try
			{
				VisualDiagnostics.s_IsVisualTreeChangedInProgress = true;
				if (isPotentialOuterChange)
				{
					VisualDiagnostics.s_ActiveHwndSource = (PresentationSource.FromDependencyObject(args.Parent) as HwndSource);
				}
				visualTreeChanged(null, args);
			}
			finally
			{
				VisualDiagnostics.s_IsVisualTreeChangedInProgress = flag;
				VisualDiagnostics.s_ActiveHwndSource = hwndSource;
			}
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x00149C10 File Offset: 0x00148210
		private static int GetChildIndex(DependencyObject parent, DependencyObject child)
		{
			int num = -1;
			Visual visual = child as Visual;
			if (visual != null)
			{
				num = visual._parentIndex;
			}
			else
			{
				Visual3D visual3D = child as Visual3D;
				if (visual3D != null)
				{
					num = visual3D.ParentIndex;
				}
			}
			if (num < 0)
			{
				int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
				for (int i = 0; i < childrenCount; i++)
				{
					if (VisualTreeHelper.GetChild(parent, i) == child)
					{
						num = i;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06003830 RID: 14384 RVA: 0x00149C6F File Offset: 0x0014826F
		internal static bool IsEnabled
		{
			get
			{
				return VisualDiagnostics.s_IsEnabled;
			}
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x00149C76 File Offset: 0x00148276
		internal static void VerifyVisualTreeChange(DependencyObject d)
		{
			if (VisualDiagnostics.s_HasVisualTreeChangedListeners)
			{
				VisualDiagnostics.VerifyVisualTreeChangeCore(d);
			}
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x00149C85 File Offset: 0x00148285
		private static void VerifyVisualTreeChangeCore(DependencyObject d)
		{
			if (VisualDiagnostics.s_IsVisualTreeChangedInProgress && !VisualDiagnostics.EnableHelper.AllowChangesDuringVisualTreeChanged(d))
			{
				throw new InvalidOperationException(SR.Get("ReentrantVisualTreeChangeError", new object[]
				{
					"VisualTreeChanged"
				}));
			}
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x00149CB4 File Offset: 0x001482B4
		internal static bool IsEnvironmentVariableSet(string value, string environmentVariable)
		{
			if (value != null)
			{
				return VisualDiagnostics.IsEnvironmentValueSet(value);
			}
			value = Environment.GetEnvironmentVariable(environmentVariable);
			return VisualDiagnostics.IsEnvironmentValueSet(value);
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x00149CD0 File Offset: 0x001482D0
		internal static bool IsEnvironmentValueSet(string value)
		{
			value = (value ?? string.Empty).Trim().ToLowerInvariant();
			return !(value == string.Empty) && !(value == "0") && !(value == "false");
		}

		// Token: 0x04002449 RID: 9289
		private static bool s_isDebuggerCheckDisabledForTestPurposes;

		// Token: 0x0400244A RID: 9290
		private static readonly bool s_IsEnabled = !CoreAppContextSwitches.DisableDiagnostics;

		// Token: 0x0400244C RID: 9292
		private static bool s_HasVisualTreeChangedListeners;

		// Token: 0x0400244D RID: 9293
		[ThreadStatic]
		private static bool s_IsVisualTreeChangedInProgress;

		// Token: 0x0400244E RID: 9294
		[ThreadStatic]
		private static HwndSource s_ActiveHwndSource;

		// Token: 0x02000571 RID: 1393
		private static class EnableHelper
		{
			// Token: 0x06003835 RID: 14389 RVA: 0x00149D1D File Offset: 0x0014831D
			static EnableHelper()
			{
				if (VisualDiagnostics.IsEnabled)
				{
					VisualDiagnostics.EnableHelper.s_IsDevMode = VisualDiagnostics.EnableHelper.GetDevModeFromRegistry();
					VisualDiagnostics.EnableHelper.s_IsEnableVisualTreeChangedAllowed = VisualDiagnostics.EnableHelper.PrecomputeIsEnableVisualTreeChangedAllowed();
				}
			}

			// Token: 0x06003836 RID: 14390 RVA: 0x00149D3A File Offset: 0x0014833A
			internal static void EnableVisualTreeChanged()
			{
				if (!VisualDiagnostics.EnableHelper.IsEnableVisualTreeChangedAllowed)
				{
					throw new InvalidOperationException(SR.Get("MethodCallNotAllowed", new object[]
					{
						"EnableVisualTreeChanged"
					}));
				}
				VisualDiagnostics.EnableHelper.s_IsVisualTreeChangedEnabled = true;
			}

			// Token: 0x06003837 RID: 14391 RVA: 0x00149D67 File Offset: 0x00148367
			internal static void DisableVisualTreeChanged()
			{
				VisualDiagnostics.EnableHelper.s_IsVisualTreeChangedEnabled = false;
			}

			// Token: 0x17000B9E RID: 2974
			// (get) Token: 0x06003838 RID: 14392 RVA: 0x00149D6F File Offset: 0x0014836F
			internal static bool IsVisualTreeChangeEnabled
			{
				get
				{
					return VisualDiagnostics.IsEnabled && (VisualDiagnostics.EnableHelper.s_IsVisualTreeChangedEnabled || Debugger.IsAttached || VisualDiagnostics.s_isDebuggerCheckDisabledForTestPurposes);
				}
			}

			// Token: 0x06003839 RID: 14393 RVA: 0x00149D90 File Offset: 0x00148390
			internal static bool AllowChangesDuringVisualTreeChanged(DependencyObject d)
			{
				bool? flag;
				bool flag2;
				if (VisualDiagnostics.EnableHelper.s_AllowChangesDuringVisualTreeChanged != null)
				{
					flag = VisualDiagnostics.EnableHelper.s_AllowChangesDuringVisualTreeChanged;
					flag2 = true;
					return (flag.GetValueOrDefault() == flag2 & flag != null) || VisualDiagnostics.EnableHelper.IsChangePermitted(d);
				}
				if (VisualDiagnostics.EnableHelper.IsChangePermitted(d))
				{
					return true;
				}
				VisualDiagnostics.EnableHelper.s_AllowChangesDuringVisualTreeChanged = new bool?(CoreAppContextSwitches.AllowChangesDuringVisualTreeChanged);
				flag = VisualDiagnostics.EnableHelper.s_AllowChangesDuringVisualTreeChanged;
				flag2 = true;
				bool flag3 = flag.GetValueOrDefault() == flag2 & flag != null;
				flag = VisualDiagnostics.EnableHelper.s_AllowChangesDuringVisualTreeChanged;
				flag2 = true;
				return flag.GetValueOrDefault() == flag2 & flag != null;
			}

			// Token: 0x0600383A RID: 14394 RVA: 0x00149E1C File Offset: 0x0014841C
			private static bool IsChangePermitted(DependencyObject d)
			{
				return VisualDiagnostics.s_ActiveHwndSource != null && d != null && VisualDiagnostics.s_ActiveHwndSource != PresentationSource.FromDependencyObject(d);
			}

			// Token: 0x0600383B RID: 14395 RVA: 0x00149E3C File Offset: 0x0014843C
			private static bool? PrecomputeIsEnableVisualTreeChangedAllowed()
			{
				if (!VisualDiagnostics.IsEnabled)
				{
					return new bool?(false);
				}
				if (VisualDiagnostics.EnableHelper.IsDevMode)
				{
					return new bool?(true);
				}
				if (VisualDiagnostics.IsEnvironmentVariableSet(null, "ENABLE_XAML_DIAGNOSTICS_VISUAL_TREE_NOTIFICATIONS"))
				{
					return new bool?(true);
				}
				return null;
			}

			// Token: 0x0600383C RID: 14396 RVA: 0x00149E84 File Offset: 0x00148484
			private static bool GetDevModeFromRegistry()
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\AppModelUnlock");
				if (registryKey != null)
				{
					using (registryKey)
					{
						object value = registryKey.GetValue("AllowDevelopmentWithoutDevLicense");
						if (value is int)
						{
							return (int)value != 0;
						}
					}
					return false;
				}
				return false;
			}

			// Token: 0x17000B9F RID: 2975
			// (get) Token: 0x0600383D RID: 14397 RVA: 0x00149EE8 File Offset: 0x001484E8
			private static bool IsDevMode
			{
				get
				{
					return VisualDiagnostics.EnableHelper.s_IsDevMode;
				}
			}

			// Token: 0x17000BA0 RID: 2976
			// (get) Token: 0x0600383E RID: 14398 RVA: 0x00149EF0 File Offset: 0x001484F0
			private static bool IsEnableVisualTreeChangedAllowed
			{
				get
				{
					bool? flag = VisualDiagnostics.EnableHelper.s_IsEnableVisualTreeChangedAllowed;
					if (flag == null)
					{
						return Debugger.IsAttached;
					}
					return flag.GetValueOrDefault();
				}
			}

			// Token: 0x0400244F RID: 9295
			private static readonly bool s_IsDevMode;

			// Token: 0x04002450 RID: 9296
			private static readonly bool? s_IsEnableVisualTreeChangedAllowed;

			// Token: 0x04002451 RID: 9297
			private static bool s_IsVisualTreeChangedEnabled;

			// Token: 0x04002452 RID: 9298
			private static bool? s_AllowChangesDuringVisualTreeChanged;

			// Token: 0x04002453 RID: 9299
			private const string c_enableVisualTreeNotificationsEnvironmentVariable = "ENABLE_XAML_DIAGNOSTICS_VISUAL_TREE_NOTIFICATIONS";

			// Token: 0x04002454 RID: 9300
			private const string c_devmodeRegKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\AppModelUnlock";

			// Token: 0x04002455 RID: 9301
			private const string c_devmodeRegKeyFullPath = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\AppModelUnlock";

			// Token: 0x04002456 RID: 9302
			private const string c_devmodeValueName = "AllowDevelopmentWithoutDevLicense";
		}
	}
}

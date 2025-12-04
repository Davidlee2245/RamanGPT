using System;
using System.Runtime.CompilerServices;
using System.Windows;

namespace MS.Internal
{
	// Token: 0x020000D6 RID: 214
	internal static class CoreAppContextSwitches
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x000906E5 File Offset: 0x0008ECE5
		public static bool DoNotScaleForDpiChanges
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.DoNotScaleForDpiChanges", ref CoreAppContextSwitches._doNotScaleForDpiChanges);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x000906F6 File Offset: 0x0008ECF6
		public static bool DisableStylusAndTouchSupport
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.Input.Stylus.DisableStylusAndTouchSupport", ref CoreAppContextSwitches._disableStylusAndTouchSupport);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00090707 File Offset: 0x0008ED07
		public static bool EnablePointerSupport
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.Input.Stylus.EnablePointerSupport", ref CoreAppContextSwitches._enablePointerSupport);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00090718 File Offset: 0x0008ED18
		public static bool OverrideExceptionWithNullReferenceException
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.Media.ImageSourceConverter.OverrideExceptionWithNullReferenceException", ref CoreAppContextSwitches._overrideExceptionWithNullReferenceException);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00090729 File Offset: 0x0008ED29
		public static bool DisableDiagnostics
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.Diagnostics.DisableDiagnostics", ref CoreAppContextSwitches._disableDiagnostics);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0009073A File Offset: 0x0008ED3A
		public static bool AllowChangesDuringVisualTreeChanged
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.Diagnostics.AllowChangesDuringVisualTreeChanged", ref CoreAppContextSwitches._allowChangesDuringVisualTreeChanged);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x0009074B File Offset: 0x0008ED4B
		public static bool DisableImplicitTouchKeyboardInvocation
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.Input.Stylus.DisableImplicitTouchKeyboardInvocation", ref CoreAppContextSwitches._disableImplicitTouchKeyboardInvocation);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0009075C File Offset: 0x0008ED5C
		public static bool UseNetFx47CompatibleAccessibilityFeatures
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return AccessibilitySwitches.UseNetFx47CompatibleAccessibilityFeatures;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00090763 File Offset: 0x0008ED63
		public static bool UseNetFx471CompatibleAccessibilityFeatures
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return AccessibilitySwitches.UseNetFx471CompatibleAccessibilityFeatures;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x0009076A File Offset: 0x0008ED6A
		public static bool UseNetFx472CompatibleAccessibilityFeatures
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return AccessibilitySwitches.UseNetFx472CompatibleAccessibilityFeatures;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00090771 File Offset: 0x0008ED71
		public static bool ShouldRenderEvenWhenNoDisplayDevicesAreAvailable
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.Media.ShouldRenderEvenWhenNoDisplayDevicesAreAvailable", ref CoreAppContextSwitches._shouldRenderEvenWhenNoDisplayDevicesAreAvailable);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00090782 File Offset: 0x0008ED82
		public static bool ShouldNotRenderInNonInteractiveWindowStation
		{
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.Media.ShouldNotRenderInNonInteractiveWindowStation", ref CoreAppContextSwitches._shouldNotRenderInNonInteractiveWindowStation);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00090793 File Offset: 0x0008ED93
		public static bool DoNotUsePresentationDpiCapabilityTier2OrGreater
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.DoNotUsePresentationDpiCapabilityTier2OrGreater", ref CoreAppContextSwitches._doNotUsePresentationDpiCapabilityTier2OrGreater);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x000907A4 File Offset: 0x0008EDA4
		public static bool DoNotUsePresentationDpiCapabilityTier3OrGreater
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.DoNotUsePresentationDpiCapabilityTier3OrGreater", ref CoreAppContextSwitches._doNotUsePresentationDpiCapabilityTier3OrGreater);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x000907B5 File Offset: 0x0008EDB5
		public static bool AllowExternalProcessToBlockAccessToTemporaryFiles
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return LocalAppContext.GetCachedSwitchValue("Switch.System.Windows.AllowExternalProcessToBlockAccessToTemporaryFiles", ref CoreAppContextSwitches._allowExternalProcessToBlockAccessToTemporaryFiles);
			}
		}

		// Token: 0x04000538 RID: 1336
		internal const string DoNotScaleForDpiChangesSwitchName = "Switch.System.Windows.DoNotScaleForDpiChanges";

		// Token: 0x04000539 RID: 1337
		private static int _doNotScaleForDpiChanges;

		// Token: 0x0400053A RID: 1338
		internal const string DisableStylusAndTouchSupportSwitchName = "Switch.System.Windows.Input.Stylus.DisableStylusAndTouchSupport";

		// Token: 0x0400053B RID: 1339
		private static int _disableStylusAndTouchSupport;

		// Token: 0x0400053C RID: 1340
		internal const string EnablePointerSupportSwitchName = "Switch.System.Windows.Input.Stylus.EnablePointerSupport";

		// Token: 0x0400053D RID: 1341
		private static int _enablePointerSupport;

		// Token: 0x0400053E RID: 1342
		internal const string OverrideExceptionWithNullReferenceExceptionName = "Switch.System.Windows.Media.ImageSourceConverter.OverrideExceptionWithNullReferenceException";

		// Token: 0x0400053F RID: 1343
		private static int _overrideExceptionWithNullReferenceException;

		// Token: 0x04000540 RID: 1344
		internal const string DisableDiagnosticsSwitchName = "Switch.System.Windows.Diagnostics.DisableDiagnostics";

		// Token: 0x04000541 RID: 1345
		private static int _disableDiagnostics;

		// Token: 0x04000542 RID: 1346
		internal const string AllowChangesDuringVisualTreeChangedSwitchName = "Switch.System.Windows.Diagnostics.AllowChangesDuringVisualTreeChanged";

		// Token: 0x04000543 RID: 1347
		private static int _allowChangesDuringVisualTreeChanged;

		// Token: 0x04000544 RID: 1348
		internal const string DisableImplicitTouchKeyboardInvocationSwitchName = "Switch.System.Windows.Input.Stylus.DisableImplicitTouchKeyboardInvocation";

		// Token: 0x04000545 RID: 1349
		private static int _disableImplicitTouchKeyboardInvocation;

		// Token: 0x04000546 RID: 1350
		internal const string ShouldRenderEvenWhenNoDisplayDevicesAreAvailableSwitchName = "Switch.System.Windows.Media.ShouldRenderEvenWhenNoDisplayDevicesAreAvailable";

		// Token: 0x04000547 RID: 1351
		private static int _shouldRenderEvenWhenNoDisplayDevicesAreAvailable;

		// Token: 0x04000548 RID: 1352
		internal const string ShouldNotRenderInNonInteractiveWindowStationSwitchName = "Switch.System.Windows.Media.ShouldNotRenderInNonInteractiveWindowStation";

		// Token: 0x04000549 RID: 1353
		private static int _shouldNotRenderInNonInteractiveWindowStation;

		// Token: 0x0400054A RID: 1354
		internal const string DoNotUsePresentationDpiCapabilityTier2OrGreaterSwitchName = "Switch.System.Windows.DoNotUsePresentationDpiCapabilityTier2OrGreater";

		// Token: 0x0400054B RID: 1355
		private static int _doNotUsePresentationDpiCapabilityTier2OrGreater;

		// Token: 0x0400054C RID: 1356
		internal const string DoNotUsePresentationDpiCapabilityTier3OrGreaterSwitchName = "Switch.System.Windows.DoNotUsePresentationDpiCapabilityTier3OrGreater";

		// Token: 0x0400054D RID: 1357
		private static int _doNotUsePresentationDpiCapabilityTier3OrGreater;

		// Token: 0x0400054E RID: 1358
		internal const string AllowExternalProcessToBlockAccessToTemporaryFilesSwitchName = "Switch.System.Windows.AllowExternalProcessToBlockAccessToTemporaryFiles";

		// Token: 0x0400054F RID: 1359
		private static int _allowExternalProcessToBlockAccessToTemporaryFiles;
	}
}

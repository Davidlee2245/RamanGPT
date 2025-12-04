using System;
using System.IO;
using System.Windows.Input.StylusPointer;
using System.Windows.Input.StylusWisp;
using System.Windows.Input.Tracing;
using System.Windows.Interop;
using System.Windows.Threading;
using Microsoft.Win32;
using MS.Internal;
using MS.Internal.Interop;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x020001EC RID: 492
	internal abstract class StylusLogic : DispatcherObject
	{
		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001801 RID: 6145 RVA: 0x000CAFBE File Offset: 0x000C95BE
		internal static bool IsInstantiated
		{
			get
			{
				SecurityCriticalDataClass<StylusLogic> currentStylusLogic = StylusLogic._currentStylusLogic;
				return ((currentStylusLogic != null) ? currentStylusLogic.Value : null) != null;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x000CAFD4 File Offset: 0x000C95D4
		internal static bool IsStylusAndTouchSupportEnabled
		{
			get
			{
				return !CoreAppContextSwitches.DisableStylusAndTouchSupport;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001803 RID: 6147 RVA: 0x000CAFDE File Offset: 0x000C95DE
		internal static bool IsPointerStackEnabled
		{
			get
			{
				if (StylusLogic._isPointerStackEnabled == null)
				{
					StylusLogic._isPointerStackEnabled = new bool?(StylusLogic.IsStylusAndTouchSupportEnabled && (CoreAppContextSwitches.EnablePointerSupport || StylusLogic.IsPointerEnabledInRegistry) && OSVersionHelper.IsOsWindows10RS2OrGreater);
				}
				return StylusLogic._isPointerStackEnabled.Value;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x000CB01D File Offset: 0x000C961D
		internal static StylusLogic CurrentStylusLogic
		{
			get
			{
				SecurityCriticalDataClass<StylusLogic> currentStylusLogic = StylusLogic._currentStylusLogic;
				if (((currentStylusLogic != null) ? currentStylusLogic.Value : null) == null)
				{
					StylusLogic.Initialize();
				}
				SecurityCriticalDataClass<StylusLogic> currentStylusLogic2 = StylusLogic._currentStylusLogic;
				if (currentStylusLogic2 == null)
				{
					return null;
				}
				return currentStylusLogic2.Value;
			}
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x000CB047 File Offset: 0x000C9647
		internal static T GetCurrentStylusLogicAs<T>() where T : StylusLogic
		{
			return StylusLogic.CurrentStylusLogic as T;
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x000CB058 File Offset: 0x000C9658
		private static void Initialize()
		{
			if (StylusLogic.IsStylusAndTouchSupportEnabled)
			{
				if (StylusLogic.IsPointerStackEnabled)
				{
					StylusLogic._currentStylusLogic = new SecurityCriticalDataClass<StylusLogic>(new PointerLogic(InputManager.UnsecureCurrent));
					return;
				}
				StylusLogic._currentStylusLogic = new SecurityCriticalDataClass<StylusLogic>(new WispLogic(InputManager.UnsecureCurrent));
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06001807 RID: 6151 RVA: 0x000CB094 File Offset: 0x000C9694
		private static bool IsPointerEnabledInRegistry
		{
			get
			{
				bool result = false;
				try
				{
					RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Avalon.Touch\\", RegistryKeyPermissionCheck.ReadSubTree);
					result = ((int)(((registryKey != null) ? registryKey.GetValue("EnablePointerSupport", 0) : null) ?? 0) == 1);
				}
				catch (Exception ex) when (ex is IOException)
				{
				}
				return result;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x000CB10C File Offset: 0x000C970C
		internal int StylusDoubleTapDelta
		{
			get
			{
				return this._stylusDoubleTapDelta;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001809 RID: 6153 RVA: 0x000CB114 File Offset: 0x000C9714
		internal int TouchDoubleTapDelta
		{
			get
			{
				return this._touchDoubleTapDelta;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x000CB11C File Offset: 0x000C971C
		internal int StylusDoubleTapDeltaTime
		{
			get
			{
				return this._stylusDoubleTapDeltaTime;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x0600180B RID: 6155 RVA: 0x000CB124 File Offset: 0x000C9724
		internal int TouchDoubleTapDeltaTime
		{
			get
			{
				return this._touchDoubleTapDeltaTime;
			}
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x000CB12C File Offset: 0x000C972C
		protected void ReadSystemConfig()
		{
			RegistryKey registryKey = null;
			RegistryKey registryKey2 = null;
			try
			{
				registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Wisp\\Software\\Microsoft\\Wisp\\Pen\\SysEventParameters");
				if (registryKey != null)
				{
					object value = registryKey.GetValue("DlbDist");
					this._stylusDoubleTapDelta = ((value == null) ? this._stylusDoubleTapDelta : ((int)value));
					value = registryKey.GetValue("DlbTime");
					this._stylusDoubleTapDeltaTime = ((value == null) ? this._stylusDoubleTapDeltaTime : ((int)value));
					value = registryKey.GetValue("Cancel");
					this._cancelDelta = ((value == null) ? this._cancelDelta : ((int)value));
				}
				registryKey2 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Wisp\\Software\\Microsoft\\Wisp\\Touch");
				if (registryKey2 != null)
				{
					object value = registryKey2.GetValue("TouchModeN_DtapDist");
					this._touchDoubleTapDelta = ((value == null) ? this._touchDoubleTapDelta : StylusLogic.FitToCplCurve((double)this._touchDoubleTapDelta * 0.7, (double)this._touchDoubleTapDelta, (double)this._touchDoubleTapDelta * 1.3, (int)value));
					value = registryKey2.GetValue("TouchModeN_DtapTime");
					this._touchDoubleTapDeltaTime = ((value == null) ? this._touchDoubleTapDeltaTime : StylusLogic.FitToCplCurve((double)this._touchDoubleTapDeltaTime * 0.7, (double)this._touchDoubleTapDeltaTime, (double)this._touchDoubleTapDeltaTime * 1.3, (int)value));
				}
			}
			finally
			{
				if (registryKey != null)
				{
					registryKey.Close();
				}
				if (registryKey2 != null)
				{
					registryKey2.Close();
				}
			}
		}

		// Token: 0x0600180D RID: 6157
		internal abstract void UpdateOverProperty(StylusDeviceBase stylusDevice, IInputElement newOver);

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600180E RID: 6158
		internal abstract StylusDeviceBase CurrentStylusDevice { get; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x0600180F RID: 6159
		internal abstract TabletDeviceCollection TabletDevices { get; }

		// Token: 0x06001810 RID: 6160
		internal abstract Point DeviceUnitsFromMeasureUnits(Point measurePoint);

		// Token: 0x06001811 RID: 6161
		internal abstract Point MeasureUnitsFromDeviceUnits(Point measurePoint);

		// Token: 0x06001812 RID: 6162
		internal abstract void UpdateStylusCapture(StylusDeviceBase stylusDevice, IInputElement oldStylusDeviceCapture, IInputElement newStylusDeviceCapture, int timestamp);

		// Token: 0x06001813 RID: 6163
		internal abstract void ReevaluateCapture(DependencyObject element, DependencyObject oldParent, bool isCoreParent);

		// Token: 0x06001814 RID: 6164
		internal abstract void ReevaluateStylusOver(DependencyObject element, DependencyObject oldParent, bool isCoreParent);

		// Token: 0x06001815 RID: 6165
		protected abstract void OnTabletRemoved(uint wisptisIndex);

		// Token: 0x06001816 RID: 6166
		internal abstract void HandleMessage(WindowMessage msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001817 RID: 6167 RVA: 0x000CB2A4 File Offset: 0x000C98A4
		// (set) Token: 0x06001818 RID: 6168 RVA: 0x000CB2AC File Offset: 0x000C98AC
		protected StylusLogic.StylusLogicShutDownListener ShutdownListener { get; set; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001819 RID: 6169 RVA: 0x000CB2B5 File Offset: 0x000C98B5
		// (set) Token: 0x0600181A RID: 6170 RVA: 0x000CB2BD File Offset: 0x000C98BD
		public StylusTraceLogger.StylusStatistics Statistics { get; protected set; } = new StylusTraceLogger.StylusStatistics();

		// Token: 0x0600181B RID: 6171 RVA: 0x000CB2C8 File Offset: 0x000C98C8
		private static int FitToCplCurve(double vMin, double vMid, double vMax, int value)
		{
			if (value < 0)
			{
				return (int)vMin;
			}
			if (value > 100)
			{
				return (int)vMax;
			}
			double num = (double)value / 100.0;
			double num2;
			if (num <= 0.5)
			{
				num2 = vMin + 2.0 * num * (vMid - vMin);
			}
			else
			{
				num2 = vMid + 2.0 * (num - 0.5) * (vMax - vMid);
			}
			return (int)num2;
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x000CB339 File Offset: 0x000C9939
		internal static bool IsPromotedMouseEvent(RawMouseInputReport mouseInputReport)
		{
			return ((long)NativeMethods.IntPtrToInt32(mouseInputReport.ExtraInformation) & (long)((ulong)-256)) == (long)((ulong)-11446528);
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x000CB356 File Offset: 0x000C9956
		internal static uint GetCursorIdFromMouseEvent(RawMouseInputReport mouseInputReport)
		{
			return (uint)(NativeMethods.IntPtrToInt32(mouseInputReport.ExtraInformation) & 127);
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x000CB366 File Offset: 0x000C9966
		internal static void CurrentStylusLogicReevaluateStylusOver(DependencyObject element, DependencyObject oldParent, bool isCoreParent)
		{
			StylusLogic.CurrentStylusLogic.ReevaluateStylusOver(element, oldParent, isCoreParent);
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x000CB375 File Offset: 0x000C9975
		internal static void CurrentStylusLogicReevaluateCapture(DependencyObject element, DependencyObject oldParent, bool isCoreParent)
		{
			StylusLogic.CurrentStylusLogic.ReevaluateCapture(element, oldParent, isCoreParent);
		}

		// Token: 0x06001820 RID: 6176 RVA: 0x000CB384 File Offset: 0x000C9984
		internal static RoutedEvent GetMainEventFromPreviewEvent(RoutedEvent routedEvent)
		{
			if (routedEvent == Stylus.PreviewStylusDownEvent)
			{
				return Stylus.StylusDownEvent;
			}
			if (routedEvent == Stylus.PreviewStylusUpEvent)
			{
				return Stylus.StylusUpEvent;
			}
			if (routedEvent == Stylus.PreviewStylusMoveEvent)
			{
				return Stylus.StylusMoveEvent;
			}
			if (routedEvent == Stylus.PreviewStylusInAirMoveEvent)
			{
				return Stylus.StylusInAirMoveEvent;
			}
			if (routedEvent == Stylus.PreviewStylusInRangeEvent)
			{
				return Stylus.StylusInRangeEvent;
			}
			if (routedEvent == Stylus.PreviewStylusOutOfRangeEvent)
			{
				return Stylus.StylusOutOfRangeEvent;
			}
			if (routedEvent == Stylus.PreviewStylusSystemGestureEvent)
			{
				return Stylus.StylusSystemGestureEvent;
			}
			if (routedEvent == Stylus.PreviewStylusButtonDownEvent)
			{
				return Stylus.StylusButtonDownEvent;
			}
			if (routedEvent == Stylus.PreviewStylusButtonUpEvent)
			{
				return Stylus.StylusButtonUpEvent;
			}
			return null;
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x000CB410 File Offset: 0x000C9A10
		internal static RoutedEvent GetPreviewEventFromRawStylusActions(RawStylusActions actions)
		{
			RoutedEvent result = null;
			if (actions <= RawStylusActions.Move)
			{
				if (actions != RawStylusActions.Down)
				{
					if (actions != RawStylusActions.Up)
					{
						if (actions == RawStylusActions.Move)
						{
							result = Stylus.PreviewStylusMoveEvent;
						}
					}
					else
					{
						result = Stylus.PreviewStylusUpEvent;
					}
				}
				else
				{
					result = Stylus.PreviewStylusDownEvent;
				}
			}
			else if (actions <= RawStylusActions.InRange)
			{
				if (actions != RawStylusActions.InAirMove)
				{
					if (actions == RawStylusActions.InRange)
					{
						result = Stylus.PreviewStylusInRangeEvent;
					}
				}
				else
				{
					result = Stylus.PreviewStylusInAirMoveEvent;
				}
			}
			else if (actions != RawStylusActions.OutOfRange)
			{
				if (actions == RawStylusActions.SystemGesture)
				{
					result = Stylus.PreviewStylusSystemGestureEvent;
				}
			}
			else
			{
				result = Stylus.PreviewStylusOutOfRangeEvent;
			}
			return result;
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x000CB48D File Offset: 0x000C9A8D
		protected bool ValidateUIElementForCapture(UIElement element)
		{
			return element.IsEnabled && element.IsVisible && element.IsHitTestVisible;
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x000CB4A7 File Offset: 0x000C9AA7
		protected bool ValidateContentElementForCapture(ContentElement element)
		{
			return element.IsEnabled;
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x000CB4AF File Offset: 0x000C9AAF
		protected bool ValidateUIElement3DForCapture(UIElement3D element)
		{
			return element.IsEnabled && element.IsVisible && element.IsHitTestVisible;
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x000CB4CC File Offset: 0x000C9ACC
		protected bool ValidateVisualForCapture(DependencyObject visual, StylusDeviceBase currentStylusDevice)
		{
			if (visual == null)
			{
				return false;
			}
			PresentationSource presentationSource = PresentationSource.CriticalFromVisual(visual);
			return presentationSource != null && (currentStylusDevice == null || currentStylusDevice.CriticalActiveSource == presentationSource || currentStylusDevice.Captured != null);
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x000CB501 File Offset: 0x000C9B01
		internal static StylusLogic.FlickAction GetFlickAction(int flickData)
		{
			return (StylusLogic.FlickAction)(flickData & 31);
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x000CB507 File Offset: 0x000C9B07
		protected static bool GetIsScrollUp(int flickData)
		{
			return NativeMethods.SignedHIWORD(flickData) == 0;
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x000CB514 File Offset: 0x000C9B14
		internal bool HandleFlick(int flickData, IInputElement element)
		{
			bool result = false;
			switch (StylusLogic.GetFlickAction(flickData))
			{
			case StylusLogic.FlickAction.Scroll:
			{
				RoutedUICommand routedUICommand = StylusLogic.GetIsScrollUp(flickData) ? ComponentCommands.ScrollPageUp : ComponentCommands.ScrollPageDown;
				if (element != null)
				{
					if (routedUICommand.CanExecute(null, element))
					{
						this.Statistics.FeaturesUsed |= StylusTraceLogger.FeatureFlags.FlickScrollingUsed;
						routedUICommand.Execute(null, element);
					}
					result = true;
				}
				break;
			}
			}
			return result;
		}

		// Token: 0x04000EC6 RID: 3782
		private const int FlickCommandMask = 31;

		// Token: 0x04000EC7 RID: 3783
		private const string WispKeyAssert = "HKEY_CURRENT_USER\\Software\\Microsoft\\Wisp\\";

		// Token: 0x04000EC8 RID: 3784
		private const string WispRootKey = "Software\\Microsoft\\Wisp\\";

		// Token: 0x04000EC9 RID: 3785
		private const string WispPenSystemEventParametersKey = "Software\\Microsoft\\Wisp\\Software\\Microsoft\\Wisp\\Pen\\SysEventParameters";

		// Token: 0x04000ECA RID: 3786
		private const string WispTouchConfigKey = "Software\\Microsoft\\Wisp\\Software\\Microsoft\\Wisp\\Touch";

		// Token: 0x04000ECB RID: 3787
		private const string WispDoubleTapDistanceValue = "DlbDist";

		// Token: 0x04000ECC RID: 3788
		private const string WispDoubleTapTimeValue = "DlbTime";

		// Token: 0x04000ECD RID: 3789
		private const string WispCancelDeltaValue = "Cancel";

		// Token: 0x04000ECE RID: 3790
		private const string WispTouchDoubleTapDistanceValue = "TouchModeN_DtapDist";

		// Token: 0x04000ECF RID: 3791
		private const string WispTouchDoubleTapTimeValue = "TouchModeN_DtapTime";

		// Token: 0x04000ED0 RID: 3792
		private const string WpfPointerKeyAssert = "HKEY_CURRENT_USER\\Software\\Microsoft\\Avalon.Touch\\";

		// Token: 0x04000ED1 RID: 3793
		private const string WpfPointerKey = "Software\\Microsoft\\Avalon.Touch\\";

		// Token: 0x04000ED2 RID: 3794
		private const string WpfPointerValue = "EnablePointerSupport";

		// Token: 0x04000ED3 RID: 3795
		private const uint PromotedMouseEventTag = 4283520768U;

		// Token: 0x04000ED4 RID: 3796
		private const uint PromotedMouseEventMask = 4294967040U;

		// Token: 0x04000ED5 RID: 3797
		private const byte PromotedMouseEventCursorIdMask = 127;

		// Token: 0x04000ED6 RID: 3798
		protected int _stylusDoubleTapDeltaTime = 800;

		// Token: 0x04000ED7 RID: 3799
		protected int _stylusDoubleTapDelta = 15;

		// Token: 0x04000ED8 RID: 3800
		protected int _cancelDelta = 10;

		// Token: 0x04000ED9 RID: 3801
		protected int _touchDoubleTapDeltaTime = 300;

		// Token: 0x04000EDA RID: 3802
		protected int _touchDoubleTapDelta = 45;

		// Token: 0x04000EDB RID: 3803
		protected const double DoubleTapMinFactor = 0.7;

		// Token: 0x04000EDC RID: 3804
		protected const double DoubleTapMaxFactor = 1.3;

		// Token: 0x04000EDD RID: 3805
		private static bool? _isPointerStackEnabled;

		// Token: 0x04000EDE RID: 3806
		[ThreadStatic]
		private static SecurityCriticalDataClass<StylusLogic> _currentStylusLogic;

		// Token: 0x0200050F RID: 1295
		internal enum FlickAction
		{
			// Token: 0x0400224E RID: 8782
			GenericKey,
			// Token: 0x0400224F RID: 8783
			Scroll,
			// Token: 0x04002250 RID: 8784
			AppCommand,
			// Token: 0x04002251 RID: 8785
			CustomKey,
			// Token: 0x04002252 RID: 8786
			KeyModifier
		}

		// Token: 0x02000510 RID: 1296
		internal enum FlickScrollDirection
		{
			// Token: 0x04002254 RID: 8788
			Up,
			// Token: 0x04002255 RID: 8789
			Down
		}

		// Token: 0x02000511 RID: 1297
		protected class StylusLogicShutDownListener : ShutDownListener
		{
			// Token: 0x0600349B RID: 13467 RVA: 0x0013427E File Offset: 0x0013287E
			public StylusLogicShutDownListener(StylusLogic target, ShutDownEvents events) : base(target, events)
			{
			}

			// Token: 0x0600349C RID: 13468 RVA: 0x00139804 File Offset: 0x00137E04
			internal override void OnShutDown(object target, object sender, EventArgs e)
			{
				StylusTraceLogger.LogStatistics(((StylusLogic)target).Statistics);
				StylusTraceLogger.LogShutdown();
			}
		}
	}
}

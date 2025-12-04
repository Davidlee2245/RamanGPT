using System;

namespace System.Windows.Input
{
	// Token: 0x020003B2 RID: 946
	public static class Stylus
	{
		// Token: 0x060026F7 RID: 9975 RVA: 0x0010C937 File Offset: 0x0010AF37
		public static void AddPreviewStylusDownHandler(DependencyObject element, StylusDownEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.PreviewStylusDownEvent, handler);
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x0010C945 File Offset: 0x0010AF45
		public static void RemovePreviewStylusDownHandler(DependencyObject element, StylusDownEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.PreviewStylusDownEvent, handler);
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x0010C953 File Offset: 0x0010AF53
		public static void AddStylusDownHandler(DependencyObject element, StylusDownEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.StylusDownEvent, handler);
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x0010C961 File Offset: 0x0010AF61
		public static void RemoveStylusDownHandler(DependencyObject element, StylusDownEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.StylusDownEvent, handler);
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x0010C96F File Offset: 0x0010AF6F
		public static void AddPreviewStylusUpHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.PreviewStylusUpEvent, handler);
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x0010C97D File Offset: 0x0010AF7D
		public static void RemovePreviewStylusUpHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.PreviewStylusUpEvent, handler);
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x0010C98B File Offset: 0x0010AF8B
		public static void AddStylusUpHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.StylusUpEvent, handler);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x0010C999 File Offset: 0x0010AF99
		public static void RemoveStylusUpHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.StylusUpEvent, handler);
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x0010C9A7 File Offset: 0x0010AFA7
		public static void AddPreviewStylusMoveHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.PreviewStylusMoveEvent, handler);
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x0010C9B5 File Offset: 0x0010AFB5
		public static void RemovePreviewStylusMoveHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.PreviewStylusMoveEvent, handler);
		}

		// Token: 0x06002701 RID: 9985 RVA: 0x0010C9C3 File Offset: 0x0010AFC3
		public static void AddStylusMoveHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.StylusMoveEvent, handler);
		}

		// Token: 0x06002702 RID: 9986 RVA: 0x0010C9D1 File Offset: 0x0010AFD1
		public static void RemoveStylusMoveHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.StylusMoveEvent, handler);
		}

		// Token: 0x06002703 RID: 9987 RVA: 0x0010C9DF File Offset: 0x0010AFDF
		public static void AddPreviewStylusInAirMoveHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.PreviewStylusInAirMoveEvent, handler);
		}

		// Token: 0x06002704 RID: 9988 RVA: 0x0010C9ED File Offset: 0x0010AFED
		public static void RemovePreviewStylusInAirMoveHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.PreviewStylusInAirMoveEvent, handler);
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x0010C9FB File Offset: 0x0010AFFB
		public static void AddStylusInAirMoveHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.StylusInAirMoveEvent, handler);
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x0010CA09 File Offset: 0x0010B009
		public static void RemoveStylusInAirMoveHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.StylusInAirMoveEvent, handler);
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x0010CA17 File Offset: 0x0010B017
		public static void AddStylusEnterHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.StylusEnterEvent, handler);
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x0010CA25 File Offset: 0x0010B025
		public static void RemoveStylusEnterHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.StylusEnterEvent, handler);
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x0010CA33 File Offset: 0x0010B033
		public static void AddStylusLeaveHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.StylusLeaveEvent, handler);
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x0010CA41 File Offset: 0x0010B041
		public static void RemoveStylusLeaveHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.StylusLeaveEvent, handler);
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x0010CA4F File Offset: 0x0010B04F
		public static void AddPreviewStylusInRangeHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.PreviewStylusInRangeEvent, handler);
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x0010CA5D File Offset: 0x0010B05D
		public static void RemovePreviewStylusInRangeHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.PreviewStylusInRangeEvent, handler);
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x0010CA6B File Offset: 0x0010B06B
		public static void AddStylusInRangeHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.StylusInRangeEvent, handler);
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x0010CA79 File Offset: 0x0010B079
		public static void RemoveStylusInRangeHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.StylusInRangeEvent, handler);
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x0010CA87 File Offset: 0x0010B087
		public static void AddPreviewStylusOutOfRangeHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.PreviewStylusOutOfRangeEvent, handler);
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x0010CA95 File Offset: 0x0010B095
		public static void RemovePreviewStylusOutOfRangeHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.PreviewStylusOutOfRangeEvent, handler);
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x0010CAA3 File Offset: 0x0010B0A3
		public static void AddStylusOutOfRangeHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.StylusOutOfRangeEvent, handler);
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x0010CAB1 File Offset: 0x0010B0B1
		public static void RemoveStylusOutOfRangeHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.StylusOutOfRangeEvent, handler);
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x0010CABF File Offset: 0x0010B0BF
		public static void AddPreviewStylusSystemGestureHandler(DependencyObject element, StylusSystemGestureEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.PreviewStylusSystemGestureEvent, handler);
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x0010CACD File Offset: 0x0010B0CD
		public static void RemovePreviewStylusSystemGestureHandler(DependencyObject element, StylusSystemGestureEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.PreviewStylusSystemGestureEvent, handler);
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x0010CADB File Offset: 0x0010B0DB
		public static void AddStylusSystemGestureHandler(DependencyObject element, StylusSystemGestureEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.StylusSystemGestureEvent, handler);
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x0010CAE9 File Offset: 0x0010B0E9
		public static void RemoveStylusSystemGestureHandler(DependencyObject element, StylusSystemGestureEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.StylusSystemGestureEvent, handler);
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x0010CAF7 File Offset: 0x0010B0F7
		public static void AddGotStylusCaptureHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.GotStylusCaptureEvent, handler);
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x0010CB05 File Offset: 0x0010B105
		public static void RemoveGotStylusCaptureHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.GotStylusCaptureEvent, handler);
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x0010CB13 File Offset: 0x0010B113
		public static void AddLostStylusCaptureHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.LostStylusCaptureEvent, handler);
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x0010CB21 File Offset: 0x0010B121
		public static void RemoveLostStylusCaptureHandler(DependencyObject element, StylusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.LostStylusCaptureEvent, handler);
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x0010CB2F File Offset: 0x0010B12F
		public static void AddStylusButtonDownHandler(DependencyObject element, StylusButtonEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.StylusButtonDownEvent, handler);
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x0010CB3D File Offset: 0x0010B13D
		public static void RemoveStylusButtonDownHandler(DependencyObject element, StylusButtonEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.StylusButtonDownEvent, handler);
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x0010CB4B File Offset: 0x0010B14B
		public static void AddStylusButtonUpHandler(DependencyObject element, StylusButtonEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.StylusButtonUpEvent, handler);
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x0010CB59 File Offset: 0x0010B159
		public static void RemoveStylusButtonUpHandler(DependencyObject element, StylusButtonEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.StylusButtonUpEvent, handler);
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x0010CB67 File Offset: 0x0010B167
		public static void AddPreviewStylusButtonDownHandler(DependencyObject element, StylusButtonEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.PreviewStylusButtonDownEvent, handler);
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x0010CB75 File Offset: 0x0010B175
		public static void RemovePreviewStylusButtonDownHandler(DependencyObject element, StylusButtonEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.PreviewStylusButtonDownEvent, handler);
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x0010CB83 File Offset: 0x0010B183
		public static void AddPreviewStylusButtonUpHandler(DependencyObject element, StylusButtonEventHandler handler)
		{
			UIElement.AddHandler(element, Stylus.PreviewStylusButtonUpEvent, handler);
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x0010CB91 File Offset: 0x0010B191
		public static void RemovePreviewStylusButtonUpHandler(DependencyObject element, StylusButtonEventHandler handler)
		{
			UIElement.RemoveHandler(element, Stylus.PreviewStylusButtonUpEvent, handler);
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x0010CBA0 File Offset: 0x0010B1A0
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static bool GetIsPressAndHoldEnabled(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			object value = element.GetValue(Stylus.IsPressAndHoldEnabledProperty);
			return value != null && (bool)value;
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x0010CBD2 File Offset: 0x0010B1D2
		public static void SetIsPressAndHoldEnabled(DependencyObject element, bool enabled)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(Stylus.IsPressAndHoldEnabledProperty, enabled);
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x0010CBF0 File Offset: 0x0010B1F0
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static bool GetIsFlicksEnabled(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			object value = element.GetValue(Stylus.IsFlicksEnabledProperty);
			return value != null && (bool)value;
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x0010CC22 File Offset: 0x0010B222
		public static void SetIsFlicksEnabled(DependencyObject element, bool enabled)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(Stylus.IsFlicksEnabledProperty, enabled);
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x0010CC40 File Offset: 0x0010B240
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static bool GetIsTapFeedbackEnabled(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			object value = element.GetValue(Stylus.IsTapFeedbackEnabledProperty);
			return value != null && (bool)value;
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x0010CC72 File Offset: 0x0010B272
		public static void SetIsTapFeedbackEnabled(DependencyObject element, bool enabled)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(Stylus.IsTapFeedbackEnabledProperty, enabled);
		}

		// Token: 0x06002729 RID: 10025 RVA: 0x0010CC90 File Offset: 0x0010B290
		public static bool GetIsTouchFeedbackEnabled(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			object value = element.GetValue(Stylus.IsTouchFeedbackEnabledProperty);
			return value != null && (bool)value;
		}

		// Token: 0x0600272A RID: 10026 RVA: 0x0010CCC2 File Offset: 0x0010B2C2
		public static void SetIsTouchFeedbackEnabled(DependencyObject element, bool enabled)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(Stylus.IsTouchFeedbackEnabledProperty, enabled);
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x0600272B RID: 10027 RVA: 0x0010CCDE File Offset: 0x0010B2DE
		public static IInputElement DirectlyOver
		{
			get
			{
				StylusDevice currentStylusDevice = Stylus.CurrentStylusDevice;
				if (currentStylusDevice == null)
				{
					return null;
				}
				return currentStylusDevice.DirectlyOver;
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x0600272C RID: 10028 RVA: 0x0010CCF0 File Offset: 0x0010B2F0
		public static IInputElement Captured
		{
			get
			{
				StylusDevice currentStylusDevice = Stylus.CurrentStylusDevice;
				return ((currentStylusDevice != null) ? currentStylusDevice.Captured : null) ?? Mouse.Captured;
			}
		}

		// Token: 0x0600272D RID: 10029 RVA: 0x0010CD0C File Offset: 0x0010B30C
		public static bool Capture(IInputElement element)
		{
			return Stylus.Capture(element, CaptureMode.Element);
		}

		// Token: 0x0600272E RID: 10030 RVA: 0x0010CD15 File Offset: 0x0010B315
		public static bool Capture(IInputElement element, CaptureMode captureMode)
		{
			return Mouse.Capture(element, captureMode);
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x0010CD1E File Offset: 0x0010B31E
		public static void Synchronize()
		{
			StylusDevice currentStylusDevice = Stylus.CurrentStylusDevice;
			if (currentStylusDevice == null)
			{
				return;
			}
			currentStylusDevice.Synchronize();
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06002730 RID: 10032 RVA: 0x0010CD2F File Offset: 0x0010B32F
		public static StylusDevice CurrentStylusDevice
		{
			get
			{
				StylusLogic currentStylusLogic = StylusLogic.CurrentStylusLogic;
				if (currentStylusLogic == null)
				{
					return null;
				}
				StylusDeviceBase currentStylusDevice = currentStylusLogic.CurrentStylusDevice;
				if (currentStylusDevice == null)
				{
					return null;
				}
				return currentStylusDevice.StylusDevice;
			}
		}

		// Token: 0x04001C27 RID: 7207
		public static readonly RoutedEvent PreviewStylusDownEvent = EventManager.RegisterRoutedEvent("PreviewStylusDown", RoutingStrategy.Tunnel, typeof(StylusDownEventHandler), typeof(Stylus));

		// Token: 0x04001C28 RID: 7208
		public static readonly RoutedEvent StylusDownEvent = EventManager.RegisterRoutedEvent("StylusDown", RoutingStrategy.Bubble, typeof(StylusDownEventHandler), typeof(Stylus));

		// Token: 0x04001C29 RID: 7209
		public static readonly RoutedEvent PreviewStylusUpEvent = EventManager.RegisterRoutedEvent("PreviewStylusUp", RoutingStrategy.Tunnel, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C2A RID: 7210
		public static readonly RoutedEvent StylusUpEvent = EventManager.RegisterRoutedEvent("StylusUp", RoutingStrategy.Bubble, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C2B RID: 7211
		public static readonly RoutedEvent PreviewStylusMoveEvent = EventManager.RegisterRoutedEvent("PreviewStylusMove", RoutingStrategy.Tunnel, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C2C RID: 7212
		public static readonly RoutedEvent StylusMoveEvent = EventManager.RegisterRoutedEvent("StylusMove", RoutingStrategy.Bubble, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C2D RID: 7213
		public static readonly RoutedEvent PreviewStylusInAirMoveEvent = EventManager.RegisterRoutedEvent("PreviewStylusInAirMove", RoutingStrategy.Tunnel, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C2E RID: 7214
		public static readonly RoutedEvent StylusInAirMoveEvent = EventManager.RegisterRoutedEvent("StylusInAirMove", RoutingStrategy.Bubble, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C2F RID: 7215
		public static readonly RoutedEvent StylusEnterEvent = EventManager.RegisterRoutedEvent("StylusEnter", RoutingStrategy.Direct, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C30 RID: 7216
		public static readonly RoutedEvent StylusLeaveEvent = EventManager.RegisterRoutedEvent("StylusLeave", RoutingStrategy.Direct, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C31 RID: 7217
		public static readonly RoutedEvent PreviewStylusInRangeEvent = EventManager.RegisterRoutedEvent("PreviewStylusInRange", RoutingStrategy.Tunnel, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C32 RID: 7218
		public static readonly RoutedEvent StylusInRangeEvent = EventManager.RegisterRoutedEvent("StylusInRange", RoutingStrategy.Bubble, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C33 RID: 7219
		public static readonly RoutedEvent PreviewStylusOutOfRangeEvent = EventManager.RegisterRoutedEvent("PreviewStylusOutOfRange", RoutingStrategy.Tunnel, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C34 RID: 7220
		public static readonly RoutedEvent StylusOutOfRangeEvent = EventManager.RegisterRoutedEvent("StylusOutOfRange", RoutingStrategy.Bubble, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C35 RID: 7221
		public static readonly RoutedEvent PreviewStylusSystemGestureEvent = EventManager.RegisterRoutedEvent("PreviewStylusSystemGesture", RoutingStrategy.Tunnel, typeof(StylusSystemGestureEventHandler), typeof(Stylus));

		// Token: 0x04001C36 RID: 7222
		public static readonly RoutedEvent StylusSystemGestureEvent = EventManager.RegisterRoutedEvent("StylusSystemGesture", RoutingStrategy.Bubble, typeof(StylusSystemGestureEventHandler), typeof(Stylus));

		// Token: 0x04001C37 RID: 7223
		public static readonly RoutedEvent GotStylusCaptureEvent = EventManager.RegisterRoutedEvent("GotStylusCapture", RoutingStrategy.Bubble, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C38 RID: 7224
		public static readonly RoutedEvent LostStylusCaptureEvent = EventManager.RegisterRoutedEvent("LostStylusCapture", RoutingStrategy.Bubble, typeof(StylusEventHandler), typeof(Stylus));

		// Token: 0x04001C39 RID: 7225
		public static readonly RoutedEvent StylusButtonDownEvent = EventManager.RegisterRoutedEvent("StylusButtonDown", RoutingStrategy.Bubble, typeof(StylusButtonEventHandler), typeof(Stylus));

		// Token: 0x04001C3A RID: 7226
		public static readonly RoutedEvent StylusButtonUpEvent = EventManager.RegisterRoutedEvent("StylusButtonUp", RoutingStrategy.Bubble, typeof(StylusButtonEventHandler), typeof(Stylus));

		// Token: 0x04001C3B RID: 7227
		public static readonly RoutedEvent PreviewStylusButtonDownEvent = EventManager.RegisterRoutedEvent("PreviewStylusButtonDown", RoutingStrategy.Tunnel, typeof(StylusButtonEventHandler), typeof(Stylus));

		// Token: 0x04001C3C RID: 7228
		public static readonly RoutedEvent PreviewStylusButtonUpEvent = EventManager.RegisterRoutedEvent("PreviewStylusButtonUp", RoutingStrategy.Tunnel, typeof(StylusButtonEventHandler), typeof(Stylus));

		// Token: 0x04001C3D RID: 7229
		public static readonly DependencyProperty IsPressAndHoldEnabledProperty = DependencyProperty.RegisterAttached("IsPressAndHoldEnabled", typeof(bool), typeof(Stylus), new PropertyMetadata(true));

		// Token: 0x04001C3E RID: 7230
		public static readonly DependencyProperty IsFlicksEnabledProperty = DependencyProperty.RegisterAttached("IsFlicksEnabled", typeof(bool), typeof(Stylus), new PropertyMetadata(true));

		// Token: 0x04001C3F RID: 7231
		public static readonly DependencyProperty IsTapFeedbackEnabledProperty = DependencyProperty.RegisterAttached("IsTapFeedbackEnabled", typeof(bool), typeof(Stylus), new PropertyMetadata(true));

		// Token: 0x04001C40 RID: 7232
		public static readonly DependencyProperty IsTouchFeedbackEnabledProperty = DependencyProperty.RegisterAttached("IsTouchFeedbackEnabled", typeof(bool), typeof(Stylus), new PropertyMetadata(true));
	}
}

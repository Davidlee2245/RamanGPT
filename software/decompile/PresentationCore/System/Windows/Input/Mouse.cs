using System;

namespace System.Windows.Input
{
	// Token: 0x020000F8 RID: 248
	public static class Mouse
	{
		// Token: 0x06000BB9 RID: 3001 RVA: 0x000A00AD File Offset: 0x0009E6AD
		public static void AddPreviewMouseMoveHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.PreviewMouseMoveEvent, handler);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x000A00BB File Offset: 0x0009E6BB
		public static void RemovePreviewMouseMoveHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.PreviewMouseMoveEvent, handler);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x000A00C9 File Offset: 0x0009E6C9
		public static void AddMouseMoveHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.MouseMoveEvent, handler);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x000A00D7 File Offset: 0x0009E6D7
		public static void RemoveMouseMoveHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.MouseMoveEvent, handler);
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x000A00E5 File Offset: 0x0009E6E5
		public static void AddPreviewMouseDownOutsideCapturedElementHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.PreviewMouseDownOutsideCapturedElementEvent, handler);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x000A00F3 File Offset: 0x0009E6F3
		public static void RemovePreviewMouseDownOutsideCapturedElementHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.PreviewMouseDownOutsideCapturedElementEvent, handler);
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x000A0101 File Offset: 0x0009E701
		public static void AddPreviewMouseUpOutsideCapturedElementHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.PreviewMouseUpOutsideCapturedElementEvent, handler);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000A010F File Offset: 0x0009E70F
		public static void RemovePreviewMouseUpOutsideCapturedElementHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.PreviewMouseUpOutsideCapturedElementEvent, handler);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x000A011D File Offset: 0x0009E71D
		public static void AddPreviewMouseDownHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.PreviewMouseDownEvent, handler);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x000A012B File Offset: 0x0009E72B
		public static void RemovePreviewMouseDownHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.PreviewMouseDownEvent, handler);
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x000A0139 File Offset: 0x0009E739
		public static void AddMouseDownHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.MouseDownEvent, handler);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x000A0147 File Offset: 0x0009E747
		public static void RemoveMouseDownHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.MouseDownEvent, handler);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x000A0155 File Offset: 0x0009E755
		public static void AddPreviewMouseUpHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.PreviewMouseUpEvent, handler);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x000A0163 File Offset: 0x0009E763
		public static void RemovePreviewMouseUpHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.PreviewMouseUpEvent, handler);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x000A0171 File Offset: 0x0009E771
		public static void AddMouseUpHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.MouseUpEvent, handler);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x000A017F File Offset: 0x0009E77F
		public static void RemoveMouseUpHandler(DependencyObject element, MouseButtonEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.MouseUpEvent, handler);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x000A018D File Offset: 0x0009E78D
		public static void AddPreviewMouseWheelHandler(DependencyObject element, MouseWheelEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.PreviewMouseWheelEvent, handler);
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x000A019B File Offset: 0x0009E79B
		public static void RemovePreviewMouseWheelHandler(DependencyObject element, MouseWheelEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.PreviewMouseWheelEvent, handler);
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x000A01A9 File Offset: 0x0009E7A9
		public static void AddMouseWheelHandler(DependencyObject element, MouseWheelEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.MouseWheelEvent, handler);
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x000A01B7 File Offset: 0x0009E7B7
		public static void RemoveMouseWheelHandler(DependencyObject element, MouseWheelEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.MouseWheelEvent, handler);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x000A01C5 File Offset: 0x0009E7C5
		public static void AddMouseEnterHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.MouseEnterEvent, handler);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x000A01D3 File Offset: 0x0009E7D3
		public static void RemoveMouseEnterHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.MouseEnterEvent, handler);
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x000A01E1 File Offset: 0x0009E7E1
		public static void AddMouseLeaveHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.MouseLeaveEvent, handler);
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x000A01EF File Offset: 0x0009E7EF
		public static void RemoveMouseLeaveHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.MouseLeaveEvent, handler);
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x000A01FD File Offset: 0x0009E7FD
		public static void AddGotMouseCaptureHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.GotMouseCaptureEvent, handler);
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x000A020B File Offset: 0x0009E80B
		public static void RemoveGotMouseCaptureHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.GotMouseCaptureEvent, handler);
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x000A0219 File Offset: 0x0009E819
		public static void AddLostMouseCaptureHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.LostMouseCaptureEvent, handler);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x000A0227 File Offset: 0x0009E827
		public static void RemoveLostMouseCaptureHandler(DependencyObject element, MouseEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.LostMouseCaptureEvent, handler);
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x000A0235 File Offset: 0x0009E835
		public static void AddQueryCursorHandler(DependencyObject element, QueryCursorEventHandler handler)
		{
			UIElement.AddHandler(element, Mouse.QueryCursorEvent, handler);
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x000A0243 File Offset: 0x0009E843
		public static void RemoveQueryCursorHandler(DependencyObject element, QueryCursorEventHandler handler)
		{
			UIElement.RemoveHandler(element, Mouse.QueryCursorEvent, handler);
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x000A0251 File Offset: 0x0009E851
		public static IInputElement DirectlyOver
		{
			get
			{
				return Mouse.PrimaryDevice.DirectlyOver;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x000A025D File Offset: 0x0009E85D
		public static IInputElement Captured
		{
			get
			{
				return Mouse.PrimaryDevice.Captured;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x000A0269 File Offset: 0x0009E869
		internal static CaptureMode CapturedMode
		{
			get
			{
				return Mouse.PrimaryDevice.CapturedMode;
			}
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x000A0275 File Offset: 0x0009E875
		public static bool Capture(IInputElement element)
		{
			return Mouse.PrimaryDevice.Capture(element);
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x000A0282 File Offset: 0x0009E882
		public static bool Capture(IInputElement element, CaptureMode captureMode)
		{
			return Mouse.PrimaryDevice.Capture(element, captureMode);
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x000A0290 File Offset: 0x0009E890
		public static int GetIntermediatePoints(IInputElement relativeTo, Point[] points)
		{
			if (Mouse.PrimaryDevice.IsActive && relativeTo != null)
			{
				PresentationSource presentationSource = PresentationSource.FromDependencyObject(InputElement.GetContainingVisual(relativeTo as DependencyObject));
				if (presentationSource != null)
				{
					IMouseInputProvider mouseInputProvider = presentationSource.GetInputProvider(typeof(MouseDevice)) as IMouseInputProvider;
					if (mouseInputProvider != null)
					{
						return mouseInputProvider.GetIntermediatePoints(relativeTo, points);
					}
				}
			}
			return -1;
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x000A02E3 File Offset: 0x0009E8E3
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x000A02EF File Offset: 0x0009E8EF
		public static Cursor OverrideCursor
		{
			get
			{
				return Mouse.PrimaryDevice.OverrideCursor;
			}
			set
			{
				Mouse.PrimaryDevice.OverrideCursor = value;
			}
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x000A02FC File Offset: 0x0009E8FC
		public static bool SetCursor(Cursor cursor)
		{
			return Mouse.PrimaryDevice.SetCursor(cursor);
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x000A0309 File Offset: 0x0009E909
		public static MouseButtonState LeftButton
		{
			get
			{
				return Mouse.PrimaryDevice.LeftButton;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x000A0315 File Offset: 0x0009E915
		public static MouseButtonState RightButton
		{
			get
			{
				return Mouse.PrimaryDevice.RightButton;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x000A0321 File Offset: 0x0009E921
		public static MouseButtonState MiddleButton
		{
			get
			{
				return Mouse.PrimaryDevice.MiddleButton;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x000A032D File Offset: 0x0009E92D
		public static MouseButtonState XButton1
		{
			get
			{
				return Mouse.PrimaryDevice.XButton1;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x000A0339 File Offset: 0x0009E939
		public static MouseButtonState XButton2
		{
			get
			{
				return Mouse.PrimaryDevice.XButton2;
			}
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x000A0345 File Offset: 0x0009E945
		public static Point GetPosition(IInputElement relativeTo)
		{
			return Mouse.PrimaryDevice.GetPosition(relativeTo);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x000A0352 File Offset: 0x0009E952
		public static void Synchronize()
		{
			Mouse.PrimaryDevice.Synchronize();
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x000A035E File Offset: 0x0009E95E
		public static void UpdateCursor()
		{
			Mouse.PrimaryDevice.UpdateCursor();
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x000A036A File Offset: 0x0009E96A
		public static MouseDevice PrimaryDevice
		{
			get
			{
				return InputManager.UnsecureCurrent.PrimaryMouseDevice;
			}
		}

		// Token: 0x0400073A RID: 1850
		public static readonly RoutedEvent PreviewMouseMoveEvent = EventManager.RegisterRoutedEvent("PreviewMouseMove", RoutingStrategy.Tunnel, typeof(MouseEventHandler), typeof(Mouse));

		// Token: 0x0400073B RID: 1851
		public static readonly RoutedEvent MouseMoveEvent = EventManager.RegisterRoutedEvent("MouseMove", RoutingStrategy.Bubble, typeof(MouseEventHandler), typeof(Mouse));

		// Token: 0x0400073C RID: 1852
		public static readonly RoutedEvent PreviewMouseDownOutsideCapturedElementEvent = EventManager.RegisterRoutedEvent("PreviewMouseDownOutsideCapturedElement", RoutingStrategy.Tunnel, typeof(MouseButtonEventHandler), typeof(Mouse));

		// Token: 0x0400073D RID: 1853
		public static readonly RoutedEvent PreviewMouseUpOutsideCapturedElementEvent = EventManager.RegisterRoutedEvent("PreviewMouseUpOutsideCapturedElement", RoutingStrategy.Tunnel, typeof(MouseButtonEventHandler), typeof(Mouse));

		// Token: 0x0400073E RID: 1854
		public static readonly RoutedEvent PreviewMouseDownEvent = EventManager.RegisterRoutedEvent("PreviewMouseDown", RoutingStrategy.Tunnel, typeof(MouseButtonEventHandler), typeof(Mouse));

		// Token: 0x0400073F RID: 1855
		public static readonly RoutedEvent MouseDownEvent = EventManager.RegisterRoutedEvent("MouseDown", RoutingStrategy.Bubble, typeof(MouseButtonEventHandler), typeof(Mouse));

		// Token: 0x04000740 RID: 1856
		public static readonly RoutedEvent PreviewMouseUpEvent = EventManager.RegisterRoutedEvent("PreviewMouseUp", RoutingStrategy.Tunnel, typeof(MouseButtonEventHandler), typeof(Mouse));

		// Token: 0x04000741 RID: 1857
		public static readonly RoutedEvent MouseUpEvent = EventManager.RegisterRoutedEvent("MouseUp", RoutingStrategy.Bubble, typeof(MouseButtonEventHandler), typeof(Mouse));

		// Token: 0x04000742 RID: 1858
		public static readonly RoutedEvent PreviewMouseWheelEvent = EventManager.RegisterRoutedEvent("PreviewMouseWheel", RoutingStrategy.Tunnel, typeof(MouseWheelEventHandler), typeof(Mouse));

		// Token: 0x04000743 RID: 1859
		public static readonly RoutedEvent MouseWheelEvent = EventManager.RegisterRoutedEvent("MouseWheel", RoutingStrategy.Bubble, typeof(MouseWheelEventHandler), typeof(Mouse));

		// Token: 0x04000744 RID: 1860
		public static readonly RoutedEvent MouseEnterEvent = EventManager.RegisterRoutedEvent("MouseEnter", RoutingStrategy.Direct, typeof(MouseEventHandler), typeof(Mouse));

		// Token: 0x04000745 RID: 1861
		public static readonly RoutedEvent MouseLeaveEvent = EventManager.RegisterRoutedEvent("MouseLeave", RoutingStrategy.Direct, typeof(MouseEventHandler), typeof(Mouse));

		// Token: 0x04000746 RID: 1862
		public static readonly RoutedEvent GotMouseCaptureEvent = EventManager.RegisterRoutedEvent("GotMouseCapture", RoutingStrategy.Bubble, typeof(MouseEventHandler), typeof(Mouse));

		// Token: 0x04000747 RID: 1863
		public static readonly RoutedEvent LostMouseCaptureEvent = EventManager.RegisterRoutedEvent("LostMouseCapture", RoutingStrategy.Bubble, typeof(MouseEventHandler), typeof(Mouse));

		// Token: 0x04000748 RID: 1864
		public static readonly RoutedEvent QueryCursorEvent = EventManager.RegisterRoutedEvent("QueryCursor", RoutingStrategy.Bubble, typeof(QueryCursorEventHandler), typeof(Mouse));

		// Token: 0x04000749 RID: 1865
		public const int MouseWheelDeltaForOneLine = 120;
	}
}

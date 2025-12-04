using System;

namespace System.Windows.Input
{
	// Token: 0x020003C7 RID: 967
	public static class Touch
	{
		// Token: 0x1400016A RID: 362
		// (add) Token: 0x060027C1 RID: 10177 RVA: 0x0010DC18 File Offset: 0x0010C218
		// (remove) Token: 0x060027C2 RID: 10178 RVA: 0x0010DC4C File Offset: 0x0010C24C
		public static event TouchFrameEventHandler FrameReported;

		// Token: 0x060027C3 RID: 10179 RVA: 0x0010DC80 File Offset: 0x0010C280
		internal static void ReportFrame()
		{
			if (Touch.FrameReported != null)
			{
				TouchFrameEventArgs e = new TouchFrameEventArgs(Environment.TickCount);
				Touch.FrameReported(null, e);
			}
		}

		// Token: 0x04001C68 RID: 7272
		internal static readonly RoutedEvent PreviewTouchDownEvent = EventManager.RegisterRoutedEvent("PreviewTouchDown", RoutingStrategy.Tunnel, typeof(EventHandler<TouchEventArgs>), typeof(Touch));

		// Token: 0x04001C69 RID: 7273
		internal static readonly RoutedEvent TouchDownEvent = EventManager.RegisterRoutedEvent("TouchDown", RoutingStrategy.Bubble, typeof(EventHandler<TouchEventArgs>), typeof(Touch));

		// Token: 0x04001C6A RID: 7274
		internal static readonly RoutedEvent PreviewTouchMoveEvent = EventManager.RegisterRoutedEvent("PreviewTouchMove", RoutingStrategy.Tunnel, typeof(EventHandler<TouchEventArgs>), typeof(Touch));

		// Token: 0x04001C6B RID: 7275
		internal static readonly RoutedEvent TouchMoveEvent = EventManager.RegisterRoutedEvent("TouchMove", RoutingStrategy.Bubble, typeof(EventHandler<TouchEventArgs>), typeof(Touch));

		// Token: 0x04001C6C RID: 7276
		internal static readonly RoutedEvent PreviewTouchUpEvent = EventManager.RegisterRoutedEvent("PreviewTouchUp", RoutingStrategy.Tunnel, typeof(EventHandler<TouchEventArgs>), typeof(Touch));

		// Token: 0x04001C6D RID: 7277
		internal static readonly RoutedEvent TouchUpEvent = EventManager.RegisterRoutedEvent("TouchUp", RoutingStrategy.Bubble, typeof(EventHandler<TouchEventArgs>), typeof(Touch));

		// Token: 0x04001C6E RID: 7278
		internal static readonly RoutedEvent GotTouchCaptureEvent = EventManager.RegisterRoutedEvent("GotTouchCapture", RoutingStrategy.Bubble, typeof(EventHandler<TouchEventArgs>), typeof(Touch));

		// Token: 0x04001C6F RID: 7279
		internal static readonly RoutedEvent LostTouchCaptureEvent = EventManager.RegisterRoutedEvent("LostTouchCapture", RoutingStrategy.Bubble, typeof(EventHandler<TouchEventArgs>), typeof(Touch));

		// Token: 0x04001C70 RID: 7280
		internal static readonly RoutedEvent TouchEnterEvent = EventManager.RegisterRoutedEvent("TouchEnter", RoutingStrategy.Direct, typeof(EventHandler<TouchEventArgs>), typeof(Touch));

		// Token: 0x04001C71 RID: 7281
		internal static readonly RoutedEvent TouchLeaveEvent = EventManager.RegisterRoutedEvent("TouchLeave", RoutingStrategy.Direct, typeof(EventHandler<TouchEventArgs>), typeof(Touch));
	}
}

using System;

namespace System.Windows.Input
{
	// Token: 0x020004DF RID: 1247
	public class TouchPoint : IEquatable<TouchPoint>
	{
		// Token: 0x060032F0 RID: 13040 RVA: 0x00134772 File Offset: 0x00132D72
		public TouchPoint(TouchDevice device, Point position, Rect bounds, TouchAction action)
		{
			if (device == null)
			{
				throw new ArgumentNullException("device");
			}
			this.TouchDevice = device;
			this.Position = position;
			this.Bounds = bounds;
			this.Action = action;
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x060032F1 RID: 13041 RVA: 0x001347A5 File Offset: 0x00132DA5
		// (set) Token: 0x060032F2 RID: 13042 RVA: 0x001347AD File Offset: 0x00132DAD
		public TouchDevice TouchDevice { get; private set; }

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x060032F3 RID: 13043 RVA: 0x001347B6 File Offset: 0x00132DB6
		// (set) Token: 0x060032F4 RID: 13044 RVA: 0x001347BE File Offset: 0x00132DBE
		public Point Position { get; private set; }

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x060032F5 RID: 13045 RVA: 0x001347C7 File Offset: 0x00132DC7
		// (set) Token: 0x060032F6 RID: 13046 RVA: 0x001347CF File Offset: 0x00132DCF
		public Rect Bounds { get; private set; }

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x060032F7 RID: 13047 RVA: 0x001347D8 File Offset: 0x00132DD8
		public Size Size
		{
			get
			{
				return this.Bounds.Size;
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x060032F8 RID: 13048 RVA: 0x001347F3 File Offset: 0x00132DF3
		// (set) Token: 0x060032F9 RID: 13049 RVA: 0x001347FB File Offset: 0x00132DFB
		public TouchAction Action { get; private set; }

		// Token: 0x060032FA RID: 13050 RVA: 0x00134804 File Offset: 0x00132E04
		bool IEquatable<TouchPoint>.Equals(TouchPoint other)
		{
			return other != null && (other.TouchDevice == this.TouchDevice && other.Position == this.Position && other.Bounds == this.Bounds) && other.Action == this.Action;
		}
	}
}

using System;

namespace System.Windows.Input
{
	// Token: 0x02000381 RID: 897
	public static class StylusPointProperties
	{
		// Token: 0x04001817 RID: 6167
		public static readonly StylusPointProperty X = new StylusPointProperty(StylusPointPropertyIds.X, false);

		// Token: 0x04001818 RID: 6168
		public static readonly StylusPointProperty Y = new StylusPointProperty(StylusPointPropertyIds.Y, false);

		// Token: 0x04001819 RID: 6169
		public static readonly StylusPointProperty Z = new StylusPointProperty(StylusPointPropertyIds.Z, false);

		// Token: 0x0400181A RID: 6170
		public static readonly StylusPointProperty Width = new StylusPointProperty(StylusPointPropertyIds.Width, false);

		// Token: 0x0400181B RID: 6171
		public static readonly StylusPointProperty Height = new StylusPointProperty(StylusPointPropertyIds.Height, false);

		// Token: 0x0400181C RID: 6172
		public static readonly StylusPointProperty SystemTouch = new StylusPointProperty(StylusPointPropertyIds.SystemTouch, false);

		// Token: 0x0400181D RID: 6173
		public static readonly StylusPointProperty PacketStatus = new StylusPointProperty(StylusPointPropertyIds.PacketStatus, false);

		// Token: 0x0400181E RID: 6174
		public static readonly StylusPointProperty SerialNumber = new StylusPointProperty(StylusPointPropertyIds.SerialNumber, false);

		// Token: 0x0400181F RID: 6175
		public static readonly StylusPointProperty NormalPressure = new StylusPointProperty(StylusPointPropertyIds.NormalPressure, false);

		// Token: 0x04001820 RID: 6176
		public static readonly StylusPointProperty TangentPressure = new StylusPointProperty(StylusPointPropertyIds.TangentPressure, false);

		// Token: 0x04001821 RID: 6177
		public static readonly StylusPointProperty ButtonPressure = new StylusPointProperty(StylusPointPropertyIds.ButtonPressure, false);

		// Token: 0x04001822 RID: 6178
		public static readonly StylusPointProperty XTiltOrientation = new StylusPointProperty(StylusPointPropertyIds.XTiltOrientation, false);

		// Token: 0x04001823 RID: 6179
		public static readonly StylusPointProperty YTiltOrientation = new StylusPointProperty(StylusPointPropertyIds.YTiltOrientation, false);

		// Token: 0x04001824 RID: 6180
		public static readonly StylusPointProperty AzimuthOrientation = new StylusPointProperty(StylusPointPropertyIds.AzimuthOrientation, false);

		// Token: 0x04001825 RID: 6181
		public static readonly StylusPointProperty AltitudeOrientation = new StylusPointProperty(StylusPointPropertyIds.AltitudeOrientation, false);

		// Token: 0x04001826 RID: 6182
		public static readonly StylusPointProperty TwistOrientation = new StylusPointProperty(StylusPointPropertyIds.TwistOrientation, false);

		// Token: 0x04001827 RID: 6183
		public static readonly StylusPointProperty PitchRotation = new StylusPointProperty(StylusPointPropertyIds.PitchRotation, false);

		// Token: 0x04001828 RID: 6184
		public static readonly StylusPointProperty RollRotation = new StylusPointProperty(StylusPointPropertyIds.RollRotation, false);

		// Token: 0x04001829 RID: 6185
		public static readonly StylusPointProperty YawRotation = new StylusPointProperty(StylusPointPropertyIds.YawRotation, false);

		// Token: 0x0400182A RID: 6186
		public static readonly StylusPointProperty TipButton = new StylusPointProperty(StylusPointPropertyIds.TipButton, true);

		// Token: 0x0400182B RID: 6187
		public static readonly StylusPointProperty BarrelButton = new StylusPointProperty(StylusPointPropertyIds.BarrelButton, true);

		// Token: 0x0400182C RID: 6188
		public static readonly StylusPointProperty SecondaryTipButton = new StylusPointProperty(StylusPointPropertyIds.SecondaryTipButton, true);
	}
}

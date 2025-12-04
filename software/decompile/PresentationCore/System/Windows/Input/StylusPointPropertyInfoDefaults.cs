using System;

namespace System.Windows.Input
{
	// Token: 0x02000380 RID: 896
	internal static class StylusPointPropertyInfoDefaults
	{
		// Token: 0x06002503 RID: 9475 RVA: 0x00106550 File Offset: 0x00104B50
		internal static StylusPointPropertyInfo GetStylusPointPropertyInfoDefault(StylusPointProperty stylusPointProperty)
		{
			if (stylusPointProperty.Id == StylusPointPropertyIds.X)
			{
				return StylusPointPropertyInfoDefaults.X;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.Y)
			{
				return StylusPointPropertyInfoDefaults.Y;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.Z)
			{
				return StylusPointPropertyInfoDefaults.Z;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.Width)
			{
				return StylusPointPropertyInfoDefaults.Width;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.Height)
			{
				return StylusPointPropertyInfoDefaults.Height;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.SystemTouch)
			{
				return StylusPointPropertyInfoDefaults.SystemTouch;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.PacketStatus)
			{
				return StylusPointPropertyInfoDefaults.PacketStatus;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.SerialNumber)
			{
				return StylusPointPropertyInfoDefaults.SerialNumber;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.NormalPressure)
			{
				return StylusPointPropertyInfoDefaults.NormalPressure;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.TangentPressure)
			{
				return StylusPointPropertyInfoDefaults.TangentPressure;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.ButtonPressure)
			{
				return StylusPointPropertyInfoDefaults.ButtonPressure;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.XTiltOrientation)
			{
				return StylusPointPropertyInfoDefaults.XTiltOrientation;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.YTiltOrientation)
			{
				return StylusPointPropertyInfoDefaults.YTiltOrientation;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.AzimuthOrientation)
			{
				return StylusPointPropertyInfoDefaults.AzimuthOrientation;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.AltitudeOrientation)
			{
				return StylusPointPropertyInfoDefaults.AltitudeOrientation;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.TwistOrientation)
			{
				return StylusPointPropertyInfoDefaults.TwistOrientation;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.PitchRotation)
			{
				return StylusPointPropertyInfoDefaults.PitchRotation;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.RollRotation)
			{
				return StylusPointPropertyInfoDefaults.RollRotation;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.YawRotation)
			{
				return StylusPointPropertyInfoDefaults.YawRotation;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.TipButton)
			{
				return StylusPointPropertyInfoDefaults.TipButton;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.BarrelButton)
			{
				return StylusPointPropertyInfoDefaults.BarrelButton;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.SecondaryTipButton)
			{
				return StylusPointPropertyInfoDefaults.SecondaryTipButton;
			}
			if (stylusPointProperty.IsButton)
			{
				return StylusPointPropertyInfoDefaults.DefaultButton;
			}
			return StylusPointPropertyInfoDefaults.DefaultValue;
		}

		// Token: 0x040017FF RID: 6143
		internal static readonly StylusPointPropertyInfo X = new StylusPointPropertyInfo(StylusPointProperties.X, int.MinValue, int.MaxValue, StylusPointPropertyUnit.Centimeters, 1000f);

		// Token: 0x04001800 RID: 6144
		internal static readonly StylusPointPropertyInfo Y = new StylusPointPropertyInfo(StylusPointProperties.Y, int.MinValue, int.MaxValue, StylusPointPropertyUnit.Centimeters, 1000f);

		// Token: 0x04001801 RID: 6145
		internal static readonly StylusPointPropertyInfo Z = new StylusPointPropertyInfo(StylusPointProperties.Z, int.MinValue, int.MaxValue, StylusPointPropertyUnit.Centimeters, 1000f);

		// Token: 0x04001802 RID: 6146
		internal static readonly StylusPointPropertyInfo Width = new StylusPointPropertyInfo(StylusPointProperties.Width, int.MinValue, int.MaxValue, StylusPointPropertyUnit.Centimeters, 1000f);

		// Token: 0x04001803 RID: 6147
		internal static readonly StylusPointPropertyInfo Height = new StylusPointPropertyInfo(StylusPointProperties.Height, int.MinValue, int.MaxValue, StylusPointPropertyUnit.Centimeters, 1000f);

		// Token: 0x04001804 RID: 6148
		internal static readonly StylusPointPropertyInfo SystemTouch = new StylusPointPropertyInfo(StylusPointProperties.SystemTouch, 0, 1, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001805 RID: 6149
		internal static readonly StylusPointPropertyInfo PacketStatus = new StylusPointPropertyInfo(StylusPointProperties.PacketStatus, int.MinValue, int.MaxValue, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001806 RID: 6150
		internal static readonly StylusPointPropertyInfo SerialNumber = new StylusPointPropertyInfo(StylusPointProperties.SerialNumber, int.MinValue, int.MaxValue, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001807 RID: 6151
		internal static readonly StylusPointPropertyInfo NormalPressure = new StylusPointPropertyInfo(StylusPointProperties.NormalPressure, 0, 1023, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001808 RID: 6152
		internal static readonly StylusPointPropertyInfo TangentPressure = new StylusPointPropertyInfo(StylusPointProperties.TangentPressure, 0, 1023, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001809 RID: 6153
		internal static readonly StylusPointPropertyInfo ButtonPressure = new StylusPointPropertyInfo(StylusPointProperties.ButtonPressure, 0, 1023, StylusPointPropertyUnit.None, 1f);

		// Token: 0x0400180A RID: 6154
		internal static readonly StylusPointPropertyInfo XTiltOrientation = new StylusPointPropertyInfo(StylusPointProperties.XTiltOrientation, 0, 3600, StylusPointPropertyUnit.Degrees, 10f);

		// Token: 0x0400180B RID: 6155
		internal static readonly StylusPointPropertyInfo YTiltOrientation = new StylusPointPropertyInfo(StylusPointProperties.YTiltOrientation, 0, 3600, StylusPointPropertyUnit.Degrees, 10f);

		// Token: 0x0400180C RID: 6156
		internal static readonly StylusPointPropertyInfo AzimuthOrientation = new StylusPointPropertyInfo(StylusPointProperties.AzimuthOrientation, 0, 3600, StylusPointPropertyUnit.Degrees, 10f);

		// Token: 0x0400180D RID: 6157
		internal static readonly StylusPointPropertyInfo AltitudeOrientation = new StylusPointPropertyInfo(StylusPointProperties.AltitudeOrientation, -900, 900, StylusPointPropertyUnit.Degrees, 10f);

		// Token: 0x0400180E RID: 6158
		internal static readonly StylusPointPropertyInfo TwistOrientation = new StylusPointPropertyInfo(StylusPointProperties.TwistOrientation, 0, 3600, StylusPointPropertyUnit.Degrees, 10f);

		// Token: 0x0400180F RID: 6159
		internal static readonly StylusPointPropertyInfo PitchRotation = new StylusPointPropertyInfo(StylusPointProperties.PitchRotation, int.MinValue, int.MaxValue, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001810 RID: 6160
		internal static readonly StylusPointPropertyInfo RollRotation = new StylusPointPropertyInfo(StylusPointProperties.RollRotation, int.MinValue, int.MaxValue, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001811 RID: 6161
		internal static readonly StylusPointPropertyInfo YawRotation = new StylusPointPropertyInfo(StylusPointProperties.YawRotation, int.MinValue, int.MaxValue, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001812 RID: 6162
		internal static readonly StylusPointPropertyInfo TipButton = new StylusPointPropertyInfo(StylusPointProperties.TipButton, 0, 1, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001813 RID: 6163
		internal static readonly StylusPointPropertyInfo BarrelButton = new StylusPointPropertyInfo(StylusPointProperties.BarrelButton, 0, 1, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001814 RID: 6164
		internal static readonly StylusPointPropertyInfo SecondaryTipButton = new StylusPointPropertyInfo(StylusPointProperties.SecondaryTipButton, 0, 1, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001815 RID: 6165
		internal static readonly StylusPointPropertyInfo DefaultValue = new StylusPointPropertyInfo(new StylusPointProperty(Guid.NewGuid(), false), int.MinValue, int.MaxValue, StylusPointPropertyUnit.None, 1f);

		// Token: 0x04001816 RID: 6166
		internal static readonly StylusPointPropertyInfo DefaultButton = new StylusPointPropertyInfo(new StylusPointProperty(Guid.NewGuid(), true), 0, 1, StylusPointPropertyUnit.None, 1f);
	}
}

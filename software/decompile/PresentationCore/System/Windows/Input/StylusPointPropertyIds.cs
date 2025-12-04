using System;
using System.Collections.Generic;

namespace System.Windows.Input
{
	// Token: 0x02000379 RID: 889
	internal static class StylusPointPropertyIds
	{
		// Token: 0x060024F7 RID: 9463 RVA: 0x00105B04 File Offset: 0x00104104
		internal static Guid GetKnownGuid(StylusPointPropertyIds.HidUsagePage page, StylusPointPropertyIds.HidUsage usage)
		{
			Guid empty = Guid.Empty;
			Dictionary<StylusPointPropertyIds.HidUsage, Guid> dictionary = null;
			if (StylusPointPropertyIds._hidToGuidMap.TryGetValue(page, out dictionary))
			{
				dictionary.TryGetValue(usage, out empty);
			}
			return empty;
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x00105B34 File Offset: 0x00104134
		internal static bool IsKnownId(Guid guid)
		{
			return guid == StylusPointPropertyIds.X || guid == StylusPointPropertyIds.Y || guid == StylusPointPropertyIds.Z || guid == StylusPointPropertyIds.Width || guid == StylusPointPropertyIds.Height || guid == StylusPointPropertyIds.SystemTouch || guid == StylusPointPropertyIds.PacketStatus || guid == StylusPointPropertyIds.SerialNumber || guid == StylusPointPropertyIds.NormalPressure || guid == StylusPointPropertyIds.TangentPressure || guid == StylusPointPropertyIds.ButtonPressure || guid == StylusPointPropertyIds.XTiltOrientation || guid == StylusPointPropertyIds.YTiltOrientation || guid == StylusPointPropertyIds.AzimuthOrientation || guid == StylusPointPropertyIds.AltitudeOrientation || guid == StylusPointPropertyIds.TwistOrientation || guid == StylusPointPropertyIds.PitchRotation || guid == StylusPointPropertyIds.RollRotation || guid == StylusPointPropertyIds.YawRotation || guid == StylusPointPropertyIds.TipButton || guid == StylusPointPropertyIds.BarrelButton || guid == StylusPointPropertyIds.SecondaryTipButton;
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x00105C88 File Offset: 0x00104288
		internal static string GetStringRepresentation(Guid guid)
		{
			if (guid == StylusPointPropertyIds.X)
			{
				return "X";
			}
			if (guid == StylusPointPropertyIds.Y)
			{
				return "Y";
			}
			if (guid == StylusPointPropertyIds.Z)
			{
				return "Z";
			}
			if (guid == StylusPointPropertyIds.Width)
			{
				return "Width";
			}
			if (guid == StylusPointPropertyIds.Height)
			{
				return "Height";
			}
			if (guid == StylusPointPropertyIds.SystemTouch)
			{
				return "SystemTouch";
			}
			if (guid == StylusPointPropertyIds.PacketStatus)
			{
				return "PacketStatus";
			}
			if (guid == StylusPointPropertyIds.SerialNumber)
			{
				return "SerialNumber";
			}
			if (guid == StylusPointPropertyIds.NormalPressure)
			{
				return "NormalPressure";
			}
			if (guid == StylusPointPropertyIds.TangentPressure)
			{
				return "TangentPressure";
			}
			if (guid == StylusPointPropertyIds.ButtonPressure)
			{
				return "ButtonPressure";
			}
			if (guid == StylusPointPropertyIds.XTiltOrientation)
			{
				return "XTiltOrientation";
			}
			if (guid == StylusPointPropertyIds.YTiltOrientation)
			{
				return "YTiltOrientation";
			}
			if (guid == StylusPointPropertyIds.AzimuthOrientation)
			{
				return "AzimuthOrientation";
			}
			if (guid == StylusPointPropertyIds.AltitudeOrientation)
			{
				return "AltitudeOrientation";
			}
			if (guid == StylusPointPropertyIds.TwistOrientation)
			{
				return "TwistOrientation";
			}
			if (guid == StylusPointPropertyIds.PitchRotation)
			{
				return "PitchRotation";
			}
			if (guid == StylusPointPropertyIds.RollRotation)
			{
				return "RollRotation";
			}
			if (guid == StylusPointPropertyIds.AltitudeOrientation)
			{
				return "AltitudeOrientation";
			}
			if (guid == StylusPointPropertyIds.YawRotation)
			{
				return "YawRotation";
			}
			if (guid == StylusPointPropertyIds.TipButton)
			{
				return "TipButton";
			}
			if (guid == StylusPointPropertyIds.BarrelButton)
			{
				return "BarrelButton";
			}
			if (guid == StylusPointPropertyIds.SecondaryTipButton)
			{
				return "SecondaryTipButton";
			}
			return "Unknown";
		}

		// Token: 0x060024FA RID: 9466 RVA: 0x00105E4F File Offset: 0x0010444F
		internal static bool IsKnownButton(Guid guid)
		{
			return guid == StylusPointPropertyIds.TipButton || guid == StylusPointPropertyIds.BarrelButton || guid == StylusPointPropertyIds.SecondaryTipButton;
		}

		// Token: 0x040017AC RID: 6060
		public static readonly Guid X = new Guid(1502243471, 21184, 19360, 147, 175, 175, 53, 116, 17, 165, 97);

		// Token: 0x040017AD RID: 6061
		public static readonly Guid Y = new Guid(3040845685U, 1248, 17560, 167, 238, 195, 13, 187, 90, 144, 17);

		// Token: 0x040017AE RID: 6062
		public static readonly Guid Z = new Guid(1935334192, 3771, 18312, 160, 228, 15, 49, 100, 144, 5, 93);

		// Token: 0x040017AF RID: 6063
		public static readonly Guid Width = new Guid(3131828557U, 10002, 18677, 190, 157, 143, 139, 94, 160, 113, 26);

		// Token: 0x040017B0 RID: 6064
		public static readonly Guid Height = new Guid(3860355282U, 58439, 16920, 157, 63, 24, 134, 92, 32, 61, 244);

		// Token: 0x040017B1 RID: 6065
		public static readonly Guid SystemTouch = new Guid(3875981316U, 22512, 20224, 138, 12, 133, 61, 87, 120, 155, 233);

		// Token: 0x040017B2 RID: 6066
		public static readonly Guid PacketStatus = new Guid(1846413247U, 45031, 19703, 135, 209, 175, 100, 70, 32, 132, 24);

		// Token: 0x040017B3 RID: 6067
		public static readonly Guid SerialNumber = new Guid(2024282966, 2357, 17555, 186, 174, 0, 84, 26, 138, 22, 196);

		// Token: 0x040017B4 RID: 6068
		public static readonly Guid NormalPressure = new Guid(1929859117U, 63988, 19992, 179, 242, 44, 225, 177, 163, 97, 12);

		// Token: 0x040017B5 RID: 6069
		public static readonly Guid TangentPressure = new Guid(1839483019, 21060, 16876, 144, 91, 50, 216, 154, 184, 8, 9);

		// Token: 0x040017B6 RID: 6070
		public static readonly Guid ButtonPressure = new Guid(2340417476U, 38570, 19454, 172, 38, 138, 95, 11, 224, 123, 245);

		// Token: 0x040017B7 RID: 6071
		public static readonly Guid XTiltOrientation = new Guid(2832235322U, 35824, 16560, 149, 169, 184, 10, 107, 183, 135, 191);

		// Token: 0x040017B8 RID: 6072
		public static readonly Guid YTiltOrientation = new Guid(244523913, 7543, 17327, 172, 0, 91, 149, 13, 109, 75, 45);

		// Token: 0x040017B9 RID: 6073
		public static readonly Guid AzimuthOrientation = new Guid(43066292U, 34856, 16651, 178, 80, 160, 83, 101, 149, 229, 220);

		// Token: 0x040017BA RID: 6074
		public static readonly Guid AltitudeOrientation = new Guid(2195637703U, 63162, 18694, 137, 79, 102, 214, 141, 252, 69, 108);

		// Token: 0x040017BB RID: 6075
		public static readonly Guid TwistOrientation = new Guid(221399392, 5042, 16868, 172, 230, 122, 233, 212, 61, 45, 59);

		// Token: 0x040017BC RID: 6076
		public static readonly Guid PitchRotation = new Guid(2138986423U, 48695, 19425, 163, 86, 122, 132, 22, 14, 24, 147);

		// Token: 0x040017BD RID: 6077
		public static readonly Guid RollRotation = new Guid(1566400086, 27561, 19547, 159, 176, 133, 28, 145, 113, 78, 86);

		// Token: 0x040017BE RID: 6078
		public static readonly Guid YawRotation = new Guid(1787074944, 31802, 17847, 170, 130, 144, 162, 98, 149, 14, 137);

		// Token: 0x040017BF RID: 6079
		public static readonly Guid TipButton = new Guid(59851731, 30923, 17564, 168, 231, 103, 209, 136, 100, 195, 50);

		// Token: 0x040017C0 RID: 6080
		public static readonly Guid BarrelButton = new Guid(4034003752U, 26171, 16783, 133, 166, 149, 49, 174, 62, 205, 250);

		// Token: 0x040017C1 RID: 6081
		public static readonly Guid SecondaryTipButton = new Guid(1735669634, 3813, 16794, 161, 43, 39, 58, 158, 192, 143, 61);

		// Token: 0x040017C2 RID: 6082
		private static Dictionary<StylusPointPropertyIds.HidUsagePage, Dictionary<StylusPointPropertyIds.HidUsage, Guid>> _hidToGuidMap = new Dictionary<StylusPointPropertyIds.HidUsagePage, Dictionary<StylusPointPropertyIds.HidUsage, Guid>>
		{
			{
				StylusPointPropertyIds.HidUsagePage.Generic,
				new Dictionary<StylusPointPropertyIds.HidUsage, Guid>
				{
					{
						StylusPointPropertyIds.HidUsage.TipPressure,
						StylusPointPropertyIds.X
					},
					{
						StylusPointPropertyIds.HidUsage.BarrelPressure,
						StylusPointPropertyIds.Y
					},
					{
						StylusPointPropertyIds.HidUsage.Z,
						StylusPointPropertyIds.Z
					}
				}
			},
			{
				StylusPointPropertyIds.HidUsagePage.Digitizer,
				new Dictionary<StylusPointPropertyIds.HidUsage, Guid>
				{
					{
						StylusPointPropertyIds.HidUsage.Width,
						StylusPointPropertyIds.Width
					},
					{
						StylusPointPropertyIds.HidUsage.Height,
						StylusPointPropertyIds.Height
					},
					{
						StylusPointPropertyIds.HidUsage.TouchConfidence,
						StylusPointPropertyIds.SystemTouch
					},
					{
						StylusPointPropertyIds.HidUsage.TipPressure,
						StylusPointPropertyIds.NormalPressure
					},
					{
						StylusPointPropertyIds.HidUsage.BarrelPressure,
						StylusPointPropertyIds.ButtonPressure
					},
					{
						StylusPointPropertyIds.HidUsage.XTilt,
						StylusPointPropertyIds.XTiltOrientation
					},
					{
						StylusPointPropertyIds.HidUsage.YTilt,
						StylusPointPropertyIds.YTiltOrientation
					},
					{
						StylusPointPropertyIds.HidUsage.Azimuth,
						StylusPointPropertyIds.AzimuthOrientation
					},
					{
						StylusPointPropertyIds.HidUsage.Altitude,
						StylusPointPropertyIds.AltitudeOrientation
					},
					{
						StylusPointPropertyIds.HidUsage.Twist,
						StylusPointPropertyIds.TwistOrientation
					},
					{
						StylusPointPropertyIds.HidUsage.TipSwitch,
						StylusPointPropertyIds.TipButton
					},
					{
						StylusPointPropertyIds.HidUsage.SecondaryTipSwitch,
						StylusPointPropertyIds.SecondaryTipButton
					},
					{
						StylusPointPropertyIds.HidUsage.BarrelSwitch,
						StylusPointPropertyIds.BarrelButton
					},
					{
						StylusPointPropertyIds.HidUsage.TransducerSerialNumber,
						StylusPointPropertyIds.SerialNumber
					}
				}
			}
		};

		// Token: 0x02000514 RID: 1300
		internal enum HidUsagePage
		{
			// Token: 0x040022A3 RID: 8867
			Undefined,
			// Token: 0x040022A4 RID: 8868
			Generic,
			// Token: 0x040022A5 RID: 8869
			Simulation,
			// Token: 0x040022A6 RID: 8870
			Vr,
			// Token: 0x040022A7 RID: 8871
			Sport,
			// Token: 0x040022A8 RID: 8872
			Game,
			// Token: 0x040022A9 RID: 8873
			Keyboard = 7,
			// Token: 0x040022AA RID: 8874
			Led,
			// Token: 0x040022AB RID: 8875
			Button,
			// Token: 0x040022AC RID: 8876
			Ordinal,
			// Token: 0x040022AD RID: 8877
			Telephony,
			// Token: 0x040022AE RID: 8878
			Consumer,
			// Token: 0x040022AF RID: 8879
			Digitizer,
			// Token: 0x040022B0 RID: 8880
			Unicode = 16,
			// Token: 0x040022B1 RID: 8881
			Alphanumeric = 20,
			// Token: 0x040022B2 RID: 8882
			BarcodeScanner = 140,
			// Token: 0x040022B3 RID: 8883
			WeighingDevice,
			// Token: 0x040022B4 RID: 8884
			MagneticStripeReader,
			// Token: 0x040022B5 RID: 8885
			CameraControl = 144,
			// Token: 0x040022B6 RID: 8886
			MicrosoftBluetoothHandsfree = 65523
		}

		// Token: 0x02000515 RID: 1301
		internal enum HidUsage
		{
			// Token: 0x040022B8 RID: 8888
			TipPressure = 48,
			// Token: 0x040022B9 RID: 8889
			X = 48,
			// Token: 0x040022BA RID: 8890
			BarrelPressure,
			// Token: 0x040022BB RID: 8891
			Y = 49,
			// Token: 0x040022BC RID: 8892
			Z,
			// Token: 0x040022BD RID: 8893
			XTilt = 61,
			// Token: 0x040022BE RID: 8894
			YTilt,
			// Token: 0x040022BF RID: 8895
			Azimuth,
			// Token: 0x040022C0 RID: 8896
			Altitude,
			// Token: 0x040022C1 RID: 8897
			Twist,
			// Token: 0x040022C2 RID: 8898
			TipSwitch,
			// Token: 0x040022C3 RID: 8899
			SecondaryTipSwitch,
			// Token: 0x040022C4 RID: 8900
			BarrelSwitch,
			// Token: 0x040022C5 RID: 8901
			TouchConfidence = 71,
			// Token: 0x040022C6 RID: 8902
			Width,
			// Token: 0x040022C7 RID: 8903
			Height,
			// Token: 0x040022C8 RID: 8904
			TransducerSerialNumber = 91
		}
	}
}

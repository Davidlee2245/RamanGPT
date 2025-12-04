using System;
using System.Drawing;
using System.Windows.Forms;
using Arction.WinForms.Charting;

namespace RAON_Spec
{
	// Token: 0x02000008 RID: 8
	public class Constants
	{
		// Token: 0x06000250 RID: 592 RVA: 0x0001392C File Offset: 0x00011B2C
		public static SeriesMarkerPointShapeStyle GetMarkerShape()
		{
			return new SeriesMarkerPointShapeStyle(null, SeriesMarkerPointShape.Circle, Color.Red, Color.Transparent, Color.Transparent, Color.Cyan, 5f, 5f, 2f, 0f, 0f, GradientFillPoint.Linear, Direction.Right, null);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00013974 File Offset: 0x00011B74
		public static DateTime Delay(int MS)
		{
			DateTime ThisMoment = DateTime.Now;
			TimeSpan duration = new TimeSpan(0, 0, 0, 0, MS);
			DateTime AfterWards = ThisMoment.Add(duration);
			while (AfterWards >= ThisMoment)
			{
				Application.DoEvents();
				ThisMoment = DateTime.Now;
			}
			return DateTime.Now;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000139B8 File Offset: 0x00011BB8
		// Note: this type is marked as 'beforefieldinit'.
		static Constants()
		{
			float[][] array = new float[2][];
			array[0] = new float[3];
			int num = 1;
			float[] array2 = new float[3];
			array2[1] = 1f;
			array[num] = array2;
			Constants.fColorG = array;
			float[][] array3 = new float[2][];
			array3[0] = new float[3];
			int num2 = 1;
			float[] array4 = new float[3];
			array4[0] = 1f;
			array3[num2] = array4;
			Constants.fColorB = array3;
			float[][] array5 = new float[2][];
			array5[0] = new float[3];
			int num3 = 1;
			float[] array6 = new float[3];
			array6[0] = 1f;
			array6[1] = 1f;
			array5[num3] = array6;
			Constants.fColorC = array5;
			Constants.fColorM = new float[][]
			{
				new float[3],
				new float[]
				{
					1f,
					0f,
					1f
				}
			};
			Constants.fColorY = new float[][]
			{
				new float[3],
				new float[]
				{
					0f,
					1f,
					1f
				}
			};
			float[][] array7 = new float[5][];
			int num4 = 0;
			float[] array8 = new float[3];
			array8[0] = 1f;
			array7[num4] = array8;
			int num5 = 1;
			float[] array9 = new float[3];
			array9[0] = 1f;
			array9[1] = 1f;
			array7[num5] = array9;
			int num6 = 2;
			float[] array10 = new float[3];
			array10[1] = 1f;
			array7[num6] = array10;
			array7[3] = new float[]
			{
				0f,
				1f,
				1f
			};
			array7[4] = new float[]
			{
				0f,
				0f,
				1f
			};
			Constants.fColorA = array7;
			Constants.colorTables = new float[][][]
			{
				Constants.fColorK,
				Constants.fColorR,
				Constants.fColorG,
				Constants.fColorB,
				Constants.fColorC,
				Constants.fColorM,
				Constants.fColorY,
				Constants.fColorA
			};
		}

		// Token: 0x0400021D RID: 541
		public const string TITLE = "RAON-Spec";

		// Token: 0x0400021E RID: 542
		public const string PASSWORD = "nostprism";

		// Token: 0x0400021F RID: 543
		public static PointShapeStyle markerShape = new PointShapeStyle(null, Shape.Circle, Color.Red, Color.Transparent, Color.Transparent, Color.Cyan, 5f, 5f, 2f, 0f, 0f, GradientFillPoint.Linear, Direction.Right, null);

		// Token: 0x04000220 RID: 544
		public static Color[] colorsPastel = new Color[]
		{
			Color.FromArgb(50, Color.SkyBlue),
			Color.FromArgb(50, Color.LimeGreen),
			Color.FromArgb(50, Color.MediumOrchid),
			Color.FromArgb(50, Color.LightCoral),
			Color.FromArgb(50, Color.SteelBlue),
			Color.FromArgb(50, Color.YellowGreen),
			Color.FromArgb(50, Color.Turquoise),
			Color.FromArgb(50, Color.HotPink),
			Color.FromArgb(50, Color.Khaki),
			Color.FromArgb(50, Color.Tan),
			Color.FromArgb(50, Color.DarkSeaGreen),
			Color.FromArgb(50, Color.CornflowerBlue),
			Color.FromArgb(50, Color.Plum),
			Color.FromArgb(50, Color.CadetBlue),
			Color.FromArgb(50, Color.PeachPuff),
			Color.FromArgb(50, Color.LightSalmon)
		};

		// Token: 0x04000221 RID: 545
		public static float[][] fColorK = new float[][]
		{
			new float[3],
			new float[]
			{
				1f,
				1f,
				1f
			}
		};

		// Token: 0x04000222 RID: 546
		public static float[][] fColorR = new float[][]
		{
			new float[3],
			new float[]
			{
				0f,
				0f,
				1f
			}
		};

		// Token: 0x04000223 RID: 547
		public static float[][] fColorG;

		// Token: 0x04000224 RID: 548
		public static float[][] fColorB;

		// Token: 0x04000225 RID: 549
		public static float[][] fColorC;

		// Token: 0x04000226 RID: 550
		public static float[][] fColorM;

		// Token: 0x04000227 RID: 551
		public static float[][] fColorY;

		// Token: 0x04000228 RID: 552
		public static float[][] fColorA;

		// Token: 0x04000229 RID: 553
		public static float[][][] colorTables;

		// Token: 0x0200004E RID: 78
		public enum DATA_TYPE
		{
			// Token: 0x04000777 RID: 1911
			SINGLE,
			// Token: 0x04000778 RID: 1912
			IMAGE,
			// Token: 0x04000779 RID: 1913
			MULTI_TRACK,
			// Token: 0x0400077A RID: 1914
			KINETIC_SINGLE,
			// Token: 0x0400077B RID: 1915
			KINETIC_IMAGE,
			// Token: 0x0400077C RID: 1916
			KINETIC_MULTI_TRACK,
			// Token: 0x0400077D RID: 1917
			SPECTRUM_SCANNING,
			// Token: 0x0400077E RID: 1918
			HRS_SCANNING,
			// Token: 0x0400077F RID: 1919
			Z_SCANNING,
			// Token: 0x04000780 RID: 1920
			MULTI_POINTS_SCANNING,
			// Token: 0x04000781 RID: 1921
			MAPPING_2D,
			// Token: 0x04000782 RID: 1922
			MAPPING_3D
		}

		// Token: 0x0200004F RID: 79
		public enum MAPDATA_TARGET
		{
			// Token: 0x04000784 RID: 1924
			PEAK,
			// Token: 0x04000785 RID: 1925
			FWHM,
			// Token: 0x04000786 RID: 1926
			INTEGRAL,
			// Token: 0x04000787 RID: 1927
			WAVELENGTH
		}

		// Token: 0x02000050 RID: 80
		public enum MAPPING_STATUS
		{
			// Token: 0x04000789 RID: 1929
			POSITION_INITIALIZING,
			// Token: 0x0400078A RID: 1930
			ACQUIRE,
			// Token: 0x0400078B RID: 1931
			DATA_PROCESSING,
			// Token: 0x0400078C RID: 1932
			MOVE_X_AXIS,
			// Token: 0x0400078D RID: 1933
			MOVE_Y_AXIS,
			// Token: 0x0400078E RID: 1934
			MOVE_Z_AXIS,
			// Token: 0x0400078F RID: 1935
			DONE
		}

		// Token: 0x02000051 RID: 81
		public enum BACKSUB_METHOD
		{
			// Token: 0x04000791 RID: 1937
			POLYFIT,
			// Token: 0x04000792 RID: 1938
			MDE,
			// Token: 0x04000793 RID: 1939
			MANUAL,
			// Token: 0x04000794 RID: 1940
			FILE,
			// Token: 0x04000795 RID: 1941
			CURRENT
		}

		// Token: 0x02000052 RID: 82
		public enum SMOOTH_METHOD
		{
			// Token: 0x04000797 RID: 1943
			SAV_GORAY,
			// Token: 0x04000798 RID: 1944
			MOV_AVG,
			// Token: 0x04000799 RID: 1945
			MEDIAN
		}

		// Token: 0x02000053 RID: 83
		public enum OPERATOR
		{
			// Token: 0x0400079B RID: 1947
			ADD,
			// Token: 0x0400079C RID: 1948
			SUB,
			// Token: 0x0400079D RID: 1949
			MULTIPLY,
			// Token: 0x0400079E RID: 1950
			DIVIDE
		}

		// Token: 0x02000054 RID: 84
		public enum XAXIS_UNIT
		{
			// Token: 0x040007A0 RID: 1952
			WAVELENGTH,
			// Token: 0x040007A1 RID: 1953
			RAMAN_SHIFT,
			// Token: 0x040007A2 RID: 1954
			ELECTRONVOLT,
			// Token: 0x040007A3 RID: 1955
			INDEX
		}

		// Token: 0x02000055 RID: 85
		public enum CHART_UPDATE_TYPE
		{
			// Token: 0x040007A5 RID: 1957
			SPECTRUM,
			// Token: 0x040007A6 RID: 1958
			FIND_PEAK,
			// Token: 0x040007A7 RID: 1959
			BACKGROUND,
			// Token: 0x040007A8 RID: 1960
			BACK_SUB,
			// Token: 0x040007A9 RID: 1961
			SMOOTH_VIEW,
			// Token: 0x040007AA RID: 1962
			SMOOTH,
			// Token: 0x040007AB RID: 1963
			ADD_ROI,
			// Token: 0x040007AC RID: 1964
			REMOVE_ROI
		}
	}
}

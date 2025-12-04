using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace MS.Internal.Media
{
	// Token: 0x020001DF RID: 479
	internal static class XamlSerializationHelper
	{
		// Token: 0x06001795 RID: 6037 RVA: 0x000C9DFC File Offset: 0x000C83FC
		[FriendAccessAllowed]
		internal static bool SerializePoint3D(BinaryWriter writer, string stringValues)
		{
			Point3DCollection point3DCollection = Point3DCollection.Parse(stringValues);
			writer.Write((uint)point3DCollection.Count);
			for (int i = 0; i < point3DCollection.Count; i++)
			{
				Point3D point3D = point3DCollection[i];
				XamlSerializationHelper.WriteDouble(writer, point3D.X);
				XamlSerializationHelper.WriteDouble(writer, point3D.Y);
				XamlSerializationHelper.WriteDouble(writer, point3D.Z);
			}
			return true;
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x000C9E60 File Offset: 0x000C8460
		[FriendAccessAllowed]
		internal static bool SerializeVector3D(BinaryWriter writer, string stringValues)
		{
			Vector3DCollection vector3DCollection = Vector3DCollection.Parse(stringValues);
			writer.Write((uint)vector3DCollection.Count);
			for (int i = 0; i < vector3DCollection.Count; i++)
			{
				Vector3D vector3D = vector3DCollection[i];
				XamlSerializationHelper.WriteDouble(writer, vector3D.X);
				XamlSerializationHelper.WriteDouble(writer, vector3D.Y);
				XamlSerializationHelper.WriteDouble(writer, vector3D.Z);
			}
			return true;
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x000C9EC4 File Offset: 0x000C84C4
		[FriendAccessAllowed]
		internal static bool SerializePoint(BinaryWriter writer, string stringValue)
		{
			PointCollection pointCollection = PointCollection.Parse(stringValue);
			writer.Write((uint)pointCollection.Count);
			for (int i = 0; i < pointCollection.Count; i++)
			{
				Point point = pointCollection[i];
				XamlSerializationHelper.WriteDouble(writer, point.X);
				XamlSerializationHelper.WriteDouble(writer, point.Y);
			}
			return true;
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x000C9F18 File Offset: 0x000C8518
		internal static void WriteDouble(BinaryWriter writer, double value)
		{
			if (value == 0.0)
			{
				writer.Write(1);
				return;
			}
			if (value == 1.0)
			{
				writer.Write(2);
				return;
			}
			if (value == -1.0)
			{
				writer.Write(3);
				return;
			}
			int value2 = 0;
			if (XamlSerializationHelper.CanConvertToInteger(value, ref value2))
			{
				writer.Write(4);
				writer.Write(value2);
				return;
			}
			writer.Write(5);
			writer.Write(value);
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x000C9F8C File Offset: 0x000C858C
		internal static double ReadDouble(BinaryReader reader)
		{
			switch (reader.ReadByte())
			{
			case 1:
				return 0.0;
			case 2:
				return 1.0;
			case 3:
				return -1.0;
			case 4:
				return XamlSerializationHelper.ReadScaledInteger(reader);
			case 5:
				return reader.ReadDouble();
			default:
				throw new ArgumentException(SR.Get("FloatUnknownBamlType"));
			}
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x000C9FF9 File Offset: 0x000C85F9
		internal static double ReadScaledInteger(BinaryReader reader)
		{
			return (double)reader.ReadInt32() * 1E-06;
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x000CA00C File Offset: 0x000C860C
		internal static bool CanConvertToInteger(double doubleValue, ref int intValue)
		{
			double num = doubleValue * 1000000.0;
			double num2 = Math.Floor(num);
			if (num2 > 2147483647.0 || num2 < -2147483648.0)
			{
				return false;
			}
			if (num - num2 > 5E-324)
			{
				return false;
			}
			intValue = (int)num;
			return true;
		}

		// Token: 0x04000E73 RID: 3699
		private const double scaleFactor = 1000000.0;

		// Token: 0x04000E74 RID: 3700
		private const double inverseScaleFactor = 1E-06;

		// Token: 0x020001E8 RID: 488
		internal enum SerializationFloatType : byte
		{
			// Token: 0x04000EB8 RID: 3768
			Unknown,
			// Token: 0x04000EB9 RID: 3769
			Zero,
			// Token: 0x04000EBA RID: 3770
			One,
			// Token: 0x04000EBB RID: 3771
			MinusOne,
			// Token: 0x04000EBC RID: 3772
			ScaledInteger,
			// Token: 0x04000EBD RID: 3773
			Double,
			// Token: 0x04000EBE RID: 3774
			Other
		}
	}
}

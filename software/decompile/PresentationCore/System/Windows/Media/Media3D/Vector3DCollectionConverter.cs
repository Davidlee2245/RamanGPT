using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000747 RID: 1863
	public sealed class Vector3DCollectionConverter : TypeConverter
	{
		// Token: 0x06004835 RID: 18485 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004836 RID: 18486 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06004837 RID: 18487 RVA: 0x001781C8 File Offset: 0x001767C8
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Vector3DCollection.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06004838 RID: 18488 RVA: 0x001781FC File Offset: 0x001767FC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Vector3DCollection)
			{
				Vector3DCollection vector3DCollection = (Vector3DCollection)value;
				if (destinationType == typeof(string))
				{
					return vector3DCollection.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000740 RID: 1856
	public sealed class Point3DCollectionConverter : TypeConverter
	{
		// Token: 0x06004811 RID: 18449 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004812 RID: 18450 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06004813 RID: 18451 RVA: 0x00177D6C File Offset: 0x0017636C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Point3DCollection.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06004814 RID: 18452 RVA: 0x00177DA0 File Offset: 0x001763A0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Point3DCollection)
			{
				Point3DCollection point3DCollection = (Point3DCollection)value;
				if (destinationType == typeof(string))
				{
					return point3DCollection.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

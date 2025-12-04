using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000741 RID: 1857
	public sealed class Point3DConverter : TypeConverter
	{
		// Token: 0x06004816 RID: 18454 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004817 RID: 18455 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06004818 RID: 18456 RVA: 0x00177DF0 File Offset: 0x001763F0
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Point3D.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06004819 RID: 18457 RVA: 0x00177E28 File Offset: 0x00176428
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Point3D)
			{
				Point3D point3D = (Point3D)value;
				if (destinationType == typeof(string))
				{
					return point3D.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

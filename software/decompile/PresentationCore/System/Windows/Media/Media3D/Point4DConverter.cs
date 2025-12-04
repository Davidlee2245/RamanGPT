using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000742 RID: 1858
	public sealed class Point4DConverter : TypeConverter
	{
		// Token: 0x0600481B RID: 18459 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x0600481C RID: 18460 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x0600481D RID: 18461 RVA: 0x00177E78 File Offset: 0x00176478
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Point4D.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600481E RID: 18462 RVA: 0x00177EB0 File Offset: 0x001764B0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Point4D)
			{
				Point4D point4D = (Point4D)value;
				if (destinationType == typeof(string))
				{
					return point4D.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows
{
	// Token: 0x0200015E RID: 350
	public sealed class PointConverter : TypeConverter
	{
		// Token: 0x06000D23 RID: 3363 RVA: 0x00050D47 File Offset: 0x0004F347
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00050D65 File Offset: 0x0004F365
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x00051090 File Offset: 0x0004F690
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Point.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x000510C8 File Offset: 0x0004F6C8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Point)
			{
				Point point = (Point)value;
				if (destinationType == typeof(string))
				{
					return point.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

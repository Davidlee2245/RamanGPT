using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media
{
	// Token: 0x020006F2 RID: 1778
	public sealed class PointCollectionConverter : TypeConverter
	{
		// Token: 0x060044A0 RID: 17568 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060044A1 RID: 17569 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060044A2 RID: 17570 RVA: 0x0016E1B0 File Offset: 0x0016C7B0
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return PointCollection.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060044A3 RID: 17571 RVA: 0x0016E1E4 File Offset: 0x0016C7E4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is PointCollection)
			{
				PointCollection pointCollection = (PointCollection)value;
				if (destinationType == typeof(string))
				{
					return pointCollection.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

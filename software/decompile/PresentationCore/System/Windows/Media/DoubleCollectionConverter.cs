using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media
{
	// Token: 0x020006EB RID: 1771
	public sealed class DoubleCollectionConverter : TypeConverter
	{
		// Token: 0x06004480 RID: 17536 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004481 RID: 17537 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06004482 RID: 17538 RVA: 0x0016DC0C File Offset: 0x0016C20C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return DoubleCollection.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06004483 RID: 17539 RVA: 0x0016DC40 File Offset: 0x0016C240
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is DoubleCollection)
			{
				DoubleCollection doubleCollection = (DoubleCollection)value;
				if (destinationType == typeof(string))
				{
					return doubleCollection.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

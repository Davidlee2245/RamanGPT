using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media
{
	// Token: 0x020006F8 RID: 1784
	public sealed class VectorCollectionConverter : TypeConverter
	{
		// Token: 0x060044E6 RID: 17638 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060044E7 RID: 17639 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060044E8 RID: 17640 RVA: 0x0016ECE0 File Offset: 0x0016D2E0
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return VectorCollection.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060044E9 RID: 17641 RVA: 0x0016ED14 File Offset: 0x0016D314
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is VectorCollection)
			{
				VectorCollection vectorCollection = (VectorCollection)value;
				if (destinationType == typeof(string))
				{
					return vectorCollection.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

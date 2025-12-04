using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media
{
	// Token: 0x020006EF RID: 1775
	public sealed class Int32CollectionConverter : TypeConverter
	{
		// Token: 0x06004496 RID: 17558 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004497 RID: 17559 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06004498 RID: 17560 RVA: 0x0016E010 File Offset: 0x0016C610
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Int32Collection.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06004499 RID: 17561 RVA: 0x0016E044 File Offset: 0x0016C644
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Int32Collection)
			{
				Int32Collection int32Collection = (Int32Collection)value;
				if (destinationType == typeof(string))
				{
					return int32Collection.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

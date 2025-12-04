using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows
{
	// Token: 0x02000162 RID: 354
	public sealed class SizeConverter : TypeConverter
	{
		// Token: 0x06000D81 RID: 3457 RVA: 0x00050D47 File Offset: 0x0004F347
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00050D65 File Offset: 0x0004F365
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x00052134 File Offset: 0x00050734
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Size.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0005216C File Offset: 0x0005076C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Size)
			{
				Size size = (Size)value;
				if (destinationType == typeof(string))
				{
					return size.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

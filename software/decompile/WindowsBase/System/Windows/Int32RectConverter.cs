using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows
{
	// Token: 0x0200015C RID: 348
	public sealed class Int32RectConverter : TypeConverter
	{
		// Token: 0x06000D03 RID: 3331 RVA: 0x00050D47 File Offset: 0x0004F347
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00050D65 File Offset: 0x0004F365
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00050D84 File Offset: 0x0004F384
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Int32Rect.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00050DBC File Offset: 0x0004F3BC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Int32Rect)
			{
				Int32Rect int32Rect = (Int32Rect)value;
				if (destinationType == typeof(string))
				{
					return int32Rect.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows
{
	// Token: 0x02000160 RID: 352
	public sealed class RectConverter : TypeConverter
	{
		// Token: 0x06000D66 RID: 3430 RVA: 0x00050D47 File Offset: 0x0004F347
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x00050D65 File Offset: 0x0004F365
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x00051D8C File Offset: 0x0005038C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Rect.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x00051DC4 File Offset: 0x000503C4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Rect)
			{
				Rect rect = (Rect)value;
				if (destinationType == typeof(string))
				{
					return rect.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

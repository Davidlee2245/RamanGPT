using System;
using System.ComponentModel;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020006E9 RID: 1769
	public sealed class CacheModeConverter : TypeConverter
	{
		// Token: 0x06004475 RID: 17525 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004476 RID: 17526 RVA: 0x0016D994 File Offset: 0x0016BF94
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (!(destinationType == typeof(string)))
			{
				return base.CanConvertTo(context, destinationType);
			}
			if (context == null || context.Instance == null)
			{
				return true;
			}
			if (!(context.Instance is CacheMode))
			{
				throw new ArgumentException(SR.Get("General_Expected_Type", new object[]
				{
					"CacheMode"
				}), "context");
			}
			return ((CacheMode)context.Instance).CanSerializeToString();
		}

		// Token: 0x06004477 RID: 17527 RVA: 0x0016DA0C File Offset: 0x0016C00C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return CacheMode.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06004478 RID: 17528 RVA: 0x0016DA40 File Offset: 0x0016C040
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is CacheMode)
			{
				CacheMode cacheMode = (CacheMode)value;
				if (destinationType == typeof(string))
				{
					if (context != null && context.Instance != null && !cacheMode.CanSerializeToString())
					{
						throw new NotSupportedException(SR.Get("Converter_ConvertToNotSupported"));
					}
					return cacheMode.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

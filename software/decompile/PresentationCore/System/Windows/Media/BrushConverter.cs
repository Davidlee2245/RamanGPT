using System;
using System.ComponentModel;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020006C9 RID: 1737
	public sealed class BrushConverter : TypeConverter
	{
		// Token: 0x060043D8 RID: 17368 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060043D9 RID: 17369 RVA: 0x0016C2BC File Offset: 0x0016A8BC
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
			if (!(context.Instance is Brush))
			{
				throw new ArgumentException(SR.Get("General_Expected_Type", new object[]
				{
					"Brush"
				}), "context");
			}
			return ((Brush)context.Instance).CanSerializeToString();
		}

		// Token: 0x060043DA RID: 17370 RVA: 0x0016C334 File Offset: 0x0016A934
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Brush.Parse(text, context);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060043DB RID: 17371 RVA: 0x0016C368 File Offset: 0x0016A968
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Brush)
			{
				Brush brush = (Brush)value;
				if (destinationType == typeof(string))
				{
					if (context != null && context.Instance != null && !brush.CanSerializeToString())
					{
						throw new NotSupportedException(SR.Get("Converter_ConvertToNotSupported"));
					}
					return brush.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

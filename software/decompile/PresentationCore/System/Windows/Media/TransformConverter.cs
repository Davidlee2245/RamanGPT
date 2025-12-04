using System;
using System.ComponentModel;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020006F5 RID: 1781
	public sealed class TransformConverter : TypeConverter
	{
		// Token: 0x060044AB RID: 17579 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060044AC RID: 17580 RVA: 0x0016E360 File Offset: 0x0016C960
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
			if (!(context.Instance is Transform))
			{
				throw new ArgumentException(SR.Get("General_Expected_Type", new object[]
				{
					"Transform"
				}), "context");
			}
			return ((Transform)context.Instance).CanSerializeToString();
		}

		// Token: 0x060044AD RID: 17581 RVA: 0x0016E3D8 File Offset: 0x0016C9D8
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Transform.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060044AE RID: 17582 RVA: 0x0016E40C File Offset: 0x0016CA0C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Transform)
			{
				Transform transform = (Transform)value;
				if (destinationType == typeof(string))
				{
					if (context != null && context.Instance != null && !transform.CanSerializeToString())
					{
						throw new NotSupportedException(SR.Get("Converter_ConvertToNotSupported"));
					}
					return transform.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

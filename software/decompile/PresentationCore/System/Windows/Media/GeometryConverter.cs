using System;
using System.ComponentModel;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020006EC RID: 1772
	public sealed class GeometryConverter : TypeConverter
	{
		// Token: 0x06004485 RID: 17541 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004486 RID: 17542 RVA: 0x0016DC90 File Offset: 0x0016C290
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
			if (!(context.Instance is Geometry))
			{
				throw new ArgumentException(SR.Get("General_Expected_Type", new object[]
				{
					"Geometry"
				}), "context");
			}
			return ((Geometry)context.Instance).CanSerializeToString();
		}

		// Token: 0x06004487 RID: 17543 RVA: 0x0016DD08 File Offset: 0x0016C308
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Geometry.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06004488 RID: 17544 RVA: 0x0016DD3C File Offset: 0x0016C33C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Geometry)
			{
				Geometry geometry = (Geometry)value;
				if (destinationType == typeof(string))
				{
					if (context != null && context.Instance != null && !geometry.CanSerializeToString())
					{
						throw new NotSupportedException(SR.Get("Converter_ConvertToNotSupported"));
					}
					return geometry.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

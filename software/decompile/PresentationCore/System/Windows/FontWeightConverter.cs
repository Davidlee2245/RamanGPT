using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x02000450 RID: 1104
	public sealed class FontWeightConverter : TypeConverter
	{
		// Token: 0x06002EFC RID: 12028 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext td, Type t)
		{
			return t == typeof(string);
		}

		// Token: 0x06002EFD RID: 12029 RVA: 0x001293B8 File Offset: 0x001279B8
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x00129628 File Offset: 0x00127C28
		public override object ConvertFrom(ITypeDescriptorContext td, CultureInfo ci, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text == null)
			{
				throw new ArgumentException(SR.Get("General_BadType", new object[]
				{
					"ConvertFrom"
				}), "value");
			}
			FontWeight fontWeight = default(FontWeight);
			if (!FontWeights.FontWeightStringToKnownWeight(text, ci, ref fontWeight))
			{
				throw new FormatException(SR.Get("Parsers_IllegalToken"));
			}
			return fontWeight;
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x00129698 File Offset: 0x00127C98
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is FontWeight)
			{
				if (destinationType == typeof(InstanceDescriptor))
				{
					return new InstanceDescriptor(typeof(FontWeight).GetMethod("FromOpenTypeWeight", new Type[]
					{
						typeof(int)
					}), new object[]
					{
						((FontWeight)value).ToOpenTypeWeight()
					});
				}
				if (destinationType == typeof(string))
				{
					return ((IFormattable)((FontWeight)value)).ToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

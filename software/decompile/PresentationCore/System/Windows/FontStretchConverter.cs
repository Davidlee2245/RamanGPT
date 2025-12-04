using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x0200044E RID: 1102
	public sealed class FontStretchConverter : TypeConverter
	{
		// Token: 0x06002EF2 RID: 12018 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext td, Type t)
		{
			return t == typeof(string);
		}

		// Token: 0x06002EF3 RID: 12019 RVA: 0x001293B8 File Offset: 0x001279B8
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06002EF4 RID: 12020 RVA: 0x001293E8 File Offset: 0x001279E8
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
			FontStretch fontStretch = default(FontStretch);
			if (!FontStretches.FontStretchStringToKnownStretch(text, ci, ref fontStretch))
			{
				throw new FormatException(SR.Get("Parsers_IllegalToken"));
			}
			return fontStretch;
		}

		// Token: 0x06002EF5 RID: 12021 RVA: 0x00129458 File Offset: 0x00127A58
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is FontStretch)
			{
				if (destinationType == typeof(InstanceDescriptor))
				{
					return new InstanceDescriptor(typeof(FontStretch).GetMethod("FromOpenTypeStretch", new Type[]
					{
						typeof(int)
					}), new object[]
					{
						((FontStretch)value).ToOpenTypeStretch()
					});
				}
				if (destinationType == typeof(string))
				{
					return ((IFormattable)((FontStretch)value)).ToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

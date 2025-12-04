using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x0200044F RID: 1103
	public sealed class FontStyleConverter : TypeConverter
	{
		// Token: 0x06002EF7 RID: 12023 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext td, Type t)
		{
			return t == typeof(string);
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x001293B8 File Offset: 0x001279B8
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06002EF9 RID: 12025 RVA: 0x0012950C File Offset: 0x00127B0C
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
			FontStyle fontStyle = default(FontStyle);
			if (!FontStyles.FontStyleStringToKnownStyle(text, ci, ref fontStyle))
			{
				throw new FormatException(SR.Get("Parsers_IllegalToken"));
			}
			return fontStyle;
		}

		// Token: 0x06002EFA RID: 12026 RVA: 0x0012957C File Offset: 0x00127B7C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is FontStyle)
			{
				if (destinationType == typeof(InstanceDescriptor))
				{
					MemberInfo constructor = typeof(FontStyle).GetConstructor(new Type[]
					{
						typeof(int)
					});
					int styleForInternalConstruction = ((FontStyle)value).GetStyleForInternalConstruction();
					return new InstanceDescriptor(constructor, new object[]
					{
						styleForInternalConstruction
					});
				}
				if (destinationType == typeof(string))
				{
					return ((IFormattable)((FontStyle)value)).ToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

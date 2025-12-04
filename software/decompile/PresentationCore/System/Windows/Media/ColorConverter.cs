using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200060F RID: 1551
	public sealed class ColorConverter : TypeConverter
	{
		// Token: 0x06003D6A RID: 15722 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext td, Type t)
		{
			return t == typeof(string);
		}

		// Token: 0x06003D6B RID: 15723 RVA: 0x0012AB21 File Offset: 0x00129121
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06003D6C RID: 15724 RVA: 0x00158CCB File Offset: 0x001572CB
		public static object ConvertFromString(string value)
		{
			if (value == null)
			{
				return null;
			}
			return Parsers.ParseColor(value, null);
		}

		// Token: 0x06003D6D RID: 15725 RVA: 0x00158CE0 File Offset: 0x001572E0
		public override object ConvertFrom(ITypeDescriptorContext td, CultureInfo ci, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			if (!(value is string))
			{
				throw new ArgumentException(SR.Get("General_BadType", new object[]
				{
					"ConvertFrom"
				}), "value");
			}
			return Parsers.ParseColor(value as string, ci, td);
		}

		// Token: 0x06003D6E RID: 15726 RVA: 0x00158D38 File Offset: 0x00157338
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Color)
			{
				if (destinationType == typeof(InstanceDescriptor))
				{
					MemberInfo method = typeof(Color).GetMethod("FromArgb", new Type[]
					{
						typeof(byte),
						typeof(byte),
						typeof(byte),
						typeof(byte)
					});
					Color color = (Color)value;
					return new InstanceDescriptor(method, new object[]
					{
						color.A,
						color.R,
						color.G,
						color.B
					});
				}
				if (destinationType == typeof(string))
				{
					return ((Color)value).ToString(culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000744 RID: 1860
	public sealed class Rect3DConverter : TypeConverter
	{
		// Token: 0x06004825 RID: 18469 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004826 RID: 18470 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06004827 RID: 18471 RVA: 0x00177F88 File Offset: 0x00176588
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Rect3D.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06004828 RID: 18472 RVA: 0x00177FC0 File Offset: 0x001765C0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Rect3D)
			{
				Rect3D rect3D = (Rect3D)value;
				if (destinationType == typeof(string))
				{
					return rect3D.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

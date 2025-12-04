using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000745 RID: 1861
	public sealed class Size3DConverter : TypeConverter
	{
		// Token: 0x0600482A RID: 18474 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x0600482B RID: 18475 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x0600482C RID: 18476 RVA: 0x00178010 File Offset: 0x00176610
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Size3D.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600482D RID: 18477 RVA: 0x00178048 File Offset: 0x00176648
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Size3D)
			{
				Size3D size3D = (Size3D)value;
				if (destinationType == typeof(string))
				{
					return size3D.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

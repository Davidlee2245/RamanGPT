using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000743 RID: 1859
	public sealed class QuaternionConverter : TypeConverter
	{
		// Token: 0x06004820 RID: 18464 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004821 RID: 18465 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06004822 RID: 18466 RVA: 0x00177F00 File Offset: 0x00176500
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Quaternion.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06004823 RID: 18467 RVA: 0x00177F38 File Offset: 0x00176538
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Quaternion)
			{
				Quaternion quaternion = (Quaternion)value;
				if (destinationType == typeof(string))
				{
					return quaternion.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

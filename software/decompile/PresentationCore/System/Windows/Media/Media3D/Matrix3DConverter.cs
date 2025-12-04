using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200073E RID: 1854
	public sealed class Matrix3DConverter : TypeConverter
	{
		// Token: 0x06004806 RID: 18438 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06004807 RID: 18439 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06004808 RID: 18440 RVA: 0x00177BB4 File Offset: 0x001761B4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Matrix3D.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06004809 RID: 18441 RVA: 0x00177BEC File Offset: 0x001761EC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Matrix3D)
			{
				Matrix3D matrix3D = (Matrix3D)value;
				if (destinationType == typeof(string))
				{
					return matrix3D.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

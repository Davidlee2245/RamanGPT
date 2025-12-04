using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000748 RID: 1864
	public sealed class Vector3DConverter : TypeConverter
	{
		// Token: 0x0600483A RID: 18490 RVA: 0x0012AB03 File Offset: 0x00129103
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x0600483B RID: 18491 RVA: 0x0016DBEB File Offset: 0x0016C1EB
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x0600483C RID: 18492 RVA: 0x0017824C File Offset: 0x0017684C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Vector3D.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600483D RID: 18493 RVA: 0x00178284 File Offset: 0x00176884
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Vector3D)
			{
				Vector3D vector3D = (Vector3D)value;
				if (destinationType == typeof(string))
				{
					return vector3D.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

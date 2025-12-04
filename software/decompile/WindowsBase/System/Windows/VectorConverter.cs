using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows
{
	// Token: 0x02000164 RID: 356
	public sealed class VectorConverter : TypeConverter
	{
		// Token: 0x06000DB0 RID: 3504 RVA: 0x00050D47 File Offset: 0x0004F347
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x00050D65 File Offset: 0x0004F365
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x000525B4 File Offset: 0x00050BB4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Vector.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x000525EC File Offset: 0x00050BEC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Vector)
			{
				Vector vector = (Vector)value;
				if (destinationType == typeof(string))
				{
					return vector.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

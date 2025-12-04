using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media
{
	// Token: 0x02000197 RID: 407
	public sealed class MatrixConverter : TypeConverter
	{
		// Token: 0x06001027 RID: 4135 RVA: 0x00050D47 File Offset: 0x0004F347
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x00050D65 File Offset: 0x0004F365
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x000595F0 File Offset: 0x00057BF0
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return Matrix.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x00059628 File Offset: 0x00057C28
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is Matrix)
			{
				Matrix matrix = (Matrix)value;
				if (destinationType == typeof(string))
				{
					return matrix.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

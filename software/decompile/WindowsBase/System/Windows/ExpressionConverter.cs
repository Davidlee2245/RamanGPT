using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows
{
	// Token: 0x02000158 RID: 344
	public class ExpressionConverter : TypeConverter
	{
		// Token: 0x06000C9A RID: 3226 RVA: 0x000312DA File Offset: 0x0002F8DA
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return false;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x000312DA File Offset: 0x0002F8DA
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return false;
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0004F97C File Offset: 0x0004DF7C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			throw base.GetConvertFromException(value);
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0004F985 File Offset: 0x0004DF85
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			throw base.GetConvertToException(value, destinationType);
		}
	}
}

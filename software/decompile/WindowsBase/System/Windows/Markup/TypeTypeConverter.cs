using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Markup
{
	// Token: 0x020001B0 RID: 432
	internal class TypeTypeConverter : TypeConverter
	{
		// Token: 0x06001097 RID: 4247 RVA: 0x0005C04A File Offset: 0x0005A64A
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x0005C05C File Offset: 0x0005A65C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (context != null && text != null)
			{
				IXamlTypeResolver xamlTypeResolver = (IXamlTypeResolver)context.GetService(typeof(IXamlTypeResolver));
				if (xamlTypeResolver != null)
				{
					return xamlTypeResolver.Resolve(text);
				}
			}
			return base.ConvertFrom(context, culture, value);
		}
	}
}

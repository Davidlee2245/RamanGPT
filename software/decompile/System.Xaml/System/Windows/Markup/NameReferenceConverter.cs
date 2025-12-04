using System;
using System.ComponentModel;
using System.Globalization;
using System.Xaml;

namespace System.Windows.Markup
{
	// Token: 0x020000AF RID: 175
	public class NameReferenceConverter : TypeConverter
	{
		// Token: 0x06000760 RID: 1888 RVA: 0x0001A39C File Offset: 0x0001919C
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x000330BC File Offset: 0x00031EBC
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			IXamlNameResolver xamlNameResolver = (IXamlNameResolver)context.GetService(typeof(IXamlNameResolver));
			if (xamlNameResolver == null)
			{
				throw new InvalidOperationException(SR.Get("MissingNameResolver"));
			}
			string text = value as string;
			if (string.IsNullOrEmpty(text))
			{
				throw new InvalidOperationException(SR.Get("MustHaveName"));
			}
			object obj = xamlNameResolver.Resolve(text);
			if (obj == null)
			{
				string[] names = new string[]
				{
					text
				};
				obj = xamlNameResolver.GetFixupToken(names, true);
			}
			return obj;
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0003313F File Offset: 0x00031F3F
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return context != null && context.GetService(typeof(IXamlNameProvider)) is IXamlNameProvider && (destinationType == typeof(string) || base.CanConvertTo(context, destinationType));
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00033179 File Offset: 0x00031F79
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			IXamlNameProvider xamlNameProvider = (IXamlNameProvider)context.GetService(typeof(IXamlNameProvider));
			if (xamlNameProvider == null)
			{
				throw new InvalidOperationException(SR.Get("MissingNameProvider"));
			}
			return xamlNameProvider.GetName(value);
		}
	}
}

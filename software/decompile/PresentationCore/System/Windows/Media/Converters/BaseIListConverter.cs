using System;
using System.ComponentModel;
using System.Globalization;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Converters
{
	// Token: 0x02000857 RID: 2135
	[FriendAccessAllowed]
	public abstract class BaseIListConverter : TypeConverter
	{
		// Token: 0x06005418 RID: 21528 RVA: 0x000E29CC File Offset: 0x000E0FCC
		public override bool CanConvertFrom(ITypeDescriptorContext td, Type t)
		{
			return t == typeof(string);
		}

		// Token: 0x06005419 RID: 21529 RVA: 0x000E29CC File Offset: 0x000E0FCC
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string);
		}

		// Token: 0x0600541A RID: 21530 RVA: 0x0019ADF8 File Offset: 0x001993F8
		public override object ConvertFrom(ITypeDescriptorContext td, CultureInfo ci, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text == null)
			{
				throw new ArgumentException(SR.Get("General_BadType", new object[]
				{
					"ConvertFrom"
				}), "value");
			}
			return this.ConvertFromCore(td, ci, text);
		}

		// Token: 0x0600541B RID: 21531 RVA: 0x0019AE46 File Offset: 0x00199446
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null)
			{
				return this.ConvertToCore(context, culture, value, destinationType);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0600541C RID: 21532
		internal abstract object ConvertFromCore(ITypeDescriptorContext td, CultureInfo ci, string value);

		// Token: 0x0600541D RID: 21533
		internal abstract object ConvertToCore(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType);

		// Token: 0x04002F36 RID: 12086
		internal TokenizerHelper _tokenizer;

		// Token: 0x04002F37 RID: 12087
		internal const char DelimiterChar = ' ';
	}
}

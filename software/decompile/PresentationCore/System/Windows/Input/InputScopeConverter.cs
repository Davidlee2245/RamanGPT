using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Input
{
	// Token: 0x020004B3 RID: 1203
	public class InputScopeConverter : TypeConverter
	{
		// Token: 0x0600319F RID: 12703 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x060031A0 RID: 12704 RVA: 0x000864F4 File Offset: 0x00084AF4
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return false;
		}

		// Token: 0x060031A1 RID: 12705 RVA: 0x00131208 File Offset: 0x0012F808
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object source)
		{
			string text = source as string;
			InputScopeNameValue nameValue = InputScopeNameValue.Default;
			if (text != null)
			{
				text = text.Trim();
				if (-1 != text.LastIndexOf('.'))
				{
					text = text.Substring(text.LastIndexOf('.') + 1);
				}
				if (!text.Equals(string.Empty))
				{
					nameValue = (InputScopeNameValue)Enum.Parse(typeof(InputScopeNameValue), text);
				}
			}
			return new InputScope
			{
				Names = 
				{
					new InputScopeName(nameValue)
				}
			};
		}

		// Token: 0x060031A2 RID: 12706 RVA: 0x00131280 File Offset: 0x0012F880
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			InputScope inputScope = value as InputScope;
			if (null != destinationType && inputScope != null && destinationType == typeof(string))
			{
				return Enum.GetName(typeof(InputScopeNameValue), ((InputScopeName)inputScope.Names[0]).NameValue);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

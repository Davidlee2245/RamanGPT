using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Input
{
	// Token: 0x020004B4 RID: 1204
	public class InputScopeNameConverter : TypeConverter
	{
		// Token: 0x060031A4 RID: 12708 RVA: 0x00128D67 File Offset: 0x00127367
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x060031A5 RID: 12709 RVA: 0x001312EA File Offset: 0x0012F8EA
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return typeof(string) == destinationType && context != null && context.Instance != null && context.Instance is InputScopeName;
		}

		// Token: 0x060031A6 RID: 12710 RVA: 0x0013131C File Offset: 0x0012F91C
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
			return new InputScopeName
			{
				NameValue = nameValue
			};
		}

		// Token: 0x060031A7 RID: 12711 RVA: 0x00131388 File Offset: 0x0012F988
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			InputScopeName inputScopeName = value as InputScopeName;
			if (null != destinationType && inputScopeName != null && destinationType == typeof(string))
			{
				return Enum.GetName(typeof(InputScopeNameValue), inputScopeName.NameValue);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}

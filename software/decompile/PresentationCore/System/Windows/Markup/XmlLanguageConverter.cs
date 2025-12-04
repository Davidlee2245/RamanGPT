using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Markup
{
	// Token: 0x020002B9 RID: 697
	public class XmlLanguageConverter : TypeConverter
	{
		// Token: 0x06001DEC RID: 7660 RVA: 0x000E29CC File Offset: 0x000E0FCC
		public override bool CanConvertFrom(ITypeDescriptorContext typeDescriptorContext, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x000E29DE File Offset: 0x000E0FDE
		public override bool CanConvertTo(ITypeDescriptorContext typeDescriptorContext, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string);
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x000E2A04 File Offset: 0x000E1004
		public override object ConvertFrom(ITypeDescriptorContext typeDescriptorContext, CultureInfo cultureInfo, object source)
		{
			string text = source as string;
			if (text != null)
			{
				return XmlLanguage.GetLanguage(text);
			}
			throw base.GetConvertFromException(source);
		}

		// Token: 0x06001DEF RID: 7663 RVA: 0x000E2A2C File Offset: 0x000E102C
		public override object ConvertTo(ITypeDescriptorContext typeDescriptorContext, CultureInfo cultureInfo, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			XmlLanguage xmlLanguage = value as XmlLanguage;
			if (xmlLanguage != null)
			{
				if (destinationType == typeof(string))
				{
					return xmlLanguage.IetfLanguageTag;
				}
				if (destinationType == typeof(InstanceDescriptor))
				{
					return new InstanceDescriptor(typeof(XmlLanguage).GetMethod("GetLanguage", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, new Type[]
					{
						typeof(string)
					}, null), new object[]
					{
						xmlLanguage.IetfLanguageTag
					});
				}
			}
			throw base.GetConvertToException(value, destinationType);
		}
	}
}

using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Windows
{
	// Token: 0x02000428 RID: 1064
	public class CultureInfoIetfLanguageTagConverter : TypeConverter
	{
		// Token: 0x06002DDA RID: 11738 RVA: 0x000E29CC File Offset: 0x000E0FCC
		public override bool CanConvertFrom(ITypeDescriptorContext typeDescriptorContext, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x000E29DE File Offset: 0x000E0FDE
		public override bool CanConvertTo(ITypeDescriptorContext typeDescriptorContext, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || destinationType == typeof(string);
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x00125BB4 File Offset: 0x001241B4
		public override object ConvertFrom(ITypeDescriptorContext typeDescriptorContext, CultureInfo cultureInfo, object source)
		{
			string text = source as string;
			if (text != null)
			{
				return CultureInfo.GetCultureInfoByIetfLanguageTag(text);
			}
			throw base.GetConvertFromException(source);
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x00125BDC File Offset: 0x001241DC
		public override object ConvertTo(ITypeDescriptorContext typeDescriptorContext, CultureInfo cultureInfo, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			CultureInfo cultureInfo2 = value as CultureInfo;
			if (cultureInfo2 != null)
			{
				if (destinationType == typeof(string))
				{
					return cultureInfo2.IetfLanguageTag;
				}
				if (destinationType == typeof(InstanceDescriptor))
				{
					return new InstanceDescriptor(typeof(CultureInfo).GetMethod("GetCultureInfo", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, new Type[]
					{
						typeof(string)
					}, null), new object[]
					{
						cultureInfo2.Name
					});
				}
			}
			throw base.GetConvertToException(value, destinationType);
		}
	}
}

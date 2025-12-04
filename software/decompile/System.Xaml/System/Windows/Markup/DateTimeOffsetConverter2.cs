using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;

namespace System.Windows.Markup
{
	// Token: 0x020000B0 RID: 176
	internal class DateTimeOffsetConverter2 : TypeConverter
	{
		// Token: 0x06000765 RID: 1893 RVA: 0x000331B7 File Offset: 0x00031FB7
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x0001A39C File Offset: 0x0001919C
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000331E8 File Offset: 0x00031FE8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string) && value is DateTimeOffset)
			{
				if (culture == null)
				{
					culture = CultureInfo.CurrentCulture;
				}
				return ((DateTimeOffset)value).ToString("O", culture);
			}
			if (!(destinationType == typeof(InstanceDescriptor)) || !(value is DateTimeOffset))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			DateTimeOffset dateTimeOffset = (DateTimeOffset)value;
			Type typeFromHandle = typeof(int);
			ConstructorInfo constructor = typeof(DateTimeOffset).GetConstructor(new Type[]
			{
				typeFromHandle,
				typeFromHandle,
				typeFromHandle,
				typeFromHandle,
				typeFromHandle,
				typeFromHandle,
				typeFromHandle,
				typeof(TimeSpan)
			});
			if (constructor != null)
			{
				return new InstanceDescriptor(constructor, new object[]
				{
					dateTimeOffset.Year,
					dateTimeOffset.Month,
					dateTimeOffset.Day,
					dateTimeOffset.Hour,
					dateTimeOffset.Minute,
					dateTimeOffset.Second,
					dateTimeOffset.Millisecond,
					dateTimeOffset.Offset
				}, true);
			}
			return null;
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00033340 File Offset: 0x00032140
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				string input = ((string)value).Trim();
				if (culture == null)
				{
					culture = CultureInfo.CurrentCulture;
				}
				return DateTimeOffset.Parse(input, culture, DateTimeStyles.None);
			}
			return base.ConvertFrom(context, culture, value);
		}
	}
}

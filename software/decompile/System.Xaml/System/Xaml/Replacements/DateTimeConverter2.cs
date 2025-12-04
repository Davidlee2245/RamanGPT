using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Markup;

namespace System.Xaml.Replacements
{
	// Token: 0x0200005E RID: 94
	internal class DateTimeConverter2 : TypeConverter
	{
		// Token: 0x060004AB RID: 1195 RVA: 0x0001A39C File Offset: 0x0001919C
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0002A7A6 File Offset: 0x000295A6
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0002A7C4 File Offset: 0x000295C4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return this._dateTimeValueSerializer.ConvertFromString(value as string, this._valueSerializerContext);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0002A7DD File Offset: 0x000295DD
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string) && value is DateTime)
			{
				return this._dateTimeValueSerializer.ConvertToString(value, this._valueSerializerContext);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x040002C9 RID: 713
		private DateTimeValueSerializer _dateTimeValueSerializer = new DateTimeValueSerializer();

		// Token: 0x040002CA RID: 714
		private IValueSerializerContext _valueSerializerContext = new DateTimeValueSerializerContext();
	}
}

using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Markup
{
	// Token: 0x020001AB RID: 427
	internal class DateTimeConverter2 : TypeConverter
	{
		// Token: 0x0600107F RID: 4223 RVA: 0x00050D47 File Offset: 0x0004F347
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00050D65 File Offset: 0x0004F365
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x0005BF3A File Offset: 0x0005A53A
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return this._dateTimeValueSerializer.ConvertFromString(value as string, this._valueSerializerContext);
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x0005BF53 File Offset: 0x0005A553
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value is DateTime)
			{
				this._dateTimeValueSerializer.ConvertToString(value as string, this._valueSerializerContext);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x040013B2 RID: 5042
		private DateTimeValueSerializer _dateTimeValueSerializer = new DateTimeValueSerializer();

		// Token: 0x040013B3 RID: 5043
		private IValueSerializerContext _valueSerializerContext = new DateTimeValueSerializerContext();
	}
}

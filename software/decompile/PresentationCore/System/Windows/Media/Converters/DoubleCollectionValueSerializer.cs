using System;
using System.Windows.Markup;

namespace System.Windows.Media.Converters
{
	// Token: 0x0200085F RID: 2143
	public class DoubleCollectionValueSerializer : ValueSerializer
	{
		// Token: 0x06005438 RID: 21560 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06005439 RID: 21561 RVA: 0x0019B2FA File Offset: 0x001998FA
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is DoubleCollection;
		}

		// Token: 0x0600543A RID: 21562 RVA: 0x0019B307 File Offset: 0x00199907
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return DoubleCollection.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x0600543B RID: 21563 RVA: 0x0019B31B File Offset: 0x0019991B
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is DoubleCollection)
			{
				return ((DoubleCollection)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}

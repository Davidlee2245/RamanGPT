using System;
using System.Windows.Markup;

namespace System.Windows.Media.Converters
{
	// Token: 0x0200085E RID: 2142
	public class CacheModeValueSerializer : ValueSerializer
	{
		// Token: 0x06005433 RID: 21555 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06005434 RID: 21556 RVA: 0x0019B28A File Offset: 0x0019988A
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is CacheMode && ((CacheMode)value).CanSerializeToString();
		}

		// Token: 0x06005435 RID: 21557 RVA: 0x0019B2A1 File Offset: 0x001998A1
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return CacheMode.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06005436 RID: 21558 RVA: 0x0019B2B8 File Offset: 0x001998B8
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (!(value is CacheMode))
			{
				return base.ConvertToString(value, context);
			}
			CacheMode cacheMode = (CacheMode)value;
			if (!cacheMode.CanSerializeToString())
			{
				return base.ConvertToString(value, context);
			}
			return cacheMode.ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
		}
	}
}

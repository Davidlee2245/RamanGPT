using System;
using System.Windows.Markup;

namespace System.Windows.Converters
{
	// Token: 0x020001A6 RID: 422
	public class SizeValueSerializer : ValueSerializer
	{
		// Token: 0x06001060 RID: 4192 RVA: 0x0002537C File Offset: 0x0002397C
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x0005B95E File Offset: 0x00059F5E
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Size;
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x0005B96B File Offset: 0x00059F6B
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Size.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x0005B984 File Offset: 0x00059F84
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Size)
			{
				return ((Size)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}

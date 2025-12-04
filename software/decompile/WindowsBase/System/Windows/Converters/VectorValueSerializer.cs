using System;
using System.Windows.Markup;

namespace System.Windows.Converters
{
	// Token: 0x020001A7 RID: 423
	public class VectorValueSerializer : ValueSerializer
	{
		// Token: 0x06001065 RID: 4197 RVA: 0x0002537C File Offset: 0x0002397C
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x0005B9B6 File Offset: 0x00059FB6
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Vector;
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x0005B9C3 File Offset: 0x00059FC3
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Vector.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x0005B9DC File Offset: 0x00059FDC
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Vector)
			{
				return ((Vector)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}

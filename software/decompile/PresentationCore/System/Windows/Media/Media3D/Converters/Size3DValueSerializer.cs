using System;
using System.Windows.Markup;

namespace System.Windows.Media.Media3D.Converters
{
	// Token: 0x0200074F RID: 1871
	public class Size3DValueSerializer : ValueSerializer
	{
		// Token: 0x0600485D RID: 18525 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x0600485E RID: 18526 RVA: 0x001784D2 File Offset: 0x00176AD2
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Size3D;
		}

		// Token: 0x0600485F RID: 18527 RVA: 0x001784DF File Offset: 0x00176ADF
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Size3D.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06004860 RID: 18528 RVA: 0x001784F8 File Offset: 0x00176AF8
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Size3D)
			{
				return ((Size3D)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}

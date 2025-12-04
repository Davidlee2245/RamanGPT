using System;
using System.Windows.Markup;

namespace System.Windows.Media.Media3D.Converters
{
	// Token: 0x02000751 RID: 1873
	public class Vector3DValueSerializer : ValueSerializer
	{
		// Token: 0x06004867 RID: 18535 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06004868 RID: 18536 RVA: 0x0017856F File Offset: 0x00176B6F
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Vector3D;
		}

		// Token: 0x06004869 RID: 18537 RVA: 0x0017857C File Offset: 0x00176B7C
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Vector3D.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x0600486A RID: 18538 RVA: 0x00178598 File Offset: 0x00176B98
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Vector3D)
			{
				return ((Vector3D)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}

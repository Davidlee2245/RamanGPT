using System;
using System.Windows.Markup;

namespace System.Windows.Media.Media3D.Converters
{
	// Token: 0x02000750 RID: 1872
	public class Vector3DCollectionValueSerializer : ValueSerializer
	{
		// Token: 0x06004862 RID: 18530 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06004863 RID: 18531 RVA: 0x0017852A File Offset: 0x00176B2A
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Vector3DCollection;
		}

		// Token: 0x06004864 RID: 18532 RVA: 0x00178537 File Offset: 0x00176B37
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Vector3DCollection.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06004865 RID: 18533 RVA: 0x0017854B File Offset: 0x00176B4B
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Vector3DCollection)
			{
				return ((Vector3DCollection)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}

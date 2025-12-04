using System;
using System.Windows.Markup;

namespace System.Windows.Media.Media3D.Converters
{
	// Token: 0x0200074D RID: 1869
	public class QuaternionValueSerializer : ValueSerializer
	{
		// Token: 0x06004853 RID: 18515 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06004854 RID: 18516 RVA: 0x00178422 File Offset: 0x00176A22
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Quaternion;
		}

		// Token: 0x06004855 RID: 18517 RVA: 0x0017842F File Offset: 0x00176A2F
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Quaternion.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06004856 RID: 18518 RVA: 0x00178448 File Offset: 0x00176A48
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Quaternion)
			{
				return ((Quaternion)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}

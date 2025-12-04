using System;
using System.Windows.Markup;

namespace System.Windows.Media.Media3D.Converters
{
	// Token: 0x02000749 RID: 1865
	public class Matrix3DValueSerializer : ValueSerializer
	{
		// Token: 0x0600483F RID: 18495 RVA: 0x00087B3A File Offset: 0x0008613A
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06004840 RID: 18496 RVA: 0x001782D2 File Offset: 0x001768D2
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Matrix3D;
		}

		// Token: 0x06004841 RID: 18497 RVA: 0x001782DF File Offset: 0x001768DF
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Matrix3D.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x06004842 RID: 18498 RVA: 0x001782F8 File Offset: 0x001768F8
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Matrix3D)
			{
				return ((Matrix3D)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}

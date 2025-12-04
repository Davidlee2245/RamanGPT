using System;
using System.Windows.Markup;

namespace System.Windows.Media.Converters
{
	// Token: 0x02000199 RID: 409
	public class MatrixValueSerializer : ValueSerializer
	{
		// Token: 0x0600102C RID: 4140 RVA: 0x0002537C File Offset: 0x0002397C
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x00059676 File Offset: 0x00057C76
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is Matrix;
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x00059683 File Offset: 0x00057C83
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value != null)
			{
				return Matrix.Parse(value);
			}
			return base.ConvertFromString(value, context);
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0005969C File Offset: 0x00057C9C
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value is Matrix)
			{
				return ((Matrix)value).ConvertToString(null, TypeConverterHelper.InvariantEnglishUS);
			}
			return base.ConvertToString(value, context);
		}
	}
}

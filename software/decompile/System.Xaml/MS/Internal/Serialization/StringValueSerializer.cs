using System;
using System.Windows.Markup;

namespace MS.Internal.Serialization
{
	// Token: 0x020000E7 RID: 231
	internal sealed class StringValueSerializer : ValueSerializer
	{
		// Token: 0x06000AE3 RID: 2787 RVA: 0x0001AAB5 File Offset: 0x000198B5
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0001AAB5 File Offset: 0x000198B5
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x000288CF File Offset: 0x000276CF
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			return value;
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0003D2D4 File Offset: 0x0003C0D4
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			return (string)value;
		}
	}
}

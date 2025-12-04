using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Xaml;

namespace MS.Internal.Serialization
{
	// Token: 0x020000E8 RID: 232
	internal sealed class TypeConverterValueSerializer : ValueSerializer
	{
		// Token: 0x06000AE7 RID: 2791 RVA: 0x0003D2DC File Offset: 0x0003C0DC
		public TypeConverterValueSerializer(TypeConverter converter)
		{
			this.converter = converter;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0003D2EB File Offset: 0x0003C0EB
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return this.converter.CanConvertTo(context, typeof(string));
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0003D303 File Offset: 0x0003C103
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			return this.converter.ConvertToString(context, TypeConverterHelper.InvariantEnglishUS, value);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0001AAB5 File Offset: 0x000198B5
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0003D317 File Offset: 0x0003C117
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			return this.converter.ConvertFrom(context, TypeConverterHelper.InvariantEnglishUS, value);
		}

		// Token: 0x040004F3 RID: 1267
		private TypeConverter converter;
	}
}

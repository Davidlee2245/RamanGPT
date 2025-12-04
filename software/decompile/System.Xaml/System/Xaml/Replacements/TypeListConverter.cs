using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Xaml.Replacements
{
	// Token: 0x02000060 RID: 96
	internal class TypeListConverter : TypeConverter
	{
		// Token: 0x060004B9 RID: 1209 RVA: 0x0002A838 File Offset: 0x00029638
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0002A84C File Offset: 0x0002964C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string typeList = (string)value;
			if (context != null)
			{
				string[] array = StringHelpers.SplitTypeList(typeList);
				Type[] array2 = new Type[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = (Type)TypeListConverter.typeTypeConverter.ConvertFrom(context, TypeConverterHelper.InvariantEnglishUS, array[i]);
				}
				return array2;
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x040002CB RID: 715
		private static readonly TypeTypeConverter typeTypeConverter = new TypeTypeConverter();
	}
}

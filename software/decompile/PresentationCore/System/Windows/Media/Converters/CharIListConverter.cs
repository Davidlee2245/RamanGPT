using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Media.Converters
{
	// Token: 0x0200085C RID: 2140
	public sealed class CharIListConverter : BaseIListConverter
	{
		// Token: 0x0600542B RID: 21547 RVA: 0x0019B1D6 File Offset: 0x001997D6
		internal override object ConvertFromCore(ITypeDescriptorContext td, CultureInfo ci, string value)
		{
			return value.ToCharArray();
		}

		// Token: 0x0600542C RID: 21548 RVA: 0x0019B1E0 File Offset: 0x001997E0
		internal override object ConvertToCore(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			IList<char> list = value as IList<char>;
			if (list == null)
			{
				throw base.GetConvertToException(value, destinationType);
			}
			char[] array = new char[list.Count];
			list.CopyTo(array, 0);
			return new string(array);
		}
	}
}

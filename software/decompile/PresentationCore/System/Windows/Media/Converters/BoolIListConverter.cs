using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using MS.Internal;

namespace System.Windows.Media.Converters
{
	// Token: 0x0200085A RID: 2138
	public sealed class BoolIListConverter : BaseIListConverter
	{
		// Token: 0x06005425 RID: 21541 RVA: 0x0019B00C File Offset: 0x0019960C
		internal override object ConvertFromCore(ITypeDescriptorContext td, CultureInfo ci, string value)
		{
			this._tokenizer = new TokenizerHelper(value, '\0', ' ');
			List<bool> list = new List<bool>(Math.Min(256, value.Length / 2 + 1));
			while (this._tokenizer.NextToken())
			{
				list.Add(Convert.ToInt32(this._tokenizer.GetCurrentToken(), ci) != 0);
			}
			return list;
		}

		// Token: 0x06005426 RID: 21542 RVA: 0x0019B06C File Offset: 0x0019966C
		internal override object ConvertToCore(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			IList<bool> list = value as IList<bool>;
			if (list == null)
			{
				throw base.GetConvertToException(value, destinationType);
			}
			StringBuilder stringBuilder = new StringBuilder(2 * list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(list[i] ? 1 : 0);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04002F3A RID: 12090
		private const int EstimatedCharCountPerItem = 2;
	}
}

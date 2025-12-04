using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using MS.Internal;

namespace System.Windows.Media.Converters
{
	// Token: 0x02000858 RID: 2136
	public sealed class DoubleIListConverter : BaseIListConverter
	{
		// Token: 0x0600541F RID: 21535 RVA: 0x0019AE6C File Offset: 0x0019946C
		internal sealed override object ConvertFromCore(ITypeDescriptorContext td, CultureInfo ci, string value)
		{
			this._tokenizer = new TokenizerHelper(value, '\0', ' ');
			List<double> list = new List<double>(Math.Min(256, value.Length / 6 + 1));
			while (this._tokenizer.NextToken())
			{
				list.Add(Convert.ToDouble(this._tokenizer.GetCurrentToken(), ci));
			}
			return list;
		}

		// Token: 0x06005420 RID: 21536 RVA: 0x0019AECC File Offset: 0x001994CC
		internal override object ConvertToCore(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			IList<double> list = value as IList<double>;
			if (list == null)
			{
				throw base.GetConvertToException(value, destinationType);
			}
			StringBuilder stringBuilder = new StringBuilder(6 * list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(list[i].ToString(culture));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04002F38 RID: 12088
		private const int EstimatedCharCountPerItem = 6;
	}
}

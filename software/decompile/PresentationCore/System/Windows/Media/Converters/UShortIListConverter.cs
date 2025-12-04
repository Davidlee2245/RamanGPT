using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using MS.Internal;

namespace System.Windows.Media.Converters
{
	// Token: 0x02000859 RID: 2137
	public sealed class UShortIListConverter : BaseIListConverter
	{
		// Token: 0x06005422 RID: 21538 RVA: 0x0019AF40 File Offset: 0x00199540
		internal override object ConvertFromCore(ITypeDescriptorContext td, CultureInfo ci, string value)
		{
			this._tokenizer = new TokenizerHelper(value, '\0', ' ');
			List<ushort> list = new List<ushort>(Math.Min(256, value.Length / 3 + 1));
			while (this._tokenizer.NextToken())
			{
				list.Add(Convert.ToUInt16(this._tokenizer.GetCurrentToken(), ci));
			}
			return list;
		}

		// Token: 0x06005423 RID: 21539 RVA: 0x0019AFA0 File Offset: 0x001995A0
		internal override object ConvertToCore(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			IList<ushort> list = value as IList<ushort>;
			if (list == null)
			{
				throw base.GetConvertToException(value, destinationType);
			}
			StringBuilder stringBuilder = new StringBuilder(3 * list.Count);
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

		// Token: 0x04002F39 RID: 12089
		private const int EstimatedCharCountPerItem = 3;
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using MS.Internal;

namespace System.Windows.Media.Converters
{
	// Token: 0x0200085B RID: 2139
	public sealed class PointIListConverter : BaseIListConverter
	{
		// Token: 0x06005428 RID: 21544 RVA: 0x0019B0D4 File Offset: 0x001996D4
		internal override object ConvertFromCore(ITypeDescriptorContext td, CultureInfo ci, string value)
		{
			this._tokenizer = new TokenizerHelper(value, '\0', ' ');
			List<Point> list = new List<Point>(Math.Min(256, value.Length / 12 + 1));
			while (this._tokenizer.NextToken())
			{
				list.Add((Point)this.converter.ConvertFrom(td, ci, this._tokenizer.GetCurrentToken()));
			}
			return list;
		}

		// Token: 0x06005429 RID: 21545 RVA: 0x0019B140 File Offset: 0x00199740
		internal override object ConvertToCore(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			IList<Point> list = value as IList<Point>;
			if (list == null)
			{
				throw base.GetConvertToException(value, destinationType);
			}
			StringBuilder stringBuilder = new StringBuilder(12 * list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append((string)this.converter.ConvertTo(context, culture, list[i], typeof(string)));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04002F3B RID: 12091
		private PointConverter converter = new PointConverter();

		// Token: 0x04002F3C RID: 12092
		private const int EstimatedCharCountPerItem = 12;
	}
}

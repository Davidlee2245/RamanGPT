using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200043B RID: 1083
	internal class Number : XslNode
	{
		// Token: 0x06002BE1 RID: 11233 RVA: 0x00151AF4 File Offset: 0x001506F4
		public Number(NumberLevel level, string count, string from, string value, string format, string lang, string letterValue, string groupingSeparator, string groupingSize, XslVersion xslVer) : base(XslNodeType.Number, null, null, xslVer)
		{
			this.Level = level;
			this.Count = count;
			this.From = from;
			this.Value = value;
			this.Format = format;
			this.Lang = lang;
			this.LetterValue = letterValue;
			this.GroupingSeparator = groupingSeparator;
			this.GroupingSize = groupingSize;
		}

		// Token: 0x040018EA RID: 6378
		public readonly NumberLevel Level;

		// Token: 0x040018EB RID: 6379
		public readonly string Count;

		// Token: 0x040018EC RID: 6380
		public readonly string From;

		// Token: 0x040018ED RID: 6381
		public readonly string Value;

		// Token: 0x040018EE RID: 6382
		public readonly string Format;

		// Token: 0x040018EF RID: 6383
		public readonly string Lang;

		// Token: 0x040018F0 RID: 6384
		public readonly string LetterValue;

		// Token: 0x040018F1 RID: 6385
		public readonly string GroupingSeparator;

		// Token: 0x040018F2 RID: 6386
		public readonly string GroupingSize;
	}
}

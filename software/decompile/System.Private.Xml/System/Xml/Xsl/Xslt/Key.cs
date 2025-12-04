using System;
using System.Text;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000439 RID: 1081
	internal class Key : XslNode
	{
		// Token: 0x06002BDF RID: 11231 RVA: 0x00151A36 File Offset: 0x00150636
		public Key(QilName name, string match, string use, XslVersion xslVer) : base(XslNodeType.Key, name, null, xslVer)
		{
			this.Match = match;
			this.Use = use;
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x00151A54 File Offset: 0x00150654
		public string GetDebugName()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<xsl:key name=\"");
			stringBuilder.Append(this.Name.QualifiedName);
			stringBuilder.Append('"');
			if (this.Match != null)
			{
				stringBuilder.Append(" match=\"");
				stringBuilder.Append(this.Match);
				stringBuilder.Append('"');
			}
			if (this.Use != null)
			{
				stringBuilder.Append(" use=\"");
				stringBuilder.Append(this.Use);
				stringBuilder.Append('"');
			}
			stringBuilder.Append('>');
			return stringBuilder.ToString();
		}

		// Token: 0x040018E3 RID: 6371
		public readonly string Match;

		// Token: 0x040018E4 RID: 6372
		public readonly string Use;

		// Token: 0x040018E5 RID: 6373
		public QilFunction Function;
	}
}

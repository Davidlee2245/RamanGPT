using System;
using System.Globalization;
using System.Text;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000435 RID: 1077
	internal class Template : ProtoTemplate
	{
		// Token: 0x06002BD9 RID: 11225 RVA: 0x001518C2 File Offset: 0x001504C2
		public Template(QilName name, string match, QilName mode, double priority, XslVersion xslVer) : base(XslNodeType.Template, name, xslVer)
		{
			this.Match = match;
			this.Mode = mode;
			this.Priority = priority;
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x001518E8 File Offset: 0x001504E8
		public override string GetDebugName()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<xsl:template");
			if (this.Match != null)
			{
				stringBuilder.Append(" match=\"");
				stringBuilder.Append(this.Match);
				stringBuilder.Append('"');
			}
			if (this.Name != null)
			{
				stringBuilder.Append(" name=\"");
				stringBuilder.Append(this.Name.QualifiedName);
				stringBuilder.Append('"');
			}
			if (!double.IsNaN(this.Priority))
			{
				stringBuilder.Append(" priority=\"");
				stringBuilder.Append(this.Priority.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append('"');
			}
			if (this.Mode.LocalName.Length != 0)
			{
				stringBuilder.Append(" mode=\"");
				stringBuilder.Append(this.Mode.QualifiedName);
				stringBuilder.Append('"');
			}
			stringBuilder.Append('>');
			return stringBuilder.ToString();
		}

		// Token: 0x040018D8 RID: 6360
		public readonly string Match;

		// Token: 0x040018D9 RID: 6361
		public readonly QilName Mode;

		// Token: 0x040018DA RID: 6362
		public readonly double Priority;

		// Token: 0x040018DB RID: 6363
		public int ImportPrecedence;

		// Token: 0x040018DC RID: 6364
		public int OrderNumber;
	}
}

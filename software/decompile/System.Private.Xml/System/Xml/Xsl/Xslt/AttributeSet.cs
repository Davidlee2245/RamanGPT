using System;
using System.Text;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000434 RID: 1076
	internal class AttributeSet : ProtoTemplate
	{
		// Token: 0x06002BD5 RID: 11221 RVA: 0x0015185D File Offset: 0x0015045D
		public AttributeSet(QilName name, XslVersion xslVer) : base(XslNodeType.AttributeSet, name, xslVer)
		{
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x00151868 File Offset: 0x00150468
		public override string GetDebugName()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<xsl:attribute-set name=\"");
			stringBuilder.Append(this.Name.QualifiedName);
			stringBuilder.Append("\">");
			return stringBuilder.ToString();
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x001518AB File Offset: 0x001504AB
		public new void AddContent(XslNode node)
		{
			base.AddContent(node);
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x001518B4 File Offset: 0x001504B4
		public void MergeContent(AttributeSet other)
		{
			base.InsertContent(other.Content);
		}

		// Token: 0x040018D7 RID: 6359
		public CycleCheck CycleCheck;
	}
}

using System;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000436 RID: 1078
	internal class VarPar : XslNode
	{
		// Token: 0x06002BDB RID: 11227 RVA: 0x001519E7 File Offset: 0x001505E7
		public VarPar(XslNodeType nt, QilName name, string select, XslVersion xslVer) : base(nt, name, select, xslVer)
		{
		}

		// Token: 0x040018DD RID: 6365
		public XslFlags DefValueFlags;

		// Token: 0x040018DE RID: 6366
		public QilNode Value;
	}
}

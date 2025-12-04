using System;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000432 RID: 1074
	internal abstract class ProtoTemplate : XslNode
	{
		// Token: 0x06002BD3 RID: 11219 RVA: 0x00151851 File Offset: 0x00150451
		public ProtoTemplate(XslNodeType nt, QilName name, XslVersion xslVer) : base(nt, name, null, xslVer)
		{
		}

		// Token: 0x06002BD4 RID: 11220
		public abstract string GetDebugName();

		// Token: 0x040018D2 RID: 6354
		public QilFunction Function;
	}
}

using System;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200043E RID: 1086
	internal class XslNodeEx : XslNode
	{
		// Token: 0x06002BE4 RID: 11236 RVA: 0x00151B81 File Offset: 0x00150781
		public XslNodeEx(XslNodeType t, QilName name, object arg, XsltInput.ContextInfo ctxInfo, XslVersion xslVer) : base(t, name, arg, xslVer)
		{
			this.ElemNameLi = ctxInfo.elemNameLi;
			this.EndTagLi = ctxInfo.endTagLi;
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x001519E7 File Offset: 0x001505E7
		public XslNodeEx(XslNodeType t, QilName name, object arg, XslVersion xslVer) : base(t, name, arg, xslVer)
		{
		}

		// Token: 0x040018F6 RID: 6390
		public readonly ISourceLineInfo ElemNameLi;

		// Token: 0x040018F7 RID: 6391
		public readonly ISourceLineInfo EndTagLi;
	}
}

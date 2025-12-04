using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200043C RID: 1084
	internal class NodeCtor : XslNode
	{
		// Token: 0x06002BE2 RID: 11234 RVA: 0x00151B52 File Offset: 0x00150752
		public NodeCtor(XslNodeType nt, string nameAvt, string nsAvt, XslVersion xslVer) : base(nt, null, null, xslVer)
		{
			this.NameAvt = nameAvt;
			this.NsAvt = nsAvt;
		}

		// Token: 0x040018F3 RID: 6387
		public readonly string NameAvt;

		// Token: 0x040018F4 RID: 6388
		public readonly string NsAvt;
	}
}

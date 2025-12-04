using System;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200043D RID: 1085
	internal class Text : XslNode
	{
		// Token: 0x06002BE3 RID: 11235 RVA: 0x00151B6D File Offset: 0x0015076D
		public Text(string data, SerializationHints hints, XslVersion xslVer) : base(XslNodeType.Text, null, data, xslVer)
		{
			this.Hints = hints;
		}

		// Token: 0x040018F5 RID: 6389
		public readonly SerializationHints Hints;
	}
}

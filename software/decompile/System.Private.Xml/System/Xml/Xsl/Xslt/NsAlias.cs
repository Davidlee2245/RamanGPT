using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000409 RID: 1033
	internal class NsAlias
	{
		// Token: 0x06002A7F RID: 10879 RVA: 0x00147E13 File Offset: 0x00146A13
		public NsAlias(string resultNsUri, string resultPrefix, int importPrecedence)
		{
			this.ResultNsUri = resultNsUri;
			this.ResultPrefix = resultPrefix;
			this.ImportPrecedence = importPrecedence;
		}

		// Token: 0x04001772 RID: 6002
		public readonly string ResultNsUri;

		// Token: 0x04001773 RID: 6003
		public readonly string ResultPrefix;

		// Token: 0x04001774 RID: 6004
		public readonly int ImportPrecedence;
	}
}

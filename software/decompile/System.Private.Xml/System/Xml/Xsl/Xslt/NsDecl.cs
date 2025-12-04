using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000430 RID: 1072
	internal class NsDecl
	{
		// Token: 0x06002BC9 RID: 11209 RVA: 0x00151763 File Offset: 0x00150363
		public NsDecl(NsDecl prev, string prefix, string nsUri)
		{
			this.Prev = prev;
			this.Prefix = prefix;
			this.NsUri = nsUri;
		}

		// Token: 0x040018C6 RID: 6342
		public readonly NsDecl Prev;

		// Token: 0x040018C7 RID: 6343
		public readonly string Prefix;

		// Token: 0x040018C8 RID: 6344
		public readonly string NsUri;
	}
}

using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000463 RID: 1123
	internal class NamespaceInfo
	{
		// Token: 0x06002E07 RID: 11783 RVA: 0x0015D54D File Offset: 0x0015C14D
		internal NamespaceInfo(string prefix, string nameSpace, int stylesheetId)
		{
			this.prefix = prefix;
			this.nameSpace = nameSpace;
			this.stylesheetId = stylesheetId;
		}

		// Token: 0x040019B6 RID: 6582
		internal string prefix;

		// Token: 0x040019B7 RID: 6583
		internal string nameSpace;

		// Token: 0x040019B8 RID: 6584
		internal int stylesheetId;
	}
}

using System;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200041B RID: 1051
	internal readonly struct Pattern
	{
		// Token: 0x06002AE6 RID: 10982 RVA: 0x00149899 File Offset: 0x00148499
		public Pattern(TemplateMatch match, int priority)
		{
			this.Match = match;
			this.Priority = priority;
		}

		// Token: 0x0400182C RID: 6188
		public readonly TemplateMatch Match;

		// Token: 0x0400182D RID: 6189
		public readonly int Priority;
	}
}

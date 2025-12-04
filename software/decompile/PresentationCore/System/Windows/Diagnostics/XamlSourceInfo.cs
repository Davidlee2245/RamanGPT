using System;
using System.Diagnostics;

namespace System.Windows.Diagnostics
{
	// Token: 0x02000573 RID: 1395
	[DebuggerDisplay("{line={LineNumber}, offset={LinePosition}, uri={SourceUri}}")]
	public class XamlSourceInfo
	{
		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06003848 RID: 14408 RVA: 0x00149F82 File Offset: 0x00148582
		// (set) Token: 0x06003849 RID: 14409 RVA: 0x00149F8A File Offset: 0x0014858A
		public Uri SourceUri { get; private set; }

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x0600384A RID: 14410 RVA: 0x00149F93 File Offset: 0x00148593
		// (set) Token: 0x0600384B RID: 14411 RVA: 0x00149F9B File Offset: 0x0014859B
		public int LineNumber { get; private set; }

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x0600384C RID: 14412 RVA: 0x00149FA4 File Offset: 0x001485A4
		// (set) Token: 0x0600384D RID: 14413 RVA: 0x00149FAC File Offset: 0x001485AC
		public int LinePosition { get; private set; }

		// Token: 0x0600384E RID: 14414 RVA: 0x00149FB5 File Offset: 0x001485B5
		public XamlSourceInfo(Uri sourceUri, int lineNumber, int linePosition)
		{
			this.SourceUri = sourceUri;
			this.LineNumber = lineNumber;
			this.LinePosition = linePosition;
		}
	}
}

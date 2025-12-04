using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x0200020B RID: 523
	public abstract class TextRun
	{
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x0600195F RID: 6495
		public abstract CharacterBufferReference CharacterBufferReference { get; }

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001960 RID: 6496
		public abstract int Length { get; }

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001961 RID: 6497
		public abstract TextRunProperties Properties { get; }
	}
}

using System;
using System.Diagnostics;

namespace dnlib.IO
{
	// Token: 0x02000043 RID: 67
	[DebuggerDisplay("O:{startOffset} L:{size} {GetType().Name}")]
	public class FileSection : IFileSection
	{
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00006185 File Offset: 0x00004385
		public FileOffset StartOffset
		{
			get
			{
				return this.startOffset;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000618D File Offset: 0x0000438D
		public FileOffset EndOffset
		{
			get
			{
				return this.startOffset + this.size;
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000619C File Offset: 0x0000439C
		protected void SetStartOffset(ref DataReader reader)
		{
			this.startOffset = (FileOffset)reader.CurrentOffset;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x000061AA File Offset: 0x000043AA
		protected void SetEndoffset(ref DataReader reader)
		{
			this.size = reader.CurrentOffset - (uint)this.startOffset;
		}

		// Token: 0x04000126 RID: 294
		protected FileOffset startOffset;

		// Token: 0x04000127 RID: 295
		protected uint size;
	}
}

using System;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200016E RID: 366
	public sealed class DebugDirectoryEntry
	{
		// Token: 0x060013AF RID: 5039 RVA: 0x00035486 File Offset: 0x00033686
		public DebugDirectoryEntry(IChunk chunk)
		{
			this.Chunk = chunk;
		}

		// Token: 0x04000607 RID: 1543
		public IMAGE_DEBUG_DIRECTORY DebugDirectory;

		// Token: 0x04000608 RID: 1544
		public readonly IChunk Chunk;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Writer;

namespace dnlib.DotNet.Pdb.WindowsPdb
{
	// Token: 0x02000200 RID: 512
	internal sealed class PdbCustomDebugInfoWriterContext
	{
		// Token: 0x060019DC RID: 6620 RVA: 0x0004FEF3 File Offset: 0x0004E0F3
		public PdbCustomDebugInfoWriterContext()
		{
			this.MemoryStream = new MemoryStream();
			this.Writer = new DataWriter(this.MemoryStream);
			this.InstructionToOffsetDict = new Dictionary<Instruction, uint>();
		}

		// Token: 0x04000957 RID: 2391
		public ILogger Logger;

		// Token: 0x04000958 RID: 2392
		public readonly MemoryStream MemoryStream;

		// Token: 0x04000959 RID: 2393
		public readonly DataWriter Writer;

		// Token: 0x0400095A RID: 2394
		public readonly Dictionary<Instruction, uint> InstructionToOffsetDict;
	}
}

using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001AD RID: 429
	internal sealed class SerializerMethodContext
	{
		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x0600177F RID: 6015 RVA: 0x00048CDC File Offset: 0x00046EDC
		public bool HasBody
		{
			get
			{
				return this.body != null;
			}
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x00048CEA File Offset: 0x00046EEA
		public SerializerMethodContext(IWriterError helper)
		{
			this.toOffset = new Dictionary<Instruction, uint>();
			this.helper = helper;
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x00048D04 File Offset: 0x00046F04
		internal void SetBody(MethodDef method)
		{
			if (this.method != method)
			{
				this.toOffset.Clear();
				this.method = method;
				this.body = ((method != null) ? method.Body : null);
				this.dictInitd = false;
			}
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x00048D3C File Offset: 0x00046F3C
		public uint GetOffset(Instruction instr)
		{
			if (!this.dictInitd)
			{
				if (this.body == null)
				{
					return 0U;
				}
				this.InitializeDict();
			}
			if (instr == null)
			{
				return this.bodySize;
			}
			uint result;
			if (this.toOffset.TryGetValue(instr, out result))
			{
				return result;
			}
			this.helper.Error("Couldn't find an instruction, maybe it was removed. It's still being referenced by some code or by the PDB");
			return this.bodySize;
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x00048D93 File Offset: 0x00046F93
		public bool IsSameMethod(MethodDef method)
		{
			return this.method == method;
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x00048DA0 File Offset: 0x00046FA0
		private void InitializeDict()
		{
			uint num = 0U;
			IList<Instruction> instructions = this.body.Instructions;
			for (int i = 0; i < instructions.Count; i++)
			{
				Instruction instruction = instructions[i];
				this.toOffset[instruction] = num;
				num += (uint)instruction.GetSize();
			}
			this.bodySize = num;
			this.dictInitd = true;
		}

		// Token: 0x040007F8 RID: 2040
		private readonly Dictionary<Instruction, uint> toOffset;

		// Token: 0x040007F9 RID: 2041
		private readonly IWriterError helper;

		// Token: 0x040007FA RID: 2042
		private MethodDef method;

		// Token: 0x040007FB RID: 2043
		private CilBody body;

		// Token: 0x040007FC RID: 2044
		private uint bodySize;

		// Token: 0x040007FD RID: 2045
		private bool dictInitd;
	}
}

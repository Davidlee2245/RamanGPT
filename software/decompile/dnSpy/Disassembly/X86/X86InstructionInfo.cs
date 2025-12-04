using System;
using Iced.Intel;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x02000681 RID: 1665
	internal struct X86InstructionInfo
	{
		// Token: 0x0600323F RID: 12863 RVA: 0x000C9767 File Offset: 0x000C7967
		public X86InstructionInfo(ArraySegment<byte> code, in Instruction instruction)
		{
			this.Code = code;
			this.Instruction = instruction;
		}

		// Token: 0x0400135D RID: 4957
		public ArraySegment<byte> Code;

		// Token: 0x0400135E RID: 4958
		public Instruction Instruction;
	}
}

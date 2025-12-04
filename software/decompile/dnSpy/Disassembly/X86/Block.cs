using System;
using dnSpy.Contracts.Disassembly;
using Iced.Intel;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x02000680 RID: 1664
	internal readonly struct Block
	{
		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06003238 RID: 12856 RVA: 0x000C96F9 File Offset: 0x000C78F9
		public NativeCodeBlockKind Kind { get; }

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06003239 RID: 12857 RVA: 0x000C9701 File Offset: 0x000C7901
		public ulong Address { get; }

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x0600323A RID: 12858 RVA: 0x000C9709 File Offset: 0x000C7909
		public string Comment { get; }

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x0600323B RID: 12859 RVA: 0x000C9711 File Offset: 0x000C7911
		public string Label { get; }

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x0600323C RID: 12860 RVA: 0x000C9719 File Offset: 0x000C7919
		public FormatterTextKind LabelKind { get; }

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x0600323D RID: 12861 RVA: 0x000C9721 File Offset: 0x000C7921
		public X86InstructionInfo[] Instructions { get; }

		// Token: 0x0600323E RID: 12862 RVA: 0x000C9729 File Offset: 0x000C7929
		public Block(NativeCodeBlockKind kind, ulong address, string comment, string label, FormatterTextKind labelKind, X86InstructionInfo[] instructions)
		{
			this.Kind = kind;
			this.Address = address;
			this.Comment = comment;
			this.Label = label;
			this.LabelKind = labelKind;
			if (instructions == null)
			{
				throw new ArgumentNullException("instructions");
			}
			this.Instructions = instructions;
		}
	}
}

using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000192 RID: 402
	public sealed class MethodBodyWriter : MethodBodyWriterBase
	{
		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x0003F7EC File Offset: 0x0003D9EC
		public byte[] Code
		{
			get
			{
				return this.code;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x0003F7F4 File Offset: 0x0003D9F4
		public byte[] ExtraSections
		{
			get
			{
				return this.extraSections;
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x0003F7FC File Offset: 0x0003D9FC
		public uint LocalVarSigTok
		{
			get
			{
				return this.localVarSigTok;
			}
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x0003F804 File Offset: 0x0003DA04
		public MethodBodyWriter(ITokenProvider helper, CilBody cilBody) : this(helper, cilBody, false)
		{
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x0003F80F File Offset: 0x0003DA0F
		public MethodBodyWriter(ITokenProvider helper, CilBody cilBody, bool keepMaxStack) : base(cilBody.Instructions, cilBody.ExceptionHandlers)
		{
			this.helper = helper;
			this.cilBody = cilBody;
			this.keepMaxStack = keepMaxStack;
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x0003F838 File Offset: 0x0003DA38
		internal MethodBodyWriter(ITokenProvider helper)
		{
			this.helper = helper;
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x0003F848 File Offset: 0x0003DA48
		internal void Reset(CilBody cilBody, bool keepMaxStack)
		{
			base.Reset(cilBody.Instructions, cilBody.ExceptionHandlers);
			this.cilBody = cilBody;
			this.keepMaxStack = keepMaxStack;
			this.codeSize = 0U;
			this.maxStack = 0U;
			this.code = null;
			this.extraSections = null;
			this.localVarSigTok = 0U;
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x0003F898 File Offset: 0x0003DA98
		public void Write()
		{
			this.codeSize = base.InitializeInstructionOffsets();
			this.maxStack = (this.keepMaxStack ? ((uint)this.cilBody.MaxStack) : base.GetMaxStack());
			if (this.NeedFatHeader())
			{
				this.WriteFatHeader();
			}
			else
			{
				this.WriteTinyHeader();
			}
			if (this.exceptionHandlers.Count > 0)
			{
				this.WriteExceptionHandlers();
			}
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x0003F8FC File Offset: 0x0003DAFC
		public byte[] GetFullMethodBody()
		{
			int num = Utils.AlignUp(this.code.Length, 4U) - this.code.Length;
			byte[] array = new byte[this.code.Length + ((this.extraSections == null) ? 0 : (num + this.extraSections.Length))];
			Array.Copy(this.code, 0, array, 0, this.code.Length);
			if (this.extraSections != null)
			{
				Array.Copy(this.extraSections, 0, array, this.code.Length + num, this.extraSections.Length);
			}
			return array;
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x0003F983 File Offset: 0x0003DB83
		private bool NeedFatHeader()
		{
			return this.codeSize > 63U || this.exceptionHandlers.Count > 0 || this.cilBody.HasVariables || this.maxStack > 8U;
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x0003F9B8 File Offset: 0x0003DBB8
		private void WriteFatHeader()
		{
			if (this.maxStack > 65535U)
			{
				base.Error("MaxStack is too big");
				this.maxStack = 65535U;
			}
			ushort num = 12291;
			if (this.exceptionHandlers.Count > 0)
			{
				num |= 8;
			}
			if (this.cilBody.InitLocals)
			{
				num |= 16;
			}
			this.code = new byte[12U + this.codeSize];
			ArrayWriter arrayWriter = new ArrayWriter(this.code);
			arrayWriter.WriteUInt16(num);
			arrayWriter.WriteUInt16((ushort)this.maxStack);
			arrayWriter.WriteUInt32(this.codeSize);
			arrayWriter.WriteUInt32(this.localVarSigTok = this.helper.GetToken(this.GetLocals(), this.cilBody.LocalVarSigTok).Raw);
			if (base.WriteInstructions(ref arrayWriter) != this.codeSize)
			{
				base.Error("Didn't write all code bytes");
			}
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x0003FAA8 File Offset: 0x0003DCA8
		private IList<TypeSig> GetLocals()
		{
			TypeSig[] array = new TypeSig[this.cilBody.Variables.Count];
			for (int i = 0; i < this.cilBody.Variables.Count; i++)
			{
				array[i] = this.cilBody.Variables[i].Type;
			}
			return array;
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x0003FB00 File Offset: 0x0003DD00
		private void WriteTinyHeader()
		{
			this.localVarSigTok = 0U;
			this.code = new byte[1U + this.codeSize];
			ArrayWriter arrayWriter = new ArrayWriter(this.code);
			arrayWriter.WriteByte((byte)(this.codeSize << 2 | 2U));
			if (base.WriteInstructions(ref arrayWriter) != this.codeSize)
			{
				base.Error("Didn't write all code bytes");
			}
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x0003FB61 File Offset: 0x0003DD61
		private void WriteExceptionHandlers()
		{
			if (this.NeedFatExceptionClauses())
			{
				this.extraSections = this.WriteFatExceptionClauses();
				return;
			}
			this.extraSections = this.WriteSmallExceptionClauses();
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x0003FB84 File Offset: 0x0003DD84
		private bool NeedFatExceptionClauses()
		{
			IList<ExceptionHandler> exceptionHandlers = this.exceptionHandlers;
			if (exceptionHandlers.Count > 20)
			{
				return true;
			}
			for (int i = 0; i < exceptionHandlers.Count; i++)
			{
				ExceptionHandler exceptionHandler = exceptionHandlers[i];
				if (!this.FitsInSmallExceptionClause(exceptionHandler.TryStart, exceptionHandler.TryEnd))
				{
					return true;
				}
				if (!this.FitsInSmallExceptionClause(exceptionHandler.HandlerStart, exceptionHandler.HandlerEnd))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x0003FBEC File Offset: 0x0003DDEC
		private bool FitsInSmallExceptionClause(Instruction start, Instruction end)
		{
			uint offset = this.GetOffset2(start);
			uint offset2 = this.GetOffset2(end);
			return offset2 >= offset && offset <= 65535U && offset2 - offset <= 255U;
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x0003FC26 File Offset: 0x0003DE26
		private uint GetOffset2(Instruction instr)
		{
			if (instr == null)
			{
				return this.codeSize;
			}
			return base.GetOffset(instr);
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x0003FC3C File Offset: 0x0003DE3C
		private byte[] WriteFatExceptionClauses()
		{
			IList<ExceptionHandler> exceptionHandlers = this.exceptionHandlers;
			int num = exceptionHandlers.Count;
			if (num > 699050)
			{
				base.Error("Too many exception handlers");
				num = 699050;
			}
			byte[] array = new byte[num * 24 + 4];
			ArrayWriter arrayWriter = new ArrayWriter(array);
			arrayWriter.WriteUInt32((uint)(num * 24 + 4 << 8 | 65));
			for (int i = 0; i < num; i++)
			{
				ExceptionHandler exceptionHandler = exceptionHandlers[i];
				arrayWriter.WriteUInt32((uint)exceptionHandler.HandlerType);
				uint offset = this.GetOffset2(exceptionHandler.TryStart);
				uint offset2 = this.GetOffset2(exceptionHandler.TryEnd);
				if (offset2 <= offset)
				{
					base.Error("Exception handler: TryEnd <= TryStart");
				}
				arrayWriter.WriteUInt32(offset);
				arrayWriter.WriteUInt32(offset2 - offset);
				offset = this.GetOffset2(exceptionHandler.HandlerStart);
				offset2 = this.GetOffset2(exceptionHandler.HandlerEnd);
				if (offset2 <= offset)
				{
					base.Error("Exception handler: HandlerEnd <= HandlerStart");
				}
				arrayWriter.WriteUInt32(offset);
				arrayWriter.WriteUInt32(offset2 - offset);
				if (exceptionHandler.HandlerType == ExceptionHandlerType.Catch)
				{
					arrayWriter.WriteUInt32(this.helper.GetToken(exceptionHandler.CatchType).Raw);
				}
				else if (exceptionHandler.HandlerType == ExceptionHandlerType.Filter)
				{
					arrayWriter.WriteUInt32(this.GetOffset2(exceptionHandler.FilterStart));
				}
				else
				{
					arrayWriter.WriteInt32(0);
				}
			}
			if (arrayWriter.Position != array.Length)
			{
				throw new InvalidOperationException();
			}
			return array;
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x0003FDB4 File Offset: 0x0003DFB4
		private byte[] WriteSmallExceptionClauses()
		{
			IList<ExceptionHandler> exceptionHandlers = this.exceptionHandlers;
			int num = exceptionHandlers.Count;
			if (num > 20)
			{
				base.Error("Too many exception handlers");
				num = 20;
			}
			byte[] array = new byte[num * 12 + 4];
			ArrayWriter arrayWriter = new ArrayWriter(array);
			arrayWriter.WriteUInt32((uint)(num * 12 + 4 << 8 | 1));
			for (int i = 0; i < num; i++)
			{
				ExceptionHandler exceptionHandler = exceptionHandlers[i];
				arrayWriter.WriteUInt16((ushort)exceptionHandler.HandlerType);
				uint offset = this.GetOffset2(exceptionHandler.TryStart);
				uint offset2 = this.GetOffset2(exceptionHandler.TryEnd);
				if (offset2 <= offset)
				{
					base.Error("Exception handler: TryEnd <= TryStart");
				}
				arrayWriter.WriteUInt16((ushort)offset);
				arrayWriter.WriteByte((byte)(offset2 - offset));
				offset = this.GetOffset2(exceptionHandler.HandlerStart);
				offset2 = this.GetOffset2(exceptionHandler.HandlerEnd);
				if (offset2 <= offset)
				{
					base.Error("Exception handler: HandlerEnd <= HandlerStart");
				}
				arrayWriter.WriteUInt16((ushort)offset);
				arrayWriter.WriteByte((byte)(offset2 - offset));
				if (exceptionHandler.HandlerType == ExceptionHandlerType.Catch)
				{
					arrayWriter.WriteUInt32(this.helper.GetToken(exceptionHandler.CatchType).Raw);
				}
				else if (exceptionHandler.HandlerType == ExceptionHandlerType.Filter)
				{
					arrayWriter.WriteUInt32(this.GetOffset2(exceptionHandler.FilterStart));
				}
				else
				{
					arrayWriter.WriteInt32(0);
				}
			}
			if (arrayWriter.Position != array.Length)
			{
				throw new InvalidOperationException();
			}
			return array;
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x0003FF2A File Offset: 0x0003E12A
		protected override void ErrorImpl(string message)
		{
			this.helper.Error(message);
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x0003FF38 File Offset: 0x0003E138
		protected override void WriteInlineField(ref ArrayWriter writer, Instruction instr)
		{
			writer.WriteUInt32(this.helper.GetToken(instr.Operand).Raw);
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x0003FF64 File Offset: 0x0003E164
		protected override void WriteInlineMethod(ref ArrayWriter writer, Instruction instr)
		{
			writer.WriteUInt32(this.helper.GetToken(instr.Operand).Raw);
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x0003FF90 File Offset: 0x0003E190
		protected override void WriteInlineSig(ref ArrayWriter writer, Instruction instr)
		{
			writer.WriteUInt32(this.helper.GetToken(instr.Operand).Raw);
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x0003FFBC File Offset: 0x0003E1BC
		protected override void WriteInlineString(ref ArrayWriter writer, Instruction instr)
		{
			writer.WriteUInt32(this.helper.GetToken(instr.Operand).Raw);
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x0003FFE8 File Offset: 0x0003E1E8
		protected override void WriteInlineTok(ref ArrayWriter writer, Instruction instr)
		{
			writer.WriteUInt32(this.helper.GetToken(instr.Operand).Raw);
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x00040014 File Offset: 0x0003E214
		protected override void WriteInlineType(ref ArrayWriter writer, Instruction instr)
		{
			writer.WriteUInt32(this.helper.GetToken(instr.Operand).Raw);
		}

		// Token: 0x04000703 RID: 1795
		private readonly ITokenProvider helper;

		// Token: 0x04000704 RID: 1796
		private CilBody cilBody;

		// Token: 0x04000705 RID: 1797
		private bool keepMaxStack;

		// Token: 0x04000706 RID: 1798
		private uint codeSize;

		// Token: 0x04000707 RID: 1799
		private uint maxStack;

		// Token: 0x04000708 RID: 1800
		private byte[] code;

		// Token: 0x04000709 RID: 1801
		private byte[] extraSections;

		// Token: 0x0400070A RID: 1802
		private uint localVarSigTok;
	}
}

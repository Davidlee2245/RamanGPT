using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000193 RID: 403
	public abstract class MethodBodyWriterBase
	{
		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x00040040 File Offset: 0x0003E240
		public bool ErrorDetected
		{
			get
			{
				return this.errors > 0;
			}
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x0004004B File Offset: 0x0003E24B
		internal MethodBodyWriterBase()
		{
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x00040069 File Offset: 0x0003E269
		protected MethodBodyWriterBase(IList<Instruction> instructions, IList<ExceptionHandler> exceptionHandlers)
		{
			this.instructions = instructions;
			this.exceptionHandlers = exceptionHandlers;
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x00040095 File Offset: 0x0003E295
		internal void Reset(IList<Instruction> instructions, IList<ExceptionHandler> exceptionHandlers)
		{
			this.instructions = instructions;
			this.exceptionHandlers = exceptionHandlers;
			this.offsets.Clear();
			this.firstInstructionOffset = 0U;
			this.errors = 0;
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x000400BE File Offset: 0x0003E2BE
		protected void Error(string message)
		{
			this.errors++;
			this.ErrorImpl(message);
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x000400D5 File Offset: 0x0003E2D5
		protected virtual void ErrorImpl(string message)
		{
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x000400D8 File Offset: 0x0003E2D8
		protected uint GetMaxStack()
		{
			if (this.instructions.Count == 0)
			{
				return 0U;
			}
			this.maxStackCalculator.Reset(this.instructions, this.exceptionHandlers);
			uint num;
			if (!this.maxStackCalculator.Calculate(out num))
			{
				this.Error("Error calculating max stack value. If the method's obfuscated, set CilBody.KeepOldMaxStack or MetadataOptions.Flags (KeepOldMaxStack, global option) to ignore this error. Otherwise fix your generated CIL code so it conforms to the ECMA standard.");
				num += 8U;
			}
			return num;
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x0004012C File Offset: 0x0003E32C
		protected uint GetOffset(Instruction instr)
		{
			if (instr == null)
			{
				this.Error("Instruction is null");
				return 0U;
			}
			uint result;
			if (this.offsets.TryGetValue(instr, out result))
			{
				return result;
			}
			this.Error("Found some other method's instruction or a removed instruction. You probably removed an instruction that is the target of a branch instruction or an instruction that's the first/last instruction in an exception handler.");
			return 0U;
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x00040168 File Offset: 0x0003E368
		protected uint InitializeInstructionOffsets()
		{
			uint num = 0U;
			IList<Instruction> list = this.instructions;
			for (int i = 0; i < list.Count; i++)
			{
				Instruction instruction = list[i];
				if (instruction != null)
				{
					this.offsets[instruction] = num;
					num += this.GetSizeOfInstruction(instruction);
				}
			}
			return num;
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x000401B2 File Offset: 0x0003E3B2
		protected virtual uint GetSizeOfInstruction(Instruction instr)
		{
			return (uint)instr.GetSize();
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x000401BC File Offset: 0x0003E3BC
		protected uint WriteInstructions(ref ArrayWriter writer)
		{
			this.firstInstructionOffset = (uint)writer.Position;
			IList<Instruction> list = this.instructions;
			for (int i = 0; i < list.Count; i++)
			{
				Instruction instruction = list[i];
				if (instruction != null)
				{
					this.WriteInstruction(ref writer, instruction);
				}
			}
			return this.ToInstructionOffset(ref writer);
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x00040207 File Offset: 0x0003E407
		protected uint ToInstructionOffset(ref ArrayWriter writer)
		{
			return (uint)(writer.Position - (int)this.firstInstructionOffset);
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x00040216 File Offset: 0x0003E416
		protected virtual void WriteInstruction(ref ArrayWriter writer, Instruction instr)
		{
			this.WriteOpCode(ref writer, instr);
			this.WriteOperand(ref writer, instr);
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x00040228 File Offset: 0x0003E428
		protected void WriteOpCode(ref ArrayWriter writer, Instruction instr)
		{
			Code code = instr.OpCode.Code;
			if (code <= Code.Prefixref)
			{
				writer.WriteByte((byte)code);
				return;
			}
			if (code >> 8 == Code.Prefix1)
			{
				writer.WriteByte((byte)(code >> 8));
				writer.WriteByte((byte)code);
				return;
			}
			if (code == Code.UNKNOWN1)
			{
				writer.WriteByte(0);
				return;
			}
			if (code == Code.UNKNOWN2)
			{
				writer.WriteUInt16(0);
				return;
			}
			this.Error("Unknown instruction");
			writer.WriteByte(0);
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x000402A4 File Offset: 0x0003E4A4
		protected void WriteOperand(ref ArrayWriter writer, Instruction instr)
		{
			switch (instr.OpCode.OperandType)
			{
			case OperandType.InlineBrTarget:
				this.WriteInlineBrTarget(ref writer, instr);
				return;
			case OperandType.InlineField:
				this.WriteInlineField(ref writer, instr);
				return;
			case OperandType.InlineI:
				this.WriteInlineI(ref writer, instr);
				return;
			case OperandType.InlineI8:
				this.WriteInlineI8(ref writer, instr);
				return;
			case OperandType.InlineMethod:
				this.WriteInlineMethod(ref writer, instr);
				return;
			case OperandType.InlineNone:
				this.WriteInlineNone(ref writer, instr);
				return;
			case OperandType.InlinePhi:
				this.WriteInlinePhi(ref writer, instr);
				return;
			case OperandType.InlineR:
				this.WriteInlineR(ref writer, instr);
				return;
			case OperandType.InlineSig:
				this.WriteInlineSig(ref writer, instr);
				return;
			case OperandType.InlineString:
				this.WriteInlineString(ref writer, instr);
				return;
			case OperandType.InlineSwitch:
				this.WriteInlineSwitch(ref writer, instr);
				return;
			case OperandType.InlineTok:
				this.WriteInlineTok(ref writer, instr);
				return;
			case OperandType.InlineType:
				this.WriteInlineType(ref writer, instr);
				return;
			case OperandType.InlineVar:
				this.WriteInlineVar(ref writer, instr);
				return;
			case OperandType.ShortInlineBrTarget:
				this.WriteShortInlineBrTarget(ref writer, instr);
				return;
			case OperandType.ShortInlineI:
				this.WriteShortInlineI(ref writer, instr);
				return;
			case OperandType.ShortInlineR:
				this.WriteShortInlineR(ref writer, instr);
				return;
			case OperandType.ShortInlineVar:
				this.WriteShortInlineVar(ref writer, instr);
				return;
			}
			this.Error("Unknown operand type");
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x000403C4 File Offset: 0x0003E5C4
		protected virtual void WriteInlineBrTarget(ref ArrayWriter writer, Instruction instr)
		{
			uint value = this.GetOffset(instr.Operand as Instruction) - (this.ToInstructionOffset(ref writer) + 4U);
			writer.WriteUInt32(value);
		}

		// Token: 0x060015F4 RID: 5620
		protected abstract void WriteInlineField(ref ArrayWriter writer, Instruction instr);

		// Token: 0x060015F5 RID: 5621 RVA: 0x000403F4 File Offset: 0x0003E5F4
		protected virtual void WriteInlineI(ref ArrayWriter writer, Instruction instr)
		{
			if (instr.Operand is int)
			{
				writer.WriteInt32((int)instr.Operand);
				return;
			}
			this.Error("Operand is not an Int32");
			writer.WriteInt32(0);
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x00040427 File Offset: 0x0003E627
		protected virtual void WriteInlineI8(ref ArrayWriter writer, Instruction instr)
		{
			if (instr.Operand is long)
			{
				writer.WriteInt64((long)instr.Operand);
				return;
			}
			this.Error("Operand is not an Int64");
			writer.WriteInt64(0L);
		}

		// Token: 0x060015F7 RID: 5623
		protected abstract void WriteInlineMethod(ref ArrayWriter writer, Instruction instr);

		// Token: 0x060015F8 RID: 5624 RVA: 0x0004045B File Offset: 0x0003E65B
		protected virtual void WriteInlineNone(ref ArrayWriter writer, Instruction instr)
		{
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x0004045D File Offset: 0x0003E65D
		protected virtual void WriteInlinePhi(ref ArrayWriter writer, Instruction instr)
		{
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x0004045F File Offset: 0x0003E65F
		protected virtual void WriteInlineR(ref ArrayWriter writer, Instruction instr)
		{
			if (instr.Operand is double)
			{
				writer.WriteDouble((double)instr.Operand);
				return;
			}
			this.Error("Operand is not a Double");
			writer.WriteDouble(0.0);
		}

		// Token: 0x060015FB RID: 5627
		protected abstract void WriteInlineSig(ref ArrayWriter writer, Instruction instr);

		// Token: 0x060015FC RID: 5628
		protected abstract void WriteInlineString(ref ArrayWriter writer, Instruction instr);

		// Token: 0x060015FD RID: 5629 RVA: 0x0004049C File Offset: 0x0003E69C
		protected virtual void WriteInlineSwitch(ref ArrayWriter writer, Instruction instr)
		{
			IList<Instruction> list = instr.Operand as IList<Instruction>;
			if (list == null)
			{
				this.Error("switch operand is not a list of instructions");
				writer.WriteInt32(0);
				return;
			}
			uint num = (uint)((ulong)(this.ToInstructionOffset(ref writer) + 4U) + (ulong)((long)(list.Count * 4)));
			writer.WriteInt32(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				Instruction instr2 = list[i];
				writer.WriteUInt32(this.GetOffset(instr2) - num);
			}
		}

		// Token: 0x060015FE RID: 5630
		protected abstract void WriteInlineTok(ref ArrayWriter writer, Instruction instr);

		// Token: 0x060015FF RID: 5631
		protected abstract void WriteInlineType(ref ArrayWriter writer, Instruction instr);

		// Token: 0x06001600 RID: 5632 RVA: 0x00040518 File Offset: 0x0003E718
		protected virtual void WriteInlineVar(ref ArrayWriter writer, Instruction instr)
		{
			IVariable variable = instr.Operand as IVariable;
			if (variable == null)
			{
				this.Error("Operand is not a local/arg");
				writer.WriteUInt16(0);
				return;
			}
			int index = variable.Index;
			if (0 <= index && index <= 65535)
			{
				writer.WriteUInt16((ushort)index);
				return;
			}
			this.Error("Local/arg index doesn't fit in a UInt16");
			writer.WriteUInt16(0);
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x00040578 File Offset: 0x0003E778
		protected virtual void WriteShortInlineBrTarget(ref ArrayWriter writer, Instruction instr)
		{
			int num = (int)(this.GetOffset(instr.Operand as Instruction) - (this.ToInstructionOffset(ref writer) + 1U));
			if (-128 <= num && num <= 127)
			{
				writer.WriteSByte((sbyte)num);
				return;
			}
			this.Error("Target instruction is too far away for a short branch. Use the long branch or call CilBody.SimplifyBranches() and CilBody.OptimizeBranches()");
			writer.WriteByte(0);
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x000405C8 File Offset: 0x0003E7C8
		protected virtual void WriteShortInlineI(ref ArrayWriter writer, Instruction instr)
		{
			if (instr.Operand is sbyte)
			{
				writer.WriteSByte((sbyte)instr.Operand);
				return;
			}
			if (instr.Operand is byte)
			{
				writer.WriteByte((byte)instr.Operand);
				return;
			}
			this.Error("Operand is not a Byte or a SByte");
			writer.WriteByte(0);
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x00040625 File Offset: 0x0003E825
		protected virtual void WriteShortInlineR(ref ArrayWriter writer, Instruction instr)
		{
			if (instr.Operand is float)
			{
				writer.WriteSingle((float)instr.Operand);
				return;
			}
			this.Error("Operand is not a Single");
			writer.WriteSingle(0f);
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x0004065C File Offset: 0x0003E85C
		protected virtual void WriteShortInlineVar(ref ArrayWriter writer, Instruction instr)
		{
			IVariable variable = instr.Operand as IVariable;
			if (variable == null)
			{
				this.Error("Operand is not a local/arg");
				writer.WriteByte(0);
				return;
			}
			int index = variable.Index;
			if (0 <= index && index <= 255)
			{
				writer.WriteByte((byte)index);
				return;
			}
			this.Error("Local/arg index doesn't fit in a Byte. Use the longer ldloc/ldarg/stloc/starg instruction.");
			writer.WriteByte(0);
		}

		// Token: 0x0400070B RID: 1803
		protected IList<Instruction> instructions;

		// Token: 0x0400070C RID: 1804
		protected IList<ExceptionHandler> exceptionHandlers;

		// Token: 0x0400070D RID: 1805
		private readonly Dictionary<Instruction, uint> offsets = new Dictionary<Instruction, uint>();

		// Token: 0x0400070E RID: 1806
		private uint firstInstructionOffset;

		// Token: 0x0400070F RID: 1807
		private int errors;

		// Token: 0x04000710 RID: 1808
		private MaxStackCalculator maxStackCalculator = MaxStackCalculator.Create();
	}
}

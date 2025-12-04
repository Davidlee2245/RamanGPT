using System;
using System.Collections.Generic;
using dnlib.IO;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002C0 RID: 704
	public abstract class MethodBodyReaderBase
	{
		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x00064E75 File Offset: 0x00063075
		public IList<Parameter> Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x00064E7D File Offset: 0x0006307D
		public IList<Local> Locals
		{
			get
			{
				return this.locals;
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x00064E85 File Offset: 0x00063085
		public IList<Instruction> Instructions
		{
			get
			{
				return this.instructions;
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x00064E8D File Offset: 0x0006308D
		public IList<ExceptionHandler> ExceptionHandlers
		{
			get
			{
				return this.exceptionHandlers;
			}
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x00064E95 File Offset: 0x00063095
		protected MethodBodyReaderBase()
		{
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x00064EB3 File Offset: 0x000630B3
		protected MethodBodyReaderBase(DataReader reader) : this(reader, null)
		{
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x00064EBD File Offset: 0x000630BD
		protected MethodBodyReaderBase(DataReader reader, IList<Parameter> parameters)
		{
			this.reader = reader;
			this.parameters = parameters;
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x00064EEC File Offset: 0x000630EC
		protected void SetLocals(IList<TypeSig> newLocals)
		{
			IList<Local> list = this.locals;
			list.Clear();
			if (newLocals == null)
			{
				return;
			}
			int count = newLocals.Count;
			for (int i = 0; i < count; i++)
			{
				list.Add(new Local(newLocals[i]));
			}
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x00064F30 File Offset: 0x00063130
		protected void SetLocals(IList<Local> newLocals)
		{
			IList<Local> list = this.locals;
			list.Clear();
			if (newLocals == null)
			{
				return;
			}
			int count = newLocals.Count;
			for (int i = 0; i < count; i++)
			{
				list.Add(new Local(newLocals[i].Type));
			}
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x00064F78 File Offset: 0x00063178
		protected void ReadInstructions(int numInstrs)
		{
			this.codeStartOffs = this.reader.Position;
			this.codeEndOffs = this.reader.Length;
			this.instructions = new List<Instruction>(numInstrs);
			this.currentOffset = 0U;
			IList<Instruction> list = this.instructions;
			int num = 0;
			while (num < numInstrs && this.reader.Position < this.codeEndOffs)
			{
				list.Add(this.ReadOneInstruction());
				num++;
			}
			this.FixBranches();
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x00064FF4 File Offset: 0x000631F4
		protected void ReadInstructionsNumBytes(uint codeSize)
		{
			this.codeStartOffs = this.reader.Position;
			this.codeEndOffs = this.reader.Position + codeSize;
			if (this.codeEndOffs < this.codeStartOffs || this.codeEndOffs > this.reader.Length)
			{
				throw new InvalidMethodException("Invalid code size");
			}
			this.instructions = new List<Instruction>();
			this.currentOffset = 0U;
			IList<Instruction> list = this.instructions;
			while (this.reader.Position < this.codeEndOffs)
			{
				list.Add(this.ReadOneInstruction());
			}
			this.reader.Position = this.codeEndOffs;
			this.FixBranches();
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x000650A4 File Offset: 0x000632A4
		private void FixBranches()
		{
			IList<Instruction> list = this.instructions;
			int count = list.Count;
			int i = 0;
			while (i < count)
			{
				Instruction instruction = list[i];
				OperandType operandType = instruction.OpCode.OperandType;
				if (operandType == OperandType.InlineBrTarget)
				{
					goto IL_3A;
				}
				if (operandType != OperandType.InlineSwitch)
				{
					if (operandType == OperandType.ShortInlineBrTarget)
					{
						goto IL_3A;
					}
				}
				else
				{
					IList<uint> list2 = (IList<uint>)instruction.Operand;
					Instruction[] array = new Instruction[list2.Count];
					for (int j = 0; j < list2.Count; j++)
					{
						array[j] = this.GetInstruction(list2[j]);
					}
					instruction.Operand = array;
				}
				IL_A0:
				i++;
				continue;
				IL_3A:
				instruction.Operand = this.GetInstruction((uint)instruction.Operand);
				goto IL_A0;
			}
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x0006515C File Offset: 0x0006335C
		protected Instruction GetInstruction(uint offset)
		{
			IList<Instruction> list = this.instructions;
			int num = 0;
			int num2 = list.Count - 1;
			while (num <= num2 && num2 != -1)
			{
				int num3 = (num + num2) / 2;
				Instruction instruction = list[num3];
				if (instruction.Offset == offset)
				{
					return instruction;
				}
				if (offset < instruction.Offset)
				{
					num2 = num3 - 1;
				}
				else
				{
					num = num3 + 1;
				}
			}
			return null;
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x000651B8 File Offset: 0x000633B8
		protected Instruction GetInstructionThrow(uint offset)
		{
			Instruction instruction = this.GetInstruction(offset);
			if (instruction != null)
			{
				return instruction;
			}
			throw new InvalidOperationException(string.Format("There's no instruction @ {0:X4}", offset));
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x000651E8 File Offset: 0x000633E8
		private Instruction ReadOneInstruction()
		{
			Instruction instruction = new Instruction();
			instruction.Offset = this.currentOffset;
			instruction.OpCode = this.ReadOpCode();
			instruction.Operand = this.ReadOperand(instruction);
			if (instruction.OpCode.Code == Code.Switch)
			{
				IList<uint> list = (IList<uint>)instruction.Operand;
				this.currentOffset += (uint)(instruction.OpCode.Size + 4 + 4 * list.Count);
			}
			else
			{
				this.currentOffset += (uint)instruction.GetSize();
			}
			if (this.currentOffset < instruction.Offset)
			{
				this.reader.Position = this.codeEndOffs;
			}
			return instruction;
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x00065294 File Offset: 0x00063494
		private OpCode ReadOpCode()
		{
			byte b = this.reader.ReadByte();
			if (b != 254)
			{
				return OpCodes.OneByteOpCodes[(int)b];
			}
			return OpCodes.TwoByteOpCodes[(int)this.reader.ReadByte()];
		}

		// Token: 0x060020E0 RID: 8416 RVA: 0x000652D0 File Offset: 0x000634D0
		private object ReadOperand(Instruction instr)
		{
			switch (instr.OpCode.OperandType)
			{
			case OperandType.InlineBrTarget:
				return this.ReadInlineBrTarget(instr);
			case OperandType.InlineField:
				return this.ReadInlineField(instr);
			case OperandType.InlineI:
				return this.ReadInlineI(instr);
			case OperandType.InlineI8:
				return this.ReadInlineI8(instr);
			case OperandType.InlineMethod:
				return this.ReadInlineMethod(instr);
			case OperandType.InlineNone:
				return this.ReadInlineNone(instr);
			case OperandType.InlinePhi:
				return this.ReadInlinePhi(instr);
			case OperandType.InlineR:
				return this.ReadInlineR(instr);
			case OperandType.InlineSig:
				return this.ReadInlineSig(instr);
			case OperandType.InlineString:
				return this.ReadInlineString(instr);
			case OperandType.InlineSwitch:
				return this.ReadInlineSwitch(instr);
			case OperandType.InlineTok:
				return this.ReadInlineTok(instr);
			case OperandType.InlineType:
				return this.ReadInlineType(instr);
			case OperandType.InlineVar:
				return this.ReadInlineVar(instr);
			case OperandType.ShortInlineBrTarget:
				return this.ReadShortInlineBrTarget(instr);
			case OperandType.ShortInlineI:
				return this.ReadShortInlineI(instr);
			case OperandType.ShortInlineR:
				return this.ReadShortInlineR(instr);
			case OperandType.ShortInlineVar:
				return this.ReadShortInlineVar(instr);
			}
			throw new InvalidOperationException("Invalid OpCode.OperandType");
		}

		// Token: 0x060020E1 RID: 8417 RVA: 0x00065433 File Offset: 0x00063633
		protected virtual uint ReadInlineBrTarget(Instruction instr)
		{
			return instr.Offset + (uint)instr.GetSize() + this.reader.ReadUInt32();
		}

		// Token: 0x060020E2 RID: 8418
		protected abstract IField ReadInlineField(Instruction instr);

		// Token: 0x060020E3 RID: 8419 RVA: 0x0006544E File Offset: 0x0006364E
		protected virtual int ReadInlineI(Instruction instr)
		{
			return this.reader.ReadInt32();
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x0006545B File Offset: 0x0006365B
		protected virtual long ReadInlineI8(Instruction instr)
		{
			return this.reader.ReadInt64();
		}

		// Token: 0x060020E5 RID: 8421
		protected abstract IMethod ReadInlineMethod(Instruction instr);

		// Token: 0x060020E6 RID: 8422 RVA: 0x00065468 File Offset: 0x00063668
		protected virtual object ReadInlineNone(Instruction instr)
		{
			return null;
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x0006546B File Offset: 0x0006366B
		protected virtual object ReadInlinePhi(Instruction instr)
		{
			return null;
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x0006546E File Offset: 0x0006366E
		protected virtual double ReadInlineR(Instruction instr)
		{
			return this.reader.ReadDouble();
		}

		// Token: 0x060020E9 RID: 8425
		protected abstract MethodSig ReadInlineSig(Instruction instr);

		// Token: 0x060020EA RID: 8426
		protected abstract string ReadInlineString(Instruction instr);

		// Token: 0x060020EB RID: 8427 RVA: 0x0006547C File Offset: 0x0006367C
		protected virtual IList<uint> ReadInlineSwitch(Instruction instr)
		{
			uint num = this.reader.ReadUInt32();
			long num2 = (long)((ulong)instr.Offset + (ulong)((long)instr.OpCode.Size) + 4UL + (ulong)num * 4UL);
			if (num2 > (long)((ulong)-1) || (ulong)this.codeStartOffs + (ulong)num2 > (ulong)this.codeEndOffs)
			{
				this.reader.Position = this.codeEndOffs;
				return Array2.Empty<uint>();
			}
			uint[] array = new uint[num];
			uint num3 = (uint)num2;
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = num3 + this.reader.ReadUInt32();
			}
			return array;
		}

		// Token: 0x060020EC RID: 8428
		protected abstract ITokenOperand ReadInlineTok(Instruction instr);

		// Token: 0x060020ED RID: 8429
		protected abstract ITypeDefOrRef ReadInlineType(Instruction instr);

		// Token: 0x060020EE RID: 8430 RVA: 0x0006550F File Offset: 0x0006370F
		protected virtual IVariable ReadInlineVar(Instruction instr)
		{
			if (MethodBodyReaderBase.IsArgOperandInstruction(instr))
			{
				return this.ReadInlineVarArg(instr);
			}
			return this.ReadInlineVarLocal(instr);
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x00065528 File Offset: 0x00063728
		protected virtual Parameter ReadInlineVarArg(Instruction instr)
		{
			return this.GetParameter((int)this.reader.ReadUInt16());
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x0006553B File Offset: 0x0006373B
		protected virtual Local ReadInlineVarLocal(Instruction instr)
		{
			return this.GetLocal((int)this.reader.ReadUInt16());
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x0006554E File Offset: 0x0006374E
		protected virtual uint ReadShortInlineBrTarget(Instruction instr)
		{
			return instr.Offset + (uint)instr.GetSize() + (uint)this.reader.ReadSByte();
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x00065569 File Offset: 0x00063769
		protected virtual object ReadShortInlineI(Instruction instr)
		{
			if (instr.OpCode.Code == Code.Ldc_I4_S)
			{
				return this.reader.ReadSByte();
			}
			return this.reader.ReadByte();
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x0006559B File Offset: 0x0006379B
		protected virtual float ReadShortInlineR(Instruction instr)
		{
			return this.reader.ReadSingle();
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x000655A8 File Offset: 0x000637A8
		protected virtual IVariable ReadShortInlineVar(Instruction instr)
		{
			if (MethodBodyReaderBase.IsArgOperandInstruction(instr))
			{
				return this.ReadShortInlineVarArg(instr);
			}
			return this.ReadShortInlineVarLocal(instr);
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x000655C1 File Offset: 0x000637C1
		protected virtual Parameter ReadShortInlineVarArg(Instruction instr)
		{
			return this.GetParameter((int)this.reader.ReadByte());
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x000655D4 File Offset: 0x000637D4
		protected virtual Local ReadShortInlineVarLocal(Instruction instr)
		{
			return this.GetLocal((int)this.reader.ReadByte());
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x000655E8 File Offset: 0x000637E8
		protected static bool IsArgOperandInstruction(Instruction instr)
		{
			Code code = instr.OpCode.Code;
			return code - Code.Ldarg_S <= 2 || code - Code.Ldarg <= 2;
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x00065618 File Offset: 0x00063818
		protected Parameter GetParameter(int index)
		{
			IList<Parameter> list = this.parameters;
			if (index < list.Count)
			{
				return list[index];
			}
			return null;
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x00065640 File Offset: 0x00063840
		protected Local GetLocal(int index)
		{
			IList<Local> list = this.locals;
			if (index < list.Count)
			{
				return list[index];
			}
			return null;
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x00065668 File Offset: 0x00063868
		protected bool Add(ExceptionHandler eh)
		{
			uint offset = this.GetOffset(eh.TryStart);
			uint offset2 = this.GetOffset(eh.TryEnd);
			if (offset2 <= offset)
			{
				return false;
			}
			uint offset3 = this.GetOffset(eh.HandlerStart);
			uint offset4 = this.GetOffset(eh.HandlerEnd);
			if (offset4 <= offset3)
			{
				return false;
			}
			if (eh.HandlerType == ExceptionHandlerType.Filter)
			{
				if (eh.FilterStart == null)
				{
					return false;
				}
				if (eh.FilterStart.Offset >= offset3)
				{
					return false;
				}
			}
			if (offset3 <= offset && offset < offset4)
			{
				return false;
			}
			if (offset3 < offset2 && offset2 <= offset4)
			{
				return false;
			}
			if (offset <= offset3 && offset3 < offset2)
			{
				return false;
			}
			if (offset < offset4 && offset4 <= offset2)
			{
				return false;
			}
			this.exceptionHandlers.Add(eh);
			return true;
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x00065710 File Offset: 0x00063910
		private uint GetOffset(Instruction instr)
		{
			if (instr != null)
			{
				return instr.Offset;
			}
			IList<Instruction> list = this.instructions;
			if (list.Count == 0)
			{
				return 0U;
			}
			return list[list.Count - 1].Offset;
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x0006574C File Offset: 0x0006394C
		public virtual void RestoreMethod(MethodDef method)
		{
			CilBody body = method.Body;
			body.Variables.Clear();
			IList<Local> list = this.locals;
			if (list != null)
			{
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					body.Variables.Add(list[i]);
				}
			}
			body.Instructions.Clear();
			IList<Instruction> list2 = this.instructions;
			if (list2 != null)
			{
				int count2 = list2.Count;
				for (int j = 0; j < count2; j++)
				{
					body.Instructions.Add(list2[j]);
				}
			}
			body.ExceptionHandlers.Clear();
			IList<ExceptionHandler> list3 = this.exceptionHandlers;
			if (list3 != null)
			{
				int count3 = list3.Count;
				for (int k = 0; k < count3; k++)
				{
					body.ExceptionHandlers.Add(list3[k]);
				}
			}
		}

		// Token: 0x04000E54 RID: 3668
		protected DataReader reader;

		// Token: 0x04000E55 RID: 3669
		protected IList<Parameter> parameters;

		// Token: 0x04000E56 RID: 3670
		protected IList<Local> locals = new List<Local>();

		// Token: 0x04000E57 RID: 3671
		protected IList<Instruction> instructions;

		// Token: 0x04000E58 RID: 3672
		protected IList<ExceptionHandler> exceptionHandlers = new List<ExceptionHandler>();

		// Token: 0x04000E59 RID: 3673
		private uint currentOffset;

		// Token: 0x04000E5A RID: 3674
		protected uint codeEndOffs;

		// Token: 0x04000E5B RID: 3675
		protected uint codeStartOffs;
	}
}

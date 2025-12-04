using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002C3 RID: 707
	public sealed class OpCode
	{
		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x0600210B RID: 8459 RVA: 0x0006693B File Offset: 0x00064B3B
		public short Value
		{
			get
			{
				return (short)this.Code;
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x0600210C RID: 8460 RVA: 0x00066944 File Offset: 0x00064B44
		public int Size
		{
			get
			{
				if (this.Code >= Code.UNKNOWN1 && this.Code != Code.UNKNOWN1)
				{
					return 2;
				}
				return 1;
			}
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x00066964 File Offset: 0x00064B64
		internal OpCode(string name, Code code, OperandType operandType, FlowControl flowControl, OpCodeType opCodeType, StackBehaviour push, StackBehaviour pop)
		{
			this.Name = name;
			this.Code = code;
			this.OperandType = operandType;
			this.FlowControl = flowControl;
			this.OpCodeType = opCodeType;
			this.StackBehaviourPush = push;
			this.StackBehaviourPop = pop;
			if (code >> 8 == Code.Nop)
			{
				OpCodes.OneByteOpCodes[(int)((byte)code)] = this;
				return;
			}
			if (code >> 8 == Code.Prefix1)
			{
				OpCodes.TwoByteOpCodes[(int)((byte)code)] = this;
			}
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x000669CE File Offset: 0x00064BCE
		public Instruction ToInstruction()
		{
			return Instruction.Create(this);
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x000669D6 File Offset: 0x00064BD6
		public Instruction ToInstruction(byte value)
		{
			return Instruction.Create(this, value);
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x000669DF File Offset: 0x00064BDF
		public Instruction ToInstruction(sbyte value)
		{
			return Instruction.Create(this, value);
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x000669E8 File Offset: 0x00064BE8
		public Instruction ToInstruction(int value)
		{
			return Instruction.Create(this, value);
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x000669F1 File Offset: 0x00064BF1
		public Instruction ToInstruction(long value)
		{
			return Instruction.Create(this, value);
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x000669FA File Offset: 0x00064BFA
		public Instruction ToInstruction(float value)
		{
			return Instruction.Create(this, value);
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x00066A03 File Offset: 0x00064C03
		public Instruction ToInstruction(double value)
		{
			return Instruction.Create(this, value);
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x00066A0C File Offset: 0x00064C0C
		public Instruction ToInstruction(string s)
		{
			return Instruction.Create(this, s);
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x00066A15 File Offset: 0x00064C15
		public Instruction ToInstruction(Instruction target)
		{
			return Instruction.Create(this, target);
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x00066A1E File Offset: 0x00064C1E
		public Instruction ToInstruction(IList<Instruction> targets)
		{
			return Instruction.Create(this, targets);
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x00066A27 File Offset: 0x00064C27
		public Instruction ToInstruction(ITypeDefOrRef type)
		{
			return Instruction.Create(this, type);
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x00066A30 File Offset: 0x00064C30
		public Instruction ToInstruction(CorLibTypeSig type)
		{
			return Instruction.Create(this, type.TypeDefOrRef);
		}

		// Token: 0x0600211A RID: 8474 RVA: 0x00066A3E File Offset: 0x00064C3E
		public Instruction ToInstruction(MemberRef mr)
		{
			return Instruction.Create(this, mr);
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x00066A47 File Offset: 0x00064C47
		public Instruction ToInstruction(IField field)
		{
			return Instruction.Create(this, field);
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x00066A50 File Offset: 0x00064C50
		public Instruction ToInstruction(IMethod method)
		{
			return Instruction.Create(this, method);
		}

		// Token: 0x0600211D RID: 8477 RVA: 0x00066A59 File Offset: 0x00064C59
		public Instruction ToInstruction(ITokenOperand token)
		{
			return Instruction.Create(this, token);
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x00066A62 File Offset: 0x00064C62
		public Instruction ToInstruction(MethodSig methodSig)
		{
			return Instruction.Create(this, methodSig);
		}

		// Token: 0x0600211F RID: 8479 RVA: 0x00066A6B File Offset: 0x00064C6B
		public Instruction ToInstruction(Parameter parameter)
		{
			return Instruction.Create(this, parameter);
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x00066A74 File Offset: 0x00064C74
		public Instruction ToInstruction(Local local)
		{
			return Instruction.Create(this, local);
		}

		// Token: 0x06002121 RID: 8481 RVA: 0x00066A7D File Offset: 0x00064C7D
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x04000E67 RID: 3687
		public readonly string Name;

		// Token: 0x04000E68 RID: 3688
		public readonly Code Code;

		// Token: 0x04000E69 RID: 3689
		public readonly OperandType OperandType;

		// Token: 0x04000E6A RID: 3690
		public readonly FlowControl FlowControl;

		// Token: 0x04000E6B RID: 3691
		public readonly OpCodeType OpCodeType;

		// Token: 0x04000E6C RID: 3692
		public readonly StackBehaviour StackBehaviourPush;

		// Token: 0x04000E6D RID: 3693
		public readonly StackBehaviour StackBehaviourPop;
	}
}

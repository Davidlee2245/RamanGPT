using System;
using System.Collections.Generic;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002B5 RID: 693
	public sealed class Instruction
	{
		// Token: 0x0600202C RID: 8236 RVA: 0x0006324A File Offset: 0x0006144A
		public Instruction()
		{
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x00063252 File Offset: 0x00061452
		public Instruction(OpCode opCode)
		{
			this.OpCode = opCode;
		}

		// Token: 0x0600202E RID: 8238 RVA: 0x00063261 File Offset: 0x00061461
		public Instruction(OpCode opCode, object operand)
		{
			this.OpCode = opCode;
			this.Operand = operand;
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x00063277 File Offset: 0x00061477
		public static Instruction Create(OpCode opCode)
		{
			if (opCode.OperandType != OperandType.InlineNone)
			{
				throw new ArgumentException("Must be a no-operand opcode", "opCode");
			}
			return new Instruction(opCode);
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x00063298 File Offset: 0x00061498
		public static Instruction Create(OpCode opCode, byte value)
		{
			if (opCode.Code != Code.Unaligned)
			{
				throw new ArgumentException("Opcode does not have a byte operand", "opCode");
			}
			return new Instruction(opCode, value);
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x000632C3 File Offset: 0x000614C3
		public static Instruction Create(OpCode opCode, sbyte value)
		{
			if (opCode.Code != Code.Ldc_I4_S)
			{
				throw new ArgumentException("Opcode does not have a sbyte operand", "opCode");
			}
			return new Instruction(opCode, value);
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x000632EB File Offset: 0x000614EB
		public static Instruction Create(OpCode opCode, int value)
		{
			if (opCode.OperandType != OperandType.InlineI)
			{
				throw new ArgumentException("Opcode does not have an int32 operand", "opCode");
			}
			return new Instruction(opCode, value);
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x00063312 File Offset: 0x00061512
		public static Instruction Create(OpCode opCode, long value)
		{
			if (opCode.OperandType != OperandType.InlineI8)
			{
				throw new ArgumentException("Opcode does not have an int64 operand", "opCode");
			}
			return new Instruction(opCode, value);
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x00063339 File Offset: 0x00061539
		public static Instruction Create(OpCode opCode, float value)
		{
			if (opCode.OperandType != OperandType.ShortInlineR)
			{
				throw new ArgumentException("Opcode does not have a real4 operand", "opCode");
			}
			return new Instruction(opCode, value);
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x00063361 File Offset: 0x00061561
		public static Instruction Create(OpCode opCode, double value)
		{
			if (opCode.OperandType != OperandType.InlineR)
			{
				throw new ArgumentException("Opcode does not have a real8 operand", "opCode");
			}
			return new Instruction(opCode, value);
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x00063388 File Offset: 0x00061588
		public static Instruction Create(OpCode opCode, string s)
		{
			if (opCode.OperandType != OperandType.InlineString)
			{
				throw new ArgumentException("Opcode does not have a string operand", "opCode");
			}
			return new Instruction(opCode, s);
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x000633AB File Offset: 0x000615AB
		public static Instruction Create(OpCode opCode, Instruction target)
		{
			if (opCode.OperandType != OperandType.ShortInlineBrTarget && opCode.OperandType != OperandType.InlineBrTarget)
			{
				throw new ArgumentException("Opcode does not have an instruction operand", "opCode");
			}
			return new Instruction(opCode, target);
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x000633D6 File Offset: 0x000615D6
		public static Instruction Create(OpCode opCode, IList<Instruction> targets)
		{
			if (opCode.OperandType != OperandType.InlineSwitch)
			{
				throw new ArgumentException("Opcode does not have a targets array operand", "opCode");
			}
			return new Instruction(opCode, targets);
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x000633F9 File Offset: 0x000615F9
		public static Instruction Create(OpCode opCode, ITypeDefOrRef type)
		{
			if (opCode.OperandType != OperandType.InlineType && opCode.OperandType != OperandType.InlineTok)
			{
				throw new ArgumentException("Opcode does not have a type operand", "opCode");
			}
			return new Instruction(opCode, type);
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x00063426 File Offset: 0x00061626
		public static Instruction Create(OpCode opCode, CorLibTypeSig type)
		{
			return Instruction.Create(opCode, type.TypeDefOrRef);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x00063434 File Offset: 0x00061634
		public static Instruction Create(OpCode opCode, MemberRef mr)
		{
			if (opCode.OperandType != OperandType.InlineField && opCode.OperandType != OperandType.InlineMethod && opCode.OperandType != OperandType.InlineTok)
			{
				throw new ArgumentException("Opcode does not have a field operand", "opCode");
			}
			return new Instruction(opCode, mr);
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x00063469 File Offset: 0x00061669
		public static Instruction Create(OpCode opCode, IField field)
		{
			if (opCode.OperandType != OperandType.InlineField && opCode.OperandType != OperandType.InlineTok)
			{
				throw new ArgumentException("Opcode does not have a field operand", "opCode");
			}
			return new Instruction(opCode, field);
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x00063495 File Offset: 0x00061695
		public static Instruction Create(OpCode opCode, IMethod method)
		{
			if (opCode.OperandType != OperandType.InlineMethod && opCode.OperandType != OperandType.InlineTok)
			{
				throw new ArgumentException("Opcode does not have a method operand", "opCode");
			}
			return new Instruction(opCode, method);
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x000634C1 File Offset: 0x000616C1
		public static Instruction Create(OpCode opCode, ITokenOperand token)
		{
			if (opCode.OperandType != OperandType.InlineTok)
			{
				throw new ArgumentException("Opcode does not have a token operand", "opCode");
			}
			return new Instruction(opCode, token);
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x000634E4 File Offset: 0x000616E4
		public static Instruction Create(OpCode opCode, MethodSig methodSig)
		{
			if (opCode.OperandType != OperandType.InlineSig)
			{
				throw new ArgumentException("Opcode does not have a method sig operand", "opCode");
			}
			return new Instruction(opCode, methodSig);
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x00063507 File Offset: 0x00061707
		public static Instruction Create(OpCode opCode, Parameter parameter)
		{
			if (opCode.OperandType != OperandType.ShortInlineVar && opCode.OperandType != OperandType.InlineVar)
			{
				throw new ArgumentException("Opcode does not have a method parameter operand", "opCode");
			}
			return new Instruction(opCode, parameter);
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x00063534 File Offset: 0x00061734
		public static Instruction Create(OpCode opCode, Local local)
		{
			if (opCode.OperandType != OperandType.ShortInlineVar && opCode.OperandType != OperandType.InlineVar)
			{
				throw new ArgumentException("Opcode does not have a method local operand", "opCode");
			}
			return new Instruction(opCode, local);
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x00063564 File Offset: 0x00061764
		public static Instruction CreateLdcI4(int value)
		{
			switch (value)
			{
			case -1:
				return OpCodes.Ldc_I4_M1.ToInstruction();
			case 0:
				return OpCodes.Ldc_I4_0.ToInstruction();
			case 1:
				return OpCodes.Ldc_I4_1.ToInstruction();
			case 2:
				return OpCodes.Ldc_I4_2.ToInstruction();
			case 3:
				return OpCodes.Ldc_I4_3.ToInstruction();
			case 4:
				return OpCodes.Ldc_I4_4.ToInstruction();
			case 5:
				return OpCodes.Ldc_I4_5.ToInstruction();
			case 6:
				return OpCodes.Ldc_I4_6.ToInstruction();
			case 7:
				return OpCodes.Ldc_I4_7.ToInstruction();
			case 8:
				return OpCodes.Ldc_I4_8.ToInstruction();
			default:
				if (-128 <= value && value <= 127)
				{
					return new Instruction(OpCodes.Ldc_I4_S, (sbyte)value);
				}
				return new Instruction(OpCodes.Ldc_I4, value);
			}
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x00063640 File Offset: 0x00061840
		public int GetSize()
		{
			OpCode opCode = this.OpCode;
			switch (opCode.OperandType)
			{
			case OperandType.InlineBrTarget:
			case OperandType.InlineField:
			case OperandType.InlineI:
			case OperandType.InlineMethod:
			case OperandType.InlineSig:
			case OperandType.InlineString:
			case OperandType.InlineTok:
			case OperandType.InlineType:
			case OperandType.ShortInlineR:
				return opCode.Size + 4;
			case OperandType.InlineI8:
			case OperandType.InlineR:
				return opCode.Size + 8;
			case OperandType.InlineSwitch:
			{
				IList<Instruction> list = this.Operand as IList<Instruction>;
				return opCode.Size + 4 + ((list == null) ? 0 : (list.Count * 4));
			}
			case OperandType.InlineVar:
				return opCode.Size + 2;
			case OperandType.ShortInlineBrTarget:
			case OperandType.ShortInlineI:
			case OperandType.ShortInlineVar:
				return opCode.Size + 1;
			}
			return opCode.Size;
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x000636FD File Offset: 0x000618FD
		private static bool IsSystemVoid(TypeSig type)
		{
			return type.RemovePinnedAndModifiers().GetElementType() == ElementType.Void;
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x0006370D File Offset: 0x0006190D
		public void UpdateStack(ref int stack)
		{
			this.UpdateStack(ref stack, false);
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x00063718 File Offset: 0x00061918
		public void UpdateStack(ref int stack, bool methodHasReturnValue)
		{
			int num;
			int num2;
			this.CalculateStackUsage(methodHasReturnValue, out num, out num2);
			if (num2 == -1)
			{
				stack = 0;
				return;
			}
			stack += num - num2;
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x00063740 File Offset: 0x00061940
		public void CalculateStackUsage(out int pushes, out int pops)
		{
			this.CalculateStackUsage(false, out pushes, out pops);
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x0006374C File Offset: 0x0006194C
		public void CalculateStackUsage(bool methodHasReturnValue, out int pushes, out int pops)
		{
			OpCode opCode = this.OpCode;
			if (opCode.FlowControl == FlowControl.Call)
			{
				this.CalculateStackUsageCall(opCode.Code, out pushes, out pops);
				return;
			}
			this.CalculateStackUsageNonCall(opCode, methodHasReturnValue, out pushes, out pops);
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x00063784 File Offset: 0x00061984
		private void CalculateStackUsageCall(Code code, out int pushes, out int pops)
		{
			pushes = 0;
			pops = 0;
			if (code == Code.Jmp)
			{
				return;
			}
			object operand = this.Operand;
			IMethod method = operand as IMethod;
			MethodSig methodSig;
			if (method != null)
			{
				methodSig = method.MethodSig;
			}
			else
			{
				methodSig = (operand as MethodSig);
			}
			if (methodSig == null)
			{
				return;
			}
			bool implicitThis = methodSig.ImplicitThis;
			if (!Instruction.IsSystemVoid(methodSig.RetType) || (code == Code.Newobj && methodSig.HasThis))
			{
				pushes++;
			}
			pops += methodSig.Params.Count;
			IList<TypeSig> paramsAfterSentinel = methodSig.ParamsAfterSentinel;
			if (paramsAfterSentinel != null)
			{
				pops += paramsAfterSentinel.Count;
			}
			if (implicitThis && code != Code.Newobj)
			{
				pops++;
			}
			if (code == Code.Calli)
			{
				pops++;
			}
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x00063828 File Offset: 0x00061A28
		private void CalculateStackUsageNonCall(OpCode opCode, bool hasReturnValue, out int pushes, out int pops)
		{
			switch (opCode.StackBehaviourPush)
			{
			case StackBehaviour.Push0:
				pushes = 0;
				goto IL_4C;
			case StackBehaviour.Push1:
			case StackBehaviour.Pushi:
			case StackBehaviour.Pushi8:
			case StackBehaviour.Pushr4:
			case StackBehaviour.Pushr8:
			case StackBehaviour.Pushref:
				pushes = 1;
				goto IL_4C;
			case StackBehaviour.Push1_push1:
				pushes = 2;
				goto IL_4C;
			}
			pushes = 0;
			IL_4C:
			StackBehaviour stackBehaviourPop = opCode.StackBehaviourPop;
			switch (stackBehaviourPop)
			{
			case StackBehaviour.Pop0:
				pops = 0;
				return;
			case StackBehaviour.Pop1:
			case StackBehaviour.Popi:
			case StackBehaviour.Popref:
				pops = 1;
				return;
			case StackBehaviour.Pop1_pop1:
			case StackBehaviour.Popi_pop1:
			case StackBehaviour.Popi_popi:
			case StackBehaviour.Popi_popi8:
			case StackBehaviour.Popi_popr4:
			case StackBehaviour.Popi_popr8:
			case StackBehaviour.Popref_pop1:
			case StackBehaviour.Popref_popi:
				pops = 2;
				return;
			case StackBehaviour.Popi_popi_popi:
			case StackBehaviour.Popref_popi_popi:
			case StackBehaviour.Popref_popi_popi8:
			case StackBehaviour.Popref_popi_popr4:
			case StackBehaviour.Popref_popi_popr8:
			case StackBehaviour.Popref_popi_popref:
			case StackBehaviour.Popref_popi_pop1:
				pops = 3;
				return;
			case StackBehaviour.Push0:
			case StackBehaviour.Push1:
			case StackBehaviour.Push1_push1:
			case StackBehaviour.Pushi:
			case StackBehaviour.Pushi8:
			case StackBehaviour.Pushr4:
			case StackBehaviour.Pushr8:
			case StackBehaviour.Pushref:
			case StackBehaviour.Varpush:
				break;
			case StackBehaviour.Varpop:
				if (hasReturnValue)
				{
					pops = 1;
					return;
				}
				pops = 0;
				return;
			default:
				if (stackBehaviourPop == StackBehaviour.PopAll)
				{
					pops = -1;
					return;
				}
				break;
			}
			pops = 0;
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x00063936 File Offset: 0x00061B36
		public bool IsLeave()
		{
			return this.OpCode == OpCodes.Leave || this.OpCode == OpCodes.Leave_S;
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x00063954 File Offset: 0x00061B54
		public bool IsBr()
		{
			return this.OpCode == OpCodes.Br || this.OpCode == OpCodes.Br_S;
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x00063972 File Offset: 0x00061B72
		public bool IsBrfalse()
		{
			return this.OpCode == OpCodes.Brfalse || this.OpCode == OpCodes.Brfalse_S;
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x00063990 File Offset: 0x00061B90
		public bool IsBrtrue()
		{
			return this.OpCode == OpCodes.Brtrue || this.OpCode == OpCodes.Brtrue_S;
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x000639B0 File Offset: 0x00061BB0
		public bool IsConditionalBranch()
		{
			Code code = this.OpCode.Code;
			return code - Code.Brfalse_S <= 11 || code - Code.Brfalse <= 11;
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x000639DC File Offset: 0x00061BDC
		public bool IsLdcI4()
		{
			Code code = this.OpCode.Code;
			return code - Code.Ldc_I4_M1 <= 11;
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x00063A00 File Offset: 0x00061C00
		public int GetLdcI4Value()
		{
			int result;
			switch (this.OpCode.Code)
			{
			case Code.Ldc_I4_M1:
				result = -1;
				break;
			case Code.Ldc_I4_0:
				result = 0;
				break;
			case Code.Ldc_I4_1:
				result = 1;
				break;
			case Code.Ldc_I4_2:
				result = 2;
				break;
			case Code.Ldc_I4_3:
				result = 3;
				break;
			case Code.Ldc_I4_4:
				result = 4;
				break;
			case Code.Ldc_I4_5:
				result = 5;
				break;
			case Code.Ldc_I4_6:
				result = 6;
				break;
			case Code.Ldc_I4_7:
				result = 7;
				break;
			case Code.Ldc_I4_8:
				result = 8;
				break;
			case Code.Ldc_I4_S:
				result = (int)((sbyte)this.Operand);
				break;
			case Code.Ldc_I4:
				result = (int)this.Operand;
				break;
			default:
				throw new InvalidOperationException(string.Format("Not a ldc.i4 instruction: {0}", this));
			}
			return result;
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x00063AAC File Offset: 0x00061CAC
		public bool IsLdarg()
		{
			Code code = this.OpCode.Code;
			return code - Code.Ldarg_0 <= 3 || code == Code.Ldarg_S || code == Code.Ldarg;
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x00063ADC File Offset: 0x00061CDC
		public bool IsLdloc()
		{
			Code code = this.OpCode.Code;
			return code - Code.Ldloc_0 <= 3 || code == Code.Ldloc_S || code == Code.Ldloc;
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x00063B0C File Offset: 0x00061D0C
		public bool IsStarg()
		{
			Code code = this.OpCode.Code;
			return code == Code.Starg_S || code == Code.Starg;
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x00063B38 File Offset: 0x00061D38
		public bool IsStloc()
		{
			Code code = this.OpCode.Code;
			return code - Code.Stloc_0 <= 3 || code == Code.Stloc_S || code == Code.Stloc;
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x00063B68 File Offset: 0x00061D68
		public Local GetLocal(IList<Local> locals)
		{
			Code code = this.OpCode.Code;
			int num;
			switch (code)
			{
			case Code.Ldloc_0:
			case Code.Ldloc_1:
			case Code.Ldloc_2:
			case Code.Ldloc_3:
				num = (int)(code - Code.Ldloc_0);
				goto IL_73;
			case Code.Stloc_0:
			case Code.Stloc_1:
			case Code.Stloc_2:
			case Code.Stloc_3:
				num = (int)(code - Code.Stloc_0);
				goto IL_73;
			case Code.Ldarg_S:
			case Code.Ldarga_S:
			case Code.Starg_S:
				goto IL_71;
			case Code.Ldloc_S:
			case Code.Ldloca_S:
			case Code.Stloc_S:
				break;
			default:
				if (code - Code.Ldloc > 2)
				{
					goto IL_71;
				}
				break;
			}
			return this.Operand as Local;
			IL_71:
			return null;
			IL_73:
			if (num < locals.Count)
			{
				return locals[num];
			}
			return null;
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x00063BFC File Offset: 0x00061DFC
		public int GetParameterIndex()
		{
			Code code = this.OpCode.Code;
			switch (code)
			{
			case Code.Ldarg_0:
				return 0;
			case Code.Ldarg_1:
				return 1;
			case Code.Ldarg_2:
				return 2;
			case Code.Ldarg_3:
				return 3;
			default:
				if (code - Code.Ldarg_S <= 2 || code - Code.Ldarg <= 2)
				{
					Parameter parameter = this.Operand as Parameter;
					if (parameter != null)
					{
						return parameter.Index;
					}
				}
				return -1;
			}
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x00063C60 File Offset: 0x00061E60
		public Parameter GetParameter(IList<Parameter> parameters)
		{
			int parameterIndex = this.GetParameterIndex();
			if (parameterIndex < parameters.Count)
			{
				return parameters[parameterIndex];
			}
			return null;
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x00063C88 File Offset: 0x00061E88
		public TypeSig GetArgumentType(MethodSig methodSig, ITypeDefOrRef declaringType)
		{
			if (methodSig == null)
			{
				return null;
			}
			int num = this.GetParameterIndex();
			if (num == 0 && methodSig.ImplicitThis)
			{
				if (declaringType == null || !declaringType.IsValueType)
				{
					return declaringType.ToTypeSig(true);
				}
				return new ByRefSig(declaringType.ToTypeSig(true));
			}
			else
			{
				if (methodSig.ImplicitThis)
				{
					num--;
				}
				if (num < methodSig.Params.Count)
				{
					return methodSig.Params[num];
				}
				return null;
			}
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x00063CF4 File Offset: 0x00061EF4
		public Instruction Clone()
		{
			return new Instruction
			{
				Offset = this.Offset,
				OpCode = this.OpCode,
				Operand = this.Operand,
				SequencePoint = this.SequencePoint
			};
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x00063D2B File Offset: 0x00061F2B
		public override string ToString()
		{
			return InstructionPrinter.ToString(this);
		}

		// Token: 0x04000E34 RID: 3636
		public OpCode OpCode;

		// Token: 0x04000E35 RID: 3637
		public object Operand;

		// Token: 0x04000E36 RID: 3638
		public uint Offset;

		// Token: 0x04000E37 RID: 3639
		public SequencePoint SequencePoint;
	}
}

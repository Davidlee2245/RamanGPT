using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002C2 RID: 706
	public static class MethodUtils
	{
		// Token: 0x06002105 RID: 8453 RVA: 0x00065C10 File Offset: 0x00063E10
		public static void SimplifyMacros(this IList<Instruction> instructions, IList<Local> locals, IList<Parameter> parameters)
		{
			int count = instructions.Count;
			for (int i = 0; i < count; i++)
			{
				Instruction instruction = instructions[i];
				Code code = instruction.OpCode.Code;
				switch (code)
				{
				case Code.Ldarg_0:
					instruction.OpCode = OpCodes.Ldarg;
					instruction.Operand = MethodUtils.ReadList<Parameter>(parameters, 0);
					break;
				case Code.Ldarg_1:
					instruction.OpCode = OpCodes.Ldarg;
					instruction.Operand = MethodUtils.ReadList<Parameter>(parameters, 1);
					break;
				case Code.Ldarg_2:
					instruction.OpCode = OpCodes.Ldarg;
					instruction.Operand = MethodUtils.ReadList<Parameter>(parameters, 2);
					break;
				case Code.Ldarg_3:
					instruction.OpCode = OpCodes.Ldarg;
					instruction.Operand = MethodUtils.ReadList<Parameter>(parameters, 3);
					break;
				case Code.Ldloc_0:
					instruction.OpCode = OpCodes.Ldloc;
					instruction.Operand = MethodUtils.ReadList<Local>(locals, 0);
					break;
				case Code.Ldloc_1:
					instruction.OpCode = OpCodes.Ldloc;
					instruction.Operand = MethodUtils.ReadList<Local>(locals, 1);
					break;
				case Code.Ldloc_2:
					instruction.OpCode = OpCodes.Ldloc;
					instruction.Operand = MethodUtils.ReadList<Local>(locals, 2);
					break;
				case Code.Ldloc_3:
					instruction.OpCode = OpCodes.Ldloc;
					instruction.Operand = MethodUtils.ReadList<Local>(locals, 3);
					break;
				case Code.Stloc_0:
					instruction.OpCode = OpCodes.Stloc;
					instruction.Operand = MethodUtils.ReadList<Local>(locals, 0);
					break;
				case Code.Stloc_1:
					instruction.OpCode = OpCodes.Stloc;
					instruction.Operand = MethodUtils.ReadList<Local>(locals, 1);
					break;
				case Code.Stloc_2:
					instruction.OpCode = OpCodes.Stloc;
					instruction.Operand = MethodUtils.ReadList<Local>(locals, 2);
					break;
				case Code.Stloc_3:
					instruction.OpCode = OpCodes.Stloc;
					instruction.Operand = MethodUtils.ReadList<Local>(locals, 3);
					break;
				case Code.Ldarg_S:
					instruction.OpCode = OpCodes.Ldarg;
					break;
				case Code.Ldarga_S:
					instruction.OpCode = OpCodes.Ldarga;
					break;
				case Code.Starg_S:
					instruction.OpCode = OpCodes.Starg;
					break;
				case Code.Ldloc_S:
					instruction.OpCode = OpCodes.Ldloc;
					break;
				case Code.Ldloca_S:
					instruction.OpCode = OpCodes.Ldloca;
					break;
				case Code.Stloc_S:
					instruction.OpCode = OpCodes.Stloc;
					break;
				case Code.Ldnull:
				case Code.Ldc_I4:
				case Code.Ldc_I8:
				case Code.Ldc_R4:
				case Code.Ldc_R8:
				case (Code)36:
				case Code.Dup:
				case Code.Pop:
				case Code.Jmp:
				case Code.Call:
				case Code.Calli:
				case Code.Ret:
					break;
				case Code.Ldc_I4_M1:
					instruction.OpCode = OpCodes.Ldc_I4;
					instruction.Operand = -1;
					break;
				case Code.Ldc_I4_0:
					instruction.OpCode = OpCodes.Ldc_I4;
					instruction.Operand = 0;
					break;
				case Code.Ldc_I4_1:
					instruction.OpCode = OpCodes.Ldc_I4;
					instruction.Operand = 1;
					break;
				case Code.Ldc_I4_2:
					instruction.OpCode = OpCodes.Ldc_I4;
					instruction.Operand = 2;
					break;
				case Code.Ldc_I4_3:
					instruction.OpCode = OpCodes.Ldc_I4;
					instruction.Operand = 3;
					break;
				case Code.Ldc_I4_4:
					instruction.OpCode = OpCodes.Ldc_I4;
					instruction.Operand = 4;
					break;
				case Code.Ldc_I4_5:
					instruction.OpCode = OpCodes.Ldc_I4;
					instruction.Operand = 5;
					break;
				case Code.Ldc_I4_6:
					instruction.OpCode = OpCodes.Ldc_I4;
					instruction.Operand = 6;
					break;
				case Code.Ldc_I4_7:
					instruction.OpCode = OpCodes.Ldc_I4;
					instruction.Operand = 7;
					break;
				case Code.Ldc_I4_8:
					instruction.OpCode = OpCodes.Ldc_I4;
					instruction.Operand = 8;
					break;
				case Code.Ldc_I4_S:
					instruction.OpCode = OpCodes.Ldc_I4;
					instruction.Operand = (int)((sbyte)instruction.Operand);
					break;
				case Code.Br_S:
					instruction.OpCode = OpCodes.Br;
					break;
				case Code.Brfalse_S:
					instruction.OpCode = OpCodes.Brfalse;
					break;
				case Code.Brtrue_S:
					instruction.OpCode = OpCodes.Brtrue;
					break;
				case Code.Beq_S:
					instruction.OpCode = OpCodes.Beq;
					break;
				case Code.Bge_S:
					instruction.OpCode = OpCodes.Bge;
					break;
				case Code.Bgt_S:
					instruction.OpCode = OpCodes.Bgt;
					break;
				case Code.Ble_S:
					instruction.OpCode = OpCodes.Ble;
					break;
				case Code.Blt_S:
					instruction.OpCode = OpCodes.Blt;
					break;
				case Code.Bne_Un_S:
					instruction.OpCode = OpCodes.Bne_Un;
					break;
				case Code.Bge_Un_S:
					instruction.OpCode = OpCodes.Bge_Un;
					break;
				case Code.Bgt_Un_S:
					instruction.OpCode = OpCodes.Bgt_Un;
					break;
				case Code.Ble_Un_S:
					instruction.OpCode = OpCodes.Ble_Un;
					break;
				case Code.Blt_Un_S:
					instruction.OpCode = OpCodes.Blt_Un;
					break;
				default:
					if (code == Code.Leave_S)
					{
						instruction.OpCode = OpCodes.Leave;
					}
					break;
				}
			}
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x00066100 File Offset: 0x00064300
		private static T ReadList<T>(IList<T> list, int index)
		{
			if (list == null)
			{
				return default(T);
			}
			if (index < list.Count)
			{
				return list[index];
			}
			return default(T);
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x00066134 File Offset: 0x00064334
		public static void OptimizeMacros(this IList<Instruction> instructions)
		{
			int count = instructions.Count;
			int i = 0;
			while (i < count)
			{
				Instruction instruction = instructions[i];
				Code code = instruction.OpCode.Code;
				Parameter parameter;
				Local local;
				if (code <= Code.Ldloc_S)
				{
					if (code == Code.Ldarg_S)
					{
						goto IL_7B;
					}
					if (code == Code.Ldloc_S)
					{
						goto IL_2FB;
					}
				}
				else
				{
					if (code != Code.Stloc_S)
					{
						if (code - Code.Ldc_I4_S > 1)
						{
							switch (code)
							{
							case Code.Ldarg:
								goto IL_7B;
							case Code.Ldarga:
								parameter = (instruction.Operand as Parameter);
								if (parameter != null && 0 <= parameter.Index && parameter.Index <= 255)
								{
									instruction.OpCode = OpCodes.Ldarga_S;
									goto IL_4EE;
								}
								goto IL_4EE;
							case Code.Starg:
								parameter = (instruction.Operand as Parameter);
								if (parameter != null && 0 <= parameter.Index && parameter.Index <= 255)
								{
									instruction.OpCode = OpCodes.Starg_S;
									goto IL_4EE;
								}
								goto IL_4EE;
							case Code.Ldloc:
								goto IL_2FB;
							case Code.Ldloca:
								local = (instruction.Operand as Local);
								if (local != null && 0 <= local.Index && local.Index <= 255)
								{
									instruction.OpCode = OpCodes.Ldloca_S;
									goto IL_4EE;
								}
								goto IL_4EE;
							case Code.Stloc:
								break;
							default:
								goto IL_4EE;
							}
						}
						else
						{
							int num;
							if (instruction.Operand is int)
							{
								num = (int)instruction.Operand;
							}
							else
							{
								if (!(instruction.Operand is sbyte))
								{
									goto IL_4EE;
								}
								num = (int)((sbyte)instruction.Operand);
							}
							switch (num)
							{
							case -1:
								instruction.OpCode = OpCodes.Ldc_I4_M1;
								instruction.Operand = null;
								goto IL_4EE;
							case 0:
								instruction.OpCode = OpCodes.Ldc_I4_0;
								instruction.Operand = null;
								goto IL_4EE;
							case 1:
								instruction.OpCode = OpCodes.Ldc_I4_1;
								instruction.Operand = null;
								goto IL_4EE;
							case 2:
								instruction.OpCode = OpCodes.Ldc_I4_2;
								instruction.Operand = null;
								goto IL_4EE;
							case 3:
								instruction.OpCode = OpCodes.Ldc_I4_3;
								instruction.Operand = null;
								goto IL_4EE;
							case 4:
								instruction.OpCode = OpCodes.Ldc_I4_4;
								instruction.Operand = null;
								goto IL_4EE;
							case 5:
								instruction.OpCode = OpCodes.Ldc_I4_5;
								instruction.Operand = null;
								goto IL_4EE;
							case 6:
								instruction.OpCode = OpCodes.Ldc_I4_6;
								instruction.Operand = null;
								goto IL_4EE;
							case 7:
								instruction.OpCode = OpCodes.Ldc_I4_7;
								instruction.Operand = null;
								goto IL_4EE;
							case 8:
								instruction.OpCode = OpCodes.Ldc_I4_8;
								instruction.Operand = null;
								goto IL_4EE;
							default:
								if (-128 <= num && num <= 127)
								{
									instruction.OpCode = OpCodes.Ldc_I4_S;
									instruction.Operand = (sbyte)num;
									goto IL_4EE;
								}
								goto IL_4EE;
							}
						}
					}
					local = (instruction.Operand as Local);
					if (local != null)
					{
						if (local.Index == 0)
						{
							instruction.OpCode = OpCodes.Stloc_0;
							instruction.Operand = null;
						}
						else if (local.Index == 1)
						{
							instruction.OpCode = OpCodes.Stloc_1;
							instruction.Operand = null;
						}
						else if (local.Index == 2)
						{
							instruction.OpCode = OpCodes.Stloc_2;
							instruction.Operand = null;
						}
						else if (local.Index == 3)
						{
							instruction.OpCode = OpCodes.Stloc_3;
							instruction.Operand = null;
						}
						else if (0 <= local.Index && local.Index <= 255)
						{
							instruction.OpCode = OpCodes.Stloc_S;
						}
					}
				}
				IL_4EE:
				i++;
				continue;
				IL_7B:
				parameter = (instruction.Operand as Parameter);
				if (parameter == null)
				{
					goto IL_4EE;
				}
				if (parameter.Index == 0)
				{
					instruction.OpCode = OpCodes.Ldarg_0;
					instruction.Operand = null;
					goto IL_4EE;
				}
				if (parameter.Index == 1)
				{
					instruction.OpCode = OpCodes.Ldarg_1;
					instruction.Operand = null;
					goto IL_4EE;
				}
				if (parameter.Index == 2)
				{
					instruction.OpCode = OpCodes.Ldarg_2;
					instruction.Operand = null;
					goto IL_4EE;
				}
				if (parameter.Index == 3)
				{
					instruction.OpCode = OpCodes.Ldarg_3;
					instruction.Operand = null;
					goto IL_4EE;
				}
				if (0 <= parameter.Index && parameter.Index <= 255)
				{
					instruction.OpCode = OpCodes.Ldarg_S;
					goto IL_4EE;
				}
				goto IL_4EE;
				IL_2FB:
				local = (instruction.Operand as Local);
				if (local == null)
				{
					goto IL_4EE;
				}
				if (local.Index == 0)
				{
					instruction.OpCode = OpCodes.Ldloc_0;
					instruction.Operand = null;
					goto IL_4EE;
				}
				if (local.Index == 1)
				{
					instruction.OpCode = OpCodes.Ldloc_1;
					instruction.Operand = null;
					goto IL_4EE;
				}
				if (local.Index == 2)
				{
					instruction.OpCode = OpCodes.Ldloc_2;
					instruction.Operand = null;
					goto IL_4EE;
				}
				if (local.Index == 3)
				{
					instruction.OpCode = OpCodes.Ldloc_3;
					instruction.Operand = null;
					goto IL_4EE;
				}
				if (0 <= local.Index && local.Index <= 255)
				{
					instruction.OpCode = OpCodes.Ldloc_S;
					goto IL_4EE;
				}
				goto IL_4EE;
			}
			instructions.OptimizeBranches();
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x00066640 File Offset: 0x00064840
		public static void SimplifyBranches(this IList<Instruction> instructions)
		{
			int count = instructions.Count;
			for (int i = 0; i < count; i++)
			{
				Instruction instruction = instructions[i];
				Code code = instruction.OpCode.Code;
				switch (code)
				{
				case Code.Br_S:
					instruction.OpCode = OpCodes.Br;
					break;
				case Code.Brfalse_S:
					instruction.OpCode = OpCodes.Brfalse;
					break;
				case Code.Brtrue_S:
					instruction.OpCode = OpCodes.Brtrue;
					break;
				case Code.Beq_S:
					instruction.OpCode = OpCodes.Beq;
					break;
				case Code.Bge_S:
					instruction.OpCode = OpCodes.Bge;
					break;
				case Code.Bgt_S:
					instruction.OpCode = OpCodes.Bgt;
					break;
				case Code.Ble_S:
					instruction.OpCode = OpCodes.Ble;
					break;
				case Code.Blt_S:
					instruction.OpCode = OpCodes.Blt;
					break;
				case Code.Bne_Un_S:
					instruction.OpCode = OpCodes.Bne_Un;
					break;
				case Code.Bge_Un_S:
					instruction.OpCode = OpCodes.Bge_Un;
					break;
				case Code.Bgt_Un_S:
					instruction.OpCode = OpCodes.Bgt_Un;
					break;
				case Code.Ble_Un_S:
					instruction.OpCode = OpCodes.Ble_Un;
					break;
				case Code.Blt_Un_S:
					instruction.OpCode = OpCodes.Blt_Un;
					break;
				default:
					if (code == Code.Leave_S)
					{
						instruction.OpCode = OpCodes.Leave;
					}
					break;
				}
			}
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x00066788 File Offset: 0x00064988
		public static void OptimizeBranches(this IList<Instruction> instructions)
		{
			bool flag;
			do
			{
				instructions.UpdateInstructionOffsets();
				flag = false;
				int count = instructions.Count;
				int i = 0;
				while (i < count)
				{
					Instruction instruction = instructions[i];
					Code code = instruction.OpCode.Code;
					OpCode opCode;
					switch (code)
					{
					case Code.Br:
						opCode = OpCodes.Br_S;
						goto IL_F4;
					case Code.Brfalse:
						opCode = OpCodes.Brfalse_S;
						goto IL_F4;
					case Code.Brtrue:
						opCode = OpCodes.Brtrue_S;
						goto IL_F4;
					case Code.Beq:
						opCode = OpCodes.Beq_S;
						goto IL_F4;
					case Code.Bge:
						opCode = OpCodes.Bge_S;
						goto IL_F4;
					case Code.Bgt:
						opCode = OpCodes.Bgt_S;
						goto IL_F4;
					case Code.Ble:
						opCode = OpCodes.Ble_S;
						goto IL_F4;
					case Code.Blt:
						opCode = OpCodes.Blt_S;
						goto IL_F4;
					case Code.Bne_Un:
						opCode = OpCodes.Bne_Un_S;
						goto IL_F4;
					case Code.Bge_Un:
						opCode = OpCodes.Bge_Un_S;
						goto IL_F4;
					case Code.Bgt_Un:
						opCode = OpCodes.Bgt_Un_S;
						goto IL_F4;
					case Code.Ble_Un:
						opCode = OpCodes.Ble_Un_S;
						goto IL_F4;
					case Code.Blt_Un:
						opCode = OpCodes.Blt_Un_S;
						goto IL_F4;
					default:
						if (code == Code.Leave)
						{
							opCode = OpCodes.Leave_S;
							goto IL_F4;
						}
						break;
					}
					IL_159:
					i++;
					continue;
					IL_F4:
					Instruction instruction2 = instruction.Operand as Instruction;
					if (instruction2 == null)
					{
						goto IL_159;
					}
					int num;
					if (instruction2.Offset >= instruction.Offset)
					{
						num = (int)(instruction.Offset + (uint)instruction.GetSize());
					}
					else
					{
						num = (int)(instruction.Offset + (uint)opCode.Size + 1U);
					}
					int num2 = (int)(instruction2.Offset - (uint)num);
					if (-128 <= num2 && num2 <= 127)
					{
						instruction.OpCode = opCode;
						flag = true;
						goto IL_159;
					}
					goto IL_159;
				}
			}
			while (flag);
		}

		// Token: 0x0600210A RID: 8458 RVA: 0x00066900 File Offset: 0x00064B00
		public static uint UpdateInstructionOffsets(this IList<Instruction> instructions)
		{
			uint num = 0U;
			int count = instructions.Count;
			for (int i = 0; i < count; i++)
			{
				Instruction instruction = instructions[i];
				instruction.Offset = num;
				num += (uint)instruction.GetSize();
			}
			return num;
		}
	}
}

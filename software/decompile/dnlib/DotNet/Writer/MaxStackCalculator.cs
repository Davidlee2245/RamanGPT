using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000180 RID: 384
	public struct MaxStackCalculator
	{
		// Token: 0x06001441 RID: 5185 RVA: 0x00037520 File Offset: 0x00035720
		public static uint GetMaxStack(IList<Instruction> instructions, IList<ExceptionHandler> exceptionHandlers)
		{
			uint result;
			new MaxStackCalculator(instructions, exceptionHandlers).Calculate(out result);
			return result;
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x00037540 File Offset: 0x00035740
		public static bool GetMaxStack(IList<Instruction> instructions, IList<ExceptionHandler> exceptionHandlers, out uint maxStack)
		{
			return new MaxStackCalculator(instructions, exceptionHandlers).Calculate(out maxStack);
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x0003755D File Offset: 0x0003575D
		internal static MaxStackCalculator Create()
		{
			return new MaxStackCalculator(true);
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x00037565 File Offset: 0x00035765
		private MaxStackCalculator(bool dummy)
		{
			this.instructions = null;
			this.exceptionHandlers = null;
			this.stackHeights = new Dictionary<Instruction, int>();
			this.hasError = false;
			this.currentMaxStack = 0;
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0003758E File Offset: 0x0003578E
		private MaxStackCalculator(IList<Instruction> instructions, IList<ExceptionHandler> exceptionHandlers)
		{
			this.instructions = instructions;
			this.exceptionHandlers = exceptionHandlers;
			this.stackHeights = new Dictionary<Instruction, int>();
			this.hasError = false;
			this.currentMaxStack = 0;
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x000375B7 File Offset: 0x000357B7
		internal void Reset(IList<Instruction> instructions, IList<ExceptionHandler> exceptionHandlers)
		{
			this.instructions = instructions;
			this.exceptionHandlers = exceptionHandlers;
			this.stackHeights.Clear();
			this.hasError = false;
			this.currentMaxStack = 0;
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x000375E0 File Offset: 0x000357E0
		internal bool Calculate(out uint maxStack)
		{
			IList<ExceptionHandler> list = this.exceptionHandlers;
			Dictionary<Instruction, int> dictionary = this.stackHeights;
			for (int i = 0; i < list.Count; i++)
			{
				ExceptionHandler exceptionHandler = list[i];
				if (exceptionHandler != null)
				{
					Instruction key;
					if ((key = exceptionHandler.TryStart) != null)
					{
						dictionary[key] = 0;
					}
					if ((key = exceptionHandler.FilterStart) != null)
					{
						dictionary[key] = 1;
						this.currentMaxStack = 1;
					}
					if ((key = exceptionHandler.HandlerStart) != null)
					{
						if (exceptionHandler.HandlerType == ExceptionHandlerType.Catch || exceptionHandler.HandlerType == ExceptionHandlerType.Filter)
						{
							dictionary[key] = 1;
							this.currentMaxStack = 1;
						}
						else
						{
							dictionary[key] = 0;
						}
					}
				}
			}
			int num = 0;
			bool flag = false;
			IList<Instruction> list2 = this.instructions;
			for (int j = 0; j < list2.Count; j++)
			{
				Instruction instruction = list2[j];
				if (instruction != null)
				{
					if (flag)
					{
						dictionary.TryGetValue(instruction, out num);
						flag = false;
					}
					num = this.WriteStack(instruction, num);
					OpCode opCode = instruction.OpCode;
					Code code = opCode.Code;
					if (code == Code.Jmp)
					{
						if (num != 0)
						{
							this.hasError = true;
						}
					}
					else
					{
						int num2;
						int num3;
						instruction.CalculateStackUsage(out num2, out num3);
						if (num3 == -1)
						{
							num = 0;
						}
						else
						{
							num -= num3;
							if (num < 0)
							{
								this.hasError = true;
								num = 0;
							}
							num += num2;
						}
					}
					if (num < 0)
					{
						this.hasError = true;
						num = 0;
					}
					switch (opCode.FlowControl)
					{
					case FlowControl.Branch:
						this.WriteStack(instruction.Operand as Instruction, num);
						flag = true;
						break;
					case FlowControl.Call:
						if (code == Code.Jmp)
						{
							flag = true;
						}
						break;
					case FlowControl.Cond_Branch:
						if (code == Code.Switch)
						{
							IList<Instruction> list3 = instruction.Operand as IList<Instruction>;
							if (list3 != null)
							{
								for (int k = 0; k < list3.Count; k++)
								{
									this.WriteStack(list3[k], num);
								}
							}
						}
						else
						{
							this.WriteStack(instruction.Operand as Instruction, num);
						}
						break;
					case FlowControl.Return:
					case FlowControl.Throw:
						flag = true;
						break;
					}
				}
			}
			maxStack = (uint)this.currentMaxStack;
			return !this.hasError;
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x00037804 File Offset: 0x00035A04
		private int WriteStack(Instruction instr, int stack)
		{
			if (instr == null)
			{
				this.hasError = true;
				return stack;
			}
			Dictionary<Instruction, int> dictionary = this.stackHeights;
			int num;
			if (dictionary.TryGetValue(instr, out num))
			{
				if (stack != num)
				{
					this.hasError = true;
				}
				return num;
			}
			dictionary[instr] = stack;
			if (stack > this.currentMaxStack)
			{
				this.currentMaxStack = stack;
			}
			return stack;
		}

		// Token: 0x04000653 RID: 1619
		private IList<Instruction> instructions;

		// Token: 0x04000654 RID: 1620
		private IList<ExceptionHandler> exceptionHandlers;

		// Token: 0x04000655 RID: 1621
		private readonly Dictionary<Instruction, int> stackHeights;

		// Token: 0x04000656 RID: 1622
		private bool hasError;

		// Token: 0x04000657 RID: 1623
		private int currentMaxStack;
	}
}

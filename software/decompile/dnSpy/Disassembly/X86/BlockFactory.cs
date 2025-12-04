using System;
using System.Collections.Generic;
using dnSpy.Contracts.Disassembly;
using Iced.Intel;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x02000683 RID: 1667
	internal static class BlockFactory
	{
		// Token: 0x06003240 RID: 12864 RVA: 0x000C977C File Offset: 0x000C797C
		private static void Add(Dictionary<ulong, BlockFactory.TargetKind> targets, ulong address, BlockFactory.TargetKind kind)
		{
			BlockFactory.TargetKind existingKind;
			if (!targets.TryGetValue(address, out existingKind) || existingKind < kind)
			{
				targets[address] = kind;
			}
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x000C97A0 File Offset: 0x000C79A0
		private static ArraySegment<byte> GetBytes(ArraySegment<byte> code, ulong address, ref Instruction instr)
		{
			int index = (int)(instr.IP - address);
			return new ArraySegment<byte>(code.Array, code.Offset + index, instr.Length);
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x000C97D2 File Offset: 0x000C79D2
		private static string GetLabel(int index)
		{
			return "LBL_" + index.ToString();
		}

		// Token: 0x06003243 RID: 12867 RVA: 0x000C97E5 File Offset: 0x000C79E5
		private static string GetFunc(int index)
		{
			return "FNC_" + index.ToString();
		}

		// Token: 0x06003244 RID: 12868 RVA: 0x000C97F8 File Offset: 0x000C79F8
		public static Block[] Create(int bitness, NativeCodeBlock[] blocks)
		{
			Dictionary<ulong, BlockFactory.TargetKind> targets = new Dictionary<ulong, BlockFactory.TargetKind>();
			List<ValueTuple<Instruction, int, ArraySegment<byte>>> instrInfo = new List<ValueTuple<Instruction, int, ArraySegment<byte>>>();
			for (int blockIndex = 0; blockIndex < blocks.Length; blockIndex++)
			{
				NativeCodeBlock block = blocks[blockIndex];
				ByteArrayCodeReader reader = new ByteArrayCodeReader(block.Code);
				Decoder decoder = Decoder.Create(bitness, reader, DecoderOptions.None);
				decoder.IP = block.Address;
				while (reader.CanReadByte)
				{
					Instruction instr;
					decoder.Decode(out instr);
					instrInfo.Add(new ValueTuple<Instruction, int, ArraySegment<byte>>(instr, blockIndex, BlockFactory.GetBytes(block.Code, block.Address, ref instr)));
					switch (instr.FlowControl)
					{
					case FlowControl.UnconditionalBranch:
						BlockFactory.Add(targets, instr.NextIP, BlockFactory.TargetKind.Unknown);
						if (instr.Op0Kind == OpKind.NearBranch16 || instr.Op0Kind == OpKind.NearBranch32 || instr.Op0Kind == OpKind.NearBranch64)
						{
							BlockFactory.Add(targets, instr.NearBranchTarget, BlockFactory.TargetKind.Branch);
						}
						break;
					case FlowControl.IndirectBranch:
						BlockFactory.Add(targets, instr.NextIP, BlockFactory.TargetKind.Unknown);
						break;
					case FlowControl.ConditionalBranch:
					case FlowControl.XbeginXabortXend:
						if (instr.Op0Kind == OpKind.NearBranch16 || instr.Op0Kind == OpKind.NearBranch32 || instr.Op0Kind == OpKind.NearBranch64)
						{
							BlockFactory.Add(targets, instr.NearBranchTarget, BlockFactory.TargetKind.Branch);
						}
						break;
					case FlowControl.Return:
					case FlowControl.Exception:
						BlockFactory.Add(targets, instr.NextIP, BlockFactory.TargetKind.Unknown);
						break;
					case FlowControl.Call:
						if (instr.Op0Kind == OpKind.NearBranch16 || instr.Op0Kind == OpKind.NearBranch32 || instr.Op0Kind == OpKind.NearBranch64)
						{
							BlockFactory.Add(targets, instr.NearBranchTarget, BlockFactory.TargetKind.Call);
						}
						break;
					}
					Register baseReg = instr.MemoryBase;
					if (baseReg == Register.RIP || baseReg == Register.EIP)
					{
						int opCount = instr.OpCount;
						int i = 0;
						while (i < opCount)
						{
							if (instr.GetOpKind(i) == OpKind.Memory)
							{
								if (BlockFactory.IsCodeAddress(blocks, instr.IPRelativeMemoryAddress))
								{
									BlockFactory.Add(targets, instr.IPRelativeMemoryAddress, BlockFactory.TargetKind.Branch);
									break;
								}
								break;
							}
							else
							{
								i++;
							}
						}
					}
					else if (instr.MemoryDisplSize >= 2)
					{
						int m = instr.MemoryDisplSize;
						ulong displ;
						if (m != 2 && m != 4)
						{
							if (m != 8)
							{
							}
							displ = instr.MemoryDisplacement64;
						}
						else
						{
							displ = (ulong)instr.MemoryDisplacement;
						}
						if (BlockFactory.IsCodeAddress(blocks, displ))
						{
							BlockFactory.Add(targets, displ, BlockFactory.TargetKind.Branch);
						}
					}
				}
			}
			foreach (NativeCodeBlock block2 in blocks)
			{
				BlockFactory.TargetKind origKind;
				if (targets.TryGetValue(block2.Address, out origKind))
				{
					if (origKind < BlockFactory.TargetKind.BlockStart && origKind != BlockFactory.TargetKind.Unknown)
					{
						targets[block2.Address] = BlockFactory.TargetKind.BlockStart;
					}
				}
				else
				{
					targets.Add(block2.Address, BlockFactory.TargetKind.Unknown);
				}
			}
			List<BlockFactory.BlockInfo> newBlocks = new List<BlockFactory.BlockInfo>();
			BlockFactory.BlockInfo currentBlock = default(BlockFactory.BlockInfo);
			int labelIndex = 0;
			int methodIndex = 0;
			for (int j = 0; j < instrInfo.Count; j++)
			{
				ValueTuple<Instruction, int, ArraySegment<byte>> info = instrInfo[j];
				ref Instruction instr2 = ref info.Item1;
				BlockFactory.TargetKind targetKind;
				if (targets.TryGetValue(instr2.IP, out targetKind))
				{
					NativeCodeBlock origBlock = blocks[info.Item2];
					currentBlock = new BlockFactory.BlockInfo(targetKind, origBlock.Kind, instr2.IP, (origBlock.Address == instr2.IP) ? origBlock.Comment : null);
					newBlocks.Add(currentBlock);
				}
				currentBlock.Instructions.Add(new X86InstructionInfo(info.Item3, ref instr2));
			}
			newBlocks.Sort((BlockFactory.BlockInfo a, BlockFactory.BlockInfo b) => a.Address.CompareTo(b.Address));
			Block[] x86Blocks = new Block[newBlocks.Count];
			for (int k = 0; k < newBlocks.Count; k++)
			{
				BlockFactory.BlockInfo block3 = newBlocks[k];
				List<X86InstructionInfo> instructions = block3.Instructions;
				X86InstructionInfo[] x86Instructions = new X86InstructionInfo[instructions.Count];
				for (int l = 0; l < instructions.Count; l++)
				{
					x86Instructions[l] = instructions[l];
				}
				string label;
				FormatterTextKind labelKind;
				switch (block3.TargetKind)
				{
				default:
					label = null;
					labelKind = FormatterTextKind.Text;
					break;
				case BlockFactory.TargetKind.Data:
					label = BlockFactory.GetLabel(labelIndex++);
					labelKind = FormatterTextKind.Data;
					break;
				case BlockFactory.TargetKind.BlockStart:
				case BlockFactory.TargetKind.Branch:
					label = BlockFactory.GetLabel(labelIndex++);
					labelKind = FormatterTextKind.Label;
					break;
				case BlockFactory.TargetKind.Call:
					label = BlockFactory.GetFunc(methodIndex++);
					labelKind = FormatterTextKind.Function;
					break;
				}
				x86Blocks[k] = new Block(block3.Kind, block3.Address, block3.Comment, label, labelKind, x86Instructions);
			}
			return x86Blocks;
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x000C9C6C File Offset: 0x000C7E6C
		private static bool IsCodeAddress(NativeCodeBlock[] blocks, ulong address)
		{
			foreach (NativeCodeBlock block in blocks)
			{
				if (address >= block.Address && address < block.Address + (ulong)block.Code.Count)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04001360 RID: 4960
		private const string LABEL_PREFIX = "LBL_";

		// Token: 0x04001361 RID: 4961
		private const string FUNC_PREFIX = "FNC_";

		// Token: 0x02000BF6 RID: 3062
		private enum TargetKind
		{
			// Token: 0x040022D5 RID: 8917
			Unknown,
			// Token: 0x040022D6 RID: 8918
			Data,
			// Token: 0x040022D7 RID: 8919
			BlockStart,
			// Token: 0x040022D8 RID: 8920
			Branch,
			// Token: 0x040022D9 RID: 8921
			Call
		}

		// Token: 0x02000BF7 RID: 3063
		private readonly struct BlockInfo
		{
			// Token: 0x06004A80 RID: 19072 RVA: 0x001101FA File Offset: 0x0010E3FA
			public BlockInfo(BlockFactory.TargetKind targetKind, NativeCodeBlockKind kind, ulong address, string comment)
			{
				this.TargetKind = targetKind;
				this.Kind = kind;
				this.Address = address;
				this.Comment = comment;
				this.Instructions = new List<X86InstructionInfo>();
			}

			// Token: 0x040022DA RID: 8922
			public readonly BlockFactory.TargetKind TargetKind;

			// Token: 0x040022DB RID: 8923
			public readonly NativeCodeBlockKind Kind;

			// Token: 0x040022DC RID: 8924
			public readonly ulong Address;

			// Token: 0x040022DD RID: 8925
			public readonly string Comment;

			// Token: 0x040022DE RID: 8926
			public readonly List<X86InstructionInfo> Instructions;
		}
	}
}

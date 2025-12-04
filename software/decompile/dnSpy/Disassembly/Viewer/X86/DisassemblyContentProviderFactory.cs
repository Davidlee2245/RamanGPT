using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Disassembly;
using dnSpy.Contracts.Disassembly.Viewer;
using dnSpy.Disassembly.X86;
using Iced.Intel;

namespace dnSpy.Disassembly.Viewer.X86
{
	// Token: 0x020006A1 RID: 1697
	internal readonly struct DisassemblyContentProviderFactory
	{
		// Token: 0x0600339D RID: 13213 RVA: 0x000CE110 File Offset: 0x000CC310
		public DisassemblyContentProviderFactory(DisassemblyContentProviderFactoryDependencies deps, int bitness, DisassemblyContentFormatterOptions formatterOptions, dnSpy.Contracts.Disassembly.ISymbolResolver symbolResolver, string header, NativeCodeOptimization optimization, NativeCodeBlock[] blocks, NativeCodeInfo codeInfo, NativeVariableInfo[] variableInfo, string methodName, string shortMethodName, string moduleName)
		{
			if (blocks == null)
			{
				throw new ArgumentNullException("blocks");
			}
			if (deps == null)
			{
				throw new ArgumentNullException("deps");
			}
			this.deps = deps;
			this.bitness = bitness;
			this.formatterOptions = formatterOptions;
			this.symbolResolver = symbolResolver;
			this.header = header;
			this.optimization = optimization;
			if (blocks == null)
			{
				throw new ArgumentNullException("blocks");
			}
			this.blocks = blocks;
			this.codeInfo = (codeInfo as X86NativeCodeInfo);
			this.variableInfo = variableInfo;
			this.methodName = methodName;
			this.shortMethodName = shortMethodName;
			this.moduleName = moduleName;
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x000CE1AC File Offset: 0x000CC3AC
		public DisassemblyContentProvider Create()
		{
			Block[] blocks = BlockFactory.Create(this.bitness, this.blocks);
			CachedSymbolResolver cachedSymResolver = new CachedSymbolResolver();
			if (this.symbolResolver != null)
			{
				ulong[] addresses = DisassemblyContentProviderFactory.GetPossibleSymbolAddresses(blocks);
				if (addresses.Length != 0)
				{
					SymbolResolverResult[] symbolResolverResults = new SymbolResolverResult[addresses.Length];
					this.symbolResolver.Resolve(addresses, symbolResolverResults);
					cachedSymResolver.AddSymbols(addresses, symbolResolverResults, false);
				}
			}
			foreach (Block block in blocks)
			{
				if (!string2.IsNullOrEmpty(block.Label))
				{
					cachedSymResolver.AddSymbol(block.Address, new SymbolResolverResult(SymbolKindUtils.ToSymbolKind(block.LabelKind), block.Label, block.Address), true);
				}
			}
			return new DisassemblyContentProviderImpl(this.bitness, cachedSymResolver, this.deps.DisasmSettings, this.deps.MasmSettings, this.deps.NasmSettings, this.deps.GasSettings, this.formatterOptions, this.header, this.optimization, blocks, this.codeInfo, this.variableInfo, this.methodName, this.shortMethodName, this.moduleName);
		}

		// Token: 0x0600339F RID: 13215 RVA: 0x000CE2C8 File Offset: 0x000CC4C8
		private static ulong[] GetPossibleSymbolAddresses(Block[] blocks)
		{
			HashSet<ulong> addresses = new HashSet<ulong>();
			foreach (Block block in blocks)
			{
				addresses.Add(block.Address);
				X86InstructionInfo[] instrs = block.Instructions;
				for (int i = 0; i < instrs.Length; i++)
				{
					ref Instruction instr = ref instrs[i].Instruction;
					int opCount = instr.OpCount;
					for (int j = 0; j < opCount; j++)
					{
						switch (instr.GetOpKind(j))
						{
						case OpKind.NearBranch16:
						case OpKind.NearBranch32:
						case OpKind.NearBranch64:
							addresses.Add(instr.NearBranchTarget);
							break;
						case OpKind.FarBranch16:
						case OpKind.FarBranch32:
							addresses.Add((ulong)instr.FarBranch32);
							addresses.Add((ulong)instr.FarBranchSelector);
							break;
						case OpKind.Immediate16:
						case OpKind.Immediate32:
						case OpKind.Immediate64:
						case OpKind.Immediate8to16:
						case OpKind.Immediate8to32:
						case OpKind.Immediate8to64:
						case OpKind.Immediate32to64:
							addresses.Add(instr.GetImmediate(j));
							break;
						case OpKind.Memory64:
							addresses.Add(instr.MemoryAddress64);
							break;
						case OpKind.Memory:
							if (instr.IsIPRelativeMemoryOperand)
							{
								addresses.Add(instr.IPRelativeMemoryAddress);
							}
							else
							{
								int memoryDisplSize = instr.MemoryDisplSize;
								if (memoryDisplSize != 2 && memoryDisplSize != 4)
								{
									if (memoryDisplSize == 8)
									{
										addresses.Add(instr.MemoryDisplacement64);
									}
								}
								else
								{
									addresses.Add((ulong)instr.MemoryDisplacement);
								}
							}
							break;
						}
					}
				}
			}
			if (addresses.Count != 0)
			{
				return addresses.ToArray<ulong>();
			}
			return Array.Empty<ulong>();
		}

		// Token: 0x040013FE RID: 5118
		private readonly DisassemblyContentProviderFactoryDependencies deps;

		// Token: 0x040013FF RID: 5119
		private readonly int bitness;

		// Token: 0x04001400 RID: 5120
		private readonly DisassemblyContentFormatterOptions formatterOptions;

		// Token: 0x04001401 RID: 5121
		private readonly dnSpy.Contracts.Disassembly.ISymbolResolver symbolResolver;

		// Token: 0x04001402 RID: 5122
		private readonly string header;

		// Token: 0x04001403 RID: 5123
		private readonly NativeCodeOptimization optimization;

		// Token: 0x04001404 RID: 5124
		private readonly NativeCodeBlock[] blocks;

		// Token: 0x04001405 RID: 5125
		private readonly X86NativeCodeInfo codeInfo;

		// Token: 0x04001406 RID: 5126
		private readonly NativeVariableInfo[] variableInfo;

		// Token: 0x04001407 RID: 5127
		private readonly string methodName;

		// Token: 0x04001408 RID: 5128
		private readonly string shortMethodName;

		// Token: 0x04001409 RID: 5129
		private readonly string moduleName;
	}
}

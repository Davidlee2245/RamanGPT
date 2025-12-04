using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using dnSpy.Contracts.Disassembly;
using dnSpy.Contracts.Disassembly.Viewer;
using dnSpy.Disassembly.X86;
using dnSpy.Properties;
using Iced.Intel;

namespace dnSpy.Disassembly.Viewer.X86
{
	// Token: 0x020006A2 RID: 1698
	internal sealed class DisassemblyContentProviderImpl : DisassemblyContentProvider
	{
		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x060033A0 RID: 13216 RVA: 0x000CE491 File Offset: 0x000CC691
		public override string Title
		{
			get
			{
				return this.shortMethodName ?? this.methodName;
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x060033A1 RID: 13217 RVA: 0x000CE4A4 File Offset: 0x000CC6A4
		public override string Description
		{
			get
			{
				if (this.methodName == null)
				{
					return null;
				}
				StringBuilder sb = new StringBuilder();
				if (this.optimization == NativeCodeOptimization.Unoptimized)
				{
					sb.AppendLine("********************************************");
					sb.AppendLine(dnSpy_Resources.Disassembly_MethodIsNotOptimized);
					sb.AppendLine("********************************************");
				}
				if (this.moduleName != null)
				{
					sb.AppendLine(this.moduleName);
				}
				sb.AppendLine(this.methodName);
				sb.Append(DisassemblyContentGenerator.GetCodeSizeString(this.blocks));
				return sb.ToString();
			}
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x060033A2 RID: 13218 RVA: 0x000CE528 File Offset: 0x000CC728
		private bool EmptyLineBetweenBasicBlocks
		{
			get
			{
				return (this.formatterOptions & DisassemblyContentFormatterOptions.EmptyLineBetweenBasicBlocks) != DisassemblyContentFormatterOptions.None || ((this.formatterOptions & DisassemblyContentFormatterOptions.NoEmptyLineBetweenBasicBlocks) == DisassemblyContentFormatterOptions.None && this.disasmSettings.EmptyLineBetweenBasicBlocks);
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x060033A3 RID: 13219 RVA: 0x000CE54D File Offset: 0x000CC74D
		private bool InstructionAddresses
		{
			get
			{
				return (this.formatterOptions & DisassemblyContentFormatterOptions.InstructionAddresses) != DisassemblyContentFormatterOptions.None || ((this.formatterOptions & DisassemblyContentFormatterOptions.NoInstructionAddresses) == DisassemblyContentFormatterOptions.None && this.disasmSettings.ShowInstructionAddress);
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x060033A4 RID: 13220 RVA: 0x000CE572 File Offset: 0x000CC772
		private bool InstructionBytes
		{
			get
			{
				return (this.formatterOptions & DisassemblyContentFormatterOptions.InstructionBytes) != DisassemblyContentFormatterOptions.None || ((this.formatterOptions & DisassemblyContentFormatterOptions.NoInstructionBytes) == DisassemblyContentFormatterOptions.None && this.disasmSettings.ShowInstructionBytes);
			}
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x060033A5 RID: 13221 RVA: 0x000CE599 File Offset: 0x000CC799
		private bool AddLabels
		{
			get
			{
				return (this.formatterOptions & DisassemblyContentFormatterOptions.AddLabels) != DisassemblyContentFormatterOptions.None || ((this.formatterOptions & DisassemblyContentFormatterOptions.NoAddLabels) == DisassemblyContentFormatterOptions.None && this.disasmSettings.AddLabels);
			}
		}

		// Token: 0x140000DE RID: 222
		// (add) Token: 0x060033A6 RID: 13222 RVA: 0x000CE5C4 File Offset: 0x000CC7C4
		// (remove) Token: 0x060033A7 RID: 13223 RVA: 0x000CE5FC File Offset: 0x000CC7FC
		public override event EventHandler OnContentChanged;

		// Token: 0x060033A8 RID: 13224 RVA: 0x000CE634 File Offset: 0x000CC834
		public DisassemblyContentProviderImpl(int bitness, CachedSymbolResolver cachedSymbolResolver, DisassemblyContentSettings disasmSettings, IX86DisassemblySettings masmSettings, IX86DisassemblySettings nasmSettings, IX86DisassemblySettings gasSettings, DisassemblyContentFormatterOptions formatterOptions, string header, NativeCodeOptimization optimization, Block[] blocks, X86NativeCodeInfo codeInfo, NativeVariableInfo[] variableInfo, string methodName, string shortMethodName, string moduleName)
		{
			this.bitness = bitness;
			if (cachedSymbolResolver == null)
			{
				throw new ArgumentNullException("cachedSymbolResolver");
			}
			this.cachedSymbolResolver = cachedSymbolResolver;
			if (disasmSettings == null)
			{
				throw new ArgumentNullException("disasmSettings");
			}
			this.disasmSettings = disasmSettings;
			if (masmSettings == null)
			{
				throw new ArgumentNullException("masmSettings");
			}
			this.masmSettings = masmSettings;
			if (nasmSettings == null)
			{
				throw new ArgumentNullException("nasmSettings");
			}
			this.nasmSettings = nasmSettings;
			if (gasSettings == null)
			{
				throw new ArgumentNullException("gasSettings");
			}
			this.gasSettings = gasSettings;
			this.formatterOptions = formatterOptions;
			this.header = header;
			this.optimization = optimization;
			if (blocks == null)
			{
				throw new ArgumentNullException("blocks");
			}
			this.blocks = blocks;
			this.codeInfo = codeInfo;
			this.variableInfo = variableInfo;
			this.methodName = methodName;
			this.shortMethodName = shortMethodName;
			this.moduleName = moduleName;
			this.symbolResolver = new DisassemblyContentProviderImpl.SymbolResolverImpl(this);
		}

		// Token: 0x060033A9 RID: 13225 RVA: 0x000CE724 File Offset: 0x000CC924
		public override DisassemblyContentProvider Clone()
		{
			return new DisassemblyContentProviderImpl(this.bitness, this.cachedSymbolResolver, this.disasmSettings, this.masmSettings, this.nasmSettings, this.gasSettings, this.formatterOptions, this.header, this.optimization, this.blocks, this.codeInfo, this.variableInfo, this.methodName, this.shortMethodName, this.moduleName);
		}

		// Token: 0x060033AA RID: 13226 RVA: 0x000CE790 File Offset: 0x000CC990
		[return: TupleElementNames(new string[]
		{
			"formatter",
			"commentPrefix",
			"contentKind"
		})]
		private ValueTuple<Formatter, string, DisassemblyContentKind> GetDisassemblerInfo(X86Disassembler disasm)
		{
			switch (disasm)
			{
			default:
				return new ValueTuple<Formatter, string, DisassemblyContentKind>(new MasmFormatter(this.masmSettings.ToIcedOptions(), this.symbolResolver, null), ";", DisassemblyContentKind.Masm);
			case X86Disassembler.Nasm:
				return new ValueTuple<Formatter, string, DisassemblyContentKind>(new NasmFormatter(this.nasmSettings.ToIcedOptions(), this.symbolResolver, null), ";", DisassemblyContentKind.Nasm);
			case X86Disassembler.Gas:
				return new ValueTuple<Formatter, string, DisassemblyContentKind>(new GasFormatter(this.gasSettings.ToIcedOptions(), this.symbolResolver, null), "//", DisassemblyContentKind.ATT);
			}
		}

		// Token: 0x060033AB RID: 13227 RVA: 0x000CE818 File Offset: 0x000CCA18
		private InternalFormatterOptions GetInternalFormatterOptions(bool uppercaseHex)
		{
			InternalFormatterOptions options = InternalFormatterOptions.None;
			if (this.EmptyLineBetweenBasicBlocks)
			{
				options |= InternalFormatterOptions.EmptyLineBetweenBasicBlocks;
			}
			if (this.InstructionAddresses)
			{
				options |= InternalFormatterOptions.InstructionAddresses;
			}
			if (this.InstructionBytes)
			{
				options |= InternalFormatterOptions.InstructionBytes;
			}
			if (this.AddLabels)
			{
				options |= InternalFormatterOptions.AddLabels;
			}
			if (uppercaseHex)
			{
				options |= InternalFormatterOptions.UppercaseHex;
			}
			return options;
		}

		// Token: 0x060033AC RID: 13228 RVA: 0x000CE860 File Offset: 0x000CCA60
		public override DisassemblyContent GetContent()
		{
			if (!this.hasRegisteredEvents)
			{
				this.hasRegisteredEvents = true;
				this.disasmSettings.PropertyChanged += this.DisassemblyContentSettings_PropertyChanged;
				this.masmSettings.PropertyChanged += this.MasmDisassemblySettings_PropertyChanged;
				this.nasmSettings.PropertyChanged += this.NasmDisassemblySettings_PropertyChanged;
				this.gasSettings.PropertyChanged += this.GasDisassemblySettings_PropertyChanged;
			}
			DisassemblyContentOutput output = new DisassemblyContentOutput();
			ValueTuple<Formatter, string, DisassemblyContentKind> disasmInfo = this.GetDisassemblerInfo(this.disasmSettings.X86Disassembler);
			DisassemblyContentGenerator.Write(this.bitness, output, this.header, this.optimization, disasmInfo.Item1, disasmInfo.Item2, this.GetInternalFormatterOptions(disasmInfo.Item1.Options.UppercaseHex), this.blocks, this.codeInfo, this.variableInfo, this.methodName, this.moduleName);
			return output.Create(disasmInfo.Item3);
		}

		// Token: 0x060033AD RID: 13229 RVA: 0x000CE954 File Offset: 0x000CCB54
		private void DisassemblyContentSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			string propertyName = e.PropertyName;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(propertyName);
			bool refresh;
			if (num <= 1817097527U)
			{
				if (num != 367147347U)
				{
					if (num != 1712704624U)
					{
						if (num != 1817097527U)
						{
							goto IL_123;
						}
						if (!(propertyName == "ShowInstructionBytes"))
						{
							goto IL_123;
						}
						refresh = ((this.formatterOptions & (DisassemblyContentFormatterOptions.InstructionBytes | DisassemblyContentFormatterOptions.NoInstructionBytes)) == DisassemblyContentFormatterOptions.None);
						goto IL_125;
					}
					else if (!(propertyName == "ShowILCode"))
					{
						goto IL_123;
					}
				}
				else
				{
					if (!(propertyName == "AddLabels"))
					{
						goto IL_123;
					}
					refresh = ((this.formatterOptions & (DisassemblyContentFormatterOptions.AddLabels | DisassemblyContentFormatterOptions.NoAddLabels)) == DisassemblyContentFormatterOptions.None);
					goto IL_125;
				}
			}
			else if (num <= 2951123156U)
			{
				if (num != 2913819620U)
				{
					if (num != 2951123156U)
					{
						goto IL_123;
					}
					if (!(propertyName == "ShowInstructionAddress"))
					{
						goto IL_123;
					}
					refresh = ((this.formatterOptions & (DisassemblyContentFormatterOptions.InstructionAddresses | DisassemblyContentFormatterOptions.NoInstructionAddresses)) == DisassemblyContentFormatterOptions.None);
					goto IL_125;
				}
				else
				{
					if (!(propertyName == "EmptyLineBetweenBasicBlocks"))
					{
						goto IL_123;
					}
					refresh = ((this.formatterOptions & (DisassemblyContentFormatterOptions.EmptyLineBetweenBasicBlocks | DisassemblyContentFormatterOptions.NoEmptyLineBetweenBasicBlocks)) == DisassemblyContentFormatterOptions.None);
					goto IL_125;
				}
			}
			else if (num != 3302275787U)
			{
				if (num != 3934804505U)
				{
					goto IL_123;
				}
				if (!(propertyName == "ShowCode"))
				{
					goto IL_123;
				}
			}
			else
			{
				if (!(propertyName == "X86Disassembler"))
				{
					goto IL_123;
				}
				refresh = true;
				goto IL_125;
			}
			refresh = false;
			goto IL_125;
			IL_123:
			refresh = false;
			IL_125:
			if (refresh)
			{
				this.RefreshContent();
			}
		}

		// Token: 0x060033AE RID: 13230 RVA: 0x000CEA8F File Offset: 0x000CCC8F
		private void MasmDisassemblySettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (this.disasmSettings.X86Disassembler == X86Disassembler.Masm)
			{
				this.RefreshContent();
			}
		}

		// Token: 0x060033AF RID: 13231 RVA: 0x000CEAA4 File Offset: 0x000CCCA4
		private void NasmDisassemblySettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (this.disasmSettings.X86Disassembler == X86Disassembler.Nasm)
			{
				this.RefreshContent();
			}
		}

		// Token: 0x060033B0 RID: 13232 RVA: 0x000CEABA File Offset: 0x000CCCBA
		private void GasDisassemblySettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (this.disasmSettings.X86Disassembler == X86Disassembler.Gas)
			{
				this.RefreshContent();
			}
		}

		// Token: 0x060033B1 RID: 13233 RVA: 0x000CEAD0 File Offset: 0x000CCCD0
		private void RefreshContent()
		{
			if (!this.closed)
			{
				EventHandler onContentChanged = this.OnContentChanged;
				if (onContentChanged == null)
				{
					return;
				}
				onContentChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x060033B2 RID: 13234 RVA: 0x000CEAF0 File Offset: 0x000CCCF0
		public override void Dispose()
		{
			this.closed = true;
			this.disasmSettings.PropertyChanged -= this.DisassemblyContentSettings_PropertyChanged;
			this.masmSettings.PropertyChanged -= this.MasmDisassemblySettings_PropertyChanged;
			this.nasmSettings.PropertyChanged -= this.NasmDisassemblySettings_PropertyChanged;
			this.gasSettings.PropertyChanged -= this.GasDisassemblySettings_PropertyChanged;
		}

		// Token: 0x0400140A RID: 5130
		private readonly int bitness;

		// Token: 0x0400140B RID: 5131
		private readonly CachedSymbolResolver cachedSymbolResolver;

		// Token: 0x0400140C RID: 5132
		private readonly DisassemblyContentSettings disasmSettings;

		// Token: 0x0400140D RID: 5133
		private readonly IX86DisassemblySettings masmSettings;

		// Token: 0x0400140E RID: 5134
		private readonly IX86DisassemblySettings nasmSettings;

		// Token: 0x0400140F RID: 5135
		private readonly IX86DisassemblySettings gasSettings;

		// Token: 0x04001410 RID: 5136
		private readonly DisassemblyContentFormatterOptions formatterOptions;

		// Token: 0x04001411 RID: 5137
		private readonly string header;

		// Token: 0x04001412 RID: 5138
		private readonly NativeCodeOptimization optimization;

		// Token: 0x04001413 RID: 5139
		private readonly Block[] blocks;

		// Token: 0x04001414 RID: 5140
		private readonly X86NativeCodeInfo codeInfo;

		// Token: 0x04001415 RID: 5141
		private readonly NativeVariableInfo[] variableInfo;

		// Token: 0x04001416 RID: 5142
		private readonly string methodName;

		// Token: 0x04001417 RID: 5143
		private readonly string shortMethodName;

		// Token: 0x04001418 RID: 5144
		private readonly string moduleName;

		// Token: 0x04001419 RID: 5145
		private readonly DisassemblyContentProviderImpl.SymbolResolverImpl symbolResolver;

		// Token: 0x0400141A RID: 5146
		private bool hasRegisteredEvents;

		// Token: 0x0400141B RID: 5147
		private bool closed;

		// Token: 0x0400141C RID: 5148
		private const string MASM_COMMENT = ";";

		// Token: 0x0400141D RID: 5149
		private const string NASM_COMMENT = ";";

		// Token: 0x0400141E RID: 5150
		private const string GAS_COMMENT = "//";

		// Token: 0x02000C01 RID: 3073
		private sealed class SymbolResolverImpl : Iced.Intel.ISymbolResolver
		{
			// Token: 0x06004AAA RID: 19114 RVA: 0x001107AF File Offset: 0x0010E9AF
			public SymbolResolverImpl(DisassemblyContentProviderImpl owner)
			{
				this.owner = owner;
			}

			// Token: 0x06004AAB RID: 19115 RVA: 0x001107C0 File Offset: 0x0010E9C0
			public bool TryGetSymbol(in Instruction instruction, int operand, int instructionOperand, ulong address, int addressSize, out SymbolResult symbol)
			{
				SymbolResolverResult symResult;
				bool fakeSymbol;
				if (this.owner.cachedSymbolResolver.TryResolve(address, out symResult, out fakeSymbol) && (!fakeSymbol || this.owner.AddLabels))
				{
					symbol = new SymbolResult(symResult.Address, symResult.Symbol, SymbolKindUtils.ToFormatterOutputTextKind(symResult.Kind), SymbolFlags.None);
					if (instruction.OpCount == 1 && (instruction.Op0Kind == OpKind.Memory || instruction.Op0Kind == OpKind.Memory64))
					{
						Code code = instruction.Code;
						if (code == Code.Call_rm32 || code == Code.Jmp_rm32)
						{
							symbol = new SymbolResult(symbol.Address, symbol.Text, symbol.Flags, MemorySize.DwordOffset);
						}
						else if (code == Code.Call_rm64 || code == Code.Jmp_rm64)
						{
							symbol = new SymbolResult(symbol.Address, symbol.Text, symbol.Flags, MemorySize.QwordOffset);
						}
					}
					return true;
				}
				symbol = default(SymbolResult);
				return false;
			}

			// Token: 0x06004AAC RID: 19116 RVA: 0x001108BC File Offset: 0x0010EABC
			bool Iced.Intel.ISymbolResolver.TryGetSymbol(in Instruction instruction, int operand, int instructionOperand, ulong address, int addressSize, out SymbolResult symbol)
			{
				return this.TryGetSymbol(instruction, operand, instructionOperand, address, addressSize, out symbol);
			}

			// Token: 0x040022F5 RID: 8949
			private readonly DisassemblyContentProviderImpl owner;
		}
	}
}

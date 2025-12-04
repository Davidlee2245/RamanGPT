using System;
using System.Collections.Generic;
using System.ComponentModel;
using dnSpy.Contracts.Disassembly;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings.Dialog;
using Iced.Intel;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x02000686 RID: 1670
	internal abstract class DisassemblyCodeStyleAppSettingsPage : AppSettingsPage
	{
		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x0600324D RID: 12877 RVA: 0x000C9DD2 File Offset: 0x000C7FD2
		public IX86DisassemblySettings Settings
		{
			get
			{
				return this.x86DisassemblySettings;
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x0600324E RID: 12878 RVA: 0x000C9DDA File Offset: 0x000C7FDA
		public sealed override Guid ParentGuid
		{
			get
			{
				return new Guid("48477544-423A-46CB-B9C4-AFBC73A1DBD3");
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x0600324F RID: 12879 RVA: 0x000C9DE6 File Offset: 0x000C7FE6
		public sealed override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06003250 RID: 12880 RVA: 0x000C9DE9 File Offset: 0x000C7FE9
		public DisasmBooleanSetting UseHexNumbers { get; }

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06003251 RID: 12881 RVA: 0x000C9DF1 File Offset: 0x000C7FF1
		public DisasmBooleanSetting UppercasePrefixes { get; }

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06003252 RID: 12882 RVA: 0x000C9DF9 File Offset: 0x000C7FF9
		public DisasmBooleanSetting UppercaseMnemonics { get; }

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06003253 RID: 12883 RVA: 0x000C9E01 File Offset: 0x000C8001
		public DisasmBooleanSetting UppercaseRegisters { get; }

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06003254 RID: 12884 RVA: 0x000C9E09 File Offset: 0x000C8009
		public DisasmBooleanSetting UppercaseKeywords { get; }

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06003255 RID: 12885 RVA: 0x000C9E11 File Offset: 0x000C8011
		public DisasmBooleanSetting UppercaseHex { get; }

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06003256 RID: 12886 RVA: 0x000C9E19 File Offset: 0x000C8019
		public DisasmBooleanSetting UppercaseAll { get; }

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06003257 RID: 12887 RVA: 0x000C9E21 File Offset: 0x000C8021
		public DisasmBooleanSetting SpaceAfterOperandSeparator { get; }

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06003258 RID: 12888 RVA: 0x000C9E29 File Offset: 0x000C8029
		public DisasmBooleanSetting SpaceAfterMemoryBracket { get; }

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06003259 RID: 12889 RVA: 0x000C9E31 File Offset: 0x000C8031
		public DisasmBooleanSetting SpaceBetweenMemoryAddOperators { get; }

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x0600325A RID: 12890 RVA: 0x000C9E39 File Offset: 0x000C8039
		public DisasmBooleanSetting SpaceBetweenMemoryMulOperators { get; }

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x0600325B RID: 12891 RVA: 0x000C9E41 File Offset: 0x000C8041
		public DisasmBooleanSetting ScaleBeforeIndex { get; }

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x0600325C RID: 12892 RVA: 0x000C9E49 File Offset: 0x000C8049
		public DisasmBooleanSetting AlwaysShowScale { get; }

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x0600325D RID: 12893 RVA: 0x000C9E51 File Offset: 0x000C8051
		public DisasmBooleanSetting AlwaysShowSegmentRegister { get; }

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x0600325E RID: 12894 RVA: 0x000C9E59 File Offset: 0x000C8059
		public DisasmBooleanSetting ShowZeroDisplacements { get; }

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x0600325F RID: 12895 RVA: 0x000C9E61 File Offset: 0x000C8061
		public DisasmBooleanSetting LeadingZeroes { get; }

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06003260 RID: 12896 RVA: 0x000C9E69 File Offset: 0x000C8069
		public DisasmBooleanSetting BranchLeadingZeroes { get; }

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06003261 RID: 12897 RVA: 0x000C9E71 File Offset: 0x000C8071
		public DisasmBooleanSetting SmallHexNumbersInDecimal { get; }

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06003262 RID: 12898 RVA: 0x000C9E79 File Offset: 0x000C8079
		public DisasmBooleanSetting AddLeadingZeroToHexNumbers { get; }

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06003263 RID: 12899 RVA: 0x000C9E81 File Offset: 0x000C8081
		public DisasmBooleanSetting SignedImmediateOperands { get; }

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06003264 RID: 12900 RVA: 0x000C9E89 File Offset: 0x000C8089
		public DisasmBooleanSetting SignedMemoryDisplacements { get; }

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06003265 RID: 12901 RVA: 0x000C9E91 File Offset: 0x000C8091
		public DisasmBooleanSetting AlwaysShowMemorySize { get; }

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06003266 RID: 12902 RVA: 0x000C9E99 File Offset: 0x000C8099
		public DisasmBooleanSetting RipRelativeAddresses { get; }

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06003267 RID: 12903 RVA: 0x000C9EA1 File Offset: 0x000C80A1
		public DisasmBooleanSetting ShowBranchSize { get; }

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x000C9EA9 File Offset: 0x000C80A9
		public DisasmBooleanSetting UsePseudoOps { get; }

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06003269 RID: 12905 RVA: 0x000C9EB1 File Offset: 0x000C80B1
		public DisasmBooleanSetting ShowSymbolAddress { get; }

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x0600326A RID: 12906 RVA: 0x000C9EB9 File Offset: 0x000C80B9
		public DisasmBooleanSetting GasNakedRegisters { get; }

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x0600326B RID: 12907 RVA: 0x000C9EC1 File Offset: 0x000C80C1
		public DisasmBooleanSetting GasShowMnemonicSizeSuffix { get; }

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x0600326C RID: 12908 RVA: 0x000C9EC9 File Offset: 0x000C80C9
		public DisasmBooleanSetting GasSpaceAfterMemoryOperandComma { get; }

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x0600326D RID: 12909 RVA: 0x000C9ED1 File Offset: 0x000C80D1
		public Int32VM OperandColumnVM { get; }

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x0600326E RID: 12910 RVA: 0x000C9ED9 File Offset: 0x000C80D9
		// (set) Token: 0x0600326F RID: 12911 RVA: 0x000C9EEF File Offset: 0x000C80EF
		public string HexPrefix
		{
			get
			{
				return this.x86DisassemblySettings.HexPrefix ?? string.Empty;
			}
			set
			{
				if (value != this.x86DisassemblySettings.HexPrefix)
				{
					this.x86DisassemblySettings.HexPrefix = value;
					base.OnPropertyChanged("HexPrefix");
					this.RefreshDisassembly();
				}
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06003270 RID: 12912 RVA: 0x000C9F21 File Offset: 0x000C8121
		// (set) Token: 0x06003271 RID: 12913 RVA: 0x000C9F37 File Offset: 0x000C8137
		public string HexSuffix
		{
			get
			{
				return this.x86DisassemblySettings.HexSuffix ?? string.Empty;
			}
			set
			{
				if (value != this.x86DisassemblySettings.HexSuffix)
				{
					this.x86DisassemblySettings.HexSuffix = value;
					base.OnPropertyChanged("HexSuffix");
					this.RefreshDisassembly();
				}
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06003272 RID: 12914 RVA: 0x000C9F69 File Offset: 0x000C8169
		// (set) Token: 0x06003273 RID: 12915 RVA: 0x000C9F7F File Offset: 0x000C817F
		public string DigitSeparator
		{
			get
			{
				return this.x86DisassemblySettings.DigitSeparator ?? string.Empty;
			}
			set
			{
				if (value != this.x86DisassemblySettings.DigitSeparator)
				{
					this.x86DisassemblySettings.DigitSeparator = value;
					base.OnPropertyChanged("DigitSeparator");
					this.RefreshDisassembly();
				}
			}
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x000C9FB4 File Offset: 0x000C81B4
		protected DisassemblyCodeStyleAppSettingsPage(DisassemblySettings global_x86DisassemblySettings, DisassemblySettings x86DisassemblySettings, Formatter formatter)
		{
			if (global_x86DisassemblySettings == null)
			{
				throw new ArgumentNullException("global_x86DisassemblySettings");
			}
			this._global_x86DisassemblySettings = global_x86DisassemblySettings;
			if (x86DisassemblySettings == null)
			{
				throw new ArgumentNullException("x86DisassemblySettings");
			}
			this.x86DisassemblySettings = x86DisassemblySettings;
			this.x86Output = new StringOutput();
			if (formatter == null)
			{
				throw new ArgumentNullException("formatter");
			}
			this.formatter = formatter;
			this.boolSettings = new List<DisasmBooleanSetting>();
			this.UseHexNumbers = this.AddDisasmBoolSetting(() => this.Settings.NumberBase == dnSpy.Contracts.Disassembly.NumberBase.Hexadecimal, delegate(bool value)
			{
				this.Settings.NumberBase = (value ? dnSpy.Contracts.Disassembly.NumberBase.Hexadecimal : dnSpy.Contracts.Disassembly.NumberBase.Decimal);
			}, Instruction.Create(Code.Mov_r64_imm64, Register.RDX, 1311768467463790320L), true);
			this.UppercasePrefixes = this.AddDisasmBoolSetting(() => this.Settings.UppercasePrefixes, delegate(bool value)
			{
				this.Settings.UppercasePrefixes = value;
			}, Instruction.CreateMovsb(64, Register.None, RepPrefixKind.Repe), true);
			this.UppercaseMnemonics = this.AddDisasmBoolSetting(() => this.Settings.UppercaseMnemonics, delegate(bool value)
			{
				this.Settings.UppercaseMnemonics = value;
			}, Instruction.Create(Code.Xchg_r64_RAX, Register.RSI, Register.RAX), true);
			this.UppercaseRegisters = this.AddDisasmBoolSetting(() => this.Settings.UppercaseRegisters, delegate(bool value)
			{
				this.Settings.UppercaseRegisters = value;
			}, Instruction.Create(Code.Xchg_r64_RAX, Register.RSI, Register.RAX), true);
			Func<bool> getValue = () => this.Settings.UppercaseKeywords;
			Action<bool> setValue = delegate(bool value)
			{
				this.Settings.UppercaseKeywords = value;
			};
			Code code = Code.Mov_rm8_imm8;
			MemoryOperand memoryOperand = new MemoryOperand(Register.RCX, 4, 1);
			this.UppercaseKeywords = this.AddDisasmBoolSetting(getValue, setValue, Instruction.Create(code, memoryOperand, 90), true);
			this.UppercaseHex = this.AddDisasmBoolSetting(() => this.Settings.UppercaseHex, delegate(bool value)
			{
				this.Settings.UppercaseHex = value;
			}, Instruction.Create(Code.Mov_r64_imm64, Register.RDX, 1311768467463790320L), true);
			this.UppercaseAll = this.AddDisasmBoolSetting(() => this.Settings.UppercaseAll, delegate(bool value)
			{
				this.Settings.UppercaseAll = value;
			}, Instruction.CreateMovsb(64, Register.None, RepPrefixKind.Repe), true);
			this.SpaceAfterOperandSeparator = this.AddDisasmBoolSetting(() => this.Settings.SpaceAfterOperandSeparator, delegate(bool value)
			{
				this.Settings.SpaceAfterOperandSeparator = value;
			}, Instruction.Create(Code.Shld_rm16_r16_CL, Register.DX, Register.AX, Register.CL), true);
			Func<bool> getValue2 = () => this.Settings.SpaceAfterMemoryBracket;
			Action<bool> setValue2 = delegate(bool value)
			{
				this.Settings.SpaceAfterMemoryBracket = value;
			};
			Code code2 = Code.Push_rm64;
			memoryOperand = new MemoryOperand(Register.RBP, Register.RDI, 4, -305419896, 8, false, Register.None);
			this.SpaceAfterMemoryBracket = this.AddDisasmBoolSetting(getValue2, setValue2, Instruction.Create(code2, memoryOperand), true);
			Func<bool> getValue3 = () => this.Settings.SpaceBetweenMemoryAddOperators;
			Action<bool> setValue3 = delegate(bool value)
			{
				this.Settings.SpaceBetweenMemoryAddOperators = value;
			};
			Code code3 = Code.Push_rm64;
			memoryOperand = new MemoryOperand(Register.RBP, Register.RDI, 4, -305419896, 8, false, Register.None);
			this.SpaceBetweenMemoryAddOperators = this.AddDisasmBoolSetting(getValue3, setValue3, Instruction.Create(code3, memoryOperand), true);
			Func<bool> getValue4 = () => this.Settings.SpaceBetweenMemoryMulOperators;
			Action<bool> setValue4 = delegate(bool value)
			{
				this.Settings.SpaceBetweenMemoryMulOperators = value;
			};
			Code code4 = Code.Push_rm64;
			memoryOperand = new MemoryOperand(Register.RBP, Register.RDI, 4, -305419896, 8, false, Register.None);
			this.SpaceBetweenMemoryMulOperators = this.AddDisasmBoolSetting(getValue4, setValue4, Instruction.Create(code4, memoryOperand), true);
			Func<bool> getValue5 = () => this.Settings.ScaleBeforeIndex;
			Action<bool> setValue5 = delegate(bool value)
			{
				this.Settings.ScaleBeforeIndex = value;
			};
			Code code5 = Code.Push_rm64;
			memoryOperand = new MemoryOperand(Register.RBP, Register.RDI, 4, -305419896, 8, false, Register.None);
			this.ScaleBeforeIndex = this.AddDisasmBoolSetting(getValue5, setValue5, Instruction.Create(code5, memoryOperand), true);
			Func<bool> getValue6 = () => this.Settings.AlwaysShowScale;
			Action<bool> setValue6 = delegate(bool value)
			{
				this.Settings.AlwaysShowScale = value;
			};
			Code code6 = Code.Push_rm64;
			memoryOperand = new MemoryOperand(Register.RBP, Register.RDI, 1, -305419896, 8, false, Register.None);
			this.AlwaysShowScale = this.AddDisasmBoolSetting(getValue6, setValue6, Instruction.Create(code6, memoryOperand), true);
			Func<bool> getValue7 = () => this.Settings.AlwaysShowSegmentRegister;
			Action<bool> setValue7 = delegate(bool value)
			{
				this.Settings.AlwaysShowSegmentRegister = value;
			};
			Code code7 = Code.Push_rm64;
			memoryOperand = new MemoryOperand(Register.RBP, Register.RDI, 4, -305419896, 8, false, Register.None);
			this.AlwaysShowSegmentRegister = this.AddDisasmBoolSetting(getValue7, setValue7, Instruction.Create(code7, memoryOperand), true);
			Func<bool> getValue8 = () => this.Settings.ShowZeroDisplacements;
			Action<bool> setValue8 = delegate(bool value)
			{
				this.Settings.ShowZeroDisplacements = value;
			};
			Code code8 = Code.Push_rm64;
			memoryOperand = new MemoryOperand(Register.RBP, Register.None, 1, 0, 1, false, Register.None);
			this.ShowZeroDisplacements = this.AddDisasmBoolSetting(getValue8, setValue8, Instruction.Create(code8, memoryOperand), true);
			this.LeadingZeroes = this.AddDisasmBoolSetting(() => this.Settings.LeadingZeroes, delegate(bool value)
			{
				this.Settings.LeadingZeroes = value;
			}, Instruction.Create(Code.Mov_rm32_imm32, Register.EDI, 291), true);
			this.BranchLeadingZeroes = this.AddDisasmBoolSetting(() => this.Settings.BranchLeadingZeroes, delegate(bool value)
			{
				this.Settings.BranchLeadingZeroes = value;
			}, Instruction.CreateBranch(Code.Je_rel8_64, 74565UL), false);
			this.SmallHexNumbersInDecimal = this.AddDisasmBoolSetting(() => this.Settings.SmallHexNumbersInDecimal, delegate(bool value)
			{
				this.Settings.SmallHexNumbersInDecimal = value;
			}, Instruction.Create(Code.Or_rm64_imm8, Register.RDX, 4), true);
			this.AddLeadingZeroToHexNumbers = this.AddDisasmBoolSetting(() => this.Settings.AddLeadingZeroToHexNumbers, delegate(bool value)
			{
				this.Settings.AddLeadingZeroToHexNumbers = value;
			}, Instruction.Create(Code.Mov_rm8_imm8, Register.AL, 165), true);
			this.SignedImmediateOperands = this.AddDisasmBoolSetting(() => this.Settings.SignedImmediateOperands, delegate(bool value)
			{
				this.Settings.SignedImmediateOperands = value;
			}, Instruction.Create(Code.Or_rm64_imm8, Register.RDX, -18), true);
			Func<bool> getValue9 = () => this.Settings.SignedMemoryDisplacements;
			Action<bool> setValue9 = delegate(bool value)
			{
				this.Settings.SignedMemoryDisplacements = value;
			};
			Code code9 = Code.Push_rm64;
			memoryOperand = new MemoryOperand(Register.RBP, Register.RDI, 4, -305419896, 8, false, Register.None);
			this.SignedMemoryDisplacements = this.AddDisasmBoolSetting(getValue9, setValue9, Instruction.Create(code9, memoryOperand), true);
			Func<bool> getValue10 = () => this.Settings.MemorySizeOptions == dnSpy.Contracts.Disassembly.MemorySizeOptions.Always;
			Action<bool> setValue10 = delegate(bool value)
			{
				this.Settings.MemorySizeOptions = (value ? dnSpy.Contracts.Disassembly.MemorySizeOptions.Always : dnSpy.Contracts.Disassembly.MemorySizeOptions.Default);
			};
			Code code10 = Code.Mov_rm64_r64;
			memoryOperand = new MemoryOperand(Register.RAX, 0, 0);
			this.AlwaysShowMemorySize = this.AddDisasmBoolSetting(getValue10, setValue10, Instruction.Create(code10, memoryOperand, Register.RCX), true);
			Func<bool> getValue11 = () => this.Settings.RipRelativeAddresses;
			Action<bool> setValue11 = delegate(bool value)
			{
				this.Settings.RipRelativeAddresses = value;
			};
			Code code11 = Code.Inc_rm64;
			memoryOperand = new MemoryOperand(Register.RIP, Register.None, 1, -305419896, 8);
			this.RipRelativeAddresses = this.AddDisasmBoolSetting(getValue11, setValue11, Instruction.Create(code11, memoryOperand), true);
			this.ShowBranchSize = this.AddDisasmBoolSetting(() => this.Settings.ShowBranchSize, delegate(bool value)
			{
				this.Settings.ShowBranchSize = value;
			}, Instruction.CreateBranch(Code.Je_rel8_64, 9223372036854775797UL), true);
			this.UsePseudoOps = this.AddDisasmBoolSetting(() => this.Settings.UsePseudoOps, delegate(bool value)
			{
				this.Settings.UsePseudoOps = value;
			}, Instruction.Create(Code.EVEX_Vcmpps_kr_k1_ymm_ymmm256b32_imm8, Register.K3, Register.YMM2, Register.YMM27, 7), true);
			this.ShowSymbolAddress = this.AddDisasmBoolSetting(() => this.Settings.ShowSymbolAddress, delegate(bool value)
			{
				this.Settings.ShowSymbolAddress = value;
			}, Instruction.Create(Code.Mov_r64_imm64, Register.RCX, 6531721910562905840UL), true);
			this.GasNakedRegisters = this.AddDisasmBoolSetting(() => this.Settings.GasNakedRegisters, delegate(bool value)
			{
				this.Settings.GasNakedRegisters = value;
			}, Instruction.Create(Code.Xchg_r64_RAX, Register.RSI, Register.RAX), true);
			this.GasShowMnemonicSizeSuffix = this.AddDisasmBoolSetting(() => this.Settings.GasShowMnemonicSizeSuffix, delegate(bool value)
			{
				this.Settings.GasShowMnemonicSizeSuffix = value;
			}, Instruction.Create(Code.Xchg_r64_RAX, Register.RSI, Register.RAX), true);
			Func<bool> getValue12 = () => this.Settings.GasSpaceAfterMemoryOperandComma;
			Action<bool> setValue12 = delegate(bool value)
			{
				this.Settings.GasSpaceAfterMemoryOperandComma = value;
			};
			Code code12 = Code.Mov_rm64_r64;
			memoryOperand = new MemoryOperand(Register.RAX, Register.RDI, 4, 305419896, 8);
			this.GasSpaceAfterMemoryOperandComma = this.AddDisasmBoolSetting(getValue12, setValue12, Instruction.Create(code12, memoryOperand, Register.RCX), true);
			this.OperandColumnVM = new Int32VM(x86DisassemblySettings.FirstOperandCharIndex + 1, delegate(DataFieldVM a)
			{
				if (!this.OperandColumnVM.HasError)
				{
					this.x86DisassemblySettings.FirstOperandCharIndex = this.OperandColumnVM.Value - 1;
				}
			}, new bool?(true))
			{
				Min = 1,
				Max = 100
			};
			this.RefreshDisassembly();
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x000CA6F8 File Offset: 0x000C88F8
		protected DisasmBooleanSetting AddDisasmBoolSetting(Func<bool> getValue, Action<bool> setValue, Instruction instruction, bool fixRip = true)
		{
			if (fixRip)
			{
				instruction.IP = 9223372036854775792UL;
			}
			DisasmBooleanSetting boolSetting = new DisasmBooleanSetting(this.x86Output, getValue, setValue, this.formatter, ref instruction);
			boolSetting.PropertyChanged += this.DisasmBooleanSetting_PropertyChanged;
			this.boolSettings.Add(boolSetting);
			return boolSetting;
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x000CA74E File Offset: 0x000C894E
		private void DisasmBooleanSetting_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "Disassembly")
			{
				return;
			}
			this.RefreshDisassembly();
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x000CA76C File Offset: 0x000C896C
		private void RefreshDisassembly()
		{
			this.InitializeFormatterOptions(this.formatter.Options);
			foreach (DisasmBooleanSetting disasmBooleanSetting in this.boolSettings)
			{
				disasmBooleanSetting.RaiseDisassemblyChanged();
			}
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x000CA7D0 File Offset: 0x000C89D0
		private void InitializeFormatterOptions(FormatterOptions options)
		{
			options.UppercasePrefixes = this.x86DisassemblySettings.UppercasePrefixes;
			options.UppercaseMnemonics = this.x86DisassemblySettings.UppercaseMnemonics;
			options.UppercaseRegisters = this.x86DisassemblySettings.UppercaseRegisters;
			options.UppercaseKeywords = this.x86DisassemblySettings.UppercaseKeywords;
			options.UppercaseDecorators = this.x86DisassemblySettings.UppercaseDecorators;
			options.UppercaseAll = this.x86DisassemblySettings.UppercaseAll;
			options.FirstOperandCharIndex = this.x86DisassemblySettings.FirstOperandCharIndex;
			options.TabSize = this.x86DisassemblySettings.TabSize;
			options.SpaceAfterOperandSeparator = this.x86DisassemblySettings.SpaceAfterOperandSeparator;
			options.SpaceAfterMemoryBracket = this.x86DisassemblySettings.SpaceAfterMemoryBracket;
			options.SpaceBetweenMemoryAddOperators = this.x86DisassemblySettings.SpaceBetweenMemoryAddOperators;
			options.SpaceBetweenMemoryMulOperators = this.x86DisassemblySettings.SpaceBetweenMemoryMulOperators;
			options.ScaleBeforeIndex = this.x86DisassemblySettings.ScaleBeforeIndex;
			options.AlwaysShowScale = this.x86DisassemblySettings.AlwaysShowScale;
			options.AlwaysShowSegmentRegister = this.x86DisassemblySettings.AlwaysShowSegmentRegister;
			options.ShowZeroDisplacements = this.x86DisassemblySettings.ShowZeroDisplacements;
			options.HexPrefix = this.x86DisassemblySettings.HexPrefix;
			options.HexSuffix = this.x86DisassemblySettings.HexSuffix;
			options.HexDigitGroupSize = this.x86DisassemblySettings.HexDigitGroupSize;
			options.DecimalPrefix = this.x86DisassemblySettings.DecimalPrefix;
			options.DecimalSuffix = this.x86DisassemblySettings.DecimalSuffix;
			options.DecimalDigitGroupSize = this.x86DisassemblySettings.DecimalDigitGroupSize;
			options.OctalPrefix = this.x86DisassemblySettings.OctalPrefix;
			options.OctalSuffix = this.x86DisassemblySettings.OctalSuffix;
			options.OctalDigitGroupSize = this.x86DisassemblySettings.OctalDigitGroupSize;
			options.BinaryPrefix = this.x86DisassemblySettings.BinaryPrefix;
			options.BinarySuffix = this.x86DisassemblySettings.BinarySuffix;
			options.BinaryDigitGroupSize = this.x86DisassemblySettings.BinaryDigitGroupSize;
			options.DigitSeparator = this.x86DisassemblySettings.DigitSeparator;
			options.LeadingZeroes = this.x86DisassemblySettings.LeadingZeroes;
			options.UppercaseHex = this.x86DisassemblySettings.UppercaseHex;
			options.SmallHexNumbersInDecimal = this.x86DisassemblySettings.SmallHexNumbersInDecimal;
			options.AddLeadingZeroToHexNumbers = this.x86DisassemblySettings.AddLeadingZeroToHexNumbers;
			options.NumberBase = (this.UseHexNumbers.Value ? Iced.Intel.NumberBase.Hexadecimal : Iced.Intel.NumberBase.Decimal);
			options.BranchLeadingZeroes = this.x86DisassemblySettings.BranchLeadingZeroes;
			options.SignedImmediateOperands = this.x86DisassemblySettings.SignedImmediateOperands;
			options.SignedMemoryDisplacements = this.x86DisassemblySettings.SignedMemoryDisplacements;
			options.DisplacementLeadingZeroes = this.x86DisassemblySettings.DisplacementLeadingZeroes;
			options.MemorySizeOptions = DisassemblySettingsUtils.ToMemorySizeOptions(this.x86DisassemblySettings.MemorySizeOptions);
			options.RipRelativeAddresses = this.x86DisassemblySettings.RipRelativeAddresses;
			options.ShowBranchSize = this.x86DisassemblySettings.ShowBranchSize;
			options.UsePseudoOps = this.x86DisassemblySettings.UsePseudoOps;
			options.ShowSymbolAddress = this.x86DisassemblySettings.ShowSymbolAddress;
			options.GasNakedRegisters = this.x86DisassemblySettings.GasNakedRegisters;
			options.GasShowMnemonicSizeSuffix = this.x86DisassemblySettings.GasShowMnemonicSizeSuffix;
			options.GasSpaceAfterMemoryOperandComma = this.x86DisassemblySettings.GasSpaceAfterMemoryOperandComma;
			options.MasmAddDsPrefix32 = this.x86DisassemblySettings.MasmAddDsPrefix32;
			options.MasmDisplInBrackets = this.x86DisassemblySettings.MasmDisplInBrackets;
			options.MasmSymbolDisplInBrackets = this.x86DisassemblySettings.MasmSymbolDisplInBrackets;
			options.NasmShowSignExtendedImmediateSize = this.x86DisassemblySettings.NasmShowSignExtendedImmediateSize;
			options.TabSize = 0;
			options.FirstOperandCharIndex = 0;
		}

		// Token: 0x0400136A RID: 4970
		private const ulong X86_RIP = 9223372036854775792UL;

		// Token: 0x0400136B RID: 4971
		private const ulong SYMBOLADDR = 6531721910562905840UL;

		// Token: 0x0400136C RID: 4972
		private const string SYMBOLNAME = "secret_data";

		// Token: 0x0400136D RID: 4973
		protected readonly DisassemblySettings _global_x86DisassemblySettings;

		// Token: 0x0400136E RID: 4974
		protected readonly DisassemblySettings x86DisassemblySettings;

		// Token: 0x0400136F RID: 4975
		private readonly StringOutput x86Output;

		// Token: 0x04001370 RID: 4976
		private readonly Formatter formatter;

		// Token: 0x04001371 RID: 4977
		private readonly List<DisasmBooleanSetting> boolSettings;

		// Token: 0x02000BFA RID: 3066
		protected sealed class SymbolResolver : Iced.Intel.ISymbolResolver
		{
			// Token: 0x06004A8C RID: 19084 RVA: 0x0011036B File Offset: 0x0010E56B
			private SymbolResolver()
			{
			}

			// Token: 0x06004A8D RID: 19085 RVA: 0x00110373 File Offset: 0x0010E573
			public bool TryGetSymbol(in Instruction instruction, int operand, int instructionOperand, ulong address, int addressSize, out SymbolResult symbol)
			{
				if (address == 6531721910562905840UL)
				{
					symbol = new SymbolResult(6531721910562905840UL, new TextInfo("secret_data", FormatterTextKind.Data), SymbolFlags.None);
					return true;
				}
				symbol = default(SymbolResult);
				return false;
			}

			// Token: 0x06004A8F RID: 19087 RVA: 0x001103BB File Offset: 0x0010E5BB
			bool Iced.Intel.ISymbolResolver.TryGetSymbol(in Instruction instruction, int operand, int instructionOperand, ulong address, int addressSize, out SymbolResult symbol)
			{
				return this.TryGetSymbol(instruction, operand, instructionOperand, address, addressSize, out symbol);
			}

			// Token: 0x040022E5 RID: 8933
			public static readonly Iced.Intel.ISymbolResolver Instance = new DisassemblyCodeStyleAppSettingsPage.SymbolResolver();
		}
	}
}

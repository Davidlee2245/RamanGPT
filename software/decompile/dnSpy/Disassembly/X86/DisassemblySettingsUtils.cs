using System;
using dnSpy.Contracts.Disassembly;
using Iced.Intel;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x02000688 RID: 1672
	internal static class DisassemblySettingsUtils
	{
		// Token: 0x0600331F RID: 13087 RVA: 0x000CC4A3 File Offset: 0x000CA6A3
		private static Iced.Intel.NumberBase ToIcedNumberBase(dnSpy.Contracts.Disassembly.NumberBase numberBase)
		{
			switch (numberBase)
			{
			case dnSpy.Contracts.Disassembly.NumberBase.Hexadecimal:
				return Iced.Intel.NumberBase.Hexadecimal;
			case dnSpy.Contracts.Disassembly.NumberBase.Decimal:
				return Iced.Intel.NumberBase.Decimal;
			case dnSpy.Contracts.Disassembly.NumberBase.Octal:
				return Iced.Intel.NumberBase.Octal;
			case dnSpy.Contracts.Disassembly.NumberBase.Binary:
				return Iced.Intel.NumberBase.Binary;
			default:
				return Iced.Intel.NumberBase.Hexadecimal;
			}
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x000CC4C6 File Offset: 0x000CA6C6
		public static Iced.Intel.MemorySizeOptions ToMemorySizeOptions(dnSpy.Contracts.Disassembly.MemorySizeOptions memorySizeOptions)
		{
			switch (memorySizeOptions)
			{
			case dnSpy.Contracts.Disassembly.MemorySizeOptions.Default:
				return Iced.Intel.MemorySizeOptions.Default;
			case dnSpy.Contracts.Disassembly.MemorySizeOptions.Always:
				return Iced.Intel.MemorySizeOptions.Always;
			case dnSpy.Contracts.Disassembly.MemorySizeOptions.Minimum:
				return Iced.Intel.MemorySizeOptions.Minimum;
			case dnSpy.Contracts.Disassembly.MemorySizeOptions.Never:
				return Iced.Intel.MemorySizeOptions.Never;
			default:
				return Iced.Intel.MemorySizeOptions.Default;
			}
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x000CC4EC File Offset: 0x000CA6EC
		private static void CopyBase(FormatterOptions options, IX86DisassemblySettings settings)
		{
			options.OctalPrefix = settings.OctalPrefix;
			options.OctalSuffix = settings.OctalSuffix;
			options.OctalDigitGroupSize = settings.OctalDigitGroupSize;
			options.BinaryPrefix = settings.BinaryPrefix;
			options.BinarySuffix = settings.BinarySuffix;
			options.BinaryDigitGroupSize = settings.BinaryDigitGroupSize;
			options.DigitSeparator = settings.DigitSeparator;
			options.LeadingZeroes = settings.LeadingZeroes;
			options.UppercaseHex = settings.UppercaseHex;
			options.SmallHexNumbersInDecimal = settings.SmallHexNumbersInDecimal;
			options.AddLeadingZeroToHexNumbers = settings.AddLeadingZeroToHexNumbers;
			options.NumberBase = DisassemblySettingsUtils.ToIcedNumberBase(settings.NumberBase);
			options.BranchLeadingZeroes = settings.BranchLeadingZeroes;
			options.SignedImmediateOperands = settings.SignedImmediateOperands;
			options.SignedMemoryDisplacements = settings.SignedMemoryDisplacements;
			options.DisplacementLeadingZeroes = settings.DisplacementLeadingZeroes;
			options.MemorySizeOptions = DisassemblySettingsUtils.ToMemorySizeOptions(settings.MemorySizeOptions);
			options.RipRelativeAddresses = settings.RipRelativeAddresses;
			options.DecimalDigitGroupSize = settings.DecimalDigitGroupSize;
			options.ShowBranchSize = settings.ShowBranchSize;
			options.DecimalSuffix = settings.DecimalSuffix;
			options.HexDigitGroupSize = settings.HexDigitGroupSize;
			options.UppercasePrefixes = settings.UppercasePrefixes;
			options.UppercaseMnemonics = settings.UppercaseMnemonics;
			options.UppercaseRegisters = settings.UppercaseRegisters;
			options.UppercaseKeywords = settings.UppercaseKeywords;
			options.UppercaseDecorators = settings.UppercaseDecorators;
			options.UppercaseAll = settings.UppercaseAll;
			options.FirstOperandCharIndex = settings.FirstOperandCharIndex;
			options.TabSize = settings.TabSize;
			options.SpaceAfterOperandSeparator = settings.SpaceAfterOperandSeparator;
			options.SpaceAfterMemoryBracket = settings.SpaceAfterMemoryBracket;
			options.SpaceBetweenMemoryAddOperators = settings.SpaceBetweenMemoryAddOperators;
			options.SpaceBetweenMemoryMulOperators = settings.SpaceBetweenMemoryMulOperators;
			options.ScaleBeforeIndex = settings.ScaleBeforeIndex;
			options.AlwaysShowScale = settings.AlwaysShowScale;
			options.AlwaysShowSegmentRegister = settings.AlwaysShowSegmentRegister;
			options.ShowZeroDisplacements = settings.ShowZeroDisplacements;
			options.HexPrefix = settings.HexPrefix;
			options.HexSuffix = settings.HexSuffix;
			options.DecimalPrefix = settings.DecimalPrefix;
			options.UsePseudoOps = settings.UsePseudoOps;
			options.ShowSymbolAddress = settings.ShowSymbolAddress;
			options.GasNakedRegisters = settings.GasNakedRegisters;
			options.GasShowMnemonicSizeSuffix = settings.GasShowMnemonicSizeSuffix;
			options.GasSpaceAfterMemoryOperandComma = settings.GasSpaceAfterMemoryOperandComma;
			options.MasmAddDsPrefix32 = settings.MasmAddDsPrefix32;
			options.MasmDisplInBrackets = settings.MasmDisplInBrackets;
			options.MasmSymbolDisplInBrackets = settings.MasmSymbolDisplInBrackets;
			options.NasmShowSignExtendedImmediateSize = settings.NasmShowSignExtendedImmediateSize;
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x000CC75B File Offset: 0x000CA95B
		public static FormatterOptions ToIcedOptions(this IX86DisassemblySettings settings)
		{
			FormatterOptions formatterOptions = new FormatterOptions();
			DisassemblySettingsUtils.CopyBase(formatterOptions, settings);
			return formatterOptions;
		}
	}
}

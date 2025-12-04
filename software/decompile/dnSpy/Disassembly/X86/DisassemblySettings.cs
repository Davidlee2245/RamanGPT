using System;
using System.ComponentModel;
using dnSpy.Contracts.Disassembly;
using dnSpy.Contracts.Settings;

namespace dnSpy.Disassembly.X86
{
	// Token: 0x02000687 RID: 1671
	internal abstract class DisassemblySettings : IX86DisassemblySettings, INotifyPropertyChanged
	{
		// Token: 0x140000DD RID: 221
		// (add) Token: 0x060032B4 RID: 12980 RVA: 0x000CAE90 File Offset: 0x000C9090
		// (remove) Token: 0x060032B5 RID: 12981 RVA: 0x000CAEC8 File Offset: 0x000C90C8
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x060032B6 RID: 12982 RVA: 0x000CAEFD File Offset: 0x000C90FD
		protected void OnPropertyChanged(string propName)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged == null)
			{
				return;
			}
			propertyChanged(this, new PropertyChangedEventArgs(propName));
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x060032B7 RID: 12983 RVA: 0x000CAF16 File Offset: 0x000C9116
		// (set) Token: 0x060032B8 RID: 12984 RVA: 0x000CAF1E File Offset: 0x000C911E
		public bool UppercasePrefixes
		{
			get
			{
				return this.uppercasePrefixes;
			}
			set
			{
				if (value != this.uppercasePrefixes)
				{
					this.uppercasePrefixes = value;
					this.OnPropertyChanged("UppercasePrefixes");
				}
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x060032B9 RID: 12985 RVA: 0x000CAF3B File Offset: 0x000C913B
		// (set) Token: 0x060032BA RID: 12986 RVA: 0x000CAF43 File Offset: 0x000C9143
		public bool UppercaseMnemonics
		{
			get
			{
				return this.uppercaseMnemonics;
			}
			set
			{
				if (value != this.uppercaseMnemonics)
				{
					this.uppercaseMnemonics = value;
					this.OnPropertyChanged("UppercaseMnemonics");
				}
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x060032BB RID: 12987 RVA: 0x000CAF60 File Offset: 0x000C9160
		// (set) Token: 0x060032BC RID: 12988 RVA: 0x000CAF68 File Offset: 0x000C9168
		public bool UppercaseRegisters
		{
			get
			{
				return this.uppercaseRegisters;
			}
			set
			{
				if (value != this.uppercaseRegisters)
				{
					this.uppercaseRegisters = value;
					this.OnPropertyChanged("UppercaseRegisters");
				}
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x060032BD RID: 12989 RVA: 0x000CAF85 File Offset: 0x000C9185
		// (set) Token: 0x060032BE RID: 12990 RVA: 0x000CAF8D File Offset: 0x000C918D
		public bool UppercaseKeywords
		{
			get
			{
				return this.uppercaseKeywords;
			}
			set
			{
				if (value != this.uppercaseKeywords)
				{
					this.uppercaseKeywords = value;
					this.OnPropertyChanged("UppercaseKeywords");
				}
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x060032BF RID: 12991 RVA: 0x000CAFAA File Offset: 0x000C91AA
		// (set) Token: 0x060032C0 RID: 12992 RVA: 0x000CAFB2 File Offset: 0x000C91B2
		public bool UppercaseDecorators
		{
			get
			{
				return this.uppercaseDecorators;
			}
			set
			{
				if (value != this.uppercaseDecorators)
				{
					this.uppercaseDecorators = value;
					this.OnPropertyChanged("UppercaseDecorators");
				}
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x060032C1 RID: 12993 RVA: 0x000CAFCF File Offset: 0x000C91CF
		// (set) Token: 0x060032C2 RID: 12994 RVA: 0x000CAFD7 File Offset: 0x000C91D7
		public bool UppercaseAll
		{
			get
			{
				return this.uppercaseAll;
			}
			set
			{
				if (value != this.uppercaseAll)
				{
					this.uppercaseAll = value;
					this.OnPropertyChanged("UppercaseAll");
				}
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x060032C3 RID: 12995 RVA: 0x000CAFF4 File Offset: 0x000C91F4
		// (set) Token: 0x060032C4 RID: 12996 RVA: 0x000CAFFC File Offset: 0x000C91FC
		public int FirstOperandCharIndex
		{
			get
			{
				return this.firstOperandCharIndex;
			}
			set
			{
				if (value != this.firstOperandCharIndex)
				{
					this.firstOperandCharIndex = value;
					this.OnPropertyChanged("FirstOperandCharIndex");
				}
			}
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x060032C5 RID: 12997 RVA: 0x000CB019 File Offset: 0x000C9219
		// (set) Token: 0x060032C6 RID: 12998 RVA: 0x000CB021 File Offset: 0x000C9221
		public int TabSize
		{
			get
			{
				return this.tabSize;
			}
			set
			{
				if (value != this.tabSize)
				{
					this.tabSize = value;
					this.OnPropertyChanged("TabSize");
				}
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x060032C7 RID: 12999 RVA: 0x000CB03E File Offset: 0x000C923E
		// (set) Token: 0x060032C8 RID: 13000 RVA: 0x000CB046 File Offset: 0x000C9246
		public bool SpaceAfterOperandSeparator
		{
			get
			{
				return this.spaceAfterOperandSeparator;
			}
			set
			{
				if (value != this.spaceAfterOperandSeparator)
				{
					this.spaceAfterOperandSeparator = value;
					this.OnPropertyChanged("SpaceAfterOperandSeparator");
				}
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x060032C9 RID: 13001 RVA: 0x000CB063 File Offset: 0x000C9263
		// (set) Token: 0x060032CA RID: 13002 RVA: 0x000CB06B File Offset: 0x000C926B
		public bool SpaceAfterMemoryBracket
		{
			get
			{
				return this.spaceAfterMemoryBracket;
			}
			set
			{
				if (value != this.spaceAfterMemoryBracket)
				{
					this.spaceAfterMemoryBracket = value;
					this.OnPropertyChanged("SpaceAfterMemoryBracket");
				}
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x060032CB RID: 13003 RVA: 0x000CB088 File Offset: 0x000C9288
		// (set) Token: 0x060032CC RID: 13004 RVA: 0x000CB090 File Offset: 0x000C9290
		public bool SpaceBetweenMemoryAddOperators
		{
			get
			{
				return this.spaceBetweenMemoryAddOperators;
			}
			set
			{
				if (value != this.spaceBetweenMemoryAddOperators)
				{
					this.spaceBetweenMemoryAddOperators = value;
					this.OnPropertyChanged("SpaceBetweenMemoryAddOperators");
				}
			}
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x060032CD RID: 13005 RVA: 0x000CB0AD File Offset: 0x000C92AD
		// (set) Token: 0x060032CE RID: 13006 RVA: 0x000CB0B5 File Offset: 0x000C92B5
		public bool SpaceBetweenMemoryMulOperators
		{
			get
			{
				return this.spaceBetweenMemoryMulOperators;
			}
			set
			{
				if (value != this.spaceBetweenMemoryMulOperators)
				{
					this.spaceBetweenMemoryMulOperators = value;
					this.OnPropertyChanged("SpaceBetweenMemoryMulOperators");
				}
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x060032CF RID: 13007 RVA: 0x000CB0D2 File Offset: 0x000C92D2
		// (set) Token: 0x060032D0 RID: 13008 RVA: 0x000CB0DA File Offset: 0x000C92DA
		public bool ScaleBeforeIndex
		{
			get
			{
				return this.scaleBeforeIndex;
			}
			set
			{
				if (value != this.scaleBeforeIndex)
				{
					this.scaleBeforeIndex = value;
					this.OnPropertyChanged("ScaleBeforeIndex");
				}
			}
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x060032D1 RID: 13009 RVA: 0x000CB0F7 File Offset: 0x000C92F7
		// (set) Token: 0x060032D2 RID: 13010 RVA: 0x000CB0FF File Offset: 0x000C92FF
		public bool AlwaysShowScale
		{
			get
			{
				return this.alwaysShowScale;
			}
			set
			{
				if (value != this.alwaysShowScale)
				{
					this.alwaysShowScale = value;
					this.OnPropertyChanged("AlwaysShowScale");
				}
			}
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x060032D3 RID: 13011 RVA: 0x000CB11C File Offset: 0x000C931C
		// (set) Token: 0x060032D4 RID: 13012 RVA: 0x000CB124 File Offset: 0x000C9324
		public bool AlwaysShowSegmentRegister
		{
			get
			{
				return this.alwaysShowSegmentRegister;
			}
			set
			{
				if (value != this.alwaysShowSegmentRegister)
				{
					this.alwaysShowSegmentRegister = value;
					this.OnPropertyChanged("AlwaysShowSegmentRegister");
				}
			}
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x060032D5 RID: 13013 RVA: 0x000CB141 File Offset: 0x000C9341
		// (set) Token: 0x060032D6 RID: 13014 RVA: 0x000CB149 File Offset: 0x000C9349
		public bool ShowZeroDisplacements
		{
			get
			{
				return this.showZeroDisplacements;
			}
			set
			{
				if (value != this.showZeroDisplacements)
				{
					this.showZeroDisplacements = value;
					this.OnPropertyChanged("ShowZeroDisplacements");
				}
			}
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x060032D7 RID: 13015 RVA: 0x000CB166 File Offset: 0x000C9366
		// (set) Token: 0x060032D8 RID: 13016 RVA: 0x000CB16E File Offset: 0x000C936E
		public string HexPrefix
		{
			get
			{
				return this.hexPrefix;
			}
			set
			{
				if (value != this.hexPrefix)
				{
					this.hexPrefix = value;
					this.OnPropertyChanged("HexPrefix");
				}
			}
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x060032D9 RID: 13017 RVA: 0x000CB190 File Offset: 0x000C9390
		// (set) Token: 0x060032DA RID: 13018 RVA: 0x000CB198 File Offset: 0x000C9398
		public string HexSuffix
		{
			get
			{
				return this.hexSuffix;
			}
			set
			{
				if (value != this.hexSuffix)
				{
					this.hexSuffix = value;
					this.OnPropertyChanged("HexSuffix");
				}
			}
		}

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x060032DB RID: 13019 RVA: 0x000CB1BA File Offset: 0x000C93BA
		// (set) Token: 0x060032DC RID: 13020 RVA: 0x000CB1C2 File Offset: 0x000C93C2
		public int HexDigitGroupSize
		{
			get
			{
				return this.hexDigitGroupSize;
			}
			set
			{
				if (value != this.hexDigitGroupSize)
				{
					this.hexDigitGroupSize = value;
					this.OnPropertyChanged("HexDigitGroupSize");
				}
			}
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x060032DD RID: 13021 RVA: 0x000CB1DF File Offset: 0x000C93DF
		// (set) Token: 0x060032DE RID: 13022 RVA: 0x000CB1E7 File Offset: 0x000C93E7
		public string DecimalPrefix
		{
			get
			{
				return this.decimalPrefix;
			}
			set
			{
				if (value != this.decimalPrefix)
				{
					this.decimalPrefix = value;
					this.OnPropertyChanged("DecimalPrefix");
				}
			}
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x060032DF RID: 13023 RVA: 0x000CB209 File Offset: 0x000C9409
		// (set) Token: 0x060032E0 RID: 13024 RVA: 0x000CB211 File Offset: 0x000C9411
		public string DecimalSuffix
		{
			get
			{
				return this.decimalSuffix;
			}
			set
			{
				if (value != this.decimalSuffix)
				{
					this.decimalSuffix = value;
					this.OnPropertyChanged("DecimalSuffix");
				}
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x060032E1 RID: 13025 RVA: 0x000CB233 File Offset: 0x000C9433
		// (set) Token: 0x060032E2 RID: 13026 RVA: 0x000CB23B File Offset: 0x000C943B
		public int DecimalDigitGroupSize
		{
			get
			{
				return this.decimalDigitGroupSize;
			}
			set
			{
				if (value != this.decimalDigitGroupSize)
				{
					this.decimalDigitGroupSize = value;
					this.OnPropertyChanged("DecimalDigitGroupSize");
				}
			}
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x060032E3 RID: 13027 RVA: 0x000CB258 File Offset: 0x000C9458
		// (set) Token: 0x060032E4 RID: 13028 RVA: 0x000CB260 File Offset: 0x000C9460
		public string OctalPrefix
		{
			get
			{
				return this.octalPrefix;
			}
			set
			{
				if (value != this.octalPrefix)
				{
					this.octalPrefix = value;
					this.OnPropertyChanged("OctalPrefix");
				}
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x060032E5 RID: 13029 RVA: 0x000CB282 File Offset: 0x000C9482
		// (set) Token: 0x060032E6 RID: 13030 RVA: 0x000CB28A File Offset: 0x000C948A
		public string OctalSuffix
		{
			get
			{
				return this.octalSuffix;
			}
			set
			{
				if (value != this.octalSuffix)
				{
					this.octalSuffix = value;
					this.OnPropertyChanged("OctalSuffix");
				}
			}
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x060032E7 RID: 13031 RVA: 0x000CB2AC File Offset: 0x000C94AC
		// (set) Token: 0x060032E8 RID: 13032 RVA: 0x000CB2B4 File Offset: 0x000C94B4
		public int OctalDigitGroupSize
		{
			get
			{
				return this.octalDigitGroupSize;
			}
			set
			{
				if (value != this.octalDigitGroupSize)
				{
					this.octalDigitGroupSize = value;
					this.OnPropertyChanged("OctalDigitGroupSize");
				}
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x060032E9 RID: 13033 RVA: 0x000CB2D1 File Offset: 0x000C94D1
		// (set) Token: 0x060032EA RID: 13034 RVA: 0x000CB2D9 File Offset: 0x000C94D9
		public string BinaryPrefix
		{
			get
			{
				return this.binaryPrefix;
			}
			set
			{
				if (value != this.binaryPrefix)
				{
					this.binaryPrefix = value;
					this.OnPropertyChanged("BinaryPrefix");
				}
			}
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x060032EB RID: 13035 RVA: 0x000CB2FB File Offset: 0x000C94FB
		// (set) Token: 0x060032EC RID: 13036 RVA: 0x000CB303 File Offset: 0x000C9503
		public string BinarySuffix
		{
			get
			{
				return this.binarySuffix;
			}
			set
			{
				if (value != this.binarySuffix)
				{
					this.binarySuffix = value;
					this.OnPropertyChanged("BinarySuffix");
				}
			}
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x060032ED RID: 13037 RVA: 0x000CB325 File Offset: 0x000C9525
		// (set) Token: 0x060032EE RID: 13038 RVA: 0x000CB32D File Offset: 0x000C952D
		public int BinaryDigitGroupSize
		{
			get
			{
				return this.binaryDigitGroupSize;
			}
			set
			{
				if (value != this.binaryDigitGroupSize)
				{
					this.binaryDigitGroupSize = value;
					this.OnPropertyChanged("BinaryDigitGroupSize");
				}
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x060032EF RID: 13039 RVA: 0x000CB34A File Offset: 0x000C954A
		// (set) Token: 0x060032F0 RID: 13040 RVA: 0x000CB352 File Offset: 0x000C9552
		public string DigitSeparator
		{
			get
			{
				return this.digitSeparator;
			}
			set
			{
				if (value != this.digitSeparator)
				{
					this.digitSeparator = value;
					this.OnPropertyChanged("DigitSeparator");
				}
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x060032F1 RID: 13041 RVA: 0x000CB374 File Offset: 0x000C9574
		// (set) Token: 0x060032F2 RID: 13042 RVA: 0x000CB37C File Offset: 0x000C957C
		public bool LeadingZeroes
		{
			get
			{
				return this.leadingZeroes;
			}
			set
			{
				if (value != this.leadingZeroes)
				{
					this.leadingZeroes = value;
					this.OnPropertyChanged("LeadingZeroes");
				}
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x060032F3 RID: 13043 RVA: 0x000CB399 File Offset: 0x000C9599
		// (set) Token: 0x060032F4 RID: 13044 RVA: 0x000CB3A1 File Offset: 0x000C95A1
		public bool UppercaseHex
		{
			get
			{
				return this.uppercaseHex;
			}
			set
			{
				if (value != this.uppercaseHex)
				{
					this.uppercaseHex = value;
					this.OnPropertyChanged("UppercaseHex");
				}
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x060032F5 RID: 13045 RVA: 0x000CB3BE File Offset: 0x000C95BE
		// (set) Token: 0x060032F6 RID: 13046 RVA: 0x000CB3C6 File Offset: 0x000C95C6
		public bool SmallHexNumbersInDecimal
		{
			get
			{
				return this.smallHexNumbersInDecimal;
			}
			set
			{
				if (value != this.smallHexNumbersInDecimal)
				{
					this.smallHexNumbersInDecimal = value;
					this.OnPropertyChanged("SmallHexNumbersInDecimal");
				}
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x060032F7 RID: 13047 RVA: 0x000CB3E3 File Offset: 0x000C95E3
		// (set) Token: 0x060032F8 RID: 13048 RVA: 0x000CB3EB File Offset: 0x000C95EB
		public bool AddLeadingZeroToHexNumbers
		{
			get
			{
				return this.addLeadingZeroToHexNumbers;
			}
			set
			{
				if (value != this.addLeadingZeroToHexNumbers)
				{
					this.addLeadingZeroToHexNumbers = value;
					this.OnPropertyChanged("AddLeadingZeroToHexNumbers");
				}
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x060032F9 RID: 13049 RVA: 0x000CB408 File Offset: 0x000C9608
		// (set) Token: 0x060032FA RID: 13050 RVA: 0x000CB410 File Offset: 0x000C9610
		public NumberBase NumberBase
		{
			get
			{
				return this.numberBase;
			}
			set
			{
				NumberBase newValue = value;
				if (newValue > NumberBase.Binary)
				{
					newValue = NumberBase.Hexadecimal;
				}
				if (newValue != this.numberBase)
				{
					this.numberBase = newValue;
					this.OnPropertyChanged("NumberBase");
				}
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x060032FB RID: 13051 RVA: 0x000CB440 File Offset: 0x000C9640
		// (set) Token: 0x060032FC RID: 13052 RVA: 0x000CB448 File Offset: 0x000C9648
		public bool BranchLeadingZeroes
		{
			get
			{
				return this.branchLeadingZeroes;
			}
			set
			{
				if (value != this.branchLeadingZeroes)
				{
					this.branchLeadingZeroes = value;
					this.OnPropertyChanged("BranchLeadingZeroes");
				}
			}
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x060032FD RID: 13053 RVA: 0x000CB465 File Offset: 0x000C9665
		// (set) Token: 0x060032FE RID: 13054 RVA: 0x000CB46D File Offset: 0x000C966D
		public bool SignedImmediateOperands
		{
			get
			{
				return this.signedImmediateOperands;
			}
			set
			{
				if (value != this.signedImmediateOperands)
				{
					this.signedImmediateOperands = value;
					this.OnPropertyChanged("SignedImmediateOperands");
				}
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x060032FF RID: 13055 RVA: 0x000CB48A File Offset: 0x000C968A
		// (set) Token: 0x06003300 RID: 13056 RVA: 0x000CB492 File Offset: 0x000C9692
		public bool SignedMemoryDisplacements
		{
			get
			{
				return this.signedMemoryDisplacements;
			}
			set
			{
				if (value != this.signedMemoryDisplacements)
				{
					this.signedMemoryDisplacements = value;
					this.OnPropertyChanged("SignedMemoryDisplacements");
				}
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06003301 RID: 13057 RVA: 0x000CB4AF File Offset: 0x000C96AF
		// (set) Token: 0x06003302 RID: 13058 RVA: 0x000CB4B7 File Offset: 0x000C96B7
		public bool DisplacementLeadingZeroes
		{
			get
			{
				return this.displacementLeadingZeroes;
			}
			set
			{
				if (value != this.displacementLeadingZeroes)
				{
					this.displacementLeadingZeroes = value;
					this.OnPropertyChanged("DisplacementLeadingZeroes");
				}
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06003303 RID: 13059 RVA: 0x000CB4D4 File Offset: 0x000C96D4
		// (set) Token: 0x06003304 RID: 13060 RVA: 0x000CB4DC File Offset: 0x000C96DC
		public MemorySizeOptions MemorySizeOptions
		{
			get
			{
				return this.memorySizeOptions;
			}
			set
			{
				if (value != this.memorySizeOptions)
				{
					this.memorySizeOptions = value;
					this.OnPropertyChanged("MemorySizeOptions");
				}
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06003305 RID: 13061 RVA: 0x000CB4F9 File Offset: 0x000C96F9
		// (set) Token: 0x06003306 RID: 13062 RVA: 0x000CB501 File Offset: 0x000C9701
		public bool RipRelativeAddresses
		{
			get
			{
				return this.ripRelativeAddresses;
			}
			set
			{
				if (value != this.ripRelativeAddresses)
				{
					this.ripRelativeAddresses = value;
					this.OnPropertyChanged("RipRelativeAddresses");
				}
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06003307 RID: 13063 RVA: 0x000CB51E File Offset: 0x000C971E
		// (set) Token: 0x06003308 RID: 13064 RVA: 0x000CB526 File Offset: 0x000C9726
		public bool ShowBranchSize
		{
			get
			{
				return this.showBranchSize;
			}
			set
			{
				if (value != this.showBranchSize)
				{
					this.showBranchSize = value;
					this.OnPropertyChanged("ShowBranchSize");
				}
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06003309 RID: 13065 RVA: 0x000CB543 File Offset: 0x000C9743
		// (set) Token: 0x0600330A RID: 13066 RVA: 0x000CB54B File Offset: 0x000C974B
		public bool UsePseudoOps
		{
			get
			{
				return this.usePseudoOps;
			}
			set
			{
				if (value != this.usePseudoOps)
				{
					this.usePseudoOps = value;
					this.OnPropertyChanged("UsePseudoOps");
				}
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x0600330B RID: 13067 RVA: 0x000CB568 File Offset: 0x000C9768
		// (set) Token: 0x0600330C RID: 13068 RVA: 0x000CB570 File Offset: 0x000C9770
		public bool ShowSymbolAddress
		{
			get
			{
				return this.showSymbolAddress;
			}
			set
			{
				if (value != this.showSymbolAddress)
				{
					this.showSymbolAddress = value;
					this.OnPropertyChanged("ShowSymbolAddress");
				}
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x0600330D RID: 13069 RVA: 0x000CB58D File Offset: 0x000C978D
		// (set) Token: 0x0600330E RID: 13070 RVA: 0x000CB595 File Offset: 0x000C9795
		public bool GasNakedRegisters
		{
			get
			{
				return this.gasNakedRegisters;
			}
			set
			{
				if (value != this.gasNakedRegisters)
				{
					this.gasNakedRegisters = value;
					this.OnPropertyChanged("GasNakedRegisters");
				}
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x0600330F RID: 13071 RVA: 0x000CB5B2 File Offset: 0x000C97B2
		// (set) Token: 0x06003310 RID: 13072 RVA: 0x000CB5BA File Offset: 0x000C97BA
		public bool GasShowMnemonicSizeSuffix
		{
			get
			{
				return this.gasShowMnemonicSizeSuffix;
			}
			set
			{
				if (value != this.gasShowMnemonicSizeSuffix)
				{
					this.gasShowMnemonicSizeSuffix = value;
					this.OnPropertyChanged("GasShowMnemonicSizeSuffix");
				}
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06003311 RID: 13073 RVA: 0x000CB5D7 File Offset: 0x000C97D7
		// (set) Token: 0x06003312 RID: 13074 RVA: 0x000CB5DF File Offset: 0x000C97DF
		public bool GasSpaceAfterMemoryOperandComma
		{
			get
			{
				return this.gasSpaceAfterMemoryOperandComma;
			}
			set
			{
				if (value != this.gasSpaceAfterMemoryOperandComma)
				{
					this.gasSpaceAfterMemoryOperandComma = value;
					this.OnPropertyChanged("GasSpaceAfterMemoryOperandComma");
				}
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06003313 RID: 13075 RVA: 0x000CB5FC File Offset: 0x000C97FC
		// (set) Token: 0x06003314 RID: 13076 RVA: 0x000CB604 File Offset: 0x000C9804
		public bool MasmAddDsPrefix32
		{
			get
			{
				return this.masmAddDsPrefix32;
			}
			set
			{
				if (value != this.masmAddDsPrefix32)
				{
					this.masmAddDsPrefix32 = value;
					this.OnPropertyChanged("MasmAddDsPrefix32");
				}
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06003315 RID: 13077 RVA: 0x000CB621 File Offset: 0x000C9821
		// (set) Token: 0x06003316 RID: 13078 RVA: 0x000CB629 File Offset: 0x000C9829
		public bool MasmSymbolDisplInBrackets
		{
			get
			{
				return this.masmSymbolDisplInBrackets;
			}
			set
			{
				if (value != this.masmSymbolDisplInBrackets)
				{
					this.masmSymbolDisplInBrackets = value;
					this.OnPropertyChanged("MasmSymbolDisplInBrackets");
				}
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06003317 RID: 13079 RVA: 0x000CB646 File Offset: 0x000C9846
		// (set) Token: 0x06003318 RID: 13080 RVA: 0x000CB64E File Offset: 0x000C984E
		public bool MasmDisplInBrackets
		{
			get
			{
				return this.masmDisplInBrackets;
			}
			set
			{
				if (value != this.masmDisplInBrackets)
				{
					this.masmDisplInBrackets = value;
					this.OnPropertyChanged("MasmDisplInBrackets");
				}
			}
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06003319 RID: 13081 RVA: 0x000CB66B File Offset: 0x000C986B
		// (set) Token: 0x0600331A RID: 13082 RVA: 0x000CB673 File Offset: 0x000C9873
		public bool NasmShowSignExtendedImmediateSize
		{
			get
			{
				return this.nasmShowSignExtendedImmediateSize;
			}
			set
			{
				if (value != this.nasmShowSignExtendedImmediateSize)
				{
					this.nasmShowSignExtendedImmediateSize = value;
					this.OnPropertyChanged("NasmShowSignExtendedImmediateSize");
				}
			}
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x000CB690 File Offset: 0x000C9890
		protected void ReadSettings(ISettingsSection sect)
		{
			this.UppercasePrefixes = (sect.Attribute<bool?>("UppercasePrefixes") ?? this.UppercasePrefixes);
			this.UppercaseMnemonics = (sect.Attribute<bool?>("UppercaseMnemonics") ?? this.UppercaseMnemonics);
			this.UppercaseRegisters = (sect.Attribute<bool?>("UppercaseRegisters") ?? this.UppercaseRegisters);
			this.UppercaseKeywords = (sect.Attribute<bool?>("UppercaseKeywords") ?? this.UppercaseKeywords);
			this.UppercaseDecorators = (sect.Attribute<bool?>("UppercaseDecorators") ?? this.UppercaseDecorators);
			this.UppercaseAll = (sect.Attribute<bool?>("UppercaseAll") ?? this.UppercaseAll);
			this.FirstOperandCharIndex = (sect.Attribute<int?>("FirstOperandCharIndex") ?? this.FirstOperandCharIndex);
			this.TabSize = (sect.Attribute<int?>("TabSize") ?? this.TabSize);
			this.SpaceAfterOperandSeparator = (sect.Attribute<bool?>("SpaceAfterOperandSeparator") ?? this.SpaceAfterOperandSeparator);
			this.SpaceAfterMemoryBracket = (sect.Attribute<bool?>("SpaceAfterMemoryBracket") ?? this.SpaceAfterMemoryBracket);
			this.SpaceBetweenMemoryAddOperators = (sect.Attribute<bool?>("SpaceBetweenMemoryAddOperators") ?? this.SpaceBetweenMemoryAddOperators);
			this.SpaceBetweenMemoryMulOperators = (sect.Attribute<bool?>("SpaceBetweenMemoryMulOperators") ?? this.SpaceBetweenMemoryMulOperators);
			this.ScaleBeforeIndex = (sect.Attribute<bool?>("ScaleBeforeIndex") ?? this.ScaleBeforeIndex);
			this.AlwaysShowScale = (sect.Attribute<bool?>("AlwaysShowScale") ?? this.AlwaysShowScale);
			this.AlwaysShowSegmentRegister = (sect.Attribute<bool?>("AlwaysShowSegmentRegister") ?? this.AlwaysShowSegmentRegister);
			this.ShowZeroDisplacements = (sect.Attribute<bool?>("ShowZeroDisplacements") ?? this.ShowZeroDisplacements);
			this.HexPrefix = (sect.Attribute<string>("HexPrefix") ?? this.HexPrefix);
			this.HexSuffix = (sect.Attribute<string>("HexSuffix") ?? this.HexSuffix);
			this.HexDigitGroupSize = (sect.Attribute<int?>("HexDigitGroupSize") ?? this.HexDigitGroupSize);
			this.DecimalPrefix = (sect.Attribute<string>("DecimalPrefix") ?? this.DecimalPrefix);
			this.DecimalSuffix = (sect.Attribute<string>("DecimalSuffix") ?? this.DecimalSuffix);
			this.DecimalDigitGroupSize = (sect.Attribute<int?>("DecimalDigitGroupSize") ?? this.DecimalDigitGroupSize);
			this.OctalPrefix = (sect.Attribute<string>("OctalPrefix") ?? this.OctalPrefix);
			this.OctalSuffix = (sect.Attribute<string>("OctalSuffix") ?? this.OctalSuffix);
			this.OctalDigitGroupSize = (sect.Attribute<int?>("OctalDigitGroupSize") ?? this.OctalDigitGroupSize);
			this.BinaryPrefix = (sect.Attribute<string>("BinaryPrefix") ?? this.BinaryPrefix);
			this.BinarySuffix = (sect.Attribute<string>("BinarySuffix") ?? this.BinarySuffix);
			this.BinaryDigitGroupSize = (sect.Attribute<int?>("BinaryDigitGroupSize") ?? this.BinaryDigitGroupSize);
			this.DigitSeparator = (sect.Attribute<string>("DigitSeparator") ?? this.DigitSeparator);
			this.LeadingZeroes = (sect.Attribute<bool?>("LeadingZeroes") ?? this.LeadingZeroes);
			this.UppercaseHex = (sect.Attribute<bool?>("UppercaseHex") ?? this.UppercaseHex);
			this.SmallHexNumbersInDecimal = (sect.Attribute<bool?>("SmallHexNumbersInDecimal") ?? this.SmallHexNumbersInDecimal);
			this.AddLeadingZeroToHexNumbers = (sect.Attribute<bool?>("AddLeadingZeroToHexNumbers") ?? this.AddLeadingZeroToHexNumbers);
			this.NumberBase = (sect.Attribute<NumberBase?>("NumberBase") ?? this.NumberBase);
			this.BranchLeadingZeroes = (sect.Attribute<bool?>("BranchLeadingZeroes") ?? this.BranchLeadingZeroes);
			this.SignedImmediateOperands = (sect.Attribute<bool?>("SignedImmediateOperands") ?? this.SignedImmediateOperands);
			this.SignedMemoryDisplacements = (sect.Attribute<bool?>("SignedMemoryDisplacements") ?? this.SignedMemoryDisplacements);
			this.DisplacementLeadingZeroes = (sect.Attribute<bool?>("DisplacementLeadingZeroes") ?? this.DisplacementLeadingZeroes);
			this.MemorySizeOptions = (sect.Attribute<MemorySizeOptions?>("MemorySizeOptions") ?? this.MemorySizeOptions);
			this.RipRelativeAddresses = (sect.Attribute<bool?>("RipRelativeAddresses") ?? this.RipRelativeAddresses);
			this.ShowBranchSize = (sect.Attribute<bool?>("ShowBranchSize") ?? this.ShowBranchSize);
			this.UsePseudoOps = (sect.Attribute<bool?>("UsePseudoOps") ?? this.UsePseudoOps);
			this.ShowSymbolAddress = (sect.Attribute<bool?>("ShowSymbolAddress") ?? this.ShowSymbolAddress);
			this.GasNakedRegisters = (sect.Attribute<bool?>("GasNakedRegisters") ?? this.GasNakedRegisters);
			this.GasShowMnemonicSizeSuffix = (sect.Attribute<bool?>("GasShowMnemonicSizeSuffix") ?? this.GasShowMnemonicSizeSuffix);
			this.GasSpaceAfterMemoryOperandComma = (sect.Attribute<bool?>("GasSpaceAfterMemoryOperandComma") ?? this.GasSpaceAfterMemoryOperandComma);
			this.MasmAddDsPrefix32 = (sect.Attribute<bool?>("MasmAddDsPrefix32") ?? this.MasmAddDsPrefix32);
			this.MasmSymbolDisplInBrackets = (sect.Attribute<bool?>("MasmSymbolDisplInBrackets") ?? this.MasmSymbolDisplInBrackets);
			this.MasmDisplInBrackets = (sect.Attribute<bool?>("MasmDisplInBrackets") ?? this.MasmDisplInBrackets);
			this.NasmShowSignExtendedImmediateSize = (sect.Attribute<bool?>("NasmShowSignExtendedImmediateSize") ?? this.NasmShowSignExtendedImmediateSize);
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x000CBE4C File Offset: 0x000CA04C
		protected void WriteSettings(ISettingsSection sect)
		{
			sect.Attribute<bool>("UppercasePrefixes", this.UppercasePrefixes);
			sect.Attribute<bool>("UppercaseMnemonics", this.UppercaseMnemonics);
			sect.Attribute<bool>("UppercaseRegisters", this.UppercaseRegisters);
			sect.Attribute<bool>("UppercaseKeywords", this.UppercaseKeywords);
			sect.Attribute<bool>("UppercaseDecorators", this.UppercaseDecorators);
			sect.Attribute<bool>("UppercaseAll", this.UppercaseAll);
			sect.Attribute<int>("FirstOperandCharIndex", this.FirstOperandCharIndex);
			sect.Attribute<int>("TabSize", this.TabSize);
			sect.Attribute<bool>("SpaceAfterOperandSeparator", this.SpaceAfterOperandSeparator);
			sect.Attribute<bool>("SpaceAfterMemoryBracket", this.SpaceAfterMemoryBracket);
			sect.Attribute<bool>("SpaceBetweenMemoryAddOperators", this.SpaceBetweenMemoryAddOperators);
			sect.Attribute<bool>("SpaceBetweenMemoryMulOperators", this.SpaceBetweenMemoryMulOperators);
			sect.Attribute<bool>("ScaleBeforeIndex", this.ScaleBeforeIndex);
			sect.Attribute<bool>("AlwaysShowScale", this.AlwaysShowScale);
			sect.Attribute<bool>("AlwaysShowSegmentRegister", this.AlwaysShowSegmentRegister);
			sect.Attribute<bool>("ShowZeroDisplacements", this.ShowZeroDisplacements);
			sect.Attribute<string>("HexPrefix", this.HexPrefix);
			sect.Attribute<string>("HexSuffix", this.HexSuffix);
			sect.Attribute<int>("HexDigitGroupSize", this.HexDigitGroupSize);
			sect.Attribute<string>("DecimalPrefix", this.DecimalPrefix);
			sect.Attribute<string>("DecimalSuffix", this.DecimalSuffix);
			sect.Attribute<int>("DecimalDigitGroupSize", this.DecimalDigitGroupSize);
			sect.Attribute<string>("OctalPrefix", this.OctalPrefix);
			sect.Attribute<string>("OctalSuffix", this.OctalSuffix);
			sect.Attribute<int>("OctalDigitGroupSize", this.OctalDigitGroupSize);
			sect.Attribute<string>("BinaryPrefix", this.BinaryPrefix);
			sect.Attribute<string>("BinarySuffix", this.BinarySuffix);
			sect.Attribute<int>("BinaryDigitGroupSize", this.BinaryDigitGroupSize);
			sect.Attribute<string>("DigitSeparator", this.DigitSeparator);
			sect.Attribute<bool>("LeadingZeroes", this.LeadingZeroes);
			sect.Attribute<bool>("UppercaseHex", this.UppercaseHex);
			sect.Attribute<bool>("SmallHexNumbersInDecimal", this.SmallHexNumbersInDecimal);
			sect.Attribute<bool>("AddLeadingZeroToHexNumbers", this.AddLeadingZeroToHexNumbers);
			sect.Attribute<NumberBase>("NumberBase", this.NumberBase);
			sect.Attribute<bool>("BranchLeadingZeroes", this.BranchLeadingZeroes);
			sect.Attribute<bool>("SignedImmediateOperands", this.SignedImmediateOperands);
			sect.Attribute<bool>("SignedMemoryDisplacements", this.SignedMemoryDisplacements);
			sect.Attribute<bool>("DisplacementLeadingZeroes", this.DisplacementLeadingZeroes);
			sect.Attribute<MemorySizeOptions>("MemorySizeOptions", this.MemorySizeOptions);
			sect.Attribute<bool>("RipRelativeAddresses", this.RipRelativeAddresses);
			sect.Attribute<bool>("ShowBranchSize", this.ShowBranchSize);
			sect.Attribute<bool>("UsePseudoOps", this.UsePseudoOps);
			sect.Attribute<bool>("ShowSymbolAddress", this.ShowSymbolAddress);
			sect.Attribute<bool>("GasNakedRegisters", this.GasNakedRegisters);
			sect.Attribute<bool>("GasShowMnemonicSizeSuffix", this.GasShowMnemonicSizeSuffix);
			sect.Attribute<bool>("GasSpaceAfterMemoryOperandComma", this.GasSpaceAfterMemoryOperandComma);
			sect.Attribute<bool>("MasmAddDsPrefix32", this.MasmAddDsPrefix32);
			sect.Attribute<bool>("MasmSymbolDisplInBrackets", this.MasmSymbolDisplInBrackets);
			sect.Attribute<bool>("MasmDisplInBrackets", this.MasmDisplInBrackets);
			sect.Attribute<bool>("NasmShowSignExtendedImmediateSize", this.NasmShowSignExtendedImmediateSize);
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x000CC1AC File Offset: 0x000CA3AC
		protected DisassemblySettings CopyTo(DisassemblySettings other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			other.UppercasePrefixes = this.UppercasePrefixes;
			other.UppercaseMnemonics = this.UppercaseMnemonics;
			other.UppercaseRegisters = this.UppercaseRegisters;
			other.UppercaseKeywords = this.UppercaseKeywords;
			other.UppercaseDecorators = this.UppercaseDecorators;
			other.UppercaseAll = this.UppercaseAll;
			other.FirstOperandCharIndex = this.FirstOperandCharIndex;
			other.TabSize = this.TabSize;
			other.SpaceAfterOperandSeparator = this.SpaceAfterOperandSeparator;
			other.SpaceAfterMemoryBracket = this.SpaceAfterMemoryBracket;
			other.SpaceBetweenMemoryAddOperators = this.SpaceBetweenMemoryAddOperators;
			other.SpaceBetweenMemoryMulOperators = this.SpaceBetweenMemoryMulOperators;
			other.ScaleBeforeIndex = this.ScaleBeforeIndex;
			other.AlwaysShowScale = this.AlwaysShowScale;
			other.AlwaysShowSegmentRegister = this.AlwaysShowSegmentRegister;
			other.ShowZeroDisplacements = this.ShowZeroDisplacements;
			other.HexPrefix = this.HexPrefix;
			other.HexSuffix = this.HexSuffix;
			other.HexDigitGroupSize = this.HexDigitGroupSize;
			other.DecimalPrefix = this.DecimalPrefix;
			other.DecimalSuffix = this.DecimalSuffix;
			other.DecimalDigitGroupSize = this.DecimalDigitGroupSize;
			other.OctalPrefix = this.OctalPrefix;
			other.OctalSuffix = this.OctalSuffix;
			other.OctalDigitGroupSize = this.OctalDigitGroupSize;
			other.BinaryPrefix = this.BinaryPrefix;
			other.BinarySuffix = this.BinarySuffix;
			other.BinaryDigitGroupSize = this.BinaryDigitGroupSize;
			other.DigitSeparator = this.DigitSeparator;
			other.LeadingZeroes = this.LeadingZeroes;
			other.UppercaseHex = this.UppercaseHex;
			other.SmallHexNumbersInDecimal = this.SmallHexNumbersInDecimal;
			other.AddLeadingZeroToHexNumbers = this.AddLeadingZeroToHexNumbers;
			other.NumberBase = this.NumberBase;
			other.BranchLeadingZeroes = this.BranchLeadingZeroes;
			other.SignedImmediateOperands = this.SignedImmediateOperands;
			other.SignedMemoryDisplacements = this.SignedMemoryDisplacements;
			other.DisplacementLeadingZeroes = this.DisplacementLeadingZeroes;
			other.MemorySizeOptions = this.MemorySizeOptions;
			other.RipRelativeAddresses = this.RipRelativeAddresses;
			other.ShowBranchSize = this.ShowBranchSize;
			other.UsePseudoOps = this.UsePseudoOps;
			other.ShowSymbolAddress = this.ShowSymbolAddress;
			other.GasNakedRegisters = this.GasNakedRegisters;
			other.GasShowMnemonicSizeSuffix = this.GasShowMnemonicSizeSuffix;
			other.GasSpaceAfterMemoryOperandComma = this.GasSpaceAfterMemoryOperandComma;
			other.MasmAddDsPrefix32 = this.MasmAddDsPrefix32;
			other.MasmSymbolDisplInBrackets = this.MasmSymbolDisplInBrackets;
			other.MasmDisplInBrackets = this.MasmDisplInBrackets;
			other.NasmShowSignExtendedImmediateSize = this.NasmShowSignExtendedImmediateSize;
			return other;
		}

		// Token: 0x04001391 RID: 5009
		private bool uppercasePrefixes;

		// Token: 0x04001392 RID: 5010
		private bool uppercaseMnemonics;

		// Token: 0x04001393 RID: 5011
		private bool uppercaseRegisters;

		// Token: 0x04001394 RID: 5012
		private bool uppercaseKeywords;

		// Token: 0x04001395 RID: 5013
		private bool uppercaseDecorators;

		// Token: 0x04001396 RID: 5014
		private bool uppercaseAll;

		// Token: 0x04001397 RID: 5015
		private int firstOperandCharIndex = 8;

		// Token: 0x04001398 RID: 5016
		private int tabSize;

		// Token: 0x04001399 RID: 5017
		private bool spaceAfterOperandSeparator;

		// Token: 0x0400139A RID: 5018
		private bool spaceAfterMemoryBracket;

		// Token: 0x0400139B RID: 5019
		private bool spaceBetweenMemoryAddOperators;

		// Token: 0x0400139C RID: 5020
		private bool spaceBetweenMemoryMulOperators;

		// Token: 0x0400139D RID: 5021
		private bool scaleBeforeIndex;

		// Token: 0x0400139E RID: 5022
		private bool alwaysShowScale;

		// Token: 0x0400139F RID: 5023
		private bool alwaysShowSegmentRegister;

		// Token: 0x040013A0 RID: 5024
		private bool showZeroDisplacements;

		// Token: 0x040013A1 RID: 5025
		private string hexPrefix;

		// Token: 0x040013A2 RID: 5026
		private string hexSuffix;

		// Token: 0x040013A3 RID: 5027
		private int hexDigitGroupSize = 4;

		// Token: 0x040013A4 RID: 5028
		private string decimalPrefix;

		// Token: 0x040013A5 RID: 5029
		private string decimalSuffix;

		// Token: 0x040013A6 RID: 5030
		private int decimalDigitGroupSize = 3;

		// Token: 0x040013A7 RID: 5031
		private string octalPrefix;

		// Token: 0x040013A8 RID: 5032
		private string octalSuffix;

		// Token: 0x040013A9 RID: 5033
		private int octalDigitGroupSize = 4;

		// Token: 0x040013AA RID: 5034
		private string binaryPrefix;

		// Token: 0x040013AB RID: 5035
		private string binarySuffix;

		// Token: 0x040013AC RID: 5036
		private int binaryDigitGroupSize = 4;

		// Token: 0x040013AD RID: 5037
		private string digitSeparator;

		// Token: 0x040013AE RID: 5038
		private bool leadingZeroes;

		// Token: 0x040013AF RID: 5039
		private bool uppercaseHex = true;

		// Token: 0x040013B0 RID: 5040
		private bool smallHexNumbersInDecimal = true;

		// Token: 0x040013B1 RID: 5041
		private bool addLeadingZeroToHexNumbers = true;

		// Token: 0x040013B2 RID: 5042
		private NumberBase numberBase;

		// Token: 0x040013B3 RID: 5043
		private bool branchLeadingZeroes;

		// Token: 0x040013B4 RID: 5044
		private bool signedImmediateOperands;

		// Token: 0x040013B5 RID: 5045
		private bool signedMemoryDisplacements = true;

		// Token: 0x040013B6 RID: 5046
		private bool displacementLeadingZeroes;

		// Token: 0x040013B7 RID: 5047
		private MemorySizeOptions memorySizeOptions = MemorySizeOptions.Minimum;

		// Token: 0x040013B8 RID: 5048
		private bool ripRelativeAddresses;

		// Token: 0x040013B9 RID: 5049
		private bool showBranchSize = true;

		// Token: 0x040013BA RID: 5050
		private bool usePseudoOps = true;

		// Token: 0x040013BB RID: 5051
		private bool showSymbolAddress = true;

		// Token: 0x040013BC RID: 5052
		private bool gasNakedRegisters;

		// Token: 0x040013BD RID: 5053
		private bool gasShowMnemonicSizeSuffix;

		// Token: 0x040013BE RID: 5054
		private bool gasSpaceAfterMemoryOperandComma;

		// Token: 0x040013BF RID: 5055
		private bool masmAddDsPrefix32 = true;

		// Token: 0x040013C0 RID: 5056
		private bool masmSymbolDisplInBrackets = true;

		// Token: 0x040013C1 RID: 5057
		private bool masmDisplInBrackets = true;

		// Token: 0x040013C2 RID: 5058
		private bool nasmShowSignExtendedImmediateSize;
	}
}

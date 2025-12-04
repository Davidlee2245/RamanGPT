using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using dnSpy.Contracts.Disassembly;
using dnSpy.Contracts.Disassembly.Viewer;
using dnSpy.Contracts.Text;
using dnSpy.Disassembly.X86;
using dnSpy.Properties;
using Iced.Intel;

namespace dnSpy.Disassembly.Viewer.X86
{
	// Token: 0x0200069F RID: 1695
	internal static class DisassemblyContentGenerator
	{
		// Token: 0x06003390 RID: 13200 RVA: 0x000CD8D4 File Offset: 0x000CBAD4
		private static object GetColor(FormatterTextKind kind)
		{
			switch (kind)
			{
			case (FormatterTextKind)(-1):
				return BoxedTextColor.AsmLabel;
			case FormatterTextKind.Text:
				return BoxedTextColor.Text;
			case FormatterTextKind.Directive:
				return BoxedTextColor.AsmDirective;
			case FormatterTextKind.Prefix:
				return BoxedTextColor.AsmPrefix;
			case FormatterTextKind.Mnemonic:
				return BoxedTextColor.AsmMnemonic;
			case FormatterTextKind.Keyword:
				return BoxedTextColor.AsmKeyword;
			case FormatterTextKind.Operator:
				return BoxedTextColor.AsmOperator;
			case FormatterTextKind.Punctuation:
				return BoxedTextColor.AsmPunctuation;
			case FormatterTextKind.Number:
				return BoxedTextColor.AsmNumber;
			case FormatterTextKind.Register:
				return BoxedTextColor.AsmRegister;
			case FormatterTextKind.Decorator:
				return BoxedTextColor.Text;
			case FormatterTextKind.SelectorValue:
				return BoxedTextColor.AsmSelectorValue;
			case FormatterTextKind.LabelAddress:
				return BoxedTextColor.AsmLabelAddress;
			case FormatterTextKind.FunctionAddress:
				return BoxedTextColor.AsmFunctionAddress;
			case FormatterTextKind.Data:
				return BoxedTextColor.AsmData;
			case FormatterTextKind.Label:
				return BoxedTextColor.AsmLabel;
			case FormatterTextKind.Function:
				return BoxedTextColor.AsmFunction;
			default:
				return BoxedTextColor.Error;
			}
		}

		// Token: 0x06003391 RID: 13201 RVA: 0x000CD99C File Offset: 0x000CBB9C
		private static void WriteComment(DisassemblyContentOutput output, string commentPrefix, string text)
		{
			string[] lines = text.Replace("\r\n", "\n").Split(DisassemblyContentGenerator.newlineChar);
			for (int i = 0; i < lines.Length; i++)
			{
				string line = lines[i];
				if (i + 1 == lines.Length && line.Length == 0)
				{
					break;
				}
				if (line.Length == 0)
				{
					output.Write(commentPrefix, BoxedTextColor.AsmComment);
				}
				else
				{
					output.Write(commentPrefix + " " + line, BoxedTextColor.AsmComment);
				}
				output.Write(Environment.NewLine, BoxedTextColor.Text);
			}
		}

		// Token: 0x06003392 RID: 13202 RVA: 0x000CDA24 File Offset: 0x000CBC24
		private static string GetName(NativeVariableInfo[] variableInfo, in X86Variable varInfo)
		{
			foreach (NativeVariableInfo info in variableInfo)
			{
				if (info.IsLocal == varInfo.IsLocal && info.Index == varInfo.Index)
				{
					return info.Name;
				}
			}
			return null;
		}

		// Token: 0x06003393 RID: 13203 RVA: 0x000CDA70 File Offset: 0x000CBC70
		public static void Write(int bitness, DisassemblyContentOutput output, string header, NativeCodeOptimization optimization, Formatter formatter, string commentPrefix, InternalFormatterOptions formatterOptions, Block[] blocks, X86NativeCodeInfo codeInfo, NativeVariableInfo[] variableInfo, string methodName, string moduleName)
		{
			if (variableInfo == null)
			{
				variableInfo = Array.Empty<NativeVariableInfo>();
			}
			if (optimization == NativeCodeOptimization.Unoptimized)
			{
				DisassemblyContentGenerator.WriteComment(output, commentPrefix, "********************************************");
				DisassemblyContentGenerator.WriteComment(output, commentPrefix, dnSpy_Resources.Disassembly_MethodIsNotOptimized);
				DisassemblyContentGenerator.WriteComment(output, commentPrefix, "********************************************");
				output.Write(Environment.NewLine, BoxedTextColor.Text);
			}
			if (header != null)
			{
				DisassemblyContentGenerator.WriteComment(output, commentPrefix, header);
				output.Write(Environment.NewLine, BoxedTextColor.Text);
			}
			if (moduleName != null)
			{
				DisassemblyContentGenerator.WriteComment(output, commentPrefix, moduleName);
			}
			if (methodName != null)
			{
				DisassemblyContentGenerator.WriteComment(output, commentPrefix, methodName);
			}
			DisassemblyContentGenerator.WriteComment(output, commentPrefix, DisassemblyContentGenerator.GetCodeSizeString(blocks));
			output.Write(Environment.NewLine, BoxedTextColor.Text);
			bool uppercaseHex = (formatterOptions & InternalFormatterOptions.UppercaseHex) > InternalFormatterOptions.None;
			X86Variable[] variables = ((codeInfo != null) ? codeInfo.Variables : null) ?? Array.Empty<X86Variable>();
			if (variables.Length != 0)
			{
				StringBuilder sb = new StringBuilder();
				foreach (X86Variable varInfo in variables)
				{
					bool printedName = false;
					if (varInfo.Index >= 0)
					{
						printedName = true;
						sb.Append(varInfo.IsLocal ? "local" : "arg");
						sb.Append(" #");
						sb.Append(varInfo.Index);
						sb.Append(' ');
					}
					string name = varInfo.Name ?? DisassemblyContentGenerator.GetName(variableInfo, varInfo);
					if (name != null)
					{
						printedName = true;
						if (varInfo.Index >= 0)
						{
							sb.Append('(');
						}
						sb.Append(name);
						if (varInfo.Index >= 0)
						{
							sb.Append(')');
						}
						sb.Append(' ');
					}
					if (!printedName)
					{
						sb.Append("???");
						sb.Append(' ');
					}
					sb.Append(DisassemblyContentGenerator.FormatAddress(bitness, varInfo.LiveAddress, uppercaseHex));
					sb.Append('-');
					sb.Append(DisassemblyContentGenerator.FormatAddress(bitness, varInfo.LiveAddress + (ulong)varInfo.LiveLength, uppercaseHex));
					sb.Append(' ');
					switch (varInfo.LocationKind)
					{
					case X86VariableLocationKind.Other:
						sb.Append("???");
						break;
					case X86VariableLocationKind.Register:
						sb.Append(formatter.Format(varInfo.Register.ToIcedRegister()));
						break;
					case X86VariableLocationKind.Memory:
					{
						sb.Append('[');
						sb.Append(formatter.Format(varInfo.Register.ToIcedRegister()));
						int memOffs = varInfo.MemoryOffset;
						if (memOffs < 0)
						{
							sb.Append('-');
							memOffs = -memOffs;
						}
						else if (memOffs > 0)
						{
							sb.Append('+');
						}
						if (memOffs != 0)
						{
							sb.Append(formatter.Options.HexPrefix ?? string.Empty);
							sb.Append(memOffs.ToString(uppercaseHex ? "X2" : "x2"));
							sb.Append(formatter.Options.HexSuffix ?? string.Empty);
						}
						sb.Append(']');
						break;
					}
					}
					DisassemblyContentGenerator.WriteComment(output, commentPrefix, sb.ToString());
					sb.Clear();
				}
				output.Write(Environment.NewLine, BoxedTextColor.Text);
			}
			DisassemblyContentGenerator.AsmReferenceFactory refFactory = new DisassemblyContentGenerator.AsmReferenceFactory();
			DisassemblyContentGenerator.FormatterOutputImpl formatterOutput = new DisassemblyContentGenerator.FormatterOutputImpl(refFactory, output);
			for (int i = 0; i < blocks.Length; i++)
			{
				ref Block block = ref blocks[i];
				if (i > 0 && (formatterOptions & InternalFormatterOptions.EmptyLineBetweenBasicBlocks) != InternalFormatterOptions.None)
				{
					output.Write(Environment.NewLine, BoxedTextColor.Text);
				}
				if (!string2.IsNullOrEmpty(block.Comment))
				{
					DisassemblyContentGenerator.WriteComment(output, commentPrefix, block.Comment);
				}
				if ((formatterOptions & InternalFormatterOptions.AddLabels) != InternalFormatterOptions.None && !string2.IsNullOrEmpty(block.Label))
				{
					output.Write(block.Label, refFactory.Create(block.LabelKind, block.Label), (DisassemblyReferenceFlags)3, DisassemblyContentGenerator.GetColor(block.LabelKind));
					output.Write(":", BoxedTextColor.AsmPunctuation);
					output.Write(Environment.NewLine, BoxedTextColor.Text);
				}
				X86InstructionInfo[] instrs = block.Instructions;
				for (int j = 0; j < instrs.Length; j++)
				{
					ref Instruction instr = ref instrs[j].Instruction;
					if ((formatterOptions & InternalFormatterOptions.InstructionAddresses) != InternalFormatterOptions.None)
					{
						string address = DisassemblyContentGenerator.FormatAddress(bitness, instr.IP, uppercaseHex);
						output.Write(address, BoxedTextColor.AsmAddress);
						output.Write(" ", BoxedTextColor.Text);
					}
					else
					{
						output.Write((formatter.Options.TabSize > 0) ? "\t\t" : "        ", BoxedTextColor.Text);
					}
					if ((formatterOptions & InternalFormatterOptions.InstructionBytes) != InternalFormatterOptions.None)
					{
						ArraySegment<byte> code = instrs[j].Code;
						byte[] codeBytes = code.Array;
						for (int k = 0; k < code.Count; k++)
						{
							byte b = codeBytes[k + code.Offset];
							output.Write(b.ToString(uppercaseHex ? "X2" : "x2"), BoxedTextColor.AsmHexBytes);
						}
						int missingBytes = 10 - code.Count;
						for (int l = 0; l < missingBytes; l++)
						{
							output.Write("  ", BoxedTextColor.Text);
						}
						output.Write(" ", BoxedTextColor.Text);
					}
					formatter.Format(instr, formatterOutput);
					output.Write(Environment.NewLine, BoxedTextColor.Text);
				}
			}
		}

		// Token: 0x06003394 RID: 13204 RVA: 0x000CDFCC File Offset: 0x000CC1CC
		internal static string GetCodeSizeString(Block[] blocks)
		{
			ulong codeSize = DisassemblyContentGenerator.GetCodeSize(blocks);
			return string.Format("Size: {0} (0x{1:X})", codeSize, codeSize);
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x000CDFF8 File Offset: 0x000CC1F8
		private static ulong GetCodeSize(Block[] blocks)
		{
			ulong codeSize = 0UL;
			foreach (Block block in blocks)
			{
				X86InstructionInfo[] instrs = block.Instructions;
				if (instrs.Length != 0)
				{
					codeSize += instrs[instrs.Length - 1].Instruction.NextIP - block.Address;
				}
			}
			return codeSize;
		}

		// Token: 0x06003396 RID: 13206 RVA: 0x000CE054 File Offset: 0x000CC254
		private static string FormatAddress(int bitness, ulong address, bool uppercaseHex)
		{
			if (bitness == 16)
			{
				return address.ToString(uppercaseHex ? "X4" : "x4");
			}
			if (bitness != 32)
			{
				if (bitness != 64)
				{
				}
				return address.ToString(uppercaseHex ? "X16" : "x16");
			}
			return address.ToString(uppercaseHex ? "X8" : "x8");
		}

		// Token: 0x040013F7 RID: 5111
		private const int HEXBYTES_COLUMN_BYTE_LENGTH = 10;

		// Token: 0x040013F8 RID: 5112
		private static readonly char[] newlineChar = new char[]
		{
			'\n'
		};

		// Token: 0x040013F9 RID: 5113
		internal const string LINE = "********************************************";

		// Token: 0x02000BFE RID: 3070
		private sealed class AsmReferenceFactory
		{
			// Token: 0x06004A9F RID: 19103 RVA: 0x001104F4 File Offset: 0x0010E6F4
			public DisassemblyContentGenerator.AsmReference Create(FormatterTextKind kind, string value)
			{
				ValueTuple<FormatterTextKind, string> key = new ValueTuple<FormatterTextKind, string>(kind, value);
				DisassemblyContentGenerator.AsmReference asmRef;
				if (!this.refDict.TryGetValue(key, out asmRef))
				{
					asmRef = (this.refDict[key] = new DisassemblyContentGenerator.AsmReference(kind, value));
				}
				return asmRef;
			}

			// Token: 0x06004AA0 RID: 19104 RVA: 0x00110530 File Offset: 0x0010E730
			public MnemonicReference Create(in Instruction instruction, string mnemonic)
			{
				ValueTuple<Code, string, CpuidFeature[]> key = new ValueTuple<Code, string, CpuidFeature[]>(instruction.Code, mnemonic, instruction.CpuidFeatures);
				MnemonicReference mnemonicRef;
				if (!this.mnemonicDict.TryGetValue(key, out mnemonicRef))
				{
					mnemonicRef = (this.mnemonicDict[key] = new MnemonicReference(instruction.Code, mnemonic, instruction.CpuidFeatures));
				}
				return mnemonicRef;
			}

			// Token: 0x040022EF RID: 8943
			[TupleElementNames(new string[]
			{
				"kind",
				"value"
			})]
			private readonly Dictionary<ValueTuple<FormatterTextKind, string>, DisassemblyContentGenerator.AsmReference> refDict = new Dictionary<ValueTuple<FormatterTextKind, string>, DisassemblyContentGenerator.AsmReference>();

			// Token: 0x040022F0 RID: 8944
			[TupleElementNames(new string[]
			{
				"code",
				"mnemonic",
				"cpuidFeatures"
			})]
			private readonly Dictionary<ValueTuple<Code, string, CpuidFeature[]>, MnemonicReference> mnemonicDict = new Dictionary<ValueTuple<Code, string, CpuidFeature[]>, MnemonicReference>(new DisassemblyContentGenerator.AsmReferenceFactory.MnemonicComparer());

			// Token: 0x02000CA0 RID: 3232
			private sealed class MnemonicComparer : IEqualityComparer<ValueTuple<Code, string, CpuidFeature[]>>
			{
				// Token: 0x06004D8F RID: 19855 RVA: 0x0011668C File Offset: 0x0011488C
				public bool Equals([TupleElementNames(new string[]
				{
					"code",
					"mnemonic",
					"cpuidFeatures"
				})] [AllowNull] ValueTuple<Code, string, CpuidFeature[]> x, [TupleElementNames(new string[]
				{
					"code",
					"mnemonic",
					"cpuidFeatures"
				})] [AllowNull] ValueTuple<Code, string, CpuidFeature[]> y)
				{
					if (x.Item1 != y.Item1)
					{
						return false;
					}
					if (x.Item2 != y.Item2)
					{
						return false;
					}
					CpuidFeature[] xc = x.Item3;
					CpuidFeature[] yc = y.Item3;
					if (xc.Length != yc.Length)
					{
						return false;
					}
					for (int i = 0; i < xc.Length; i++)
					{
						if (xc[i] != yc[i])
						{
							return false;
						}
					}
					return true;
				}

				// Token: 0x06004D90 RID: 19856 RVA: 0x001166EF File Offset: 0x001148EF
				public int GetHashCode([TupleElementNames(new string[]
				{
					"code",
					"mnemonic",
					"cpuidFeatures"
				})] [DisallowNull] ValueTuple<Code, string, CpuidFeature[]> obj)
				{
					return (int)(obj.Item1 ^ (Code)StringComparer.Ordinal.GetHashCode(obj.Item2));
				}
			}
		}

		// Token: 0x02000BFF RID: 3071
		private sealed class AsmReference
		{
			// Token: 0x06004AA2 RID: 19106 RVA: 0x001105A5 File Offset: 0x0010E7A5
			public AsmReference(FormatterTextKind kind, string value)
			{
				this.kind = kind;
				this.value = value;
			}

			// Token: 0x06004AA3 RID: 19107 RVA: 0x001105BC File Offset: 0x0010E7BC
			public override bool Equals(object obj)
			{
				DisassemblyContentGenerator.AsmReference other = obj as DisassemblyContentGenerator.AsmReference;
				return other != null && this.kind == other.kind && StringComparer.Ordinal.Equals(this.value, other.value);
			}

			// Token: 0x06004AA4 RID: 19108 RVA: 0x001105F9 File Offset: 0x0010E7F9
			public override int GetHashCode()
			{
				return (int)(this.kind ^ (FormatterTextKind)StringComparer.Ordinal.GetHashCode(this.value ?? string.Empty));
			}

			// Token: 0x040022F1 RID: 8945
			private readonly FormatterTextKind kind;

			// Token: 0x040022F2 RID: 8946
			private readonly string value;
		}

		// Token: 0x02000C00 RID: 3072
		private sealed class FormatterOutputImpl : FormatterOutput
		{
			// Token: 0x06004AA5 RID: 19109 RVA: 0x0011061B File Offset: 0x0010E81B
			public FormatterOutputImpl(DisassemblyContentGenerator.AsmReferenceFactory refFactory, DisassemblyContentOutput output)
			{
				this.refFactory = refFactory;
				this.output = output;
			}

			// Token: 0x06004AA6 RID: 19110 RVA: 0x00110634 File Offset: 0x0010E834
			public override void Write(string text, FormatterTextKind kind)
			{
				object color = DisassemblyContentGenerator.GetColor(kind);
				switch (kind)
				{
				case (FormatterTextKind)(-1):
				case FormatterTextKind.Directive:
				case FormatterTextKind.Prefix:
				case FormatterTextKind.Mnemonic:
				case FormatterTextKind.Keyword:
				case FormatterTextKind.Register:
				case FormatterTextKind.Decorator:
				case FormatterTextKind.Data:
				case FormatterTextKind.Label:
				case FormatterTextKind.Function:
					this.output.Write(text, this.refFactory.Create(kind, text), DisassemblyReferenceFlags.Local, color);
					return;
				}
				this.output.Write(text, color);
			}

			// Token: 0x06004AA7 RID: 19111 RVA: 0x001106C0 File Offset: 0x0010E8C0
			public override void WriteNumber(in Instruction instruction, int operand, int instructionOperand, string text, ulong value, NumberKind numberKind, FormatterTextKind kind)
			{
				object color = DisassemblyContentGenerator.GetColor(kind);
				this.output.Write(text, DisassemblyContentGenerator.FormatterOutputImpl.GetValue(value, numberKind), (DisassemblyReferenceFlags)18, color);
			}

			// Token: 0x06004AA8 RID: 19112 RVA: 0x001106F0 File Offset: 0x0010E8F0
			private static object GetValue(ulong value, NumberKind numberKind)
			{
				switch (numberKind)
				{
				case NumberKind.Int8:
					return (sbyte)value;
				case NumberKind.UInt8:
					return (byte)value;
				case NumberKind.Int16:
					return (short)value;
				case NumberKind.UInt16:
					return (ushort)value;
				case NumberKind.Int32:
					return (int)value;
				case NumberKind.UInt32:
					return (uint)value;
				case NumberKind.Int64:
					return (long)value;
				case NumberKind.UInt64:
					return value;
				default:
					throw new ArgumentOutOfRangeException("numberKind", string.Format("Unknown number kind: {0}", numberKind));
				}
			}

			// Token: 0x06004AA9 RID: 19113 RVA: 0x00110780 File Offset: 0x0010E980
			public override void WriteMnemonic(in Instruction instruction, string text)
			{
				object color = DisassemblyContentGenerator.GetColor(FormatterTextKind.Mnemonic);
				this.output.Write(text, this.refFactory.Create(instruction, text), DisassemblyReferenceFlags.Local, color);
			}

			// Token: 0x040022F3 RID: 8947
			private readonly DisassemblyContentGenerator.AsmReferenceFactory refFactory;

			// Token: 0x040022F4 RID: 8948
			private readonly DisassemblyContentOutput output;
		}
	}
}

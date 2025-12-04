using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.DotNet;
using dnSpy.Contracts.Hex.Text;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003A7 RID: 935
	internal sealed class HexFieldFormatterImpl : HexFieldFormatter
	{
		// Token: 0x06001FC3 RID: 8131 RVA: 0x0007C6E8 File Offset: 0x0007A8E8
		public HexFieldFormatterImpl(HexTextWriter writer, HexFieldFormatterOptions options, NumberFormatter arrayIndexFormatter, NumberFormatter numberFormatter)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.writer = writer;
			this.options = options;
			this.arrayIndexFormatter = arrayIndexFormatter;
			this.numberFormatter = numberFormatter;
			this.numberFormatterShort = new NumberFormatter(numberFormatter.Options | HexNumberOptions.MinimumDigits);
			HexNumberOptions tokenOptions = numberFormatter.Options & (HexNumberOptions)2147483647;
			if ((tokenOptions & HexNumberOptions.NumberBaseMask) == HexNumberOptions.Decimal)
			{
				tokenOptions |= HexNumberOptions.None;
			}
			this.tokenFormatter = new NumberFormatter(tokenOptions);
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x0007C763 File Offset: 0x0007A963
		public override void Write(string text, string tag)
		{
			this.writer.Write(text, tag);
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x0007C772 File Offset: 0x0007A972
		public override void WriteEquals()
		{
			this.writer.WriteSpace();
			this.writer.Write("=", "Operator");
			this.writer.WriteSpace();
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x0007C79F File Offset: 0x0007A99F
		public override void WriteField(string name)
		{
			this.writer.Write(".", "Operator");
			this.Write(name, "Field");
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x0007C7C4 File Offset: 0x0007A9C4
		public override void WriteArrayField(uint index)
		{
			this.writer.Write("[", "Punctuation");
			this.writer.Write(this.arrayIndexFormatter.ToString(index), "Number");
			this.writer.Write("]", "Punctuation");
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x0007C818 File Offset: 0x0007AA18
		public override void WriteField(ComplexData structure, HexPosition position)
		{
			if (structure == null)
			{
				throw new ArgumentNullException("structure");
			}
			if (!structure.Span.Span.Contains(position))
			{
				throw new ArgumentOutOfRangeException("position");
			}
			structure.WriteName(this);
			ComplexData str = structure;
			do
			{
				BufferField field = str.GetFieldByPosition(position);
				if (field == null)
				{
					break;
				}
				field.WriteName(this);
				str = (field.Data as ComplexData);
			}
			while (str != null);
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x0007C884 File Offset: 0x0007AA84
		public override void WriteValue(ComplexData structure, HexPosition position)
		{
			if (structure == null)
			{
				throw new ArgumentNullException("structure");
			}
			if (!structure.Span.Span.Contains(position))
			{
				throw new ArgumentOutOfRangeException("position");
			}
			BufferField field = structure.GetSimpleField(position);
			if (field == null)
			{
				return;
			}
			SimpleData data = field.Data as SimpleData;
			if (data == null)
			{
				return;
			}
			try
			{
				data.WriteValue(this);
				return;
			}
			catch (ArithmeticException)
			{
			}
			catch (OutOfMemoryException)
			{
			}
			this.WriteUnknownValue();
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x0007C914 File Offset: 0x0007AB14
		public override void WriteToken(uint token)
		{
			this.writer.Write(this.tokenFormatter.ToString(token), "Number");
			this.writer.WriteSpace();
			this.writer.Write("(", "Punctuation");
			MDToken mdToken = new MDToken(token);
			this.writer.Write(mdToken.Table.ToString(), "Enum");
			this.writer.Write(",", "Punctuation");
			this.writer.WriteSpace();
			this.writer.Write(mdToken.Rid.ToString(), "Number");
			this.writer.Write(")", "Punctuation");
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x0007C9DE File Offset: 0x0007ABDE
		private void WriteShortNumber(ulong value)
		{
			this.writer.Write(this.numberFormatterShort.ToString(value), "Number");
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x0007C9FC File Offset: 0x0007ABFC
		private void WriteValue(string text, ulong value)
		{
			this.writer.Write(text, "Number");
			if ((this.options & HexFieldFormatterOptions.DontPrintDecimalValueInParens) == HexFieldFormatterOptions.None && (this.numberFormatter.Options & HexNumberOptions.NumberBaseMask) != HexNumberOptions.Decimal)
			{
				this.writer.WriteSpace();
				this.writer.Write("(", "Punctuation");
				this.writer.Write(value.ToString(), "Number");
				this.writer.Write(")", "Punctuation");
			}
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x0007CA80 File Offset: 0x0007AC80
		private void WriteValue(string text, long value)
		{
			this.writer.Write(text, "Number");
			if ((this.options & HexFieldFormatterOptions.DontPrintDecimalValueInParens) == HexFieldFormatterOptions.None && (this.numberFormatter.Options & HexNumberOptions.NumberBaseMask) != HexNumberOptions.Decimal)
			{
				this.writer.WriteSpace();
				this.writer.Write("(", "Punctuation");
				this.writer.Write(value.ToString(), "Number");
				this.writer.Write(")", "Punctuation");
			}
		}

		// Token: 0x06001FCE RID: 8142 RVA: 0x0007CB04 File Offset: 0x0007AD04
		public override void WriteBoolean(bool value)
		{
			this.writer.Write(value ? "true" : "false", "Keyword");
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x0007CB25 File Offset: 0x0007AD25
		public override void WriteChar(char value)
		{
			this.writer.Write(this.numberFormatter.ToString(value), "Char");
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x0007CB43 File Offset: 0x0007AD43
		public override void WriteByte(byte value)
		{
			this.WriteValue(this.numberFormatter.ToString(value), (ulong)value);
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x0007CB59 File Offset: 0x0007AD59
		public override void WriteUInt16(ushort value)
		{
			this.WriteValue(this.numberFormatter.ToString(value), (ulong)value);
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x0007CB6F File Offset: 0x0007AD6F
		public override void WriteUInt24(uint value)
		{
			this.WriteValue(this.numberFormatter.ToString24(value), (ulong)value);
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x0007CB85 File Offset: 0x0007AD85
		public override void WriteUInt32(uint value)
		{
			this.WriteValue(this.numberFormatter.ToString(value), (ulong)value);
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x0007CB9B File Offset: 0x0007AD9B
		public override void WriteUInt64(ulong value)
		{
			this.WriteValue(this.numberFormatter.ToString(value), value);
		}

		// Token: 0x06001FD5 RID: 8149 RVA: 0x0007CBB0 File Offset: 0x0007ADB0
		public override void WriteSByte(sbyte value)
		{
			this.WriteValue(this.numberFormatter.ToString(value), (long)value);
		}

		// Token: 0x06001FD6 RID: 8150 RVA: 0x0007CBC6 File Offset: 0x0007ADC6
		public override void WriteInt16(short value)
		{
			this.WriteValue(this.numberFormatter.ToString(value), (long)value);
		}

		// Token: 0x06001FD7 RID: 8151 RVA: 0x0007CBDC File Offset: 0x0007ADDC
		public override void WriteInt32(int value)
		{
			this.WriteValue(this.numberFormatter.ToString(value), (long)value);
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x0007CBF2 File Offset: 0x0007ADF2
		public override void WriteInt64(long value)
		{
			this.WriteValue(this.numberFormatter.ToString(value), value);
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x0007CC07 File Offset: 0x0007AE07
		public override void WriteSingle(float value)
		{
			this.writer.Write(this.numberFormatter.ToString(value), "Number");
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x0007CC25 File Offset: 0x0007AE25
		public override void WriteDouble(double value)
		{
			this.writer.Write(this.numberFormatter.ToString(value), "Number");
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x0007CC43 File Offset: 0x0007AE43
		public override void WriteString(string value)
		{
			this.writer.Write(this.numberFormatter.ToString(this.FilterStringLength(value)), "String");
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x0007CC67 File Offset: 0x0007AE67
		public override void WriteDecimal(decimal value)
		{
			this.writer.Write(this.numberFormatter.ToString(value), "Number");
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x0007CC88 File Offset: 0x0007AE88
		public override void WriteFlags(ulong value, ReadOnlyCollection<FlagInfo> infos)
		{
			ulong checkedBits = 0UL;
			int count = infos.Count;
			for (int i = 0; i < count; i++)
			{
				FlagInfo info = infos[i];
				if (!info.IsEnumName && (value & info.Mask) == info.Value && (info.Mask & checkedBits) == 0UL)
				{
					if (checkedBits != 0UL)
					{
						this.writer.WriteSpace();
						this.writer.Write("|", "Operator");
						this.writer.WriteSpace();
					}
					this.writer.Write(info.Name, "EnumField");
					if ((this.options & HexFieldFormatterOptions.DontPrintFlagValueInParens) == HexFieldFormatterOptions.None)
					{
						this.writer.WriteSpace();
						this.writer.Write("(", "Punctuation");
						this.WriteShortNumber(info.Value);
						this.writer.Write(")", "Punctuation");
					}
					checkedBits |= info.Mask;
				}
			}
			if ((value & ~(checkedBits != 0UL)) != 0UL || checkedBits == 0UL)
			{
				if (checkedBits != 0UL)
				{
					this.writer.WriteSpace();
					this.writer.Write("|", "Operator");
					this.writer.WriteSpace();
				}
				this.WriteShortNumber(value & ~checkedBits);
			}
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x0007CDC4 File Offset: 0x0007AFC4
		public override void WriteEnum(ulong value, ReadOnlyCollection<EnumFieldInfo> infos)
		{
			int count = infos.Count;
			for (int i = 0; i < count; i++)
			{
				EnumFieldInfo info = infos[i];
				if (info.Value == value)
				{
					this.writer.Write(info.Name, "EnumField");
					if ((this.options & HexFieldFormatterOptions.DontPrintEnumValueInParens) == HexFieldFormatterOptions.None)
					{
						this.writer.WriteSpace();
						this.writer.Write("(", "Punctuation");
						this.WriteShortNumber(info.Value);
						this.writer.Write(")", "Punctuation");
					}
					return;
				}
			}
			this.WriteShortNumber(value);
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x0007CE64 File Offset: 0x0007B064
		public override void WriteFilename(string filename)
		{
			if (filename == null)
			{
				throw new ArgumentNullException("filename");
			}
			filename = this.FilterStringLength(filename);
			string[] parts = filename.Split(HexFieldFormatterImpl.pathSeparators);
			int index = 0;
			for (int i = 0; i < parts.Length - 1; i++)
			{
				string part = parts[i];
				this.writer.Write(part, "PathName");
				index += part.Length + 1;
				this.writer.Write(filename.Substring(index - 1, 1), "PathSeparator");
			}
			string name = parts[parts.Length - 1];
			int dot = name.LastIndexOf('.');
			if (dot < 0)
			{
				this.writer.Write(name, "Filename");
				return;
			}
			this.writer.Write(name.Substring(0, dot), "Filename");
			this.writer.Write(name.Substring(dot, 1), "FileDot");
			this.writer.Write(name.Substring(dot + 1), "FileExtension");
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x0007CF58 File Offset: 0x0007B158
		private string FilterStringLength(string s)
		{
			if (s.Length <= 1024)
			{
				return s;
			}
			return s.Substring(0, 1024) + "[...]";
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x0007CF7F File Offset: 0x0007B17F
		public override void WriteUnknownValue()
		{
			this.writer.Write("???", "Error");
		}

		// Token: 0x04000BC4 RID: 3012
		private readonly HexTextWriter writer;

		// Token: 0x04000BC5 RID: 3013
		private readonly HexFieldFormatterOptions options;

		// Token: 0x04000BC6 RID: 3014
		private readonly NumberFormatter arrayIndexFormatter;

		// Token: 0x04000BC7 RID: 3015
		private readonly NumberFormatter numberFormatter;

		// Token: 0x04000BC8 RID: 3016
		private readonly NumberFormatter numberFormatterShort;

		// Token: 0x04000BC9 RID: 3017
		private readonly NumberFormatter tokenFormatter;

		// Token: 0x04000BCA RID: 3018
		private static readonly char[] pathSeparators = new char[]
		{
			'/',
			'\\'
		};
	}
}

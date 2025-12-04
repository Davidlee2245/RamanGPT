using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200031A RID: 794
	internal abstract class HexValueFormatter
	{
		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06001BE5 RID: 7141 RVA: 0x0006EA66 File Offset: 0x0006CC66
		public HexValuesDisplayFormat Format { get; }

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x0006EA6E File Offset: 0x0006CC6E
		public int ByteCount { get; }

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06001BE7 RID: 7143 RVA: 0x0006EA76 File Offset: 0x0006CC76
		public int FormattedLength { get; }

		// Token: 0x06001BE8 RID: 7144 RVA: 0x0006EA7E File Offset: 0x0006CC7E
		protected HexValueFormatter(int byteCount, int formattedLength, HexValuesDisplayFormat format)
		{
			this.Format = format;
			this.ByteCount = byteCount;
			this.FormattedLength = formattedLength;
			this.stringBuilder = new StringBuilder(this.FormattedLength);
		}

		// Token: 0x06001BE9 RID: 7145
		public abstract int FormatValue(StringBuilder dest, HexBytes hexBytes, long valueIndex, HexValueFormatterFlags flags);

		// Token: 0x06001BEA RID: 7146 RVA: 0x0006EAAC File Offset: 0x0006CCAC
		protected int WriteInvalid(StringBuilder dest)
		{
			dest.Append('?', this.FormattedLength);
			return 0;
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x0006EAC0 File Offset: 0x0006CCC0
		protected void WriteHexByte(StringBuilder dest, HexValueFormatterFlags flags, byte b)
		{
			bool lower = (flags & HexValueFormatterFlags.LowerCaseHex) > HexValueFormatterFlags.None;
			this.WriteHexNibble(dest, b >> 4 & 15, lower);
			this.WriteHexNibble(dest, (int)(b & 15), lower);
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x0006EAF0 File Offset: 0x0006CCF0
		protected void WriteHexUInt16(StringBuilder dest, HexValueFormatterFlags flags, ushort v)
		{
			bool lower = (flags & HexValueFormatterFlags.LowerCaseHex) > HexValueFormatterFlags.None;
			this.WriteHexNibble(dest, v >> 12 & 15, lower);
			this.WriteHexNibble(dest, v >> 8 & 15, lower);
			this.WriteHexNibble(dest, v >> 4 & 15, lower);
			this.WriteHexNibble(dest, (int)(v & 15), lower);
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x0006EB3C File Offset: 0x0006CD3C
		protected void WriteHexUInt32(StringBuilder dest, HexValueFormatterFlags flags, uint v)
		{
			bool lower = (flags & HexValueFormatterFlags.LowerCaseHex) > HexValueFormatterFlags.None;
			this.WriteHexNibble(dest, v >> 28 & 15U, lower);
			this.WriteHexNibble(dest, v >> 24 & 15U, lower);
			this.WriteHexNibble(dest, v >> 20 & 15U, lower);
			this.WriteHexNibble(dest, v >> 16 & 15U, lower);
			this.WriteHexNibble(dest, v >> 12 & 15U, lower);
			this.WriteHexNibble(dest, v >> 8 & 15U, lower);
			this.WriteHexNibble(dest, v >> 4 & 15U, lower);
			this.WriteHexNibble(dest, v & 15U, lower);
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x0006EBC3 File Offset: 0x0006CDC3
		protected void WriteHexUInt64(StringBuilder dest, HexValueFormatterFlags flags, ulong v)
		{
			this.WriteHexUInt32(dest, flags, (uint)(v >> 32));
			this.WriteHexUInt32(dest, flags, (uint)v);
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x0006EBDC File Offset: 0x0006CDDC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void WriteHexNibble(StringBuilder dest, int nibble, bool lower)
		{
			if (nibble < 10)
			{
				dest.Append((char)(48 + nibble));
				return;
			}
			dest.Append((char)((lower ? 97 : 65) + nibble - 10));
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x0006EC06 File Offset: 0x0006CE06
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private void WriteHexNibble(StringBuilder dest, uint nibble, bool lower)
		{
			if (nibble < 10U)
			{
				dest.Append((char)(48U + nibble));
				return;
			}
			dest.Append((char)((lower ? 97U : 65U) + nibble - 10U));
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x0006EC30 File Offset: 0x0006CE30
		protected int WriteFormattedValue(StringBuilder dest, string formattedValue)
		{
			if (formattedValue.Length > this.FormattedLength)
			{
				dest.Append(formattedValue, 0, this.FormattedLength - 1);
				dest.Append('?');
				return 0;
			}
			int spaces = this.FormattedLength - formattedValue.Length;
			if (spaces > 0)
			{
				dest.Append(' ', spaces);
			}
			dest.Append(formattedValue);
			return spaces;
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x0006EC8C File Offset: 0x0006CE8C
		protected int FormatHexUInt16(StringBuilder dest, HexValueFormatterFlags flags, ushort? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			this.WriteHexUInt16(dest, flags, v.Value);
			return 0;
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x0006ECAF File Offset: 0x0006CEAF
		protected int FormatHexUInt32(StringBuilder dest, HexValueFormatterFlags flags, uint? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			this.WriteHexUInt32(dest, flags, v.Value);
			return 0;
		}

		// Token: 0x06001BF4 RID: 7156 RVA: 0x0006ECD2 File Offset: 0x0006CED2
		protected int FormatHexUInt64(StringBuilder dest, HexValueFormatterFlags flags, ulong? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			this.WriteHexUInt64(dest, flags, v.Value);
			return 0;
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x0006ECF8 File Offset: 0x0006CEF8
		protected int FormatHexSByte(StringBuilder dest, HexValueFormatterFlags flags, sbyte? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			sbyte value = v.Value;
			int spaces;
			if (value < 0)
			{
				dest.Append('-');
				value = -value;
				spaces = 0;
			}
			else
			{
				dest.Append(' ');
				spaces = 1;
			}
			this.WriteHexByte(dest, flags, (byte)value);
			return spaces;
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x0006ED4C File Offset: 0x0006CF4C
		protected int FormatHexInt16(StringBuilder dest, HexValueFormatterFlags flags, short? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			short value = v.Value;
			int spaces;
			if (value < 0)
			{
				dest.Append('-');
				value = -value;
				spaces = 0;
			}
			else
			{
				dest.Append(' ');
				spaces = 1;
			}
			this.WriteHexUInt16(dest, flags, (ushort)value);
			return spaces;
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x0006EDA0 File Offset: 0x0006CFA0
		protected int FormatHexInt32(StringBuilder dest, HexValueFormatterFlags flags, int? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			int value = v.Value;
			int spaces;
			if (value < 0)
			{
				dest.Append('-');
				value = -value;
				spaces = 0;
			}
			else
			{
				dest.Append(' ');
				spaces = 1;
			}
			this.WriteHexUInt32(dest, flags, (uint)value);
			return spaces;
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x0006EDF0 File Offset: 0x0006CFF0
		protected int FormatHexInt64(StringBuilder dest, HexValueFormatterFlags flags, long? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			long value = v.Value;
			int spaces;
			if (value < 0L)
			{
				dest.Append('-');
				value = -value;
				spaces = 0;
			}
			else
			{
				dest.Append(' ');
				spaces = 1;
			}
			this.WriteHexUInt64(dest, flags, (ulong)value);
			return spaces;
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x0006EE40 File Offset: 0x0006D040
		protected int FormatDecimalUInt16(StringBuilder dest, HexValueFormatterFlags flags, ushort? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			return this.WriteFormattedValue(dest, v.Value.ToString(HexValueFormatter.culture));
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x0006EE7C File Offset: 0x0006D07C
		protected int FormatDecimalUInt32(StringBuilder dest, HexValueFormatterFlags flags, uint? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			return this.WriteFormattedValue(dest, v.Value.ToString(HexValueFormatter.culture));
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x0006EEB8 File Offset: 0x0006D0B8
		protected int FormatDecimalUInt64(StringBuilder dest, HexValueFormatterFlags flags, ulong? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			return this.WriteFormattedValue(dest, v.Value.ToString(HexValueFormatter.culture));
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x0006EEF4 File Offset: 0x0006D0F4
		protected int FormatDecimalSByte(StringBuilder dest, HexValueFormatterFlags flags, sbyte? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			return this.WriteFormattedValue(dest, v.Value.ToString(HexValueFormatter.culture));
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x0006EF30 File Offset: 0x0006D130
		protected int FormatDecimalInt16(StringBuilder dest, HexValueFormatterFlags flags, short? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			return this.WriteFormattedValue(dest, v.Value.ToString(HexValueFormatter.culture));
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x0006EF6C File Offset: 0x0006D16C
		protected int FormatDecimalInt32(StringBuilder dest, HexValueFormatterFlags flags, int? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			return this.WriteFormattedValue(dest, v.Value.ToString(HexValueFormatter.culture));
		}

		// Token: 0x06001BFF RID: 7167 RVA: 0x0006EFA8 File Offset: 0x0006D1A8
		protected int FormatDecimalInt64(StringBuilder dest, HexValueFormatterFlags flags, long? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			return this.WriteFormattedValue(dest, v.Value.ToString(HexValueFormatter.culture));
		}

		// Token: 0x06001C00 RID: 7168 RVA: 0x0006EFE4 File Offset: 0x0006D1E4
		protected int FormatSingle(StringBuilder dest, HexValueFormatterFlags flags, float? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			float value = v.Value;
			if (float.IsNaN(value))
			{
				return this.WriteFormattedValue(dest, "NaN");
			}
			if (float.IsPositiveInfinity(value))
			{
				return this.WriteFormattedValue(dest, "Inf");
			}
			if (float.IsNegativeInfinity(value))
			{
				return this.WriteFormattedValue(dest, "-Inf");
			}
			return this.WriteFormattedValue(dest, value.ToString("G7", HexValueFormatter.culture));
		}

		// Token: 0x06001C01 RID: 7169 RVA: 0x0006F064 File Offset: 0x0006D264
		protected int FormatDouble(StringBuilder dest, HexValueFormatterFlags flags, double? v)
		{
			if (v == null)
			{
				return this.WriteInvalid(dest);
			}
			double value = v.Value;
			if (double.IsNaN(value))
			{
				return this.WriteFormattedValue(dest, "NaN");
			}
			if (double.IsPositiveInfinity(value))
			{
				return this.WriteFormattedValue(dest, "Inf");
			}
			if (double.IsNegativeInfinity(value))
			{
				return this.WriteFormattedValue(dest, "-Inf");
			}
			return this.WriteFormattedValue(dest, value.ToString("G15", HexValueFormatter.culture));
		}

		// Token: 0x06001C02 RID: 7170 RVA: 0x0006F0E1 File Offset: 0x0006D2E1
		public virtual HexBufferSpan GetBufferSpan(HexBufferSpan bufferSpan, int cellPosition)
		{
			return bufferSpan;
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x0006F0E4 File Offset: 0x0006D2E4
		public PositionAndData? Edit(HexBufferPoint position, int cellPosition, char c)
		{
			if (position.IsDefault)
			{
				return null;
			}
			if (cellPosition >= this.FormattedLength)
			{
				return null;
			}
			return this.EditCore(position, cellPosition, c);
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06001C04 RID: 7172 RVA: 0x0006F120 File Offset: 0x0006D320
		public virtual bool CanEdit
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x0006F124 File Offset: 0x0006D324
		protected virtual PositionAndData? EditCore(HexBufferPoint position, int cellPosition, char c)
		{
			return null;
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x0006F13C File Offset: 0x0006D33C
		protected PositionAndData? EditUnsignedHexLittleEndian(HexBufferPoint position, int cellPosition, char c)
		{
			int v = HexValueFormatter.ConvertFromHexCharacter(c);
			if (v < 0)
			{
				return null;
			}
			int bytePos = (this.ByteCount - cellPosition / 2 - 1) % this.ByteCount;
			HexPosition dataPos = position.Position + bytePos;
			if (dataPos >= HexPosition.MaxEndPosition)
			{
				return null;
			}
			byte[] newData = new byte[]
			{
				position.Buffer.ReadByte(dataPos)
			};
			if ((cellPosition & 1) == 0)
			{
				newData[0] = (byte)((int)(newData[0] & 15) | v << 4);
			}
			else
			{
				newData[0] = (byte)((int)(newData[0] & 240) | v);
			}
			return new PositionAndData?(new PositionAndData(new HexBufferPoint(position.Buffer, dataPos), newData));
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x0006F1F4 File Offset: 0x0006D3F4
		protected PositionAndData? EditUnsignedHexBigEndian(HexBufferPoint position, int cellPosition, char c)
		{
			int v = HexValueFormatter.ConvertFromHexCharacter(c);
			if (v < 0)
			{
				return null;
			}
			HexPosition dataPos = position.Position + cellPosition / 2;
			if (dataPos >= HexPosition.MaxEndPosition)
			{
				return null;
			}
			byte[] newData = new byte[]
			{
				position.Buffer.ReadByte(dataPos)
			};
			if ((cellPosition & 1) == 0)
			{
				newData[0] = (byte)((int)(newData[0] & 15) | v << 4);
			}
			else
			{
				newData[0] = (byte)((int)(newData[0] & 240) | v);
			}
			return new PositionAndData?(new PositionAndData(new HexBufferPoint(position.Buffer, dataPos), newData));
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x0006F298 File Offset: 0x0006D498
		private static long ToSignedHex(StringBuilder sb, long minValue, long maxValue)
		{
			int i = 0;
			bool isNegative = sb[i] == '-';
			i++;
			ulong v = 0UL;
			while (i < sb.Length)
			{
				int hi = HexValueFormatter.ConvertFromHexCharacter(sb[i++]);
				int lo = HexValueFormatter.ConvertFromHexCharacter(sb[i++]);
				v = (v << 8 | (ulong)hi << 4 | (ulong)lo);
			}
			if (isNegative)
			{
				if (v > (ulong)(maxValue + 1L))
				{
					return minValue;
				}
				return (long)(-(long)v);
			}
			else
			{
				if (v > (ulong)maxValue)
				{
					return maxValue;
				}
				return (long)v;
			}
		}

		// Token: 0x06001C09 RID: 7177 RVA: 0x0006F30B File Offset: 0x0006D50B
		protected PositionAndData? EditSignedHexLittleEndian(HexBufferPoint position, int cellPosition, char c)
		{
			return this.EditSignedHex(position, cellPosition, c, false);
		}

		// Token: 0x06001C0A RID: 7178 RVA: 0x0006F317 File Offset: 0x0006D517
		protected PositionAndData? EditSignedHexBigEndian(HexBufferPoint position, int cellPosition, char c)
		{
			return this.EditSignedHex(position, cellPosition, c, true);
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x0006F324 File Offset: 0x0006D524
		protected PositionAndData? EditSignedHex(HexBufferPoint position, int cellPosition, char c, bool isBigEndian)
		{
			HexBytes hexBytes = position.Buffer.ReadHexBytes(position, (long)this.ByteCount);
			this.stringBuilder.Clear();
			this.FormatValue(this.stringBuilder, hexBytes, 0L, HexValueFormatterFlags.None);
			if (cellPosition >= this.stringBuilder.Length)
			{
				return null;
			}
			if (cellPosition == 0)
			{
				if (HexValueFormatter.ConvertToSign(c) == 0)
				{
					return null;
				}
			}
			else if (HexValueFormatter.ConvertFromHexCharacter(c) < 0)
			{
				return null;
			}
			this.stringBuilder[cellPosition] = c;
			int byteCount = this.ByteCount;
			long minValue;
			long maxValue;
			switch (byteCount)
			{
			case 1:
				minValue = -128L;
				maxValue = 127L;
				goto IL_F5;
			case 2:
				minValue = -32768L;
				maxValue = 32767L;
				goto IL_F5;
			case 3:
				break;
			case 4:
				minValue = -2147483648L;
				maxValue = 2147483647L;
				goto IL_F5;
			default:
				if (byteCount == 8)
				{
					minValue = long.MinValue;
					maxValue = long.MaxValue;
					goto IL_F5;
				}
				break;
			}
			throw new InvalidOperationException();
			IL_F5:
			long v = HexValueFormatter.ToSignedHex(this.stringBuilder, minValue, maxValue);
			byte[] bytes = new byte[this.ByteCount];
			byteCount = this.ByteCount;
			switch (byteCount)
			{
			case 1:
				bytes[0] = (byte)v;
				goto IL_257;
			case 2:
				if (isBigEndian)
				{
					bytes[0] = (byte)(v >> 8);
					bytes[1] = (byte)v;
					goto IL_257;
				}
				bytes[1] = (byte)(v >> 8);
				bytes[0] = (byte)v;
				goto IL_257;
			case 3:
				break;
			case 4:
				if (isBigEndian)
				{
					bytes[0] = (byte)(v >> 24);
					bytes[1] = (byte)(v >> 16);
					bytes[2] = (byte)(v >> 8);
					bytes[3] = (byte)v;
					goto IL_257;
				}
				bytes[3] = (byte)(v >> 24);
				bytes[2] = (byte)(v >> 16);
				bytes[1] = (byte)(v >> 8);
				bytes[0] = (byte)v;
				goto IL_257;
			default:
				if (byteCount == 8)
				{
					if (isBigEndian)
					{
						bytes[0] = (byte)(v >> 56);
						bytes[1] = (byte)(v >> 48);
						bytes[2] = (byte)(v >> 40);
						bytes[3] = (byte)(v >> 32);
						bytes[4] = (byte)(v >> 24);
						bytes[5] = (byte)(v >> 16);
						bytes[6] = (byte)(v >> 8);
						bytes[7] = (byte)v;
						goto IL_257;
					}
					bytes[7] = (byte)(v >> 56);
					bytes[6] = (byte)(v >> 48);
					bytes[5] = (byte)(v >> 40);
					bytes[4] = (byte)(v >> 32);
					bytes[3] = (byte)(v >> 24);
					bytes[2] = (byte)(v >> 16);
					bytes[1] = (byte)(v >> 8);
					bytes[0] = (byte)v;
					goto IL_257;
				}
				break;
			}
			throw new InvalidOperationException();
			IL_257:
			return new PositionAndData?(new PositionAndData(position, bytes));
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x0006F598 File Offset: 0x0006D798
		protected PositionAndData? EditBit(HexBufferPoint position, int cellPosition, char c)
		{
			int newBit = HexValueFormatter.ConvertFromBitCharacter(c);
			if (newBit < 0)
			{
				return null;
			}
			HexPosition dataPos = position.Position + cellPosition / 8;
			if (dataPos >= HexPosition.MaxEndPosition)
			{
				return null;
			}
			int bitNo = 8 - (cellPosition & 7) - 1 & 7;
			byte[] newData = new byte[]
			{
				position.Buffer.ReadByte(dataPos)
			};
			newData[0] = (byte)(((int)newData[0] & ~(1 << bitNo)) | newBit << bitNo);
			return new PositionAndData?(new PositionAndData(new HexBufferPoint(position.Buffer, dataPos), newData));
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x0006F637 File Offset: 0x0006D837
		private static int ConvertFromHexCharacter(char c)
		{
			if ('0' <= c && c <= '9')
			{
				return (int)(c - '0');
			}
			if ('A' <= c && c <= 'F')
			{
				return (int)(c - 'A' + '\n');
			}
			if ('a' <= c && c <= 'f')
			{
				return (int)(c - 'a' + '\n');
			}
			return -1;
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x0006F66D File Offset: 0x0006D86D
		private static int ConvertFromBitCharacter(char c)
		{
			if ('0' <= c && c <= '1')
			{
				return (int)(c - '0');
			}
			return -1;
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x0006F67F File Offset: 0x0006D87F
		private static int ConvertToSign(char c)
		{
			if (c == '+' || c == ' ')
			{
				return 1;
			}
			if (c == '-')
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x04000A6F RID: 2671
		protected static CultureInfo culture = CultureInfo.InvariantCulture;

		// Token: 0x04000A70 RID: 2672
		private const string stringNaN = "NaN";

		// Token: 0x04000A71 RID: 2673
		private const string stringPositiveInfinity = "Inf";

		// Token: 0x04000A72 RID: 2674
		private const string stringNegativeInfinity = "-Inf";

		// Token: 0x04000A73 RID: 2675
		protected const int MaxSingleFormattedLength = 13;

		// Token: 0x04000A74 RID: 2676
		protected const int MaxDoubleFormattedLength = 22;

		// Token: 0x04000A75 RID: 2677
		private const string SingleFormatString = "G7";

		// Token: 0x04000A76 RID: 2678
		private const string DoubleFormatString = "G15";

		// Token: 0x04000A7A RID: 2682
		private readonly StringBuilder stringBuilder;
	}
}

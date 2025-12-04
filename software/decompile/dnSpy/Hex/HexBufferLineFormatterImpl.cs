using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using dnSpy.Contracts.Hex;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Hex
{
	// Token: 0x0200030E RID: 782
	internal sealed class HexBufferLineFormatterImpl : HexBufferLineFormatter
	{
		// Token: 0x06001B45 RID: 6981 RVA: 0x0006B750 File Offset: 0x00069950
		static HexBufferLineFormatterImpl()
		{
			for (int i = 0; i < HexBufferLineFormatterImpl.valueFormatters.Length; i++)
			{
				if (HexBufferLineFormatterImpl.valueFormatters[i].Format != (HexValuesDisplayFormat)i)
				{
					throw new InvalidOperationException();
				}
			}
			foreach (FieldInfo fi in typeof(HexValuesDisplayFormat).GetFields())
			{
				if (fi.IsLiteral)
				{
					HexValuesDisplayFormat value = (HexValuesDisplayFormat)fi.GetValue(null);
					if (value < HexValuesDisplayFormat.HexByte || value > HexValuesDisplayFormat.DoubleBigEndian)
					{
						throw new InvalidOperationException();
					}
				}
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06001B46 RID: 6982 RVA: 0x0006B90C File Offset: 0x00069B0C
		public override HexBuffer Buffer
		{
			get
			{
				return this.buffer;
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06001B47 RID: 6983 RVA: 0x0006B914 File Offset: 0x00069B14
		public override HexBufferSpan BufferSpan
		{
			get
			{
				return HexBufferSpan.FromBounds(new HexBufferPoint(this.buffer, this.startPosition), new HexBufferPoint(this.buffer, this.endPosition));
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06001B48 RID: 6984 RVA: 0x0006B93D File Offset: 0x00069B3D
		public override HexPosition LineCount { get; }

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06001B49 RID: 6985 RVA: 0x0006B945 File Offset: 0x00069B45
		public override int CharsPerLine { get; }

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06001B4A RID: 6986 RVA: 0x0006B94D File Offset: 0x00069B4D
		public override int BytesPerLine
		{
			get
			{
				return (int)this.bytesPerLine;
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06001B4B RID: 6987 RVA: 0x0006B956 File Offset: 0x00069B56
		public override int GroupSizeInBytes
		{
			get
			{
				return this.groupSizeInBytes;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06001B4C RID: 6988 RVA: 0x0006B95E File Offset: 0x00069B5E
		public override bool ShowOffset
		{
			get
			{
				return this.showOffset;
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06001B4D RID: 6989 RVA: 0x0006B966 File Offset: 0x00069B66
		public override bool OffsetLowerCaseHex
		{
			get
			{
				return this.offsetFormatter.LowerCaseHex;
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06001B4E RID: 6990 RVA: 0x0006B973 File Offset: 0x00069B73
		public override HexOffsetFormat OffsetFormat
		{
			get
			{
				return this.offsetFormatter.Format;
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06001B4F RID: 6991 RVA: 0x0006B980 File Offset: 0x00069B80
		public override HexPosition StartPosition
		{
			get
			{
				return this.startPosition;
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06001B50 RID: 6992 RVA: 0x0006B988 File Offset: 0x00069B88
		public override HexPosition EndPosition
		{
			get
			{
				return this.endPosition;
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06001B51 RID: 6993 RVA: 0x0006B990 File Offset: 0x00069B90
		public override HexPosition BasePosition
		{
			get
			{
				return this.basePosition;
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06001B52 RID: 6994 RVA: 0x0006B998 File Offset: 0x00069B98
		public override bool UseRelativePositions
		{
			get
			{
				return this.useRelativePositions;
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001B53 RID: 6995 RVA: 0x0006B9A0 File Offset: 0x00069BA0
		public override bool ShowValues
		{
			get
			{
				return this.showValues;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001B54 RID: 6996 RVA: 0x0006B9A8 File Offset: 0x00069BA8
		public override bool ValuesLowerCaseHex
		{
			get
			{
				return this.valuesLowerCaseHex;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001B55 RID: 6997 RVA: 0x0006B9B0 File Offset: 0x00069BB0
		public override int OffsetBitSize
		{
			get
			{
				return this.offsetFormatter.OffsetBitSize;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06001B56 RID: 6998 RVA: 0x0006B9BD File Offset: 0x00069BBD
		public override HexValuesDisplayFormat ValuesFormat
		{
			get
			{
				return this.valueFormatter.Format;
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06001B57 RID: 6999 RVA: 0x0006B9CA File Offset: 0x00069BCA
		public override int BytesPerValue
		{
			get
			{
				return this.valueFormatter.ByteCount;
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06001B58 RID: 7000 RVA: 0x0006B9D7 File Offset: 0x00069BD7
		public override bool ShowAscii
		{
			get
			{
				return this.showAscii;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06001B59 RID: 7001 RVA: 0x0006B9DF File Offset: 0x00069BDF
		public override ReadOnlyCollection<HexColumnType> ColumnOrder
		{
			get
			{
				return this.columnOrder;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06001B5A RID: 7002 RVA: 0x0006B9E7 File Offset: 0x00069BE7
		public override Span OffsetSpan { get; }

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06001B5B RID: 7003 RVA: 0x0006B9EF File Offset: 0x00069BEF
		public override Span ValuesSpan { get; }

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06001B5C RID: 7004 RVA: 0x0006B9F7 File Offset: 0x00069BF7
		public override Span AsciiSpan { get; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06001B5D RID: 7005 RVA: 0x0006B9FF File Offset: 0x00069BFF
		public override ReadOnlyCollection<HexGroupInformation> ValuesGroup { get; }

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06001B5E RID: 7006 RVA: 0x0006BA07 File Offset: 0x00069C07
		public override ReadOnlyCollection<HexGroupInformation> AsciiGroup { get; }

		// Token: 0x06001B5F RID: 7007 RVA: 0x0006BA10 File Offset: 0x00069C10
		public HexBufferLineFormatterImpl(HexBuffer buffer, HexBufferLineFormatterOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (options.CharsPerLine < 0)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if (options.BytesPerLine < HexBufferLineFormatterOptions.MinBytesPerLine || options.BytesPerLine > HexBufferLineFormatterOptions.MaxBytesPerLine)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if (options.GroupSizeInBytes < 0)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if (options.OffsetFormat < HexOffsetFormat.Hex || options.OffsetFormat > HexOffsetFormat.HexAssembly)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if (options.StartPosition >= HexPosition.MaxEndPosition)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if (options.EndPosition > HexPosition.MaxEndPosition)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if (options.StartPosition > options.EndPosition)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if (options.BasePosition >= HexPosition.MaxEndPosition)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if (options.OffsetBitSize < HexBufferLineFormatterOptions.MinOffsetBitSize || options.OffsetBitSize > HexBufferLineFormatterOptions.MaxOffsetBitSize)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if (options.ValuesFormat < HexValuesDisplayFormat.HexByte || options.ValuesFormat > HexValuesDisplayFormat.DoubleBigEndian)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.buffer = buffer;
			ReadOnlyCollection<HexColumnType> readOnlyCollection = HexBufferLineFormatterImpl.TryCreateColumns(options.ColumnOrder ?? HexBufferLineFormatterImpl.defaultColumnOrders);
			if (readOnlyCollection == null)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			this.columnOrder = readOnlyCollection;
			this.cellList = new List<HexCell>();
			this.useRelativePositions = options.UseRelativePositions;
			this.startPosition = options.StartPosition;
			this.endPosition = options.EndPosition;
			this.basePosition = options.BasePosition;
			this.showOffset = options.ShowOffset;
			this.showValues = options.ShowValues;
			this.showAscii = options.ShowAscii;
			this.valuesLowerCaseHex = options.ValuesLowerCaseHex;
			int bitSize = options.OffsetBitSize;
			if (bitSize == 0)
			{
				bitSize = this.CalculateOffsetBitSize();
			}
			this.offsetFormatter = HexBufferLineFormatterImpl.CreateOffsetFormatter(options.OffsetFormat, bitSize, options.OffsetLowerCaseHex);
			this.valueFormatter = HexBufferLineFormatterImpl.valueFormatters[(int)options.ValuesFormat];
			this.bytesPerLine = (ulong)((long)options.BytesPerLine);
			if (this.bytesPerLine == 0UL)
			{
				this.bytesPerLine = (ulong)((long)this.CalculateBytesPerLine(options.CharsPerLine));
			}
			if (this.bytesPerLine % (ulong)((long)this.valueFormatter.ByteCount) != 0UL)
			{
				this.bytesPerLine = this.bytesPerLine - this.bytesPerLine % (ulong)((long)this.valueFormatter.ByteCount) + (ulong)((long)this.valueFormatter.ByteCount);
			}
			if (this.bytesPerLine > (ulong)((long)HexBufferLineFormatterOptions.MaxBytesPerLine))
			{
				this.bytesPerLine = (ulong)((long)(HexBufferLineFormatterOptions.MaxBytesPerLine / this.valueFormatter.ByteCount * this.valueFormatter.ByteCount));
			}
			if (this.bytesPerLine <= 0UL)
			{
				throw new InvalidOperationException();
			}
			this.groupSizeInBytes = options.GroupSizeInBytes;
			if (this.groupSizeInBytes == 0)
			{
				this.groupSizeInBytes = 8;
			}
			if ((long)this.groupSizeInBytes > (long)this.bytesPerLine)
			{
				this.groupSizeInBytes = (int)this.bytesPerLine;
			}
			this.groupSizeInBytes = (this.groupSizeInBytes + this.valueFormatter.ByteCount - 1) / this.valueFormatter.ByteCount * this.valueFormatter.ByteCount;
			if (this.groupSizeInBytes <= 0)
			{
				throw new InvalidOperationException();
			}
			this.CharsPerLine = this.CalculateCharsPerLine();
			this.stringBuilder = new StringBuilder(this.CharsPerLine);
			HexPosition totalBytes = options.EndPosition - options.StartPosition;
			if (totalBytes == 0)
			{
				this.LineCount = 1;
			}
			else if (this.bytesPerLine == 1UL)
			{
				this.LineCount = totalBytes;
			}
			else if (totalBytes == new HexPosition(1UL, 0UL))
			{
				ulong d = (0UL - this.bytesPerLine) / this.bytesPerLine + 1UL;
				ulong r = 0UL - d * this.bytesPerLine;
				this.LineCount = d + ((r == 0UL) ? 0UL : 1UL);
			}
			else
			{
				ulong v = totalBytes.ToUInt64();
				this.LineCount = v / this.bytesPerLine + ((v % this.bytesPerLine == 0UL) ? 0UL : 1UL);
			}
			if (this.LineCount == 0)
			{
				throw new InvalidOperationException();
			}
			Span offsetSpan;
			Span valuesSpan;
			Span asciiSpan;
			this.CalculateColumnSpans(out offsetSpan, out valuesSpan, out asciiSpan);
			this.OffsetSpan = offsetSpan;
			this.ValuesSpan = valuesSpan;
			this.AsciiSpan = asciiSpan;
			List<HexGroupInformation> group = new List<HexGroupInformation>();
			this.CalculateValuesGroupSpans(group);
			this.ValuesGroup = new ReadOnlyCollection<HexGroupInformation>(group.ToArray());
			this.CalculateAsciiGroupSpans(group);
			this.AsciiGroup = new ReadOnlyCollection<HexGroupInformation>(group.ToArray());
			if (this.ShowValues == this.ShowAscii && this.ValuesGroup.Count != this.AsciiGroup.Count)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x0006BEDC File Offset: 0x0006A0DC
		private void CalculateValuesGroupSpans(List<HexGroupInformation> list)
		{
			list.Clear();
			if (!this.ShowValues)
			{
				return;
			}
			int bytePos = 0;
			int pos = 0;
			bool isGroup0 = true;
			while (bytePos < this.BytesPerLine)
			{
				int groupByteEnd = bytePos + this.groupSizeInBytes;
				int groupStart = pos;
				bool needSep = false;
				while (bytePos < this.BytesPerLine && bytePos < groupByteEnd)
				{
					if (needSep)
					{
						pos++;
					}
					needSep = true;
					pos += this.valueFormatter.FormattedLength;
					bytePos += this.valueFormatter.ByteCount;
				}
				int groupIndex = isGroup0 ? 0 : 1;
				Span span = Span.FromBounds(groupStart, pos);
				Span fullSpan;
				if (bytePos < this.BytesPerLine)
				{
					fullSpan = new Span(span.Start, span.Length + 1);
					pos++;
				}
				else
				{
					fullSpan = span;
				}
				list.Add(new HexGroupInformation(groupIndex, fullSpan, span));
				isGroup0 = !isGroup0;
			}
			if (pos != this.ValuesSpan.Length)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x0006BFC0 File Offset: 0x0006A1C0
		private void CalculateAsciiGroupSpans(List<HexGroupInformation> list)
		{
			list.Clear();
			if (!this.ShowAscii)
			{
				return;
			}
			int pos = 0;
			bool isGroup0 = true;
			while (pos < this.BytesPerLine)
			{
				int groupStart = pos;
				pos += Math.Min(this.BytesPerLine - pos, this.groupSizeInBytes);
				int groupIndex = isGroup0 ? 0 : 1;
				Span span = Span.FromBounds(groupStart, pos);
				list.Add(new HexGroupInformation(groupIndex, span, span));
				isGroup0 = !isGroup0;
			}
			if (pos != this.AsciiSpan.Length)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x0006C044 File Offset: 0x0006A244
		private void CalculateColumnSpans(out Span offsetSpan, out Span valuesSpan, out Span asciiSpan)
		{
			offsetSpan = default(Span);
			valuesSpan = default(Span);
			asciiSpan = default(Span);
			bool needSep = false;
			int position = 0;
			using (IEnumerator<HexColumnType> enumerator = this.columnOrder.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					switch (enumerator.Current)
					{
					case HexColumnType.Offset:
						if (this.showOffset)
						{
							if (needSep)
							{
								position++;
							}
							needSep = true;
							offsetSpan = new Span(position, this.offsetFormatter.FormattedLength);
							position = offsetSpan.End;
						}
						break;
					case HexColumnType.Values:
						if (this.showValues)
						{
							if (needSep)
							{
								position++;
							}
							needSep = true;
							int cellCount = (int)(this.bytesPerLine / (ulong)((long)this.valueFormatter.ByteCount));
							valuesSpan = new Span(position, this.valueFormatter.FormattedLength * cellCount + cellCount - 1);
							position = valuesSpan.End;
						}
						break;
					case HexColumnType.Ascii:
						if (this.showAscii)
						{
							if (needSep)
							{
								position++;
							}
							needSep = true;
							asciiSpan = new Span(position, (int)this.bytesPerLine);
							position = asciiSpan.End;
						}
						break;
					default:
						throw new InvalidOperationException();
					}
				}
			}
			if (position != this.CharsPerLine)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x0006C188 File Offset: 0x0006A388
		private int CalculateCharsPerLine()
		{
			int columnCount = (this.showOffset ? 1 : 0) + (this.showValues ? 1 : 0) + (this.showAscii ? 1 : 0);
			if (columnCount == 0)
			{
				return 0;
			}
			int length = columnCount - 1;
			if (this.showOffset)
			{
				length += this.offsetFormatter.FormattedLength;
			}
			if (this.showValues)
			{
				int vc = (int)(this.bytesPerLine / (ulong)((long)this.valueFormatter.ByteCount));
				length += this.valueFormatter.FormattedLength * vc + vc - 1;
			}
			if (this.showAscii)
			{
				length += (int)this.bytesPerLine;
			}
			return length;
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x0006C220 File Offset: 0x0006A420
		private static ReadOnlyCollection<HexColumnType> TryCreateColumns(HexColumnType[] columnOrders)
		{
			List<HexColumnType> columns = columnOrders.ToList<HexColumnType>();
			if (!columns.Contains(HexColumnType.Offset))
			{
				columns.Add(HexColumnType.Offset);
			}
			if (!columns.Contains(HexColumnType.Values))
			{
				columns.Add(HexColumnType.Values);
			}
			if (!columns.Contains(HexColumnType.Ascii))
			{
				columns.Add(HexColumnType.Ascii);
			}
			if (columns.Count != 3)
			{
				return null;
			}
			return new ReadOnlyCollection<HexColumnType>(columns.ToArray());
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x0006C27C File Offset: 0x0006A47C
		private int CalculateBytesPerLine(int charsPerLine)
		{
			int columnCount = (this.showOffset ? 1 : 0) + (this.showValues ? 1 : 0) + (this.showAscii ? 1 : 0);
			if (columnCount == 0)
			{
				return 1;
			}
			int fixedLength = columnCount - 1;
			if (this.showOffset)
			{
				fixedLength += this.offsetFormatter.FormattedLength;
			}
			if (fixedLength >= charsPerLine)
			{
				if (!this.showValues)
				{
					return 1;
				}
				return this.valueFormatter.ByteCount;
			}
			else
			{
				int remainingChars = charsPerLine - fixedLength;
				if (this.showValues && this.showAscii)
				{
					int vl = this.valueFormatter.FormattedLength;
					int vb = this.valueFormatter.ByteCount;
					int vc = (remainingChars + 1) / (vl + 1 + vb);
					if (vc <= 0)
					{
						vc = 1;
					}
					return vc * vb;
				}
				if (this.showValues)
				{
					int vl2 = this.valueFormatter.FormattedLength;
					int vb2 = this.valueFormatter.ByteCount;
					int vc2 = (remainingChars + 1) / (vl2 + 1);
					if (vc2 <= 0)
					{
						vc2 = 1;
					}
					return vc2 * vb2;
				}
				if (this.showAscii)
				{
					return Math.Max(1, remainingChars);
				}
				return 1;
			}
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x0006C37C File Offset: 0x0006A57C
		private int CalculateOffsetBitSize()
		{
			return Math.Max(this.CalculateOffsetBitSize(this.startPosition), this.CalculateOffsetBitSize((this.endPosition > 0) ? (this.endPosition - 1) : 0));
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x0006C3CC File Offset: 0x0006A5CC
		private int CalculateOffsetBitSize(HexPosition position)
		{
			ulong logicalPosition = this.ToLogicalPosition(position).ToUInt64();
			if (logicalPosition <= 255UL)
			{
				return 8;
			}
			if (logicalPosition <= 65535UL)
			{
				return 16;
			}
			if (logicalPosition <= 16777215UL)
			{
				return 24;
			}
			if (logicalPosition <= (ulong)-1)
			{
				return 32;
			}
			if (logicalPosition <= 1099511627775UL)
			{
				return 40;
			}
			if (logicalPosition <= 281474976710655UL)
			{
				return 48;
			}
			if (logicalPosition <= 72057594037927935UL)
			{
				return 56;
			}
			return 64;
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x0006C444 File Offset: 0x0006A644
		private static HexOffsetFormatter CreateOffsetFormatter(HexOffsetFormat format, int bitSize, bool lowerCaseHex)
		{
			bitSize = (bitSize + 3) / 4 * 4;
			switch (format)
			{
			case HexOffsetFormat.Hex:
				return new OnlyHexOffsetFormatter(bitSize, lowerCaseHex);
			case HexOffsetFormat.HexCSharp:
				return new HexCSharpOffsetFormatter(bitSize, lowerCaseHex);
			case HexOffsetFormat.HexVisualBasic:
				return new HexVisualBasicOffsetFormatter(bitSize, lowerCaseHex);
			case HexOffsetFormat.HexAssembly:
				return new HexAssemblyOffsetFormatter(bitSize, lowerCaseHex);
			default:
				throw new ArgumentOutOfRangeException("bitSize");
			}
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x0006C49C File Offset: 0x0006A69C
		public override HexPosition GetLineNumberFromPosition(HexBufferPoint position)
		{
			position = base.FilterAndVerify(position);
			return (position.Position - this.startPosition).ToUInt64() / this.bytesPerLine;
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x0006C4D8 File Offset: 0x0006A6D8
		public override HexBufferPoint GetBufferPositionFromLineNumber(HexPosition lineNumber)
		{
			if (lineNumber >= this.LineCount)
			{
				throw new ArgumentOutOfRangeException("lineNumber");
			}
			return new HexBufferPoint(this.Buffer, this.startPosition + checked(lineNumber.ToUInt64() * this.bytesPerLine));
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x0006C528 File Offset: 0x0006A728
		public override HexBufferLine GetLineFromLineNumber(HexPosition lineNumber)
		{
			if (lineNumber >= this.LineCount)
			{
				throw new ArgumentOutOfRangeException("lineNumber");
			}
			HexPosition position = this.startPosition + checked(lineNumber.ToUInt64() * this.bytesPerLine);
			return this.GetLineFromPosition(new HexBufferPoint(this.Buffer, position));
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x0006C580 File Offset: 0x0006A780
		public override HexBufferLine GetLineFromPosition(HexBufferPoint position)
		{
			position = base.FilterAndVerify(position);
			this.ResetBuilderFields();
			HexPosition hexPosition = this.startPosition + (position.Position - this.startPosition).ToUInt64() / this.bytesPerLine * this.bytesPerLine;
			HexPosition lineEnd = HexPosition.Min(hexPosition + this.bytesPerLine, this.endPosition);
			HexSpan lineSpan = HexSpan.FromBounds(hexPosition, lineEnd);
			HexPosition logicalOffset = this.ToLogicalPosition(lineSpan.Start);
			HexBytes hexBytes = this.buffer.ReadHexBytes(lineSpan.Start, (long)lineSpan.Length.ToUInt64());
			Span offsetSpan = default(Span);
			Span fullValuesSpan = default(Span);
			Span visibleValuesSpan = default(Span);
			Span fullAsciiSpan = default(Span);
			Span visibleAsciiSpan = default(Span);
			HexCell[] valueCells = Array.Empty<HexCell>();
			HexCell[] asciiCells = Array.Empty<HexCell>();
			bool needSep = false;
			using (IEnumerator<HexColumnType> enumerator = this.columnOrder.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					switch (enumerator.Current)
					{
					case HexColumnType.Offset:
						if (this.showOffset)
						{
							if (needSep)
							{
								this.stringBuilder.Append(' ');
							}
							needSep = true;
							this.WriteOffset(logicalOffset, out offsetSpan);
						}
						break;
					case HexColumnType.Values:
						if (this.showValues)
						{
							if (needSep)
							{
								this.stringBuilder.Append(' ');
							}
							needSep = true;
							valueCells = this.WriteValues(hexBytes, lineSpan, out fullValuesSpan, out visibleValuesSpan);
						}
						break;
					case HexColumnType.Ascii:
						if (this.showAscii)
						{
							if (needSep)
							{
								this.stringBuilder.Append(' ');
							}
							needSep = true;
							asciiCells = this.WriteAscii(hexBytes, lineSpan, out fullAsciiSpan, out visibleAsciiSpan);
						}
						break;
					default:
						throw new InvalidOperationException();
					}
				}
			}
			string text = this.stringBuilder.ToString();
			if (text.Length != this.CharsPerLine)
			{
				throw new InvalidOperationException();
			}
			HexCellCollection valueCellColl = (valueCells.Length == 0) ? HexCellCollection.Empty : new HexCellCollection(valueCells);
			HexCellCollection asciiCellColl = (asciiCells.Length == 0) ? HexCellCollection.Empty : new HexCellCollection(asciiCells);
			HexPosition lineNumber = this.GetLineNumberFromPosition(new HexBufferPoint(this.Buffer, lineSpan.Start));
			HexBufferLine result = new HexBufferLineImpl(this, lineNumber, this.columnOrder, new HexBufferSpan(this.buffer, lineSpan), hexBytes, text, this.showOffset, this.showValues, this.showAscii, logicalOffset, valueCellColl, asciiCellColl, offsetSpan, fullValuesSpan, visibleValuesSpan, fullAsciiSpan, visibleAsciiSpan);
			this.ResetBuilderFields();
			return result;
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x0006C7F8 File Offset: 0x0006A9F8
		private void ResetBuilderFields()
		{
			this.stringBuilder.Clear();
			this.cellList.Clear();
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06001B6E RID: 7022 RVA: 0x0006C811 File Offset: 0x0006AA11
		private int CurrentTextIndex
		{
			get
			{
				return this.stringBuilder.Length;
			}
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x0006C820 File Offset: 0x0006AA20
		private void WriteOffset(HexPosition logicalPosition, out Span offsetSpan)
		{
			int start = this.CurrentTextIndex;
			this.offsetFormatter.FormatOffset(this.stringBuilder, logicalPosition);
			offsetSpan = Span.FromBounds(start, this.CurrentTextIndex);
			if (this.OffsetSpan != offsetSpan)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x0006C874 File Offset: 0x0006AA74
		private HexCell[] WriteValues(HexBytes hexBytes, HexSpan visibleBytesSpan, out Span fullSpan, out Span visibleSpan)
		{
			this.cellList.Clear();
			int fullStart = this.CurrentTextIndex;
			ulong cellCount = this.bytesPerLine / (ulong)((long)this.valueFormatter.ByteCount);
			HexValueFormatterFlags flags = this.valuesLowerCaseHex ? HexValueFormatterFlags.LowerCaseHex : HexValueFormatterFlags.None;
			HexPosition pos = visibleBytesSpan.Start;
			HexPosition end = visibleBytesSpan.Start + this.bytesPerLine;
			int? visStart = null;
			int? visEnd = null;
			int cellPos = 0;
			for (ulong i = 0UL; i < cellCount; i += 1UL)
			{
				if (i != 0UL)
				{
					this.stringBuilder.Append(' ');
				}
				int groupIndex = cellPos / this.groupSizeInBytes & 1;
				int currentTextIndex = this.CurrentTextIndex;
				int spaces;
				HexBufferSpan bufferSpan;
				if (visibleBytesSpan.Contains(pos))
				{
					if (visStart == null)
					{
						visStart = new int?(this.CurrentTextIndex);
					}
					long valueIndex = (long)(pos - visibleBytesSpan.Start).ToUInt64();
					spaces = this.valueFormatter.FormatValue(this.stringBuilder, hexBytes, valueIndex, flags);
					HexPosition endPos = HexPosition.Min(this.endPosition, pos + (ulong)((long)this.valueFormatter.ByteCount));
					bufferSpan = new HexBufferSpan(new HexBufferPoint(this.buffer, pos), new HexBufferPoint(this.buffer, endPos));
				}
				else
				{
					if (visStart != null && visEnd == null)
					{
						visEnd = new int?(this.CurrentTextIndex);
					}
					this.stringBuilder.Append(' ', this.valueFormatter.FormattedLength);
					spaces = this.valueFormatter.FormattedLength;
					bufferSpan = default(HexBufferSpan);
				}
				if (currentTextIndex + this.valueFormatter.FormattedLength != this.CurrentTextIndex)
				{
					throw new InvalidOperationException();
				}
				Span textSpan = Span.FromBounds(currentTextIndex + spaces, this.CurrentTextIndex);
				Span cellSpan = Span.FromBounds(currentTextIndex, this.CurrentTextIndex);
				Span separatorSpan;
				if (i + 1UL < cellCount)
				{
					separatorSpan = new Span(this.CurrentTextIndex, 1);
				}
				else
				{
					separatorSpan = new Span(this.CurrentTextIndex, 0);
				}
				Span cellFullSpan = Span.FromBounds(currentTextIndex, separatorSpan.End);
				this.cellList.Add(new HexCell((int)i, groupIndex, bufferSpan, textSpan, cellSpan, separatorSpan, cellFullSpan));
				pos += (ulong)((long)this.valueFormatter.ByteCount);
				cellPos += this.valueFormatter.ByteCount;
			}
			if (pos != end)
			{
				throw new InvalidOperationException();
			}
			if (visStart != null && visEnd == null)
			{
				visEnd = new int?(this.CurrentTextIndex);
			}
			visibleSpan = ((visStart == null) ? default(Span) : Span.FromBounds(visStart.Value, visEnd.Value));
			fullSpan = Span.FromBounds(fullStart, this.CurrentTextIndex);
			if (this.ValuesSpan != fullSpan)
			{
				throw new InvalidOperationException();
			}
			return this.cellList.ToArray();
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x0006CB54 File Offset: 0x0006AD54
		private HexCell[] WriteAscii(HexBytes hexBytes, HexSpan visibleBytesSpan, out Span fullSpan, out Span visibleSpan)
		{
			this.cellList.Clear();
			int fullStart = this.CurrentTextIndex;
			int? visStart = null;
			int? visEnd = null;
			HexPosition pos = visibleBytesSpan.Start;
			int cellPos = 0;
			ulong i = 0UL;
			while (i < this.bytesPerLine)
			{
				int groupIndex = cellPos / this.groupSizeInBytes & 1;
				int currentTextIndex = this.CurrentTextIndex;
				HexBufferSpan bufferSpan;
				if (visibleBytesSpan.Contains(pos))
				{
					if (visStart == null)
					{
						visStart = new int?(this.CurrentTextIndex);
					}
					long index = (long)(pos - visibleBytesSpan.Start).ToUInt64();
					int b = hexBytes.TryReadByte(index);
					if (b < 0)
					{
						this.stringBuilder.Append('?');
					}
					else if (b < 32 || b > 126)
					{
						this.stringBuilder.Append('.');
					}
					else
					{
						this.stringBuilder.Append((char)b);
					}
					bufferSpan = new HexBufferSpan(this.buffer, new HexSpan(pos, 1UL));
				}
				else
				{
					if (visStart != null && visEnd == null)
					{
						visEnd = new int?(this.CurrentTextIndex);
					}
					this.stringBuilder.Append(' ');
					bufferSpan = default(HexBufferSpan);
				}
				Span cellSpan = Span.FromBounds(currentTextIndex, this.CurrentTextIndex);
				Span separatorSpan = new Span(cellSpan.End, 0);
				this.cellList.Add(new HexCell((int)i, groupIndex, bufferSpan, cellSpan, cellSpan, separatorSpan, cellSpan));
				cellPos++;
				i += 1UL;
				pos = ++pos;
			}
			if ((long)fullStart + (long)this.bytesPerLine != (long)this.CurrentTextIndex)
			{
				throw new InvalidOperationException();
			}
			if (visStart != null && visEnd == null)
			{
				visEnd = new int?(this.CurrentTextIndex);
			}
			visibleSpan = ((visStart == null) ? default(Span) : Span.FromBounds(visStart.Value, visEnd.Value));
			fullSpan = Span.FromBounds(fullStart, this.CurrentTextIndex);
			if (this.AsciiSpan != fullSpan)
			{
				throw new InvalidOperationException();
			}
			return this.cellList.ToArray();
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x0006CD74 File Offset: 0x0006AF74
		public override HexPosition ToLogicalPosition(HexPosition physicalPosition)
		{
			return (physicalPosition - (this.useRelativePositions ? this.startPosition : 0) + this.basePosition).ToUInt64();
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x0006CDB8 File Offset: 0x0006AFB8
		public override HexPosition ToPhysicalPosition(HexPosition logicalPosition)
		{
			return (logicalPosition - this.basePosition + (this.useRelativePositions ? this.startPosition : 0)).ToUInt64();
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x0006CDF9 File Offset: 0x0006AFF9
		public override int GetCharsPerCell(HexColumnType column)
		{
			switch (column)
			{
			case HexColumnType.Offset:
				return this.offsetFormatter.FormattedLength;
			case HexColumnType.Values:
				return this.valueFormatter.FormattedLength;
			case HexColumnType.Ascii:
				return 1;
			default:
				throw new ArgumentOutOfRangeException("column");
			}
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x0006CE33 File Offset: 0x0006B033
		public override int GetCharsPerCellIncludingSeparator(HexColumnType column)
		{
			switch (column)
			{
			case HexColumnType.Offset:
				return this.offsetFormatter.FormattedLength;
			case HexColumnType.Values:
				return this.valueFormatter.FormattedLength + 1;
			case HexColumnType.Ascii:
				return 1;
			default:
				throw new ArgumentOutOfRangeException("column");
			}
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x0006CE70 File Offset: 0x0006B070
		public override HexBufferSpan GetValueBufferSpan(HexCell cell, int cellPosition)
		{
			if (cell == null)
			{
				throw new ArgumentNullException("cell");
			}
			if (cellPosition < 0 || cellPosition >= cell.CellSpan.Length)
			{
				throw new ArgumentOutOfRangeException("cellPosition");
			}
			return this.valueFormatter.GetBufferSpan(cell.BufferSpan, cellPosition);
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06001B77 RID: 7031 RVA: 0x0006CEBD File Offset: 0x0006B0BD
		public override bool CanEditValueCell
		{
			get
			{
				return this.valueFormatter.CanEdit;
			}
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x0006CECC File Offset: 0x0006B0CC
		public override PositionAndData? EditValueCell(HexCell cell, int cellPosition, char c)
		{
			if (cell == null)
			{
				throw new ArgumentNullException("cell");
			}
			if (cell.BufferSpan.Buffer != this.Buffer)
			{
				throw new ArgumentException();
			}
			if (cellPosition >= cell.CellSpan.Length)
			{
				throw new ArgumentOutOfRangeException("cellPosition");
			}
			if (!cell.HasData)
			{
				return null;
			}
			return this.valueFormatter.Edit(cell.BufferStart, cellPosition, c);
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x0006CF44 File Offset: 0x0006B144
		public override string GetFormattedOffset(HexPosition position)
		{
			this.ResetBuilderFields();
			this.offsetFormatter.FormatOffset(this.stringBuilder, position);
			string result = this.stringBuilder.ToString();
			this.ResetBuilderFields();
			return result;
		}

		// Token: 0x04000A22 RID: 2594
		private const int DEFAULT_GROUP_SIZE_IN_BYTES = 8;

		// Token: 0x04000A23 RID: 2595
		private static readonly HexValueFormatter[] valueFormatters = new HexValueFormatter[]
		{
			new HexByteValueFormatter(),
			new HexUInt16ValueFormatter(),
			new HexUInt32ValueFormatter(),
			new HexUInt64ValueFormatter(),
			new HexSByteValueFormatter(),
			new HexInt16ValueFormatter(),
			new HexInt32ValueFormatter(),
			new HexInt64ValueFormatter(),
			new DecimalByteValueFormatter(),
			new DecimalUInt16ValueFormatter(),
			new DecimalUInt32ValueFormatter(),
			new DecimalUInt64ValueFormatter(),
			new DecimalSByteValueFormatter(),
			new DecimalInt16ValueFormatter(),
			new DecimalInt32ValueFormatter(),
			new DecimalInt64ValueFormatter(),
			new SingleValueFormatter(),
			new DoubleValueFormatter(),
			new Bit8ValueFormatter(),
			new HexUInt16BigEndianValueFormatter(),
			new HexUInt32BigEndianValueFormatter(),
			new HexUInt64BigEndianValueFormatter(),
			new HexInt16BigEndianValueFormatter(),
			new HexInt32BigEndianValueFormatter(),
			new HexInt64BigEndianValueFormatter(),
			new DecimalUInt16BigEndianValueFormatter(),
			new DecimalUInt32BigEndianValueFormatter(),
			new DecimalUInt64BigEndianValueFormatter(),
			new DecimalInt16BigEndianValueFormatter(),
			new DecimalInt32BigEndianValueFormatter(),
			new DecimalInt64BigEndianValueFormatter(),
			new SingleBigEndianValueFormatter(),
			new DoubleBigEndianValueFormatter()
		};

		// Token: 0x04000A2B RID: 2603
		private readonly HexBuffer buffer;

		// Token: 0x04000A2C RID: 2604
		private readonly StringBuilder stringBuilder;

		// Token: 0x04000A2D RID: 2605
		private readonly List<HexCell> cellList;

		// Token: 0x04000A2E RID: 2606
		private readonly bool useRelativePositions;

		// Token: 0x04000A2F RID: 2607
		private readonly HexPosition startPosition;

		// Token: 0x04000A30 RID: 2608
		private readonly HexPosition endPosition;

		// Token: 0x04000A31 RID: 2609
		private readonly HexPosition basePosition;

		// Token: 0x04000A32 RID: 2610
		private readonly HexOffsetFormatter offsetFormatter;

		// Token: 0x04000A33 RID: 2611
		private readonly HexValueFormatter valueFormatter;

		// Token: 0x04000A34 RID: 2612
		private readonly ulong bytesPerLine;

		// Token: 0x04000A35 RID: 2613
		private readonly int groupSizeInBytes;

		// Token: 0x04000A36 RID: 2614
		private readonly bool showOffset;

		// Token: 0x04000A37 RID: 2615
		private readonly bool showValues;

		// Token: 0x04000A38 RID: 2616
		private readonly bool showAscii;

		// Token: 0x04000A39 RID: 2617
		private readonly bool valuesLowerCaseHex;

		// Token: 0x04000A3A RID: 2618
		private readonly ReadOnlyCollection<HexColumnType> columnOrder;

		// Token: 0x04000A3B RID: 2619
		private static readonly HexColumnType[] defaultColumnOrders = new HexColumnType[]
		{
			HexColumnType.Offset,
			HexColumnType.Values,
			HexColumnType.Ascii
		};
	}
}

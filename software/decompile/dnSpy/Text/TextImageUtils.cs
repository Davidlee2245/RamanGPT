using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Text
{
	// Token: 0x02000044 RID: 68
	internal static class TextImageUtils
	{
		// Token: 0x06000257 RID: 599 RVA: 0x0000F1F8 File Offset: 0x0000D3F8
		public static int GetLineNumberFromPosition(uint[] lineOffsets, int position, int length)
		{
			if (position == length)
			{
				return lineOffsets.Length - 1;
			}
			int lo = 0;
			int hi = lineOffsets.Length - 1;
			while (lo <= hi)
			{
				int lineNo = (lo + hi) / 2;
				int start = (int)(lineOffsets[lineNo] & 1073741823U);
				int end = (int)((lineNo + 1 < lineOffsets.Length) ? (lineOffsets[lineNo + 1] & 1073741823U) : ((uint)length));
				if (position < start)
				{
					hi = lineNo - 1;
				}
				else
				{
					if (position < end)
					{
						return lineNo;
					}
					lo = lineNo + 1;
				}
			}
			throw new ArgumentOutOfRangeException("position");
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000F268 File Offset: 0x0000D468
		public static void GetLineInfo(uint[] lineOffsets, int lineNumber, int length, out int start, out int end, out int lineBreakLength)
		{
			if (lineNumber >= lineOffsets.Length)
			{
				throw new ArgumentOutOfRangeException("lineNumber");
			}
			start = (int)(lineOffsets[lineNumber] & 1073741823U);
			lineBreakLength = (int)(lineOffsets[lineNumber] >> 30);
			end = (int)(((lineNumber + 1 < lineOffsets.Length) ? (lineOffsets[lineNumber + 1] & 1073741823U) : ((uint)length)) - (uint)lineBreakLength);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000F2B8 File Offset: 0x0000D4B8
		public static uint[] CreateLineOffsets(ITextImage textImage)
		{
			char[] buffer = TextImageUtils.Cache.GetReadBuffer();
			List<uint> builder = TextImageUtils.Cache.GetOffsetBuilder();
			int pos = 0;
			int endPos = textImage.Length;
			bool lastCharWasCR = false;
			int linePos = pos;
			int lineLen = 0;
			while (pos < endPos)
			{
				int bufLen = buffer.Length;
				if (bufLen > endPos - pos)
				{
					bufLen = endPos - pos;
				}
				textImage.CopyTo(pos, buffer, 0, bufLen);
				pos += bufLen;
				int bufPos = 0;
				if (lastCharWasCR)
				{
					if (buffer[0] == '\n')
					{
						builder.Add((uint)(int.MinValue | linePos));
						linePos += lineLen + 2;
						bufPos++;
					}
					else
					{
						builder.Add((uint)(1073741824 | linePos));
						linePos += lineLen + 1;
					}
					lineLen = 0;
					lastCharWasCR = false;
				}
				while (bufPos < bufLen)
				{
					char c = buffer[bufPos++];
					if (c != '\r' && c != '\n' && c != '\u0085' && c != '\u2028' && c != '\u2029')
					{
						lineLen++;
					}
					else
					{
						int lineBreakSize;
						if (c == '\r')
						{
							if (bufPos == bufLen)
							{
								lastCharWasCR = true;
								break;
							}
							if (buffer[bufPos] == '\n')
							{
								lineBreakSize = 2;
								bufPos++;
							}
							else
							{
								lineBreakSize = 1;
							}
						}
						else
						{
							lineBreakSize = 1;
						}
						builder.Add((uint)(lineBreakSize << 30 | linePos));
						linePos += lineLen + lineBreakSize;
						lineLen = 0;
						lastCharWasCR = false;
					}
				}
			}
			if (lastCharWasCR)
			{
				builder.Add((uint)(1073741824 | linePos));
				linePos += lineLen + 1;
				lineLen = 0;
			}
			builder.Add((uint)(0 | linePos));
			linePos += lineLen;
			TextImageUtils.Cache.FreeReadBuffer(buffer);
			return TextImageUtils.Cache.FreeOffsetBuilder(builder);
		}

		// Token: 0x040000D3 RID: 211
		private const uint OFFSET_MASK = 1073741823U;

		// Token: 0x040000D4 RID: 212
		private const int LINEBREAK_SHIFT = 30;

		// Token: 0x02000785 RID: 1925
		private static class Cache
		{
			// Token: 0x060039E2 RID: 14818 RVA: 0x000DF787 File Offset: 0x000DD987
			public static void FreeReadBuffer(char[] buffer)
			{
				Interlocked.Exchange<char[]>(ref TextImageUtils.Cache.__readBuffer, buffer);
			}

			// Token: 0x060039E3 RID: 14819 RVA: 0x000DF795 File Offset: 0x000DD995
			public static char[] GetReadBuffer()
			{
				return Interlocked.Exchange<char[]>(ref TextImageUtils.Cache.__readBuffer, null) ?? new char[4096];
			}

			// Token: 0x060039E4 RID: 14820 RVA: 0x000DF7B0 File Offset: 0x000DD9B0
			public static List<uint> GetOffsetBuilder()
			{
				WeakReference weakReference = Interlocked.Exchange<WeakReference>(ref TextImageUtils.Cache.__offsetBuilderWeakRef, null);
				return (((weakReference != null) ? weakReference.Target : null) as List<uint>) ?? new List<uint>();
			}

			// Token: 0x060039E5 RID: 14821 RVA: 0x000DF7D7 File Offset: 0x000DD9D7
			public static uint[] FreeOffsetBuilder(List<uint> list)
			{
				uint[] result = list.ToArray();
				list.Clear();
				Interlocked.Exchange<WeakReference>(ref TextImageUtils.Cache.__offsetBuilderWeakRef, new WeakReference(list));
				return result;
			}

			// Token: 0x04001659 RID: 5721
			private static char[] __readBuffer;

			// Token: 0x0400165A RID: 5722
			private const int BUF_LENGTH = 4096;

			// Token: 0x0400165B RID: 5723
			private static WeakReference __offsetBuilderWeakRef;
		}
	}
}

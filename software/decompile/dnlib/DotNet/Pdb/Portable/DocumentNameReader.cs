using System;
using System.Collections.Generic;
using System.Text;
using dnlib.DotNet.MD;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Portable
{
	// Token: 0x0200020D RID: 525
	internal struct DocumentNameReader
	{
		// Token: 0x06001A40 RID: 6720 RVA: 0x0005187C File Offset: 0x0004FA7C
		public DocumentNameReader(BlobStream blobStream)
		{
			this.docNamePartDict = new Dictionary<uint, string>();
			this.blobStream = blobStream;
			this.sb = new StringBuilder();
			this.prevSepChars = new char[2];
			this.prevSepCharsLength = 0;
			this.prevSepCharBytes = new byte[3];
			this.prevSepCharBytesCount = 0;
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x000518CC File Offset: 0x0004FACC
		public string ReadDocumentName(uint offset)
		{
			this.sb.Length = 0;
			DataReader dataReader;
			if (!this.blobStream.TryCreateReader(offset, out dataReader))
			{
				return string.Empty;
			}
			int num;
			char[] array = this.ReadSeparatorChar(ref dataReader, out num);
			bool flag = false;
			while (dataReader.Position < dataReader.Length)
			{
				if (flag)
				{
					this.sb.Append(array, 0, num);
				}
				flag = (num != 1 || array[0] > '\0');
				string value = this.ReadDocumentNamePart(dataReader.ReadCompressedUInt32());
				this.sb.Append(value);
				if (this.sb.Length > 65536)
				{
					this.sb.Length = 65536;
					break;
				}
			}
			return this.sb.ToString();
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x00051988 File Offset: 0x0004FB88
		private string ReadDocumentNamePart(uint offset)
		{
			string text;
			if (this.docNamePartDict.TryGetValue(offset, out text))
			{
				return text;
			}
			DataReader dataReader;
			if (!this.blobStream.TryCreateReader(offset, out dataReader))
			{
				return string.Empty;
			}
			text = dataReader.ReadUtf8String((int)dataReader.BytesLeft);
			this.docNamePartDict.Add(offset, text);
			return text;
		}

		// Token: 0x06001A43 RID: 6723 RVA: 0x000519DC File Offset: 0x0004FBDC
		private char[] ReadSeparatorChar(ref DataReader reader, out int charLength)
		{
			if (this.prevSepCharBytesCount != 0 && (long)this.prevSepCharBytesCount <= (long)((ulong)reader.Length))
			{
				uint position = reader.Position;
				bool flag = true;
				for (int i = 0; i < this.prevSepCharBytesCount; i++)
				{
					if (i >= this.prevSepCharBytes.Length || reader.ReadByte() != this.prevSepCharBytes[i])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					charLength = this.prevSepCharsLength;
					return this.prevSepChars;
				}
				reader.Position = position;
			}
			Decoder decoder = Encoding.UTF8.GetDecoder();
			byte[] array = new byte[1];
			this.prevSepCharBytesCount = 0;
			int num = 0;
			for (;;)
			{
				byte b = reader.ReadByte();
				this.prevSepCharBytesCount++;
				if (num == 0 && b == 0)
				{
					break;
				}
				if (num < this.prevSepCharBytes.Length)
				{
					this.prevSepCharBytes[num] = b;
				}
				array[0] = b;
				bool flush = reader.Position + 1U == reader.Length;
				int num2;
				bool flag2;
				decoder.Convert(array, 0, 1, this.prevSepChars, 0, this.prevSepChars.Length, flush, out num2, out this.prevSepCharsLength, out flag2);
				if (this.prevSepCharsLength > 0)
				{
					break;
				}
				num++;
			}
			charLength = this.prevSepCharsLength;
			return this.prevSepChars;
		}

		// Token: 0x04000977 RID: 2423
		private const int MAX_NAME_LENGTH = 65536;

		// Token: 0x04000978 RID: 2424
		private readonly Dictionary<uint, string> docNamePartDict;

		// Token: 0x04000979 RID: 2425
		private readonly BlobStream blobStream;

		// Token: 0x0400097A RID: 2426
		private readonly StringBuilder sb;

		// Token: 0x0400097B RID: 2427
		private char[] prevSepChars;

		// Token: 0x0400097C RID: 2428
		private int prevSepCharsLength;

		// Token: 0x0400097D RID: 2429
		private byte[] prevSepCharBytes;

		// Token: 0x0400097E RID: 2430
		private int prevSepCharBytesCount;
	}
}

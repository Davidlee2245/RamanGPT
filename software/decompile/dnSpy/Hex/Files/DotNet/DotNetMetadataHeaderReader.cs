using System;
using System.Text;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003C4 RID: 964
	internal sealed class DotNetMetadataHeaderReader
	{
		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06002111 RID: 8465 RVA: 0x0008401A File Offset: 0x0008221A
		// (set) Token: 0x06002112 RID: 8466 RVA: 0x00084022 File Offset: 0x00082222
		public HexSpan MetadataSpan { get; private set; }

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06002113 RID: 8467 RVA: 0x0008402B File Offset: 0x0008222B
		// (set) Token: 0x06002114 RID: 8468 RVA: 0x00084033 File Offset: 0x00082233
		public HexSpan MetadataHeaderSpan { get; private set; }

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06002115 RID: 8469 RVA: 0x0008403C File Offset: 0x0008223C
		// (set) Token: 0x06002116 RID: 8470 RVA: 0x00084044 File Offset: 0x00082244
		public HexSpan StorageSignatureSpan { get; private set; }

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06002117 RID: 8471 RVA: 0x0008404D File Offset: 0x0008224D
		// (set) Token: 0x06002118 RID: 8472 RVA: 0x00084055 File Offset: 0x00082255
		public HexSpan VersionStringSpan { get; private set; }

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06002119 RID: 8473 RVA: 0x0008405E File Offset: 0x0008225E
		// (set) Token: 0x0600211A RID: 8474 RVA: 0x00084066 File Offset: 0x00082266
		public HexSpan StorageHeaderSpan { get; private set; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x0600211B RID: 8475 RVA: 0x0008406F File Offset: 0x0008226F
		// (set) Token: 0x0600211C RID: 8476 RVA: 0x00084077 File Offset: 0x00082277
		public int StreamCount { get; private set; }

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x0600211D RID: 8477 RVA: 0x00084080 File Offset: 0x00082280
		// (set) Token: 0x0600211E RID: 8478 RVA: 0x00084088 File Offset: 0x00082288
		public StorageStreamHeader[] StorageStreamHeaders { get; private set; }

		// Token: 0x0600211F RID: 8479 RVA: 0x00084091 File Offset: 0x00082291
		private DotNetMetadataHeaderReader(HexBufferFile file, HexSpan mdSpan)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			this.file = file;
			this.MetadataSpan = mdSpan;
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x000840B8 File Offset: 0x000822B8
		public static DotNetMetadataHeaderReader TryCreate(HexBufferFile file, HexSpan span)
		{
			if (span.Length < 20)
			{
				return null;
			}
			if (!file.Span.Contains(span))
			{
				return null;
			}
			if (file.Buffer.ReadUInt32(span.Start) != 1112167234U)
			{
				return null;
			}
			DotNetMetadataHeaderReader reader = new DotNetMetadataHeaderReader(file, span);
			if (!reader.Read())
			{
				return null;
			}
			return reader;
		}

		// Token: 0x06002121 RID: 8481 RVA: 0x00084120 File Offset: 0x00082320
		private bool Read()
		{
			HexPosition pos = this.MetadataSpan.Start + 12;
			uint versionStringLength = this.file.Buffer.ReadUInt32(pos);
			HexPosition endPos = pos + 4 + versionStringLength;
			if (!this.file.Span.Contains(pos + 4) || !this.file.Span.Contains(endPos - 1))
			{
				return false;
			}
			this.VersionStringSpan = HexSpan.FromBounds(pos + 4, endPos);
			this.StorageSignatureSpan = HexSpan.FromBounds(this.MetadataSpan.Start, this.VersionStringSpan.End);
			if (!this.file.Span.Contains(this.VersionStringSpan.End + 4))
			{
				return false;
			}
			this.StorageHeaderSpan = HexSpan.FromBounds(this.VersionStringSpan.End, this.VersionStringSpan.End + 4);
			this.StreamCount = (int)this.file.Buffer.ReadUInt16(this.StorageHeaderSpan.End - 2);
			this.StorageStreamHeaders = new StorageStreamHeader[this.StreamCount];
			pos = this.StorageHeaderSpan.End;
			StringBuilder sb = new StringBuilder();
			HexPosition lastStreamOffset = this.MetadataSpan.Start;
			for (int i = 0; i < this.StorageStreamHeaders.Length; i++)
			{
				StorageStreamHeader? stream = this.ReadStorageStreamHeader(pos, sb);
				if (stream == null)
				{
					return false;
				}
				this.StorageStreamHeaders[i] = stream.Value;
				pos = stream.Value.Span.End;
				lastStreamOffset = HexPosition.Max(lastStreamOffset, stream.Value.DataSpan.End);
			}
			this.MetadataHeaderSpan = HexSpan.FromBounds(this.MetadataSpan.Start, pos);
			this.MetadataSpan = HexSpan.FromBounds(this.MetadataSpan.Start, lastStreamOffset);
			return true;
		}

		// Token: 0x06002122 RID: 8482 RVA: 0x0008437C File Offset: 0x0008257C
		private StorageStreamHeader? ReadStorageStreamHeader(HexPosition position, StringBuilder sb)
		{
			if (!this.file.Buffer.Span.Contains(position) || !this.file.Buffer.Span.Contains(position + 8 - 1))
			{
				return null;
			}
			uint offset = this.file.Buffer.ReadUInt32(position);
			uint size = this.file.Buffer.ReadUInt32(position + 4);
			HexPosition startPos = this.MetadataSpan.Start + offset;
			HexPosition endPos = startPos + size;
			if (startPos < this.MetadataSpan.Start || startPos >= this.MetadataSpan.End || endPos > this.MetadataSpan.End)
			{
				startPos = this.MetadataSpan.Start;
				endPos = this.MetadataSpan.Start;
			}
			int stringLength = this.GetStorageStreamStringLength(position + 8, 32);
			if (stringLength < 0)
			{
				return null;
			}
			HexPosition end = position + 8 + stringLength;
			if (!this.file.Span.Contains(end - 1))
			{
				return null;
			}
			return new StorageStreamHeader?(new StorageStreamHeader(DotNetMetadataHeaderReader.GetString(sb, this.file.Buffer, position + 8, stringLength), HexSpan.FromBounds(position, end), HexSpan.FromBounds(startPos, endPos), stringLength));
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x00084548 File Offset: 0x00082748
		private static string GetString(StringBuilder sb, HexBuffer buffer, HexPosition position, int stringLength)
		{
			sb.Clear();
			for (int i = 0; i < stringLength; i++)
			{
				HexPosition hexPosition = position;
				position = ++hexPosition;
				byte b = buffer.ReadByte(hexPosition);
				if (b == 0)
				{
					break;
				}
				sb.Append((char)b);
			}
			return sb.ToString();
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x0008458C File Offset: 0x0008278C
		private int GetStorageStreamStringLength(HexPosition position, int maxLen)
		{
			int i;
			for (i = 0; i < maxLen; i++)
			{
				if (!this.file.Span.Contains(position))
				{
					return -1;
				}
				HexBuffer buffer = this.file.Buffer;
				HexPosition hexPosition = position;
				position = ++hexPosition;
				if (buffer.ReadByte(hexPosition) == 0)
				{
					break;
				}
			}
			return i + 1 + 3 & -4;
		}

		// Token: 0x04000C8F RID: 3215
		private readonly HexBufferFile file;
	}
}

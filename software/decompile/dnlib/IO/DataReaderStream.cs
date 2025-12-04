using System;
using System.IO;

namespace dnlib.IO
{
	// Token: 0x0200003D RID: 61
	internal sealed class DataReaderStream : Stream
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00005E3A File Offset: 0x0000403A
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00005E3D File Offset: 0x0000403D
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00005E40 File Offset: 0x00004040
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00005E43 File Offset: 0x00004043
		public override long Length
		{
			get
			{
				return (long)((ulong)this.reader.Length);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00005E51 File Offset: 0x00004051
		// (set) Token: 0x060001EE RID: 494 RVA: 0x00005E59 File Offset: 0x00004059
		public override long Position
		{
			get
			{
				return this.position;
			}
			set
			{
				this.position = value;
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00005E62 File Offset: 0x00004062
		public DataReaderStream(in DataReader reader)
		{
			this.reader = reader;
			this.position = (long)((ulong)reader.Position);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00005E83 File Offset: 0x00004083
		public override void Flush()
		{
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00005E85 File Offset: 0x00004085
		private bool CheckAndSetPosition()
		{
			if (this.position > (long)((ulong)this.reader.Length))
			{
				return false;
			}
			this.reader.Position = (uint)this.position;
			return true;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00005EB0 File Offset: 0x000040B0
		public override long Seek(long offset, SeekOrigin origin)
		{
			switch (origin)
			{
			case SeekOrigin.Begin:
				this.Position = offset;
				break;
			case SeekOrigin.Current:
				this.Position += offset;
				break;
			case SeekOrigin.End:
				this.Position = this.Length + offset;
				break;
			}
			return this.Position;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00005F00 File Offset: 0x00004100
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (!this.CheckAndSetPosition())
			{
				return 0;
			}
			int num = (int)Math.Min((uint)count, this.reader.BytesLeft);
			this.reader.ReadBytes(buffer, offset, num);
			this.Position += (long)num;
			return num;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00005F74 File Offset: 0x00004174
		public override int ReadByte()
		{
			if (!this.CheckAndSetPosition() || !this.reader.CanRead(1U))
			{
				return -1;
			}
			long num = this.Position;
			this.Position = num + 1L;
			return (int)this.reader.ReadByte();
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00005FB5 File Offset: 0x000041B5
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00005FBC File Offset: 0x000041BC
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000121 RID: 289
		private DataReader reader;

		// Token: 0x04000122 RID: 290
		private long position;
	}
}

using System;
using System.Diagnostics;
using System.Text;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002A8 RID: 680
	[DebuggerDisplay("O:{offset} L:{streamSize} {name}")]
	public sealed class StreamHeader : FileSection
	{
		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06001F32 RID: 7986 RVA: 0x0005FC24 File Offset: 0x0005DE24
		public uint Offset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06001F33 RID: 7987 RVA: 0x0005FC2C File Offset: 0x0005DE2C
		public uint StreamSize
		{
			get
			{
				return this.streamSize;
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06001F34 RID: 7988 RVA: 0x0005FC34 File Offset: 0x0005DE34
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x0005FC3C File Offset: 0x0005DE3C
		public StreamHeader(ref DataReader reader, bool verify)
		{
			bool flag;
			this..ctor(ref reader, verify, verify, CLRRuntimeReaderKind.CLR, out flag);
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x0005FC58 File Offset: 0x0005DE58
		internal StreamHeader(ref DataReader reader, bool throwOnError, bool verify, CLRRuntimeReaderKind runtime, out bool failedVerification)
		{
			failedVerification = false;
			base.SetStartOffset(ref reader);
			this.offset = reader.ReadUInt32();
			this.streamSize = reader.ReadUInt32();
			this.name = StreamHeader.ReadString(ref reader, 32, verify, ref failedVerification);
			base.SetEndoffset(ref reader);
			if (runtime == CLRRuntimeReaderKind.Mono)
			{
				if (this.offset > reader.Length)
				{
					this.offset = reader.Length;
				}
				this.streamSize = reader.Length - this.offset;
			}
			if (verify && this.offset + this.size < this.offset)
			{
				failedVerification = true;
			}
			if (throwOnError & failedVerification)
			{
				throw new BadImageFormatException("Invalid stream header");
			}
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x0005FD06 File Offset: 0x0005DF06
		internal StreamHeader(uint offset, uint streamSize, string name)
		{
			this.offset = offset;
			this.streamSize = streamSize;
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.name = name;
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x0005FD34 File Offset: 0x0005DF34
		private static string ReadString(ref DataReader reader, int maxLen, bool verify, ref bool failedVerification)
		{
			uint position = reader.Position;
			StringBuilder stringBuilder = new StringBuilder(maxLen);
			int i;
			for (i = 0; i < maxLen; i++)
			{
				byte b = reader.ReadByte();
				if (b == 0)
				{
					break;
				}
				stringBuilder.Append((char)b);
			}
			if (verify && i == maxLen)
			{
				failedVerification = true;
			}
			if (i != maxLen)
			{
				reader.Position = position + (uint)(i + 1 + 3 & -4);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000C92 RID: 3218
		private readonly uint offset;

		// Token: 0x04000C93 RID: 3219
		private readonly uint streamSize;

		// Token: 0x04000C94 RID: 3220
		private readonly string name;
	}
}

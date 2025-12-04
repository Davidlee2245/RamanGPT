using System;
using System.Collections.Generic;
using System.Text;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200026E RID: 622
	public sealed class MetadataHeader : FileSection
	{
		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x0005D620 File Offset: 0x0005B820
		public uint Signature
		{
			get
			{
				return this.signature;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001E3A RID: 7738 RVA: 0x0005D628 File Offset: 0x0005B828
		public ushort MajorVersion
		{
			get
			{
				return this.majorVersion;
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06001E3B RID: 7739 RVA: 0x0005D630 File Offset: 0x0005B830
		public ushort MinorVersion
		{
			get
			{
				return this.minorVersion;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06001E3C RID: 7740 RVA: 0x0005D638 File Offset: 0x0005B838
		public uint Reserved1
		{
			get
			{
				return this.reserved1;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06001E3D RID: 7741 RVA: 0x0005D640 File Offset: 0x0005B840
		public uint StringLength
		{
			get
			{
				return this.stringLength;
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001E3E RID: 7742 RVA: 0x0005D648 File Offset: 0x0005B848
		public string VersionString
		{
			get
			{
				return this.versionString;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001E3F RID: 7743 RVA: 0x0005D650 File Offset: 0x0005B850
		public FileOffset StorageHeaderOffset
		{
			get
			{
				return this.offset2ndPart;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06001E40 RID: 7744 RVA: 0x0005D658 File Offset: 0x0005B858
		public StorageFlags Flags
		{
			get
			{
				return this.flags;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06001E41 RID: 7745 RVA: 0x0005D660 File Offset: 0x0005B860
		public byte Reserved2
		{
			get
			{
				return this.reserved2;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001E42 RID: 7746 RVA: 0x0005D668 File Offset: 0x0005B868
		public ushort Streams
		{
			get
			{
				return this.streams;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06001E43 RID: 7747 RVA: 0x0005D670 File Offset: 0x0005B870
		public IList<StreamHeader> StreamHeaders
		{
			get
			{
				return this.streamHeaders;
			}
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x0005D678 File Offset: 0x0005B878
		public MetadataHeader(ref DataReader reader, bool verify) : this(ref reader, CLRRuntimeReaderKind.CLR, verify)
		{
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x0005D684 File Offset: 0x0005B884
		public MetadataHeader(ref DataReader reader, CLRRuntimeReaderKind runtime, bool verify)
		{
			base.SetStartOffset(ref reader);
			this.signature = reader.ReadUInt32();
			if (verify && this.signature != 1112167234U)
			{
				throw new BadImageFormatException("Invalid metadata header signature");
			}
			this.majorVersion = reader.ReadUInt16();
			this.minorVersion = reader.ReadUInt16();
			this.reserved1 = reader.ReadUInt32();
			this.stringLength = reader.ReadUInt32();
			this.versionString = MetadataHeader.ReadString(ref reader, this.stringLength, runtime);
			this.offset2ndPart = (FileOffset)reader.CurrentOffset;
			this.flags = (StorageFlags)reader.ReadByte();
			this.reserved2 = reader.ReadByte();
			this.streams = reader.ReadUInt16();
			this.streamHeaders = new StreamHeader[(int)this.streams];
			for (int i = 0; i < this.streamHeaders.Count; i++)
			{
				bool flag;
				StreamHeader streamHeader = new StreamHeader(ref reader, false, verify, runtime, ref flag);
				if (flag || (ulong)streamHeader.Offset + (ulong)streamHeader.StreamSize > (ulong)reader.EndOffset)
				{
					streamHeader = new StreamHeader(0U, 0U, "<invalid>");
				}
				this.streamHeaders[i] = streamHeader;
			}
			base.SetEndoffset(ref reader);
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x0005D7A8 File Offset: 0x0005B9A8
		private static string ReadString(ref DataReader reader, uint maxLength, CLRRuntimeReaderKind runtime)
		{
			ulong num = (ulong)reader.CurrentOffset + (ulong)maxLength;
			if (runtime == CLRRuntimeReaderKind.Mono)
			{
				num = (num + 3UL) / 4UL * 4UL;
			}
			if (num > (ulong)reader.EndOffset)
			{
				throw new BadImageFormatException("Invalid MD version string");
			}
			byte[] array = new byte[maxLength];
			uint num2;
			for (num2 = 0U; num2 < maxLength; num2 += 1U)
			{
				byte b = reader.ReadByte();
				if (b == 0)
				{
					break;
				}
				array[(int)num2] = b;
			}
			reader.CurrentOffset = (uint)num;
			return Encoding.UTF8.GetString(array, 0, (int)num2);
		}

		// Token: 0x04000BDF RID: 3039
		private readonly uint signature;

		// Token: 0x04000BE0 RID: 3040
		private readonly ushort majorVersion;

		// Token: 0x04000BE1 RID: 3041
		private readonly ushort minorVersion;

		// Token: 0x04000BE2 RID: 3042
		private readonly uint reserved1;

		// Token: 0x04000BE3 RID: 3043
		private readonly uint stringLength;

		// Token: 0x04000BE4 RID: 3044
		private readonly string versionString;

		// Token: 0x04000BE5 RID: 3045
		private readonly FileOffset offset2ndPart;

		// Token: 0x04000BE6 RID: 3046
		private readonly StorageFlags flags;

		// Token: 0x04000BE7 RID: 3047
		private readonly byte reserved2;

		// Token: 0x04000BE8 RID: 3048
		private readonly ushort streams;

		// Token: 0x04000BE9 RID: 3049
		private readonly IList<StreamHeader> streamHeaders;
	}
}

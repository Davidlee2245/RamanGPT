using System;
using System.Text;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001A6 RID: 422
	public sealed class PESection : ChunkList<IChunk>
	{
		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x0600172B RID: 5931 RVA: 0x000460CB File Offset: 0x000442CB
		// (set) Token: 0x0600172C RID: 5932 RVA: 0x000460D3 File Offset: 0x000442D3
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x0600172D RID: 5933 RVA: 0x000460DC File Offset: 0x000442DC
		// (set) Token: 0x0600172E RID: 5934 RVA: 0x000460E4 File Offset: 0x000442E4
		public uint Characteristics
		{
			get
			{
				return this.characteristics;
			}
			set
			{
				this.characteristics = value;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x000460ED File Offset: 0x000442ED
		public bool IsCode
		{
			get
			{
				return (this.characteristics & 32U) > 0U;
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001730 RID: 5936 RVA: 0x000460FB File Offset: 0x000442FB
		public bool IsInitializedData
		{
			get
			{
				return (this.characteristics & 64U) > 0U;
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001731 RID: 5937 RVA: 0x00046109 File Offset: 0x00044309
		public bool IsUninitializedData
		{
			get
			{
				return (this.characteristics & 128U) > 0U;
			}
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x0004611A File Offset: 0x0004431A
		public PESection(string name, uint characteristics)
		{
			this.name = name;
			this.characteristics = characteristics;
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x00046130 File Offset: 0x00044330
		public uint WriteHeaderTo(DataWriter writer, uint fileAlignment, uint sectionAlignment, uint rva)
		{
			uint virtualSize = base.GetVirtualSize();
			uint fileLength = base.GetFileLength();
			uint result = Utils.AlignUp(virtualSize, sectionAlignment);
			uint value = Utils.AlignUp(fileLength, fileAlignment);
			uint fileOffset = (uint)base.FileOffset;
			writer.WriteBytes(Encoding.UTF8.GetBytes(this.Name + "\0\0\0\0\0\0\0\0"), 0, 8);
			writer.WriteUInt32(virtualSize);
			writer.WriteUInt32(rva);
			writer.WriteUInt32(value);
			writer.WriteUInt32(fileOffset);
			writer.WriteInt32(0);
			writer.WriteInt32(0);
			writer.WriteUInt16(0);
			writer.WriteUInt16(0);
			writer.WriteUInt32(this.Characteristics);
			return result;
		}

		// Token: 0x040007D0 RID: 2000
		private string name;

		// Token: 0x040007D1 RID: 2001
		private uint characteristics;
	}
}

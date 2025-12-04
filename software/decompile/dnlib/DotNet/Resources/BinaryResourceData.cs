using System;
using System.IO;
using System.Runtime.Serialization;

namespace dnlib.DotNet.Resources
{
	// Token: 0x020001C4 RID: 452
	public sealed class BinaryResourceData : UserResourceData
	{
		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001869 RID: 6249 RVA: 0x0004D5AF File Offset: 0x0004B7AF
		public byte[] Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0004D5B7 File Offset: 0x0004B7B7
		public BinaryResourceData(UserResourceType type, byte[] data) : base(type)
		{
			this.data = data;
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x0004D5C7 File Offset: 0x0004B7C7
		public override void WriteData(BinaryWriter writer, IFormatter formatter)
		{
			writer.Write(this.data);
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x0004D5D8 File Offset: 0x0004B7D8
		public override string ToString()
		{
			return "Binary: Length: " + this.data.Length.ToString();
		}

		// Token: 0x040008A5 RID: 2213
		private byte[] data;
	}
}

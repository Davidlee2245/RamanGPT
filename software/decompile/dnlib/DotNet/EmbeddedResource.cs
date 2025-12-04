using System;
using dnlib.IO;

namespace dnlib.DotNet
{
	// Token: 0x02000114 RID: 276
	public sealed class EmbeddedResource : Resource
	{
		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00023CA9 File Offset: 0x00021EA9
		public uint Length
		{
			get
			{
				return this.resourceLength;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00023CB1 File Offset: 0x00021EB1
		public override ResourceType ResourceType
		{
			get
			{
				return ResourceType.Embedded;
			}
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x00023CB4 File Offset: 0x00021EB4
		public EmbeddedResource(UTF8String name, byte[] data, ManifestResourceAttributes flags = ManifestResourceAttributes.Private) : this(name, ByteArrayDataReaderFactory.Create(data, null), 0U, (uint)data.Length, flags)
		{
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x00023CC9 File Offset: 0x00021EC9
		public EmbeddedResource(UTF8String name, DataReaderFactory dataReaderFactory, uint offset, uint length, ManifestResourceAttributes flags = ManifestResourceAttributes.Private) : base(name, flags)
		{
			if (dataReaderFactory == null)
			{
				throw new ArgumentNullException("dataReaderFactory");
			}
			this.dataReaderFactory = dataReaderFactory;
			this.resourceStartOffset = offset;
			this.resourceLength = length;
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00023CF9 File Offset: 0x00021EF9
		public DataReader CreateReader()
		{
			return this.dataReaderFactory.CreateReader(this.resourceStartOffset, this.resourceLength);
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x00023D12 File Offset: 0x00021F12
		public override string ToString()
		{
			return string.Format("{0} - size: {1}", UTF8String.ToSystemStringOrEmpty(base.Name), this.resourceLength);
		}

		// Token: 0x04000468 RID: 1128
		private readonly DataReaderFactory dataReaderFactory;

		// Token: 0x04000469 RID: 1129
		private readonly uint resourceStartOffset;

		// Token: 0x0400046A RID: 1130
		private readonly uint resourceLength;
	}
}

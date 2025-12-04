using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x0200030B RID: 779
	[Export(typeof(HexBufferFactoryService))]
	internal sealed class HexBufferFactoryServiceImpl : HexBufferFactoryService
	{
		// Token: 0x14000084 RID: 132
		// (add) Token: 0x06001B04 RID: 6916 RVA: 0x0006ADB4 File Offset: 0x00068FB4
		// (remove) Token: 0x06001B05 RID: 6917 RVA: 0x0006ADEC File Offset: 0x00068FEC
		public override event EventHandler<HexBufferCreatedEventArgs> HexBufferCreated;

		// Token: 0x06001B06 RID: 6918 RVA: 0x0006AE21 File Offset: 0x00069021
		[ImportingConstructor]
		private HexBufferFactoryServiceImpl(HexBufferStreamFactoryService hexBufferStreamFactoryService)
		{
			this.hexBufferStreamFactoryService = hexBufferStreamFactoryService;
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x0006AE30 File Offset: 0x00069030
		public override HexBuffer Create(string filename, HexTags tags)
		{
			if (filename == null)
			{
				throw new ArgumentNullException("filename");
			}
			return this.Create(this.hexBufferStreamFactoryService.Create(filename), tags ?? base.DefaultFileTags, true);
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x0006AE5E File Offset: 0x0006905E
		public override HexBuffer Create(byte[] data, string name, HexTags tags)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			return this.Create(this.hexBufferStreamFactoryService.Create(data, name), tags ?? base.DefaultFileTags, true);
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x0006AE90 File Offset: 0x00069090
		public override HexBuffer Create(HexBufferStream stream, HexTags tags, bool disposeStream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (tags == null)
			{
				throw new ArgumentNullException("tags");
			}
			HexBufferImpl buffer = new HexBufferImpl(stream, tags, disposeStream);
			EventHandler<HexBufferCreatedEventArgs> hexBufferCreated = this.HexBufferCreated;
			if (hexBufferCreated != null)
			{
				hexBufferCreated(this, new HexBufferCreatedEventArgs(buffer));
			}
			return buffer;
		}

		// Token: 0x04000A15 RID: 2581
		private readonly HexBufferStreamFactoryService hexBufferStreamFactoryService;
	}
}

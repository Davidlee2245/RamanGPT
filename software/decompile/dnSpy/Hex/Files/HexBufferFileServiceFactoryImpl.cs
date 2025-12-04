using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Files;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Files
{
	// Token: 0x020003A4 RID: 932
	[Export(typeof(HexBufferFileServiceFactory))]
	internal sealed class HexBufferFileServiceFactoryImpl : HexBufferFileServiceFactory
	{
		// Token: 0x1400009B RID: 155
		// (add) Token: 0x06001FB0 RID: 8112 RVA: 0x0007C230 File Offset: 0x0007A430
		// (remove) Token: 0x06001FB1 RID: 8113 RVA: 0x0007C268 File Offset: 0x0007A468
		public override event EventHandler<BufferFileServiceCreatedEventArgs> BufferFileServiceCreated;

		// Token: 0x06001FB2 RID: 8114 RVA: 0x0007C29D File Offset: 0x0007A49D
		[ImportingConstructor]
		private HexBufferFileServiceFactoryImpl([ImportMany] IEnumerable<Lazy<StructureProviderFactory, IOrderable>> structureProviderFactories, [ImportMany] IEnumerable<Lazy<BufferFileHeadersProviderFactory>> bufferFileHeadersProviderFactories)
		{
			this.structureProviderFactories = Orderer.Order<StructureProviderFactory, IOrderable>(structureProviderFactories).ToArray<Lazy<StructureProviderFactory, IOrderable>>();
			this.bufferFileHeadersProviderFactories = bufferFileHeadersProviderFactories.ToArray<Lazy<BufferFileHeadersProviderFactory>>();
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x0007C2C4 File Offset: 0x0007A4C4
		public override HexBufferFileService Create(HexBuffer buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			HexBufferFileServiceImpl impl;
			if (buffer.Properties.TryGetProperty<HexBufferFileServiceImpl>(typeof(HexBufferFileServiceImpl), out impl))
			{
				return impl;
			}
			impl = new HexBufferFileServiceImpl(buffer, this.structureProviderFactories, this.bufferFileHeadersProviderFactories);
			buffer.Properties.AddProperty(typeof(HexBufferFileServiceImpl), impl);
			EventHandler<BufferFileServiceCreatedEventArgs> bufferFileServiceCreated = this.BufferFileServiceCreated;
			if (bufferFileServiceCreated != null)
			{
				bufferFileServiceCreated(this, new BufferFileServiceCreatedEventArgs(impl));
			}
			return impl;
		}

		// Token: 0x04000BBC RID: 3004
		private readonly Lazy<StructureProviderFactory, IOrderable>[] structureProviderFactories;

		// Token: 0x04000BBD RID: 3005
		private readonly Lazy<BufferFileHeadersProviderFactory>[] bufferFileHeadersProviderFactories;
	}
}

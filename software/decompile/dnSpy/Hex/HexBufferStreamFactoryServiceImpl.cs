using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000310 RID: 784
	[Export(typeof(HexBufferStreamFactoryService))]
	internal sealed class HexBufferStreamFactoryServiceImpl : HexBufferStreamFactoryService
	{
		// Token: 0x06001B8A RID: 7050 RVA: 0x0006D107 File Offset: 0x0006B307
		public override HexBufferStream Create(byte[] data, string name)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return new ByteArrayHexBufferStream(data, name);
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x0006D12C File Offset: 0x0006B32C
		public override HexCachedBufferStream CreateCached(HexSimpleBufferStream simpleStream, bool disposeStream)
		{
			if (simpleStream == null)
			{
				throw new ArgumentNullException("simpleStream");
			}
			return new HexCachedBufferStreamImpl(simpleStream, disposeStream);
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x0006D143 File Offset: 0x0006B343
		public override HexSimpleBufferStream CreateSimpleProcessStream(IntPtr hProcess, string name, bool isReadOnly, bool isVolatile)
		{
			return new HexProcessSimpleBufferStream(hProcess, name, isReadOnly, isVolatile);
		}
	}
}

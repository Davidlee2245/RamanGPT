using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.HexGroups
{
	// Token: 0x02000383 RID: 899
	[Export(typeof(HexEditorFactoryServiceListener))]
	internal sealed class HexEditorFactoryServiceListenerImpl : HexEditorFactoryServiceListener
	{
		// Token: 0x06001ED2 RID: 7890 RVA: 0x00078167 File Offset: 0x00076367
		[ImportingConstructor]
		private HexEditorFactoryServiceListenerImpl(HexViewOptionsGroupServiceImpl hexViewOptionsGroupServiceImpl)
		{
			this.hexViewOptionsGroupServiceImpl = hexViewOptionsGroupServiceImpl;
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x00078176 File Offset: 0x00076376
		public override void HexViewCreated(WpfHexView hexView)
		{
			this.hexViewOptionsGroupServiceImpl.HexViewCreated(hexView);
		}

		// Token: 0x04000B36 RID: 2870
		private readonly HexViewOptionsGroupServiceImpl hexViewOptionsGroupServiceImpl;
	}
}

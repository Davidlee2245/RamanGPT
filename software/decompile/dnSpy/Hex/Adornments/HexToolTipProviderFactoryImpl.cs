using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Adornments;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Adornments
{
	// Token: 0x020004F6 RID: 1270
	[Export(typeof(HexToolTipProviderFactory))]
	internal sealed class HexToolTipProviderFactoryImpl : HexToolTipProviderFactory
	{
		// Token: 0x0600291C RID: 10524 RVA: 0x000AA1FC File Offset: 0x000A83FC
		public override HexToolTipProvider GetToolTipProvider(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			WpfHexView wpfHexView = hexView as WpfHexView;
			if (wpfHexView == null)
			{
				throw new ArgumentException();
			}
			return wpfHexView.Properties.GetOrCreateSingletonProperty<HexToolTipProviderImpl>(typeof(HexToolTipProviderImpl), () => new HexToolTipProviderImpl(wpfHexView));
		}
	}
}

using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Intellisense;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000368 RID: 872
	[Export(typeof(HexIntellisenseSessionStackMapService))]
	internal sealed class HexIntellisenseSessionStackMapServiceImpl : HexIntellisenseSessionStackMapService
	{
		// Token: 0x06001E22 RID: 7714 RVA: 0x00075DFC File Offset: 0x00073FFC
		public override HexIntellisenseSessionStack GetStackForHexView(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			WpfHexView wpfHexView = hexView as WpfHexView;
			if (wpfHexView == null)
			{
				throw new InvalidOperationException();
			}
			return hexView.Properties.GetOrCreateSingletonProperty<HexIntellisenseSessionStackImpl>(typeof(HexIntellisenseSessionStackImpl), () => new HexIntellisenseSessionStackImpl(wpfHexView));
		}
	}
}

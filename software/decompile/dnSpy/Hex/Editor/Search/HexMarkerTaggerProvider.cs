using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x02000482 RID: 1154
	[Export(typeof(HexViewTaggerProvider))]
	[TextViewRole("hex-Interactive")]
	[HexTagType(typeof(HexMarkerTag))]
	internal sealed class HexMarkerTaggerProvider : HexViewTaggerProvider
	{
		// Token: 0x060026AA RID: 9898 RVA: 0x000A2F16 File Offset: 0x000A1116
		[ImportingConstructor]
		private HexMarkerTaggerProvider(HexViewSearchServiceProvider hexViewSearchServiceProvider)
		{
			this.hexViewSearchServiceProvider = hexViewSearchServiceProvider;
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x000A2F28 File Offset: 0x000A1128
		public override IHexTagger<T> CreateTagger<T>(HexView hexView, HexBuffer buffer)
		{
			WpfHexView wpfHexView = hexView as WpfHexView;
			if (wpfHexView == null)
			{
				return null;
			}
			return wpfHexView.Properties.GetOrCreateSingletonProperty<HexMarkerTagger>(typeof(HexMarkerTagger), () => new HexMarkerTagger(this.hexViewSearchServiceProvider, wpfHexView)) as HexTagger<T>;
		}

		// Token: 0x04000F0B RID: 3851
		private readonly HexViewSearchServiceProvider hexViewSearchServiceProvider;
	}
}

using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000108 RID: 264
	internal interface IGlyphTextMarkerServiceImpl : IGlyphTextMarkerService
	{
		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060008DC RID: 2268
		IViewTagAggregatorFactoryService ViewTagAggregatorFactoryService { get; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060008DD RID: 2269
		IEditorFormatMapService EditorFormatMapService { get; }

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060008DE RID: 2270
		IEnumerable<IGlyphTextMarkerImpl> AllMarkers { get; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060008DF RID: 2271
		Lazy<IGlyphTextMarkerMouseProcessorProvider, IGlyphTextMarkerMouseProcessorProviderMetadata>[] GlyphTextMarkerMouseProcessorProviders { get; }

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060008E0 RID: 2272
		// (remove) Token: 0x060008E1 RID: 2273
		event EventHandler<GlyphTextMarkerAddedEventArgs> MarkerAdded;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060008E2 RID: 2274
		// (remove) Token: 0x060008E3 RID: 2275
		event EventHandler<GlyphTextMarkerRemovedEventArgs> MarkerRemoved;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060008E4 RID: 2276
		// (remove) Token: 0x060008E5 RID: 2277
		event EventHandler<GlyphTextMarkersRemovedEventArgs> MarkersRemoved;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x060008E6 RID: 2278
		// (remove) Token: 0x060008E7 RID: 2279
		event EventHandler<GetGlyphTextMarkerAndSpanEventArgs> GetGlyphTextMarkerAndSpan;
	}
}

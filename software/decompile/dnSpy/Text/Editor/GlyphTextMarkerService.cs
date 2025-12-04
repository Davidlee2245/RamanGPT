using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Metadata;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000F2 RID: 242
	[Export(typeof(IGlyphTextMarkerService))]
	[Export(typeof(IGlyphTextMarkerServiceImpl))]
	internal sealed class GlyphTextMarkerService : IGlyphTextMarkerServiceImpl, IGlyphTextMarkerService
	{
		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000837 RID: 2103 RVA: 0x00025730 File Offset: 0x00023930
		// (remove) Token: 0x06000838 RID: 2104 RVA: 0x00025768 File Offset: 0x00023968
		public event EventHandler<GlyphTextMarkerAddedEventArgs> MarkerAdded;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000839 RID: 2105 RVA: 0x000257A0 File Offset: 0x000239A0
		// (remove) Token: 0x0600083A RID: 2106 RVA: 0x000257D8 File Offset: 0x000239D8
		public event EventHandler<GlyphTextMarkerRemovedEventArgs> MarkerRemoved;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x0600083B RID: 2107 RVA: 0x00025810 File Offset: 0x00023A10
		// (remove) Token: 0x0600083C RID: 2108 RVA: 0x00025848 File Offset: 0x00023A48
		public event EventHandler<GlyphTextMarkersRemovedEventArgs> MarkersRemoved;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x0600083D RID: 2109 RVA: 0x00025880 File Offset: 0x00023A80
		// (remove) Token: 0x0600083E RID: 2110 RVA: 0x000258B8 File Offset: 0x00023AB8
		public event EventHandler<GetGlyphTextMarkerAndSpanEventArgs> GetGlyphTextMarkerAndSpan;

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x000258ED File Offset: 0x00023AED
		public IViewTagAggregatorFactoryService ViewTagAggregatorFactoryService { get; }

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x000258F5 File Offset: 0x00023AF5
		public IEditorFormatMapService EditorFormatMapService { get; }

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x000258FD File Offset: 0x00023AFD
		public IEnumerable<IGlyphTextMarkerImpl> AllMarkers
		{
			get
			{
				return this.glyphTextMarkers;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x00025905 File Offset: 0x00023B05
		public Lazy<IGlyphTextMarkerMouseProcessorProvider, IGlyphTextMarkerMouseProcessorProviderMetadata>[] GlyphTextMarkerMouseProcessorProviders { get; }

		// Token: 0x06000843 RID: 2115 RVA: 0x0002590D File Offset: 0x00023B0D
		[ImportingConstructor]
		private GlyphTextMarkerService(IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IEditorFormatMapService editorFormatMapService, [ImportMany] IEnumerable<Lazy<IGlyphTextMarkerMouseProcessorProvider, IGlyphTextMarkerMouseProcessorProviderMetadata>> glyphTextMarkerMouseProcessorProviders)
		{
			this.ViewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			this.EditorFormatMapService = editorFormatMapService;
			this.glyphTextMarkers = new HashSet<IGlyphTextMarkerImpl>();
			this.GlyphTextMarkerMouseProcessorProviders = Orderer.Order<IGlyphTextMarkerMouseProcessorProvider, IGlyphTextMarkerMouseProcessorProviderMetadata>(glyphTextMarkerMouseProcessorProviders).ToArray<Lazy<IGlyphTextMarkerMouseProcessorProvider, IGlyphTextMarkerMouseProcessorProviderMetadata>>();
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00025940 File Offset: 0x00023B40
		IGlyphTextMethodMarker IGlyphTextMarkerService.AddMarker(ModuleTokenId tokenId, uint ilOffset, ImageReference? glyphImage, string markerTypeName, string selectedMarkerTypeName, IClassificationType classificationType, int zIndex, object tag, IGlyphTextMarkerHandler handler, Func<ITextView, bool> textViewFilter)
		{
			return this.AddMarker(tokenId.Module, tokenId.Token, ilOffset, glyphImage, markerTypeName, selectedMarkerTypeName, classificationType, zIndex, tag, handler, textViewFilter);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00025974 File Offset: 0x00023B74
		private IGlyphTextMethodMarker AddMarker(ModuleId module, uint token, uint ilOffset, ImageReference? glyphImage, string markerTypeName, string selectedMarkerTypeName, IClassificationType classificationType, int zIndex, object tag, IGlyphTextMarkerHandler handler, Func<ITextView, bool> textViewFilter)
		{
			GlyphTextMarkerService.GlyphTextMethodMarker marker = new GlyphTextMarkerService.GlyphTextMethodMarker(module, token, ilOffset, glyphImage, markerTypeName, selectedMarkerTypeName, classificationType, zIndex, tag, handler, textViewFilter);
			this.glyphTextMarkers.Add(marker);
			EventHandler<GlyphTextMarkerAddedEventArgs> markerAdded = this.MarkerAdded;
			if (markerAdded != null)
			{
				markerAdded(this, new GlyphTextMarkerAddedEventArgs(marker));
			}
			return marker;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x000259C0 File Offset: 0x00023BC0
		private IGlyphTextDotNetTokenMarker AddMarker(ModuleId module, uint token, ImageReference? glyphImage, string markerTypeName, string selectedMarkerTypeName, IClassificationType classificationType, int zIndex, object tag, IGlyphTextMarkerHandler handler, Func<ITextView, bool> textViewFilter)
		{
			GlyphTextMarkerService.GlyphTextDotNetTokenMarker marker = new GlyphTextMarkerService.GlyphTextDotNetTokenMarker(module, token, glyphImage, markerTypeName, selectedMarkerTypeName, classificationType, zIndex, tag, handler, textViewFilter);
			this.glyphTextMarkers.Add(marker);
			EventHandler<GlyphTextMarkerAddedEventArgs> markerAdded = this.MarkerAdded;
			if (markerAdded != null)
			{
				markerAdded(this, new GlyphTextMarkerAddedEventArgs(marker));
			}
			return marker;
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00025A0C File Offset: 0x00023C0C
		public IGlyphTextMarker AddMarker(GlyphTextMarkerLocationInfo location, ImageReference? glyphImage, string markerTypeName, string selectedMarkerTypeName, IClassificationType classificationType, int zIndex, object tag, IGlyphTextMarkerHandler handler, Func<ITextView, bool> textViewFilter)
		{
			if (location == null)
			{
				throw new ArgumentNullException("location");
			}
			DotNetMethodBodyGlyphTextMarkerLocationInfo bodyLoc = location as DotNetMethodBodyGlyphTextMarkerLocationInfo;
			if (bodyLoc != null)
			{
				return this.AddMarker(bodyLoc.Module, bodyLoc.Token, bodyLoc.ILOffset, glyphImage, markerTypeName, selectedMarkerTypeName, classificationType, zIndex, tag, handler, textViewFilter);
			}
			DotNetTokenGlyphTextMarkerLocationInfo tokenLoc = location as DotNetTokenGlyphTextMarkerLocationInfo;
			if (tokenLoc == null)
			{
				throw new InvalidOperationException();
			}
			return this.AddMarker(tokenLoc.Module, tokenLoc.Token, glyphImage, markerTypeName, selectedMarkerTypeName, classificationType, zIndex, tag, handler, textViewFilter);
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00025A8C File Offset: 0x00023C8C
		public void Remove(IGlyphTextMarker marker)
		{
			if (marker == null)
			{
				throw new ArgumentNullException("marker");
			}
			IGlyphTextMarkerImpl markerImpl = (IGlyphTextMarkerImpl)marker;
			this.glyphTextMarkers.Remove(markerImpl);
			EventHandler<GlyphTextMarkerRemovedEventArgs> markerRemoved = this.MarkerRemoved;
			if (markerRemoved == null)
			{
				return;
			}
			markerRemoved(this, new GlyphTextMarkerRemovedEventArgs(markerImpl));
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00025AD4 File Offset: 0x00023CD4
		public void Remove(IEnumerable<IGlyphTextMarker> markers)
		{
			if (markers == null)
			{
				throw new ArgumentNullException("markers");
			}
			HashSet<IGlyphTextMarkerImpl> hash = new HashSet<IGlyphTextMarkerImpl>();
			foreach (IGlyphTextMarker i in markers)
			{
				hash.Add((IGlyphTextMarkerImpl)i);
			}
			if (hash.Count == 0)
			{
				return;
			}
			foreach (IGlyphTextMarkerImpl j in hash)
			{
				this.glyphTextMarkers.Remove(j);
			}
			EventHandler<GlyphTextMarkersRemovedEventArgs> markersRemoved = this.MarkersRemoved;
			if (markersRemoved == null)
			{
				return;
			}
			markersRemoved(this, new GlyphTextMarkersRemovedEventArgs(hash));
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00025B9C File Offset: 0x00023D9C
		public GlyphTextMarkerAndSpan[] GetMarkers(ITextView textView, SnapshotSpan span)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (textView.TextSnapshot != span.Snapshot)
			{
				throw new ArgumentException();
			}
			GetGlyphTextMarkerAndSpanEventArgs e = new GetGlyphTextMarkerAndSpanEventArgs(textView, span);
			EventHandler<GetGlyphTextMarkerAndSpanEventArgs> getGlyphTextMarkerAndSpan = this.GetGlyphTextMarkerAndSpan;
			if (getGlyphTextMarkerAndSpan != null)
			{
				getGlyphTextMarkerAndSpan(this, e);
			}
			return e.Result ?? Array.Empty<GlyphTextMarkerAndSpan>();
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00025BF6 File Offset: 0x00023DF6
		public void SetDotNetSpanMap(ITextView textView, IDotNetSpanMap map)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			IGlyphTextViewMarkerService glyphTextViewMarkerService = GlyphTextViewMarkerService.TryGet(textView);
			if (glyphTextViewMarkerService == null)
			{
				return;
			}
			glyphTextViewMarkerService.SetDotNetSpanMap(map);
		}

		// Token: 0x040002B6 RID: 694
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("dnSpy-GlyphTextMarker")]
		[Order(After = "dnSpy-BottomLayer", Before = "dnSpy-TopLayer")]
		[Order(Before = "SelectionAndProvisionHighlight", After = "Outlining")]
		[Order(Before = "TextMarker")]
		private static AdornmentLayerDefinition glyphTextMarkerAdornmentLayerDefinition;

		// Token: 0x040002BA RID: 698
		private readonly HashSet<IGlyphTextMarkerImpl> glyphTextMarkers;

		// Token: 0x020007D2 RID: 2002
		private sealed class NullGlyphTextMarkerHandler : IGlyphTextMarkerHandler
		{
			// Token: 0x17001036 RID: 4150
			// (get) Token: 0x06003B86 RID: 15238 RVA: 0x000E6A03 File Offset: 0x000E4C03
			IGlyphTextMarkerHandlerMouseProcessor IGlyphTextMarkerHandler.MouseProcessor
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06003B87 RID: 15239 RVA: 0x000E6A06 File Offset: 0x000E4C06
			FrameworkElement IGlyphTextMarkerHandler.GetPopupContent(IGlyphTextMarkerHandlerContext context, IGlyphTextMarker marker)
			{
				return null;
			}

			// Token: 0x06003B88 RID: 15240 RVA: 0x000E6A09 File Offset: 0x000E4C09
			GlyphTextMarkerToolTip IGlyphTextMarkerHandler.GetToolTipContent(IGlyphTextMarkerHandlerContext context, IGlyphTextMarker marker)
			{
				return null;
			}

			// Token: 0x06003B89 RID: 15241 RVA: 0x000E6A0C File Offset: 0x000E4C0C
			IEnumerable<GuidObject> IGlyphTextMarkerHandler.GetContextMenuObjects(IGlyphTextMarkerHandlerContext context, IGlyphTextMarker marker, Point marginRelativePoint)
			{
				yield break;
			}

			// Token: 0x04001827 RID: 6183
			public static readonly GlyphTextMarkerService.NullGlyphTextMarkerHandler Instance = new GlyphTextMarkerService.NullGlyphTextMarkerHandler();
		}

		// Token: 0x020007D3 RID: 2003
		private sealed class GlyphTextMethodMarker : IGlyphTextMethodMarkerImpl, IGlyphTextMethodMarker, IGlyphTextMarker, IGlyphTextMarkerImpl
		{
			// Token: 0x17001037 RID: 4151
			// (get) Token: 0x06003B8C RID: 15244 RVA: 0x000E6A29 File Offset: 0x000E4C29
			public ImageReference? GlyphImageReference { get; }

			// Token: 0x17001038 RID: 4152
			// (get) Token: 0x06003B8D RID: 15245 RVA: 0x000E6A31 File Offset: 0x000E4C31
			public string MarkerTypeName { get; }

			// Token: 0x17001039 RID: 4153
			// (get) Token: 0x06003B8E RID: 15246 RVA: 0x000E6A39 File Offset: 0x000E4C39
			public string SelectedMarkerTypeName { get; }

			// Token: 0x1700103A RID: 4154
			// (get) Token: 0x06003B8F RID: 15247 RVA: 0x000E6A41 File Offset: 0x000E4C41
			public IClassificationType ClassificationType { get; }

			// Token: 0x1700103B RID: 4155
			// (get) Token: 0x06003B90 RID: 15248 RVA: 0x000E6A49 File Offset: 0x000E4C49
			public int ZIndex { get; }

			// Token: 0x1700103C RID: 4156
			// (get) Token: 0x06003B91 RID: 15249 RVA: 0x000E6A51 File Offset: 0x000E4C51
			public object Tag { get; }

			// Token: 0x1700103D RID: 4157
			// (get) Token: 0x06003B92 RID: 15250 RVA: 0x000E6A59 File Offset: 0x000E4C59
			public IGlyphTextMarkerHandler Handler { get; }

			// Token: 0x1700103E RID: 4158
			// (get) Token: 0x06003B93 RID: 15251 RVA: 0x000E6A61 File Offset: 0x000E4C61
			public Func<ITextView, bool> TextViewFilter { get; }

			// Token: 0x1700103F RID: 4159
			// (get) Token: 0x06003B94 RID: 15252 RVA: 0x000E6A69 File Offset: 0x000E4C69
			public ModuleTokenId Method { get; }

			// Token: 0x17001040 RID: 4160
			// (get) Token: 0x06003B95 RID: 15253 RVA: 0x000E6A71 File Offset: 0x000E4C71
			public uint ILOffset { get; }

			// Token: 0x06003B96 RID: 15254 RVA: 0x000E6A7C File Offset: 0x000E4C7C
			public GlyphTextMethodMarker(ModuleId module, uint token, uint ilOffset, ImageReference? glyphImage, string markerTypeName, string selectedMarkerTypeName, IClassificationType classificationType, int zIndex, object tag, IGlyphTextMarkerHandler handler, Func<ITextView, bool> textViewFilter)
			{
				this.Method = new ModuleTokenId(module, token);
				this.ILOffset = ilOffset;
				this.GlyphImageReference = ((glyphImage == null || glyphImage.Value.IsDefault) ? null : glyphImage);
				this.MarkerTypeName = markerTypeName;
				this.SelectedMarkerTypeName = selectedMarkerTypeName;
				this.ClassificationType = classificationType;
				this.ZIndex = zIndex;
				this.Tag = tag;
				this.Handler = (handler ?? GlyphTextMarkerService.NullGlyphTextMarkerHandler.Instance);
				this.TextViewFilter = (textViewFilter ?? GlyphTextMarkerService.GlyphTextMethodMarker.defaultTextViewFilter);
			}

			// Token: 0x04001832 RID: 6194
			private static readonly Func<ITextView, bool> defaultTextViewFilter = (ITextView a) => true;
		}

		// Token: 0x020007D4 RID: 2004
		private sealed class GlyphTextDotNetTokenMarker : IGlyphTextDotNetTokenMarkerImpl, IGlyphTextDotNetTokenMarker, IGlyphTextMarker, IGlyphTextMarkerImpl
		{
			// Token: 0x17001041 RID: 4161
			// (get) Token: 0x06003B98 RID: 15256 RVA: 0x000E6B31 File Offset: 0x000E4D31
			public ImageReference? GlyphImageReference { get; }

			// Token: 0x17001042 RID: 4162
			// (get) Token: 0x06003B99 RID: 15257 RVA: 0x000E6B39 File Offset: 0x000E4D39
			public string MarkerTypeName { get; }

			// Token: 0x17001043 RID: 4163
			// (get) Token: 0x06003B9A RID: 15258 RVA: 0x000E6B41 File Offset: 0x000E4D41
			public string SelectedMarkerTypeName { get; }

			// Token: 0x17001044 RID: 4164
			// (get) Token: 0x06003B9B RID: 15259 RVA: 0x000E6B49 File Offset: 0x000E4D49
			public IClassificationType ClassificationType { get; }

			// Token: 0x17001045 RID: 4165
			// (get) Token: 0x06003B9C RID: 15260 RVA: 0x000E6B51 File Offset: 0x000E4D51
			public int ZIndex { get; }

			// Token: 0x17001046 RID: 4166
			// (get) Token: 0x06003B9D RID: 15261 RVA: 0x000E6B59 File Offset: 0x000E4D59
			public object Tag { get; }

			// Token: 0x17001047 RID: 4167
			// (get) Token: 0x06003B9E RID: 15262 RVA: 0x000E6B61 File Offset: 0x000E4D61
			public IGlyphTextMarkerHandler Handler { get; }

			// Token: 0x17001048 RID: 4168
			// (get) Token: 0x06003B9F RID: 15263 RVA: 0x000E6B69 File Offset: 0x000E4D69
			public Func<ITextView, bool> TextViewFilter { get; }

			// Token: 0x17001049 RID: 4169
			// (get) Token: 0x06003BA0 RID: 15264 RVA: 0x000E6B71 File Offset: 0x000E4D71
			public ModuleId Module { get; }

			// Token: 0x1700104A RID: 4170
			// (get) Token: 0x06003BA1 RID: 15265 RVA: 0x000E6B79 File Offset: 0x000E4D79
			public uint Token { get; }

			// Token: 0x06003BA2 RID: 15266 RVA: 0x000E6B84 File Offset: 0x000E4D84
			public GlyphTextDotNetTokenMarker(ModuleId module, uint token, ImageReference? glyphImage, string markerTypeName, string selectedMarkerTypeName, IClassificationType classificationType, int zIndex, object tag, IGlyphTextMarkerHandler handler, Func<ITextView, bool> textViewFilter)
			{
				this.Module = module;
				this.Token = token;
				this.GlyphImageReference = ((glyphImage == null || glyphImage.Value.IsDefault) ? null : glyphImage);
				this.MarkerTypeName = markerTypeName;
				this.SelectedMarkerTypeName = selectedMarkerTypeName;
				this.ClassificationType = classificationType;
				this.ZIndex = zIndex;
				this.Tag = tag;
				this.Handler = (handler ?? GlyphTextMarkerService.NullGlyphTextMarkerHandler.Instance);
				this.TextViewFilter = (textViewFilter ?? GlyphTextMarkerService.GlyphTextDotNetTokenMarker.defaultTextViewFilter);
			}

			// Token: 0x0400183D RID: 6205
			private static readonly Func<ITextView, bool> defaultTextViewFilter = (ITextView a) => true;
		}
	}
}

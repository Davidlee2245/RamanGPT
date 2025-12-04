using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Tagging;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Menus;
using dnSpy.Hex.MEF;
using dnSpy.Text.Editor;
using dnSpy.Text.WPF;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000431 RID: 1073
	internal sealed class HexGlyphMargin : WpfHexViewMargin
	{
		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06002408 RID: 9224 RVA: 0x00095D9C File Offset: 0x00093F9C
		public override bool Enabled
		{
			get
			{
				return this.wpfHexViewHost.HexView.Options.IsGlyphMarginEnabled();
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06002409 RID: 9225 RVA: 0x00095DB3 File Offset: 0x00093FB3
		public override double MarginSize
		{
			get
			{
				return this.canvas.ActualWidth;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x0600240A RID: 9226 RVA: 0x00095DC0 File Offset: 0x00093FC0
		public override FrameworkElement VisualElement
		{
			get
			{
				return this.canvas;
			}
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x00095DC8 File Offset: 0x00093FC8
		public HexGlyphMargin(IMenuService menuService, WpfHexViewHost wpfHexViewHost, HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService, HexEditorFormatMapService editorFormatMapService, Lazy<HexGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>[] glyphMouseProcessorProviders, Lazy<HexGlyphFactoryProvider, IGlyphMetadata>[] glyphFactoryProviders, HexMarginContextMenuService marginContextMenuHandlerProviderService)
		{
			if (menuService == null)
			{
				throw new ArgumentNullException("menuService");
			}
			this.canvas = new Canvas();
			this.glyphFactories = new Dictionary<Type, HexGlyphMargin.GlyphFactoryInfo>();
			this.childCanvases = Array.Empty<Canvas>();
			if (wpfHexViewHost == null)
			{
				throw new ArgumentNullException("wpfHexViewHost");
			}
			this.wpfHexViewHost = wpfHexViewHost;
			if (viewTagAggregatorFactoryService == null)
			{
				throw new ArgumentNullException("viewTagAggregatorFactoryService");
			}
			this.viewTagAggregatorFactoryService = viewTagAggregatorFactoryService;
			if (editorFormatMapService == null)
			{
				throw new ArgumentNullException("editorFormatMapService");
			}
			this.editorFormatMapService = editorFormatMapService;
			if (glyphMouseProcessorProviders == null)
			{
				throw new ArgumentNullException("glyphMouseProcessorProviders");
			}
			this.lazyGlyphMouseProcessorProviders = glyphMouseProcessorProviders;
			if (glyphFactoryProviders == null)
			{
				throw new ArgumentNullException("glyphFactoryProviders");
			}
			this.lazyGlyphFactoryProviders = glyphFactoryProviders;
			Binding binding = new Binding
			{
				Path = new PropertyPath(Panel.BackgroundProperty),
				Source = this.canvas
			};
			this.canvas.SetBinding(DsImage.BackgroundBrushProperty, binding);
			wpfHexViewHost.HexView.Options.OptionChanged += this.Options_OptionChanged;
			wpfHexViewHost.HexView.ZoomLevelChanged += this.HexView_ZoomLevelChanged;
			this.canvas.IsVisibleChanged += this.GlyphMargin_IsVisibleChanged;
			this.UpdateVisibility();
			this.canvas.Width = 17.0;
			this.canvas.ClipToBounds = true;
			menuService.InitializeContextMenu(this.VisualElement, new Guid(MenuConstants.GUIDOBJ_GLYPHMARGIN_GUID), marginContextMenuHandlerProviderService.Create(wpfHexViewHost, this, "hex-Glyph"), null, new Guid?(new Guid("53F9F2FF-5AF8-4FC6-B849-74AB88EFB367")));
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x00095F54 File Offset: 0x00094154
		private void UpdateVisibility()
		{
			this.canvas.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x00095F6D File Offset: 0x0009416D
		private void HexView_ZoomLevelChanged(object sender, ZoomLevelChangedEventArgs e)
		{
			this.canvas.LayoutTransform = e.ZoomTransform;
			DsImage.SetZoom(this.canvas, e.NewZoomLevel / 100.0);
		}

		// Token: 0x0600240E RID: 9230 RVA: 0x00095F9B File Offset: 0x0009419B
		public override HexViewMargin GetHexViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals(marginName, "hex-Glyph"))
			{
				return null;
			}
			return this;
		}

		// Token: 0x0600240F RID: 9231 RVA: 0x00095FB2 File Offset: 0x000941B2
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "HexViewHost/GlyphMargin")
			{
				this.UpdateVisibility();
			}
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x00095FCC File Offset: 0x000941CC
		private HexMouseProcessor[] CreateMouseProcessors()
		{
			List<HexMouseProcessor> list = new List<HexMouseProcessor>();
			Lazy<HexGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>[] array = this.lazyGlyphMouseProcessorProviders;
			int i = 0;
			while (i < array.Length)
			{
				Lazy<HexGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata> lazy = array[i];
				if (lazy.Metadata.GlyphMargins == null || !lazy.Metadata.GlyphMargins.Any<string>())
				{
					goto IL_65;
				}
				if (lazy.Metadata.GlyphMargins.Any((string a) => StringComparer.OrdinalIgnoreCase.Equals(a, "HexGlyphMargin")))
				{
					goto IL_65;
				}
				IL_85:
				i++;
				continue;
				IL_65:
				HexMouseProcessor mouseProcessor = lazy.Value.GetAssociatedMouseProcessor(this.wpfHexViewHost, this);
				if (mouseProcessor != null)
				{
					list.Add(mouseProcessor);
					goto IL_85;
				}
				goto IL_85;
			}
			return list.ToArray();
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x00096070 File Offset: 0x00094270
		private void InitializeGlyphFactories()
		{
			Dictionary<HexGlyphFactoryProvider, HexGlyphFactory> oldFactories = new Dictionary<HexGlyphFactoryProvider, HexGlyphFactory>();
			foreach (HexGlyphMargin.GlyphFactoryInfo info in this.glyphFactories.Values)
			{
				oldFactories[info.FactoryProvider] = info.Factory;
			}
			this.glyphFactories.Clear();
			bool newFactory = false;
			int order = 0;
			foreach (Lazy<HexGlyphFactoryProvider, IGlyphMetadata> lazy in this.lazyGlyphFactoryProviders)
			{
				HexGlyphFactory glyphFactory = null;
				foreach (Type type in lazy.Metadata.TagTypes)
				{
					if (type == null)
					{
						break;
					}
					if (!this.glyphFactories.ContainsKey(type) && typeof(HexGlyphTag).IsAssignableFrom(type))
					{
						if (glyphFactory == null)
						{
							if (oldFactories.TryGetValue(lazy.Value, out glyphFactory))
							{
								oldFactories.Remove(lazy.Value);
							}
							else
							{
								glyphFactory = lazy.Value.GetGlyphFactory(this.wpfHexViewHost.HexView, this);
								if (glyphFactory == null)
								{
									break;
								}
								newFactory = true;
							}
						}
						this.glyphFactories.Add(type, new HexGlyphMargin.GlyphFactoryInfo(order++, glyphFactory, lazy.Value));
					}
				}
			}
			foreach (HexGlyphFactory hexGlyphFactory in oldFactories.Values)
			{
				IDisposable disposable = hexGlyphFactory as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			if (newFactory || oldFactories.Count != 0)
			{
				this.childCanvases = (from a in this.glyphFactories.Values
				orderby a.Order
				select a.Canvas).ToArray<Canvas>();
				this.iconCanvas.Children.Clear();
				foreach (Canvas c in this.childCanvases)
				{
					this.iconCanvas.Children.Add(c);
				}
				this.RefreshEverything();
			}
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x000962F4 File Offset: 0x000944F4
		private void Initialize()
		{
			if (this.mouseProcessorCollection != null)
			{
				return;
			}
			this.iconCanvas = new Canvas
			{
				Background = Brushes.Transparent
			};
			this.canvas.Children.Add(this.iconCanvas);
			this.mouseProcessorCollection = new HexMouseProcessorCollection(this.VisualElement, null, new DefaultHexMouseProcessor(), this.CreateMouseProcessors(), null);
			this.lineInfos = new Dictionary<object, HexGlyphMargin.LineInfo>();
			this.tagAggregator = this.viewTagAggregatorFactoryService.CreateTagAggregator<HexGlyphTag>(this.wpfHexViewHost.HexView);
			this.editorFormatMap = this.editorFormatMapService.GetEditorFormatMap(this.wpfHexViewHost.HexView);
			this.InitializeGlyphFactories();
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x000963A0 File Offset: 0x000945A0
		private void GlyphMargin_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (this.canvas.Visibility == Visibility.Visible && !this.wpfHexViewHost.IsClosed)
			{
				this.Initialize();
				this.RegisterEvents();
				this.UpdateBackground();
				Canvas.SetTop(this.iconCanvas, -this.wpfHexViewHost.HexView.ViewportTop);
				this.RefreshEverything();
				return;
			}
			this.UnregisterEvents();
			Dictionary<object, HexGlyphMargin.LineInfo> dictionary = this.lineInfos;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			Canvas[] array = this.childCanvases;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Children.Clear();
			}
		}

		// Token: 0x06002414 RID: 9236 RVA: 0x00096438 File Offset: 0x00094638
		private void RefreshEverything()
		{
			this.lineInfos.Clear();
			Canvas[] array = this.childCanvases;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Children.Clear();
			}
			this.OnNewLayout(this.wpfHexViewHost.HexView.HexViewLines, Array.Empty<HexViewLine>());
		}

		// Token: 0x06002415 RID: 9237 RVA: 0x00096490 File Offset: 0x00094690
		private void HexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			if (e.OldViewState.ViewportTop != e.NewViewState.ViewportTop)
			{
				Canvas.SetTop(this.iconCanvas, -this.wpfHexViewHost.HexView.ViewportTop);
			}
			this.OnNewLayout(e.NewOrReformattedLines, e.TranslatedLines);
		}

		// Token: 0x06002416 RID: 9238 RVA: 0x000964E4 File Offset: 0x000946E4
		private void OnNewLayout(IReadOnlyList<HexViewLine> newOrReformattedLines, IReadOnlyList<HexViewLine> translatedLines)
		{
			Dictionary<object, HexGlyphMargin.LineInfo> newInfos = new Dictionary<object, HexGlyphMargin.LineInfo>();
			foreach (HexViewLine line in newOrReformattedLines)
			{
				this.AddLine(newInfos, line);
			}
			foreach (HexViewLine line2 in translatedLines)
			{
				HexGlyphMargin.LineInfo info;
				if (this.lineInfos.TryGetValue(line2.IdentityTag, out info))
				{
					this.lineInfos.Remove(line2.IdentityTag);
					newInfos.Add(line2.IdentityTag, info);
					foreach (HexGlyphMargin.IconInfo iconInfo in info.Icons)
					{
						Canvas.SetTop(iconInfo.Element, iconInfo.BaseTopValue + line2.TextTop);
					}
				}
			}
			foreach (HexViewLine line3 in this.wpfHexViewHost.HexView.HexViewLines)
			{
				HexGlyphMargin.LineInfo info2;
				if (!newInfos.ContainsKey(line3.IdentityTag) && this.lineInfos.TryGetValue(line3.IdentityTag, out info2))
				{
					this.lineInfos.Remove(line3.IdentityTag);
					newInfos.Add(line3.IdentityTag, info2);
				}
			}
			foreach (HexGlyphMargin.LineInfo info3 in this.lineInfos.Values)
			{
				foreach (HexGlyphMargin.IconInfo iconInfo2 in info3.Icons)
				{
					this.childCanvases[iconInfo2.Order].Children.Remove(iconInfo2.Element);
				}
			}
			this.lineInfos = newInfos;
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x00096724 File Offset: 0x00094924
		private void AddLine(Dictionary<object, HexGlyphMargin.LineInfo> newInfos, HexViewLine line)
		{
			WpfHexViewLine wpfLine = line as WpfHexViewLine;
			if (wpfLine == null)
			{
				return;
			}
			HexGlyphMargin.LineInfo info = new HexGlyphMargin.LineInfo(line, this.CreateIconInfos(wpfLine));
			newInfos.Add(line.IdentityTag, info);
			foreach (HexGlyphMargin.IconInfo iconInfo in info.Icons)
			{
				this.childCanvases[iconInfo.Order].Children.Add(iconInfo.Element);
			}
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x000967B8 File Offset: 0x000949B8
		private List<HexGlyphMargin.IconInfo> CreateIconInfos(WpfHexViewLine line)
		{
			List<HexGlyphMargin.IconInfo> icons = new List<HexGlyphMargin.IconInfo>();
			foreach (HexGlyphTag glyphTag in this.GetGlyphTags(line))
			{
				HexGlyphMargin.GlyphFactoryInfo factoryInfo;
				if (glyphTag != null && this.glyphFactories.TryGetValue(glyphTag.GetType(), out factoryInfo))
				{
					UIElement elem = factoryInfo.Factory.GenerateGlyph(line, glyphTag);
					if (elem != null)
					{
						elem.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
						HexGlyphMargin.IconInfo iconInfo = new HexGlyphMargin.IconInfo(factoryInfo.Order, elem);
						icons.Add(iconInfo);
						Canvas.SetLeft(elem, (17.0 - elem.DesiredSize.Width) / 2.0);
						Canvas.SetTop(elem, iconInfo.BaseTopValue + line.TextTop);
					}
				}
			}
			return icons;
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x000968B4 File Offset: 0x00094AB4
		private IEnumerable<HexGlyphTag> GetGlyphTags(WpfHexViewLine line)
		{
			foreach (IHexTagSpan<HexGlyphTag> tagSpan in this.tagAggregator.GetTags(line.BufferSpan))
			{
				if (line.IntersectsBufferSpan(tagSpan.Span))
				{
					yield return tagSpan.Tag;
				}
			}
			IEnumerator<IHexTagSpan<HexGlyphTag>> enumerator = null;
			HexTaggerContext taggerContext = new HexTaggerContext(line.BufferLine, line.BufferLine.TextSpan);
			foreach (IHexTextTagSpan<HexGlyphTag> tagSpan2 in this.tagAggregator.GetLineTags(taggerContext))
			{
				yield return tagSpan2.Tag;
			}
			IEnumerator<IHexTextTagSpan<HexGlyphTag>> enumerator2 = null;
			yield break;
			yield break;
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x000968CC File Offset: 0x00094ACC
		private void TagAggregator_BatchedTagsChanged(object sender, HexBatchedTagsChangedEventArgs e)
		{
			this.canvas.Dispatcher.VerifyAccess();
			HashSet<HexViewLine> checkedLines = null;
			foreach (HexBufferSpan span in e.Spans)
			{
				this.Update(span, ref checkedLines);
			}
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x00096930 File Offset: 0x00094B30
		private void Update(HexBufferSpan span, ref HashSet<HexViewLine> checkedLines)
		{
			HexBufferSpan? intersection = span.Intersection(this.wpfHexViewHost.HexView.HexViewLines.FormattedSpan);
			if (intersection == null)
			{
				return;
			}
			HexBufferPoint point = intersection.Value.Start;
			while (point <= intersection.Value.End)
			{
				WpfHexViewLine line = this.wpfHexViewHost.HexView.WpfHexViewLines.GetWpfHexViewLineContainingBufferPosition(point);
				if (line == null)
				{
					break;
				}
				if (checkedLines == null)
				{
					checkedLines = new HashSet<HexViewLine>();
				}
				if (!checkedLines.Contains(line))
				{
					checkedLines.Add(line);
					this.Update(line);
				}
				if (line.IsLastDocumentLine())
				{
					break;
				}
				point = line.BufferEnd;
			}
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x000969DC File Offset: 0x00094BDC
		private void Update(WpfHexViewLine line)
		{
			HexGlyphMargin.LineInfo info;
			if (!this.lineInfos.TryGetValue(line.IdentityTag, out info))
			{
				return;
			}
			this.lineInfos.Remove(line.IdentityTag);
			foreach (HexGlyphMargin.IconInfo iconInfo in info.Icons)
			{
				this.childCanvases[iconInfo.Order].Children.Remove(iconInfo.Element);
			}
			this.AddLine(this.lineInfos, line);
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x00096A80 File Offset: 0x00094C80
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if (e.ChangedItems.Contains("HexGlyphMargin"))
			{
				this.UpdateBackground();
			}
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x00096A9C File Offset: 0x00094C9C
		private void UpdateBackground()
		{
			if (this.editorFormatMap == null)
			{
				return;
			}
			Brush newBackground = ResourceDictionaryUtilities.GetBackgroundBrush(this.editorFormatMap.GetProperties("HexGlyphMargin"), Brushes.Transparent);
			if (!BrushComparer.Equals(this.canvas.Background, newBackground))
			{
				this.canvas.Background = newBackground;
				if (this.childCanvases.Any((Canvas a) => a.Children.Count > 0))
				{
					this.canvas.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(this.RefreshEverything));
				}
			}
		}

		// Token: 0x0600241F RID: 9247 RVA: 0x00096B38 File Offset: 0x00094D38
		private void RegisterEvents()
		{
			if (this.hasRegisteredEvents)
			{
				return;
			}
			if (this.wpfHexViewHost.IsClosed)
			{
				return;
			}
			this.hasRegisteredEvents = true;
			this.editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
			this.tagAggregator.BatchedTagsChanged += this.TagAggregator_BatchedTagsChanged;
			this.wpfHexViewHost.HexView.LayoutChanged += this.HexView_LayoutChanged;
		}

		// Token: 0x06002420 RID: 9248 RVA: 0x00096BB0 File Offset: 0x00094DB0
		private void UnregisterEvents()
		{
			this.hasRegisteredEvents = false;
			if (this.editorFormatMap != null)
			{
				this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
			}
			if (this.tagAggregator != null)
			{
				this.tagAggregator.BatchedTagsChanged -= this.TagAggregator_BatchedTagsChanged;
			}
			this.wpfHexViewHost.HexView.LayoutChanged -= this.HexView_LayoutChanged;
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x00096C20 File Offset: 0x00094E20
		protected override void DisposeCore()
		{
			this.wpfHexViewHost.HexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.wpfHexViewHost.HexView.ZoomLevelChanged -= this.HexView_ZoomLevelChanged;
			this.canvas.IsVisibleChanged -= this.GlyphMargin_IsVisibleChanged;
			this.UnregisterEvents();
			Dictionary<object, HexGlyphMargin.LineInfo> dictionary = this.lineInfos;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			Canvas canvas = this.iconCanvas;
			if (canvas != null)
			{
				canvas.Children.Clear();
			}
			HexMouseProcessorCollection hexMouseProcessorCollection = this.mouseProcessorCollection;
			if (hexMouseProcessorCollection != null)
			{
				hexMouseProcessorCollection.Dispose();
			}
			HexTagAggregator<HexGlyphTag> hexTagAggregator = this.tagAggregator;
			if (hexTagAggregator == null)
			{
				return;
			}
			hexTagAggregator.Dispose();
		}

		// Token: 0x04000E02 RID: 3586
		private readonly Canvas canvas;

		// Token: 0x04000E03 RID: 3587
		private readonly WpfHexViewHost wpfHexViewHost;

		// Token: 0x04000E04 RID: 3588
		private readonly HexViewTagAggregatorFactoryService viewTagAggregatorFactoryService;

		// Token: 0x04000E05 RID: 3589
		private readonly HexEditorFormatMapService editorFormatMapService;

		// Token: 0x04000E06 RID: 3590
		private readonly Lazy<HexGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>[] lazyGlyphMouseProcessorProviders;

		// Token: 0x04000E07 RID: 3591
		private readonly Lazy<HexGlyphFactoryProvider, IGlyphMetadata>[] lazyGlyphFactoryProviders;

		// Token: 0x04000E08 RID: 3592
		private HexMouseProcessorCollection mouseProcessorCollection;

		// Token: 0x04000E09 RID: 3593
		private readonly Dictionary<Type, HexGlyphMargin.GlyphFactoryInfo> glyphFactories;

		// Token: 0x04000E0A RID: 3594
		private HexTagAggregator<HexGlyphTag> tagAggregator;

		// Token: 0x04000E0B RID: 3595
		private IEditorFormatMap editorFormatMap;

		// Token: 0x04000E0C RID: 3596
		private Dictionary<object, HexGlyphMargin.LineInfo> lineInfos;

		// Token: 0x04000E0D RID: 3597
		private Canvas iconCanvas;

		// Token: 0x04000E0E RID: 3598
		private Canvas[] childCanvases;

		// Token: 0x04000E0F RID: 3599
		private const double MARGIN_WIDTH = 17.0;

		// Token: 0x04000E10 RID: 3600
		private bool hasRegisteredEvents;

		// Token: 0x02000A91 RID: 2705
		private readonly struct GlyphFactoryInfo
		{
			// Token: 0x170011C3 RID: 4547
			// (get) Token: 0x060043CE RID: 17358 RVA: 0x000FCA5D File Offset: 0x000FAC5D
			public int Order { get; }

			// Token: 0x170011C4 RID: 4548
			// (get) Token: 0x060043CF RID: 17359 RVA: 0x000FCA65 File Offset: 0x000FAC65
			public HexGlyphFactory Factory { get; }

			// Token: 0x170011C5 RID: 4549
			// (get) Token: 0x060043D0 RID: 17360 RVA: 0x000FCA6D File Offset: 0x000FAC6D
			public HexGlyphFactoryProvider FactoryProvider { get; }

			// Token: 0x170011C6 RID: 4550
			// (get) Token: 0x060043D1 RID: 17361 RVA: 0x000FCA75 File Offset: 0x000FAC75
			public Canvas Canvas { get; }

			// Token: 0x060043D2 RID: 17362 RVA: 0x000FCA80 File Offset: 0x000FAC80
			public GlyphFactoryInfo(int order, HexGlyphFactory factory, HexGlyphFactoryProvider glyphFactoryProvider)
			{
				this.Order = order;
				if (factory == null)
				{
					throw new ArgumentNullException("factory");
				}
				this.Factory = factory;
				if (glyphFactoryProvider == null)
				{
					throw new ArgumentNullException("glyphFactoryProvider");
				}
				this.FactoryProvider = glyphFactoryProvider;
				this.Canvas = new Canvas
				{
					Background = Brushes.Transparent
				};
			}
		}

		// Token: 0x02000A92 RID: 2706
		private readonly struct LineInfo
		{
			// Token: 0x170011C7 RID: 4551
			// (get) Token: 0x060043D3 RID: 17363 RVA: 0x000FCAD6 File Offset: 0x000FACD6
			public HexViewLine Line { get; }

			// Token: 0x170011C8 RID: 4552
			// (get) Token: 0x060043D4 RID: 17364 RVA: 0x000FCADE File Offset: 0x000FACDE
			public List<HexGlyphMargin.IconInfo> Icons { get; }

			// Token: 0x060043D5 RID: 17365 RVA: 0x000FCAE6 File Offset: 0x000FACE6
			public LineInfo(HexViewLine hexViewLine, List<HexGlyphMargin.IconInfo> icons)
			{
				if (hexViewLine == null)
				{
					throw new ArgumentNullException("hexViewLine");
				}
				this.Line = hexViewLine;
				if (icons == null)
				{
					throw new ArgumentNullException("icons");
				}
				this.Icons = icons;
			}
		}

		// Token: 0x02000A93 RID: 2707
		private readonly struct IconInfo
		{
			// Token: 0x170011C9 RID: 4553
			// (get) Token: 0x060043D6 RID: 17366 RVA: 0x000FCB14 File Offset: 0x000FAD14
			public UIElement Element { get; }

			// Token: 0x170011CA RID: 4554
			// (get) Token: 0x060043D7 RID: 17367 RVA: 0x000FCB1C File Offset: 0x000FAD1C
			public double BaseTopValue { get; }

			// Token: 0x170011CB RID: 4555
			// (get) Token: 0x060043D8 RID: 17368 RVA: 0x000FCB24 File Offset: 0x000FAD24
			public int Order { get; }

			// Token: 0x060043D9 RID: 17369 RVA: 0x000FCB2C File Offset: 0x000FAD2C
			public IconInfo(int order, UIElement element)
			{
				if (element == null)
				{
					throw new ArgumentNullException("element");
				}
				this.Element = element;
				this.BaseTopValue = HexGlyphMargin.IconInfo.GetBaseTopValue(element);
				this.Order = order;
			}

			// Token: 0x060043DA RID: 17370 RVA: 0x000FCB58 File Offset: 0x000FAD58
			private static double GetBaseTopValue(UIElement element)
			{
				double top = Canvas.GetTop(element);
				if (!double.IsNaN(top))
				{
					return top;
				}
				return 0.0;
			}
		}
	}
}

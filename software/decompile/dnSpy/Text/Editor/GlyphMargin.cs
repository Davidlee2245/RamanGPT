using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.MEF;
using dnSpy.Text.WPF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000EE RID: 238
	internal sealed class GlyphMargin : Canvas, IWpfTextViewMargin, ITextViewMargin, IDisposable
	{
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x000246EC File Offset: 0x000228EC
		public bool Enabled
		{
			get
			{
				return this.wpfTextViewHost.TextView.Options.IsGlyphMarginEnabled();
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x00024703 File Offset: 0x00022903
		public double MarginSize
		{
			get
			{
				return base.ActualWidth;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x0002470B File Offset: 0x0002290B
		public FrameworkElement VisualElement
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00024710 File Offset: 0x00022910
		public GlyphMargin(IMenuService menuService, IWpfTextViewHost wpfTextViewHost, IViewTagAggregatorFactoryService viewTagAggregatorFactoryService, IEditorFormatMapService editorFormatMapService, Lazy<IGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>[] glyphMouseProcessorProviders, Lazy<IGlyphFactoryProvider, IGlyphMetadata>[] glyphFactoryProviders, IMarginContextMenuService marginContextMenuHandlerProviderService)
		{
			if (menuService == null)
			{
				throw new ArgumentNullException("menuService");
			}
			this.glyphFactories = new Dictionary<Type, GlyphMargin.GlyphFactoryInfo>();
			this.childCanvases = Array.Empty<Canvas>();
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			this.wpfTextViewHost = wpfTextViewHost;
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
				Source = this
			};
			base.SetBinding(DsImage.BackgroundBrushProperty, binding);
			wpfTextViewHost.TextView.Options.OptionChanged += this.Options_OptionChanged;
			wpfTextViewHost.TextView.ZoomLevelChanged += this.TextView_ZoomLevelChanged;
			base.IsVisibleChanged += this.GlyphMargin_IsVisibleChanged;
			this.UpdateVisibility();
			base.Width = 17.0;
			base.ClipToBounds = true;
			menuService.InitializeContextMenu(this.VisualElement, new Guid(MenuConstants.GUIDOBJ_GLYPHMARGIN_GUID), marginContextMenuHandlerProviderService.Create(wpfTextViewHost, this, "Glyph"), null, new Guid?(new Guid("53F9F2FF-5AF8-4FC6-B849-74AB88EFB367")));
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00024878 File Offset: 0x00022A78
		private void UpdateVisibility()
		{
			base.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0002488C File Offset: 0x00022A8C
		private void TextView_ZoomLevelChanged(object sender, ZoomLevelChangedEventArgs e)
		{
			base.LayoutTransform = e.ZoomTransform;
			DsImage.SetZoom(this, e.NewZoomLevel / 100.0);
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x000248B0 File Offset: 0x00022AB0
		public ITextViewMargin GetTextViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals(marginName, "Glyph"))
			{
				return null;
			}
			return this;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x000248C7 File Offset: 0x00022AC7
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "TextViewHost/GlyphMargin")
			{
				this.UpdateVisibility();
			}
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x000248E4 File Offset: 0x00022AE4
		private IMouseProcessor[] CreateMouseProcessors()
		{
			List<IMouseProcessor> list = new List<IMouseProcessor>();
			IContentType contentType = this.wpfTextViewHost.TextView.TextDataModel.ContentType;
			foreach (Lazy<IGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata> lazy in this.lazyGlyphMouseProcessorProviders)
			{
				if (contentType.IsOfAnyType(lazy.Metadata.ContentTypes))
				{
					if (lazy.Metadata.GlyphMargins != null && lazy.Metadata.GlyphMargins.Any<string>())
					{
						if (!lazy.Metadata.GlyphMargins.Any((string a) => StringComparer.OrdinalIgnoreCase.Equals(a, "Indicator Margin")))
						{
							goto IL_B7;
						}
					}
					IMouseProcessor mouseProcessor = lazy.Value.GetAssociatedMouseProcessor(this.wpfTextViewHost, this);
					if (mouseProcessor != null)
					{
						list.Add(mouseProcessor);
					}
				}
				IL_B7:;
			}
			return list.ToArray();
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x000249BC File Offset: 0x00022BBC
		private void InitializeGlyphFactories(IContentType beforeContentType, IContentType afterContentType)
		{
			Dictionary<IGlyphFactoryProvider, IGlyphFactory> oldFactories = new Dictionary<IGlyphFactoryProvider, IGlyphFactory>();
			foreach (GlyphMargin.GlyphFactoryInfo info in this.glyphFactories.Values)
			{
				oldFactories[info.FactoryProvider] = info.Factory;
			}
			this.glyphFactories.Clear();
			bool newFactory = false;
			int order = 0;
			foreach (Lazy<IGlyphFactoryProvider, IGlyphMetadata> lazy in this.lazyGlyphFactoryProviders)
			{
				if (afterContentType.IsOfAnyType(lazy.Metadata.ContentTypes))
				{
					IGlyphFactory glyphFactory = null;
					foreach (Type type in lazy.Metadata.TagTypes)
					{
						if (type == null)
						{
							break;
						}
						if (!this.glyphFactories.ContainsKey(type) && typeof(IGlyphTag).IsAssignableFrom(type))
						{
							if (glyphFactory == null)
							{
								if (oldFactories.TryGetValue(lazy.Value, out glyphFactory))
								{
									oldFactories.Remove(lazy.Value);
								}
								else
								{
									glyphFactory = lazy.Value.GetGlyphFactory(this.wpfTextViewHost.TextView, this);
									if (glyphFactory == null)
									{
										break;
									}
									newFactory = true;
								}
							}
							this.glyphFactories.Add(type, new GlyphMargin.GlyphFactoryInfo(order++, glyphFactory, lazy.Value));
						}
					}
				}
			}
			foreach (IGlyphFactory glyphFactory2 in oldFactories.Values)
			{
				IDisposable disposable = glyphFactory2 as IDisposable;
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
				if (beforeContentType != null)
				{
					this.RefreshEverything();
				}
			}
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00024C58 File Offset: 0x00022E58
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
			base.Children.Add(this.iconCanvas);
			this.mouseProcessorCollection = new MouseProcessorCollection(this.VisualElement, null, new DefaultMouseProcessor(), this.CreateMouseProcessors(), null);
			this.wpfTextViewHost.TextView.TextDataModel.ContentTypeChanged += this.TextDataModel_ContentTypeChanged;
			this.lineInfos = new Dictionary<object, GlyphMargin.LineInfo>();
			this.tagAggregator = this.viewTagAggregatorFactoryService.CreateTagAggregator<IGlyphTag>(this.wpfTextViewHost.TextView);
			this.editorFormatMap = this.editorFormatMapService.GetEditorFormatMap(this.wpfTextViewHost.TextView);
			this.InitializeGlyphFactories(null, this.wpfTextViewHost.TextView.TextDataModel.ContentType);
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00024D34 File Offset: 0x00022F34
		private void TextDataModel_ContentTypeChanged(object sender, TextDataModelContentTypeChangedEventArgs e)
		{
			this.InitializeGlyphFactories(e.BeforeContentType, e.AfterContentType);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00024D48 File Offset: 0x00022F48
		private void GlyphMargin_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (base.Visibility == Visibility.Visible && !this.wpfTextViewHost.IsClosed)
			{
				this.Initialize();
				this.RegisterEvents();
				this.UpdateBackground();
				Canvas.SetTop(this.iconCanvas, -this.wpfTextViewHost.TextView.ViewportTop);
				this.RefreshEverything();
				return;
			}
			this.UnregisterEvents();
			Dictionary<object, GlyphMargin.LineInfo> dictionary = this.lineInfos;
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

		// Token: 0x06000828 RID: 2088 RVA: 0x00024DD8 File Offset: 0x00022FD8
		private void RefreshEverything()
		{
			this.lineInfos.Clear();
			Canvas[] array = this.childCanvases;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Children.Clear();
			}
			this.OnNewLayout(this.wpfTextViewHost.TextView.TextViewLines, Array.Empty<ITextViewLine>());
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00024E30 File Offset: 0x00023030
		private void TextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			if (e.OldViewState.ViewportTop != e.NewViewState.ViewportTop)
			{
				Canvas.SetTop(this.iconCanvas, -this.wpfTextViewHost.TextView.ViewportTop);
			}
			this.OnNewLayout(e.NewOrReformattedLines, e.TranslatedLines);
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00024E84 File Offset: 0x00023084
		private void OnNewLayout(IList<ITextViewLine> newOrReformattedLines, IList<ITextViewLine> translatedLines)
		{
			Dictionary<object, GlyphMargin.LineInfo> newInfos = new Dictionary<object, GlyphMargin.LineInfo>();
			foreach (ITextViewLine line in newOrReformattedLines)
			{
				this.AddLine(newInfos, line);
			}
			foreach (ITextViewLine line2 in translatedLines)
			{
				GlyphMargin.LineInfo info;
				if (this.lineInfos.TryGetValue(line2.IdentityTag, out info))
				{
					this.lineInfos.Remove(line2.IdentityTag);
					newInfos.Add(line2.IdentityTag, info);
					foreach (GlyphMargin.IconInfo iconInfo in info.Icons)
					{
						Canvas.SetTop(iconInfo.Element, iconInfo.BaseTopValue + line2.TextTop);
					}
				}
			}
			foreach (ITextViewLine line3 in this.wpfTextViewHost.TextView.TextViewLines)
			{
				GlyphMargin.LineInfo info2;
				if (!newInfos.ContainsKey(line3.IdentityTag) && this.lineInfos.TryGetValue(line3.IdentityTag, out info2))
				{
					this.lineInfos.Remove(line3.IdentityTag);
					newInfos.Add(line3.IdentityTag, info2);
				}
			}
			foreach (GlyphMargin.LineInfo info3 in this.lineInfos.Values)
			{
				foreach (GlyphMargin.IconInfo iconInfo2 in info3.Icons)
				{
					this.childCanvases[iconInfo2.Order].Children.Remove(iconInfo2.Element);
				}
			}
			this.lineInfos = newInfos;
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x000250C4 File Offset: 0x000232C4
		private void AddLine(Dictionary<object, GlyphMargin.LineInfo> newInfos, ITextViewLine line)
		{
			IWpfTextViewLine wpfLine = line as IWpfTextViewLine;
			if (wpfLine == null)
			{
				return;
			}
			GlyphMargin.LineInfo info = new GlyphMargin.LineInfo(line, this.CreateIconInfos(wpfLine));
			newInfos.Add(line.IdentityTag, info);
			foreach (GlyphMargin.IconInfo iconInfo in info.Icons)
			{
				this.childCanvases[iconInfo.Order].Children.Add(iconInfo.Element);
			}
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00025158 File Offset: 0x00023358
		private List<GlyphMargin.IconInfo> CreateIconInfos(IWpfTextViewLine line)
		{
			List<GlyphMargin.IconInfo> icons = new List<GlyphMargin.IconInfo>();
			foreach (IMappingTagSpan<IGlyphTag> mappingSpan in this.tagAggregator.GetTags(line.ExtentAsMappingSpan))
			{
				IGlyphTag tag = mappingSpan.Tag;
				GlyphMargin.GlyphFactoryInfo factoryInfo;
				if (tag != null && this.glyphFactories.TryGetValue(tag.GetType(), out factoryInfo))
				{
					foreach (SnapshotSpan span in mappingSpan.Span.GetSpans(this.wpfTextViewHost.TextView.TextSnapshot))
					{
						if (line.IntersectsBufferSpan(span))
						{
							UIElement elem = factoryInfo.Factory.GenerateGlyph(line, tag);
							if (elem != null)
							{
								elem.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
								GlyphMargin.IconInfo iconInfo = new GlyphMargin.IconInfo(factoryInfo.Order, elem);
								icons.Add(iconInfo);
								Canvas.SetLeft(elem, (17.0 - elem.DesiredSize.Width) / 2.0);
								Canvas.SetTop(elem, iconInfo.BaseTopValue + line.TextTop);
							}
						}
					}
				}
			}
			return icons;
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x000252E0 File Offset: 0x000234E0
		private void TagAggregator_BatchedTagsChanged(object sender, BatchedTagsChangedEventArgs e)
		{
			base.Dispatcher.VerifyAccess();
			HashSet<ITextViewLine> checkedLines = null;
			foreach (IMappingSpan mappingSpan in e.Spans)
			{
				foreach (SnapshotSpan span in mappingSpan.GetSpans(this.wpfTextViewHost.TextView.TextSnapshot))
				{
					this.Update(span, ref checkedLines);
				}
			}
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00025380 File Offset: 0x00023580
		private void Update(SnapshotSpan span, ref HashSet<ITextViewLine> checkedLines)
		{
			SnapshotSpan? intersection = span.Intersection(this.wpfTextViewHost.TextView.TextViewLines.FormattedSpan);
			if (intersection == null)
			{
				return;
			}
			SnapshotPoint point = intersection.Value.Start;
			while (point <= intersection.Value.End)
			{
				IWpfTextViewLine line = this.wpfTextViewHost.TextView.TextViewLines.GetTextViewLineContainingBufferPosition(point);
				if (line == null)
				{
					break;
				}
				if (checkedLines == null)
				{
					checkedLines = new HashSet<ITextViewLine>();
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
				point = line.GetPointAfterLineBreak();
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00025430 File Offset: 0x00023630
		private void Update(IWpfTextViewLine line)
		{
			GlyphMargin.LineInfo info;
			if (!this.lineInfos.TryGetValue(line.IdentityTag, out info))
			{
				return;
			}
			this.lineInfos.Remove(line.IdentityTag);
			foreach (GlyphMargin.IconInfo iconInfo in info.Icons)
			{
				this.childCanvases[iconInfo.Order].Children.Remove(iconInfo.Element);
			}
			this.AddLine(this.lineInfos, line);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x000254D4 File Offset: 0x000236D4
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if (e.ChangedItems.Contains("Indicator Margin"))
			{
				this.UpdateBackground();
			}
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x000254F0 File Offset: 0x000236F0
		private void UpdateBackground()
		{
			if (this.editorFormatMap == null)
			{
				return;
			}
			Brush newBackground = ResourceDictionaryUtilities.GetBackgroundBrush(this.editorFormatMap.GetProperties("Indicator Margin"), Brushes.Transparent);
			if (!BrushComparer.Equals(base.Background, newBackground))
			{
				base.Background = newBackground;
				if (this.childCanvases.Any((Canvas a) => a.Children.Count > 0))
				{
					base.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(this.RefreshEverything));
				}
			}
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0002557C File Offset: 0x0002377C
		private void RegisterEvents()
		{
			if (this.hasRegisteredEvents)
			{
				return;
			}
			if (this.wpfTextViewHost.IsClosed)
			{
				return;
			}
			this.hasRegisteredEvents = true;
			this.editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
			this.tagAggregator.BatchedTagsChanged += this.TagAggregator_BatchedTagsChanged;
			this.wpfTextViewHost.TextView.LayoutChanged += this.TextView_LayoutChanged;
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x000255F4 File Offset: 0x000237F4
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
			this.wpfTextViewHost.TextView.LayoutChanged -= this.TextView_LayoutChanged;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00025664 File Offset: 0x00023864
		public void Dispose()
		{
			this.wpfTextViewHost.TextView.Options.OptionChanged -= this.Options_OptionChanged;
			this.wpfTextViewHost.TextView.ZoomLevelChanged -= this.TextView_ZoomLevelChanged;
			this.wpfTextViewHost.TextView.TextDataModel.ContentTypeChanged -= this.TextDataModel_ContentTypeChanged;
			base.IsVisibleChanged -= this.GlyphMargin_IsVisibleChanged;
			this.UnregisterEvents();
			Dictionary<object, GlyphMargin.LineInfo> dictionary = this.lineInfos;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			Canvas canvas = this.iconCanvas;
			if (canvas != null)
			{
				canvas.Children.Clear();
			}
			MouseProcessorCollection mouseProcessorCollection = this.mouseProcessorCollection;
			if (mouseProcessorCollection != null)
			{
				mouseProcessorCollection.Dispose();
			}
			ITagAggregator<IGlyphTag> tagAggregator = this.tagAggregator;
			if (tagAggregator == null)
			{
				return;
			}
			tagAggregator.Dispose();
		}

		// Token: 0x040002A4 RID: 676
		private readonly IWpfTextViewHost wpfTextViewHost;

		// Token: 0x040002A5 RID: 677
		private readonly IViewTagAggregatorFactoryService viewTagAggregatorFactoryService;

		// Token: 0x040002A6 RID: 678
		private readonly IEditorFormatMapService editorFormatMapService;

		// Token: 0x040002A7 RID: 679
		private readonly Lazy<IGlyphMouseProcessorProvider, IGlyphMouseProcessorProviderMetadata>[] lazyGlyphMouseProcessorProviders;

		// Token: 0x040002A8 RID: 680
		private readonly Lazy<IGlyphFactoryProvider, IGlyphMetadata>[] lazyGlyphFactoryProviders;

		// Token: 0x040002A9 RID: 681
		private MouseProcessorCollection mouseProcessorCollection;

		// Token: 0x040002AA RID: 682
		private readonly Dictionary<Type, GlyphMargin.GlyphFactoryInfo> glyphFactories;

		// Token: 0x040002AB RID: 683
		private ITagAggregator<IGlyphTag> tagAggregator;

		// Token: 0x040002AC RID: 684
		private IEditorFormatMap editorFormatMap;

		// Token: 0x040002AD RID: 685
		private Dictionary<object, GlyphMargin.LineInfo> lineInfos;

		// Token: 0x040002AE RID: 686
		private Canvas iconCanvas;

		// Token: 0x040002AF RID: 687
		private Canvas[] childCanvases;

		// Token: 0x040002B0 RID: 688
		private const double MARGIN_WIDTH = 17.0;

		// Token: 0x040002B1 RID: 689
		private bool hasRegisteredEvents;

		// Token: 0x020007CE RID: 1998
		private readonly struct GlyphFactoryInfo
		{
			// Token: 0x1700102D RID: 4141
			// (get) Token: 0x06003B73 RID: 15219 RVA: 0x000E6899 File Offset: 0x000E4A99
			public int Order { get; }

			// Token: 0x1700102E RID: 4142
			// (get) Token: 0x06003B74 RID: 15220 RVA: 0x000E68A1 File Offset: 0x000E4AA1
			public IGlyphFactory Factory { get; }

			// Token: 0x1700102F RID: 4143
			// (get) Token: 0x06003B75 RID: 15221 RVA: 0x000E68A9 File Offset: 0x000E4AA9
			public IGlyphFactoryProvider FactoryProvider { get; }

			// Token: 0x17001030 RID: 4144
			// (get) Token: 0x06003B76 RID: 15222 RVA: 0x000E68B1 File Offset: 0x000E4AB1
			public Canvas Canvas { get; }

			// Token: 0x06003B77 RID: 15223 RVA: 0x000E68BC File Offset: 0x000E4ABC
			public GlyphFactoryInfo(int order, IGlyphFactory factory, IGlyphFactoryProvider glyphFactoryProvider)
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

		// Token: 0x020007CF RID: 1999
		private readonly struct LineInfo
		{
			// Token: 0x17001031 RID: 4145
			// (get) Token: 0x06003B78 RID: 15224 RVA: 0x000E6912 File Offset: 0x000E4B12
			public ITextViewLine Line { get; }

			// Token: 0x17001032 RID: 4146
			// (get) Token: 0x06003B79 RID: 15225 RVA: 0x000E691A File Offset: 0x000E4B1A
			public List<GlyphMargin.IconInfo> Icons { get; }

			// Token: 0x06003B7A RID: 15226 RVA: 0x000E6922 File Offset: 0x000E4B22
			public LineInfo(ITextViewLine textViewLine, List<GlyphMargin.IconInfo> icons)
			{
				if (textViewLine == null)
				{
					throw new ArgumentNullException("textViewLine");
				}
				this.Line = textViewLine;
				if (icons == null)
				{
					throw new ArgumentNullException("icons");
				}
				this.Icons = icons;
			}
		}

		// Token: 0x020007D0 RID: 2000
		private readonly struct IconInfo
		{
			// Token: 0x17001033 RID: 4147
			// (get) Token: 0x06003B7B RID: 15227 RVA: 0x000E6950 File Offset: 0x000E4B50
			public UIElement Element { get; }

			// Token: 0x17001034 RID: 4148
			// (get) Token: 0x06003B7C RID: 15228 RVA: 0x000E6958 File Offset: 0x000E4B58
			public double BaseTopValue { get; }

			// Token: 0x17001035 RID: 4149
			// (get) Token: 0x06003B7D RID: 15229 RVA: 0x000E6960 File Offset: 0x000E4B60
			public int Order { get; }

			// Token: 0x06003B7E RID: 15230 RVA: 0x000E6968 File Offset: 0x000E4B68
			public IconInfo(int order, UIElement element)
			{
				if (element == null)
				{
					throw new ArgumentNullException("element");
				}
				this.Element = element;
				this.BaseTopValue = GlyphMargin.IconInfo.GetBaseTopValue(element);
				this.Order = order;
			}

			// Token: 0x06003B7F RID: 15231 RVA: 0x000E6994 File Offset: 0x000E4B94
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

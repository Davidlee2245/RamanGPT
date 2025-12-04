using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Images;
using dnSpy.Hex.Formatting;
using dnSpy.Hex.MEF;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000472 RID: 1138
	internal sealed class WpfHexViewImpl : WpfHexView
	{
		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x060025C8 RID: 9672 RVA: 0x0009F171 File Offset: 0x0009D371
		public override FrameworkElement VisualElement
		{
			get
			{
				return this.canvas;
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x060025C9 RID: 9673 RVA: 0x0009F179 File Offset: 0x0009D379
		public override ITextViewRoleSet Roles { get; }

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x060025CA RID: 9674 RVA: 0x0009F181 File Offset: 0x0009D381
		public override IEditorOptions Options { get; }

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x060025CB RID: 9675 RVA: 0x0009F189 File Offset: 0x0009D389
		public override ICommandTargetCollection CommandTarget
		{
			get
			{
				return this.RegisteredCommandElement.CommandTarget;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x060025CC RID: 9676 RVA: 0x0009F196 File Offset: 0x0009D396
		private IRegisteredCommandElement RegisteredCommandElement { get; }

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x060025CD RID: 9677 RVA: 0x0009F19E File Offset: 0x0009D39E
		public override HexCaret Caret
		{
			get
			{
				return this.HexCaret;
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x060025CE RID: 9678 RVA: 0x0009F1A6 File Offset: 0x0009D3A6
		private HexCaretImpl HexCaret { get; }

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x060025CF RID: 9679 RVA: 0x0009F1AE File Offset: 0x0009D3AE
		public override HexSelection Selection
		{
			get
			{
				return this.HexSelection;
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x060025D0 RID: 9680 RVA: 0x0009F1B6 File Offset: 0x0009D3B6
		private HexSelectionImpl HexSelection { get; }

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x060025D1 RID: 9681 RVA: 0x0009F1BE File Offset: 0x0009D3BE
		public override HexViewScroller ViewScroller { get; }

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x060025D2 RID: 9682 RVA: 0x0009F1C6 File Offset: 0x0009D3C6
		public override bool HasAggregateFocus
		{
			get
			{
				return this.canvas.IsKeyboardFocusWithin || this.spaceReservationStack.HasAggregateFocus;
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x060025D3 RID: 9683 RVA: 0x0009F1E2 File Offset: 0x0009D3E2
		public override bool IsMouseOverViewOrAdornments
		{
			get
			{
				return this.canvas.IsMouseOver || this.spaceReservationStack.IsMouseOver;
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x060025D4 RID: 9684 RVA: 0x0009F1FE File Offset: 0x0009D3FE
		public override HexBuffer Buffer { get; }

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x060025D5 RID: 9685 RVA: 0x0009F206 File Offset: 0x0009D406
		public override bool IsClosed
		{
			get
			{
				return this.isClosed;
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x0009F20E File Offset: 0x0009D40E
		// (set) Token: 0x060025D7 RID: 9687 RVA: 0x0009F216 File Offset: 0x0009D416
		public override HexBufferSpan? ProvisionalTextHighlight { get; set; }

		// Token: 0x140000B2 RID: 178
		// (add) Token: 0x060025D8 RID: 9688 RVA: 0x0009F220 File Offset: 0x0009D420
		// (remove) Token: 0x060025D9 RID: 9689 RVA: 0x0009F258 File Offset: 0x0009D458
		public override event EventHandler GotAggregateFocus;

		// Token: 0x140000B3 RID: 179
		// (add) Token: 0x060025DA RID: 9690 RVA: 0x0009F290 File Offset: 0x0009D490
		// (remove) Token: 0x060025DB RID: 9691 RVA: 0x0009F2C8 File Offset: 0x0009D4C8
		public override event EventHandler LostAggregateFocus;

		// Token: 0x140000B4 RID: 180
		// (add) Token: 0x060025DC RID: 9692 RVA: 0x0009F300 File Offset: 0x0009D500
		// (remove) Token: 0x060025DD RID: 9693 RVA: 0x0009F338 File Offset: 0x0009D538
		public override event EventHandler Closed;

		// Token: 0x140000B5 RID: 181
		// (add) Token: 0x060025DE RID: 9694 RVA: 0x0009F370 File Offset: 0x0009D570
		// (remove) Token: 0x060025DF RID: 9695 RVA: 0x0009F3A8 File Offset: 0x0009D5A8
		public override event EventHandler<BackgroundBrushChangedEventArgs> BackgroundBrushChanged;

		// Token: 0x140000B6 RID: 182
		// (add) Token: 0x060025E0 RID: 9696 RVA: 0x0009F3E0 File Offset: 0x0009D5E0
		// (remove) Token: 0x060025E1 RID: 9697 RVA: 0x0009F418 File Offset: 0x0009D618
		public override event EventHandler ViewportLeftChanged;

		// Token: 0x140000B7 RID: 183
		// (add) Token: 0x060025E2 RID: 9698 RVA: 0x0009F450 File Offset: 0x0009D650
		// (remove) Token: 0x060025E3 RID: 9699 RVA: 0x0009F488 File Offset: 0x0009D688
		public override event EventHandler ViewportHeightChanged;

		// Token: 0x140000B8 RID: 184
		// (add) Token: 0x060025E4 RID: 9700 RVA: 0x0009F4C0 File Offset: 0x0009D6C0
		// (remove) Token: 0x060025E5 RID: 9701 RVA: 0x0009F4F8 File Offset: 0x0009D6F8
		public override event EventHandler ViewportWidthChanged;

		// Token: 0x140000B9 RID: 185
		// (add) Token: 0x060025E6 RID: 9702 RVA: 0x0009F530 File Offset: 0x0009D730
		// (remove) Token: 0x060025E7 RID: 9703 RVA: 0x0009F568 File Offset: 0x0009D768
		public override event EventHandler<HexViewLayoutChangedEventArgs> LayoutChanged;

		// Token: 0x140000BA RID: 186
		// (add) Token: 0x060025E8 RID: 9704 RVA: 0x0009F5A0 File Offset: 0x0009D7A0
		// (remove) Token: 0x060025E9 RID: 9705 RVA: 0x0009F5D8 File Offset: 0x0009D7D8
		public override event EventHandler<ZoomLevelChangedEventArgs> ZoomLevelChanged;

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060025EA RID: 9706 RVA: 0x0009F60D File Offset: 0x0009D80D
		public override HexFormattedLineSource FormattedLineSource
		{
			get
			{
				return this.formattedLineSource;
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060025EB RID: 9707 RVA: 0x0009F615 File Offset: 0x0009D815
		public override bool InLayout
		{
			get
			{
				return this.inLayout;
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060025EC RID: 9708 RVA: 0x0009F61D File Offset: 0x0009D81D
		public override HexViewLineCollection HexViewLines
		{
			get
			{
				return this.WpfHexViewLines;
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060025ED RID: 9709 RVA: 0x0009F625 File Offset: 0x0009D825
		public override WpfHexViewLineCollection WpfHexViewLines
		{
			get
			{
				return this.AllHexViewLines;
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x0009F630 File Offset: 0x0009D830
		public override double MaxTextRightCoordinate
		{
			get
			{
				double max = 0.0;
				foreach (PhysicalLine physicalLine in this.visiblePhysicalLines)
				{
					foreach (HexFormattedLine i in physicalLine.Lines)
					{
						max = Math.Max(max, i.Right);
					}
				}
				return max;
			}
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x0009F6B0 File Offset: 0x0009D8B0
		public WpfHexViewImpl(HexBuffer buffer, ITextViewRoleSet roles, IEditorOptions parentOptions, HexEditorOptionsFactoryService hexEditorOptionsFactoryService, ICommandService commandService, FormattedHexSourceFactoryService formattedHexSourceFactoryService, HexViewClassifierAggregatorService hexViewClassifierAggregatorService, HexAndAdornmentSequencerFactoryService hexAndAdornmentSequencerFactoryService, HexBufferLineFormatterFactoryService bufferLineProviderFactoryService, HexClassificationFormatMapService classificationFormatMapService, HexEditorFormatMapService editorFormatMapService, HexAdornmentLayerDefinitionService adornmentLayerDefinitionService, HexLineTransformProviderService lineTransformProviderService, HexSpaceReservationStackProvider spaceReservationStackProvider, Lazy<WpfHexViewCreationListener, IDeferrableTextViewRoleMetadata>[] wpfHexViewCreationListeners, Lazy<HexViewCreationListener, IDeferrableTextViewRoleMetadata>[] hexViewCreationListeners, IClassificationTypeRegistryService classificationTypeRegistryService, Lazy<HexCursorProviderFactory, ITextViewRoleMetadata>[] hexCursorProviderFactories)
		{
			if (roles == null)
			{
				throw new ArgumentNullException("roles");
			}
			if (hexEditorOptionsFactoryService == null)
			{
				throw new ArgumentNullException("hexEditorOptionsFactoryService");
			}
			if (commandService == null)
			{
				throw new ArgumentNullException("commandService");
			}
			if (hexViewClassifierAggregatorService == null)
			{
				throw new ArgumentNullException("hexViewClassifierAggregatorService");
			}
			if (hexAndAdornmentSequencerFactoryService == null)
			{
				throw new ArgumentNullException("hexAndAdornmentSequencerFactoryService");
			}
			if (classificationFormatMapService == null)
			{
				throw new ArgumentNullException("classificationFormatMapService");
			}
			if (editorFormatMapService == null)
			{
				throw new ArgumentNullException("editorFormatMapService");
			}
			if (spaceReservationStackProvider == null)
			{
				throw new ArgumentNullException("spaceReservationStackProvider");
			}
			if (wpfHexViewCreationListeners == null)
			{
				throw new ArgumentNullException("wpfHexViewCreationListeners");
			}
			if (hexViewCreationListeners == null)
			{
				throw new ArgumentNullException("hexViewCreationListeners");
			}
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			if (hexCursorProviderFactories == null)
			{
				throw new ArgumentNullException("hexCursorProviderFactories");
			}
			this.canvas = new WpfHexViewImpl.HexViewCanvas(this);
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.Buffer = buffer;
			this.thisHexLineTransformSource = new WpfHexViewImpl.MyHexLineTransformSource(this);
			if (bufferLineProviderFactoryService == null)
			{
				throw new ArgumentNullException("bufferLineProviderFactoryService");
			}
			this.bufferLineProviderFactoryService = bufferLineProviderFactoryService;
			this.mouseHoverHelper = new WpfHexViewImpl.MouseHoverHelper(this);
			this.physicalLineCache = new PhysicalLineCache(32);
			this.visiblePhysicalLines = new List<PhysicalLine>();
			this.invalidatedRegions = new List<HexBufferSpan>();
			if (formattedHexSourceFactoryService == null)
			{
				throw new ArgumentNullException("formattedHexSourceFactoryService");
			}
			this.formattedHexSourceFactoryService = formattedHexSourceFactoryService;
			this.zoomLevel = 100.0;
			DsImage.SetZoom(this.VisualElement, this.zoomLevel / 100.0);
			if (adornmentLayerDefinitionService == null)
			{
				throw new ArgumentNullException("adornmentLayerDefinitionService");
			}
			this.adornmentLayerDefinitionService = adornmentLayerDefinitionService;
			if (lineTransformProviderService == null)
			{
				throw new ArgumentNullException("lineTransformProviderService");
			}
			this.lineTransformProviderService = lineTransformProviderService;
			this.wpfHexViewCreationListeners = (from a in wpfHexViewCreationListeners
			where roles.ContainsAny(a.Metadata.TextViewRoles)
			select a).ToArray<Lazy<WpfHexViewCreationListener, IDeferrableTextViewRoleMetadata>>();
			this.hexViewCreationListeners = (from a in hexViewCreationListeners
			where roles.ContainsAny(a.Metadata.TextViewRoles)
			select a).ToArray<Lazy<HexViewCreationListener, IDeferrableTextViewRoleMetadata>>();
			this.recreateLineTransformProvider = true;
			this.normalAdornmentLayerCollection = new HexAdornmentLayerCollection(this, HexLayerKind.Normal);
			this.overlayAdornmentLayerCollection = new HexAdornmentLayerCollection(this, HexLayerKind.Overlay);
			this.underlayAdornmentLayerCollection = new HexAdornmentLayerCollection(this, HexLayerKind.Underlay);
			this.canvas.IsVisibleChanged += this.WpfHexView_IsVisibleChanged;
			this.Roles = roles;
			this.Options = hexEditorOptionsFactoryService.GetOptions(this);
			IEditorOptions options = this.Options;
			if (parentOptions == null)
			{
				throw new ArgumentNullException("parentOptions");
			}
			options.Parent = parentOptions;
			this.ViewScroller = new HexViewScrollerImpl(this);
			this.hasKeyboardFocus = this.canvas.IsKeyboardFocusWithin;
			this.oldViewState = new HexViewState(this);
			this.aggregateClassifier = hexViewClassifierAggregatorService.GetClassifier(this);
			this.hexAndAdornmentSequencer = hexAndAdornmentSequencerFactoryService.Create(this);
			this.classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap(this);
			this.editorFormatMap = editorFormatMapService.GetEditorFormatMap(this);
			this.spaceReservationStack = spaceReservationStackProvider.Create(this);
			this.textLayer = new TextLayer(this.GetAdornmentLayer("hex-Text"));
			this.HexSelection = new HexSelectionImpl(this, this.GetAdornmentLayer("hex-Selection"), this.editorFormatMap);
			this.HexCaret = new HexCaretImpl(this, this.GetAdornmentLayer("hex-Caret"), this.classificationFormatMap, classificationTypeRegistryService);
			this.canvas.Children.Add(this.underlayAdornmentLayerCollection);
			this.canvas.Children.Add(this.normalAdornmentLayerCollection);
			this.canvas.Children.Add(this.overlayAdornmentLayerCollection);
			this.canvas.Focusable = true;
			this.canvas.FocusVisualStyle = null;
			this.InitializeOptions();
			this.Options.OptionChanged += this.EditorOptions_OptionChanged;
			this.Buffer.ChangedLowPriority += this.HexBuffer_ChangedLowPriority;
			this.Buffer.BufferSpanInvalidated += this.Buffer_BufferSpanInvalidated;
			this.aggregateClassifier.ClassificationChanged += this.AggregateClassifier_ClassificationChanged;
			this.hexAndAdornmentSequencer.SequenceChanged += this.HexAndAdornmentSequencer_SequenceChanged;
			this.classificationFormatMap.ClassificationFormatMappingChanged += this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			this.editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
			this.spaceReservationStack.GotAggregateFocus += this.SpaceReservationStack_GotAggregateFocus;
			this.spaceReservationStack.LostAggregateFocus += this.SpaceReservationStack_LostAggregateFocus;
			this.UpdateBackground();
			this.CreateFormattedLineSource(this.ViewportWidth);
			HexBufferLineFormatter bufferLines = this.BufferLines;
			this.HexSelection.Initialize();
			this.HexCaret.Initialize();
			this.InitializeZoom();
			this.UpdateRemoveExtraTextLineVerticalPixels();
			if (this.Roles.Contains("hex-Interactive"))
			{
				this.RegisteredCommandElement = commandService.Register(this.VisualElement, this);
			}
			else
			{
				this.RegisteredCommandElement = NullRegisteredCommandElement.Instance;
			}
			this.hexCursorProviderInfoCollection = new WpfHexViewImpl.HexCursorProviderInfoCollection(this.CreateCursorProviders(hexCursorProviderFactories), Cursors.IBeam);
			this.hexCursorProviderInfoCollection.CursorChanged += this.HexCursorProviderInfoCollection_CursorChanged;
			this.canvas.Cursor = this.hexCursorProviderInfoCollection.Cursor;
			this.NotifyHexViewCreated();
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x0009FBEB File Offset: 0x0009DDEB
		private void HexCursorProviderInfoCollection_CursorChanged(Cursor newCursor)
		{
			if (this.IsClosed)
			{
				return;
			}
			this.canvas.Cursor = newCursor;
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x0009FC04 File Offset: 0x0009DE04
		private HexCursorProvider[] CreateCursorProviders(Lazy<HexCursorProviderFactory, ITextViewRoleMetadata>[] hexCursorProviderFactories)
		{
			List<HexCursorProvider> list = new List<HexCursorProvider>();
			foreach (Lazy<HexCursorProviderFactory, ITextViewRoleMetadata> lz in hexCursorProviderFactories)
			{
				if (this.Roles.ContainsAny(lz.Metadata.TextViewRoles))
				{
					HexCursorProvider provider = lz.Value.Create(this);
					if (provider != null)
					{
						list.Add(provider);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x0009FC64 File Offset: 0x0009DE64
		private void NotifyHexViewCreated()
		{
			Lazy<WpfHexViewCreationListener, IDeferrableTextViewRoleMetadata>[] array = this.wpfHexViewCreationListeners;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Value.HexViewCreated(this);
			}
			Lazy<HexViewCreationListener, IDeferrableTextViewRoleMetadata>[] array2 = this.hexViewCreationListeners;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Value.HexViewCreated(this);
			}
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x0009FCB8 File Offset: 0x0009DEB8
		private void DelayScreenRefresh()
		{
			if (this.IsClosed)
			{
				return;
			}
			if (this.screenRefreshTimer != null)
			{
				return;
			}
			int ms = this.Options.GetRefreshScreenOnChangeWaitMilliSeconds();
			if (ms > 0)
			{
				this.screenRefreshTimer = new DispatcherTimer(TimeSpan.FromMilliseconds((double)ms), DispatcherPriority.Normal, new EventHandler(this.RefreshScreenHandler), this.canvas.Dispatcher);
				return;
			}
			this.RefreshScreen();
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x0009FD19 File Offset: 0x0009DF19
		private void RefreshScreen()
		{
			this.DelayLayoutLines(true);
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x0009FD22 File Offset: 0x0009DF22
		private void RefreshScreenHandler(object sender, EventArgs e)
		{
			this.StopRefreshTimer();
			this.RefreshScreen();
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x0009FD30 File Offset: 0x0009DF30
		private void StopRefreshTimer()
		{
			DispatcherTimer dispatcherTimer = this.screenRefreshTimer;
			if (dispatcherTimer != null)
			{
				dispatcherTimer.Stop();
			}
			this.screenRefreshTimer = null;
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x0009FD4C File Offset: 0x0009DF4C
		private void Buffer_BufferSpanInvalidated(object sender, HexBufferSpanInvalidatedEventArgs e)
		{
			if (e.Span.Length > 0)
			{
				this.InvalidateSpan(new HexBufferSpan(this.Buffer, e.Span));
			}
			this.BufferChangedCommon();
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x0009FD94 File Offset: 0x0009DF94
		private void HexBuffer_ChangedLowPriority(object sender, HexContentChangedEventArgs e)
		{
			foreach (HexChange c in e.Changes)
			{
				if (c.OldSpan.Length > 0)
				{
					this.InvalidateSpan(new HexBufferSpan(this.Buffer, c.OldSpan));
				}
				if (c.NewSpan.Length > 0)
				{
					this.InvalidateSpan(new HexBufferSpan(this.Buffer, c.NewSpan));
				}
			}
			this.BufferChangedCommon();
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x0009FE44 File Offset: 0x0009E044
		private void BufferChangedCommon()
		{
			this.InvalidateFormattedLineSource(false);
			if (this.Options.IsRefreshScreenOnChangeEnabled())
			{
				this.DelayScreenRefresh();
			}
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x0009FE60 File Offset: 0x0009E060
		private void AggregateClassifier_ClassificationChanged(object sender, HexClassificationChangedEventArgs e)
		{
			this.canvas.Dispatcher.BeginInvoke(new Action(delegate()
			{
				this.InvalidateSpan(e.ChangeSpan);
			}), DispatcherPriority.Normal, Array.Empty<object>());
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x0009FEA5 File Offset: 0x0009E0A5
		private void ClassificationFormatMap_ClassificationFormatMappingChanged(object sender, EventArgs e)
		{
			this.canvas.Dispatcher.BeginInvoke(new Action(delegate()
			{
				if (this.IsClosed)
				{
					return;
				}
				this.UpdateForceClearTypeIfNeeded();
				this.InvalidateFormattedLineSource(true);
			}), DispatcherPriority.Normal, Array.Empty<object>());
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x0009FECB File Offset: 0x0009E0CB
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if (e.ChangedItems.Contains("TextView Background"))
			{
				this.UpdateBackground();
			}
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x0009FEE8 File Offset: 0x0009E0E8
		private void UpdateBackground()
		{
			ResourceDictionary bgProps = this.editorFormatMap.GetProperties("TextView Background");
			this.Background = ResourceDictionaryUtilities.GetBackgroundBrush(bgProps, SystemColors.WindowBrush);
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x0009FF18 File Offset: 0x0009E118
		private void HexAndAdornmentSequencer_SequenceChanged(object sender, HexAndAdornmentSequenceChangedEventArgs e)
		{
			this.canvas.Dispatcher.BeginInvoke(new Action(delegate()
			{
				this.InvalidateSpan(e.Span);
			}), DispatcherPriority.Normal, Array.Empty<object>());
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x0009FF60 File Offset: 0x0009E160
		private void InvalidateSpans(IEnumerable<HexBufferSpan> spans)
		{
			this.canvas.Dispatcher.VerifyAccess();
			int count = this.invalidatedRegions.Count;
			this.invalidatedRegions.AddRange(spans);
			if (this.invalidatedRegions.Count != count)
			{
				this.DelayLayoutLines(false);
			}
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x0009FFAA File Offset: 0x0009E1AA
		private void InvalidateSpan(HexBufferSpan span)
		{
			this.canvas.Dispatcher.VerifyAccess();
			this.invalidatedRegions.Add(span);
			this.DelayLayoutLines(false);
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x0009FFD0 File Offset: 0x0009E1D0
		private void DelayLayoutLines(bool refreshAllLines = false)
		{
			this.canvas.Dispatcher.VerifyAccess();
			if (this.IsClosed)
			{
				return;
			}
			if (refreshAllLines)
			{
				this.invalidatedRegions.Clear();
				this.invalidatedRegions.Add(new HexBufferSpan(new HexBufferPoint(this.Buffer, 0), new HexBufferPoint(this.Buffer, HexPosition.MaxEndPosition)));
			}
			if (this.delayLayoutLinesInProgress)
			{
				return;
			}
			this.delayLayoutLinesInProgress = true;
			this.canvas.Dispatcher.BeginInvoke(new Action(this.DelayLayoutLinesHandler), DispatcherPriority.DataBind, Array.Empty<object>());
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x000A0068 File Offset: 0x0009E268
		private void DelayLayoutLinesHandler()
		{
			this.DoDelayDisplayLines();
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x000A0070 File Offset: 0x0009E270
		private void DoDelayDisplayLines()
		{
			this.canvas.Dispatcher.VerifyAccess();
			if (this.IsClosed)
			{
				return;
			}
			if (!this.delayLayoutLinesInProgress)
			{
				return;
			}
			this.delayLayoutLinesInProgress = false;
			double verticalDistance;
			HexBufferPoint bufferPosition;
			if (this.wpfHexViewLineCollection == null)
			{
				verticalDistance = 0.0;
				bufferPosition = this.BufferLines.BufferStart;
			}
			else
			{
				HexViewLine firstVisibleLine = this.wpfHexViewLineCollection.FirstVisibleLine;
				verticalDistance = firstVisibleLine.Top - this.ViewportTop;
				bufferPosition = firstVisibleLine.BufferStart;
			}
			this.DisplayLines(bufferPosition, verticalDistance, ViewRelativePosition.Top, this.ViewportWidth, this.ViewportHeight, DisplayHexLineOptions.CanRecreateBufferLines, new double?(this.ViewportTop));
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x000A0106 File Offset: 0x0009E306
		private void InvalidateFormattedLineSource(bool refreshAllLines)
		{
			this.canvas.Dispatcher.VerifyAccess();
			this.formattedLineSourceIsInvalidated = true;
			this.recreateHexBufferLineFormatter = true;
			this.DelayLayoutLines(refreshAllLines);
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x000A012D File Offset: 0x0009E32D
		private void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
		{
			if (e.Property == TextOptions.TextFormattingModeProperty || e.Property == TextOptions.TextRenderingModeProperty)
			{
				this.InvalidateFormattedLineSource(true);
			}
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x000A0154 File Offset: 0x0009E354
		private void EditorOptions_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			this.UpdateOption(e.OptionId);
			if (e.OptionId == "HexView/RefreshScreenOnChange")
			{
				if (!this.Options.IsRefreshScreenOnChangeEnabled())
				{
					this.StopRefreshTimer();
					return;
				}
			}
			else
			{
				if (e.OptionId == "HexView/EnableColorization")
				{
					this.InvalidateFormattedLineSource(true);
					return;
				}
				if (e.OptionId == "HexView/RemoveExtraTextLineVerticalPixels")
				{
					this.UpdateRemoveExtraTextLineVerticalPixels();
				}
			}
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x000A01C8 File Offset: 0x0009E3C8
		private void UpdateRemoveExtraTextLineVerticalPixels()
		{
			bool newValue = this.Options.IsRemoveExtraTextLineVerticalPixelsEnabled();
			if (newValue == this.removeExtraTextLineVerticalPixels)
			{
				return;
			}
			this.removeExtraTextLineVerticalPixels = newValue;
			this.recreateLineTransformProvider = true;
			this.DelayLayoutLines(true);
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x000A0200 File Offset: 0x0009E400
		private void CreateFormattedLineSource(double viewportWidthOverride)
		{
			this.lastFormattedLineSourceViewportWidth = viewportWidthOverride;
			bool useDisplayMode = TextOptions.GetTextFormattingMode(this.canvas) == TextFormattingMode.Display;
			HexClassifier classifier = this.Options.IsColorizationEnabled() ? this.aggregateClassifier : NullHexClassifier.Instance;
			IDisposable disposable = this.formattedLineSource as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
			this.formattedLineSource = this.formattedHexSourceFactoryService.Create(2.0, useDisplayMode, classifier, this.hexAndAdornmentSequencer, this.classificationFormatMap);
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x000A027C File Offset: 0x0009E47C
		private void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
		{
			this.UpdateKeyboardFocus();
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x000A0284 File Offset: 0x0009E484
		private void SpaceReservationStack_GotAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateKeyboardFocus();
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x000A028C File Offset: 0x0009E48C
		private void SpaceReservationStack_LostAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateKeyboardFocus();
		}

		// Token: 0x0600260C RID: 9740 RVA: 0x000A0294 File Offset: 0x0009E494
		private void UpdateKeyboardFocus()
		{
			if (this.IsClosed)
			{
				return;
			}
			if (this.updateKeyboardFocusInProgress)
			{
				return;
			}
			this.updateKeyboardFocusInProgress = true;
			this.canvas.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				if (this.IsClosed)
				{
					return;
				}
				this.updateKeyboardFocusInProgress = false;
				bool newValue = this.HasAggregateFocus;
				if (this.hasKeyboardFocus != newValue)
				{
					this.hasKeyboardFocus = newValue;
					if (this.hasKeyboardFocus)
					{
						EventHandler gotAggregateFocus = this.GotAggregateFocus;
						if (gotAggregateFocus == null)
						{
							return;
						}
						gotAggregateFocus(this, EventArgs.Empty);
						return;
					}
					else
					{
						EventHandler lostAggregateFocus = this.LostAggregateFocus;
						if (lostAggregateFocus == null)
						{
							return;
						}
						lostAggregateFocus(this, EventArgs.Empty);
					}
				}
			}));
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x0600260D RID: 9741 RVA: 0x000A02CD File Offset: 0x0009E4CD
		// (set) Token: 0x0600260E RID: 9742 RVA: 0x000A02DA File Offset: 0x0009E4DA
		public override Brush Background
		{
			get
			{
				return this.canvas.Background;
			}
			set
			{
				if (this.canvas.Background != value)
				{
					this.canvas.Background = value;
					if (!this.IsClosed)
					{
						EventHandler<BackgroundBrushChangedEventArgs> backgroundBrushChanged = this.BackgroundBrushChanged;
						if (backgroundBrushChanged == null)
						{
							return;
						}
						backgroundBrushChanged(this, new BackgroundBrushChangedEventArgs(value));
					}
				}
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x0600260F RID: 9743 RVA: 0x000A0315 File Offset: 0x0009E515
		// (set) Token: 0x06002610 RID: 9744 RVA: 0x000A0320 File Offset: 0x0009E520
		public override double ZoomLevel
		{
			get
			{
				return this.zoomLevel;
			}
			set
			{
				if (this.IsClosed)
				{
					return;
				}
				double newValue = Math.Min(400.0, value);
				newValue = Math.Max(20.0, newValue);
				if (double.IsNaN(newValue) || Math.Abs(newValue - 100.0) < 0.01)
				{
					newValue = 100.0;
				}
				if (newValue == this.zoomLevel)
				{
					return;
				}
				this.zoomLevel = newValue;
				MetroWindow metroWindow = this.metroWindow;
				if (metroWindow != null)
				{
					metroWindow.SetScaleTransform(this.canvas, this.zoomLevel / 100.0);
				}
				EventHandler<ZoomLevelChangedEventArgs> zoomLevelChanged = this.ZoomLevelChanged;
				if (zoomLevelChanged != null)
				{
					zoomLevelChanged(this, new ZoomLevelChangedEventArgs(newValue, this.canvas.LayoutTransform));
				}
				DsImage.SetZoom(this.VisualElement, this.zoomLevel / 100.0);
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06002611 RID: 9745 RVA: 0x000A03FB File Offset: 0x0009E5FB
		private WpfHexViewLineCollectionImpl AllHexViewLines
		{
			get
			{
				if (this.InLayout)
				{
					throw new InvalidOperationException();
				}
				if (this.wpfHexViewLineCollection == null)
				{
					this.DoDelayDisplayLines();
				}
				return this.wpfHexViewLineCollection;
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06002612 RID: 9746 RVA: 0x000A041F File Offset: 0x0009E61F
		public override double LineHeight
		{
			get
			{
				return this.FormattedLineSource.LineHeight;
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06002613 RID: 9747 RVA: 0x000A042C File Offset: 0x0009E62C
		public override double ViewportTop
		{
			get
			{
				return this.viewportTop;
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06002614 RID: 9748 RVA: 0x000A0434 File Offset: 0x0009E634
		public override double ViewportBottom
		{
			get
			{
				return this.ViewportTop + this.ViewportHeight;
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06002615 RID: 9749 RVA: 0x000A0443 File Offset: 0x0009E643
		public override double ViewportRight
		{
			get
			{
				return this.ViewportLeft + this.ViewportWidth;
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06002616 RID: 9750 RVA: 0x000A0452 File Offset: 0x0009E652
		public override double ViewportWidth
		{
			get
			{
				return this.canvas.ActualWidth;
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06002617 RID: 9751 RVA: 0x000A045F File Offset: 0x0009E65F
		public override double ViewportHeight
		{
			get
			{
				return this.canvas.ActualHeight;
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06002618 RID: 9752 RVA: 0x000A046C File Offset: 0x0009E66C
		// (set) Token: 0x06002619 RID: 9753 RVA: 0x000A0474 File Offset: 0x0009E674
		public override double ViewportLeft
		{
			get
			{
				return this.viewportLeft;
			}
			set
			{
				if (double.IsNaN(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				double left = value;
				if (left < 0.0)
				{
					left = 0.0;
				}
				if (this.viewportLeft == left)
				{
					return;
				}
				this.viewportLeft = left;
				this.UpdateVisibleLines();
				Canvas.SetLeft(this.normalAdornmentLayerCollection, -this.viewportLeft);
				this.RaiseLayoutChanged();
				if (!this.IsClosed)
				{
					EventHandler viewportLeftChanged = this.ViewportLeftChanged;
					if (viewportLeftChanged == null)
					{
						return;
					}
					viewportLeftChanged(this, EventArgs.Empty);
				}
			}
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x000A04F9 File Offset: 0x0009E6F9
		private void RaiseLayoutChanged()
		{
			this.RaiseLayoutChanged(this.ViewportWidth, this.ViewportHeight, Array.Empty<HexViewLine>(), Array.Empty<HexViewLine>());
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x000A0518 File Offset: 0x0009E718
		private void RaiseLayoutChanged(double effectiveViewportWidth, double effectiveViewportHeight, HexViewLine[] newOrReformattedLines, HexViewLine[] translatedLines)
		{
			if (this.IsClosed)
			{
				return;
			}
			this.raisingLayoutChanged = true;
			HexViewState newViewState = new HexViewState(this, effectiveViewportWidth, effectiveViewportHeight);
			HexViewLayoutChangedEventArgs layoutChangedEventArgs = new HexViewLayoutChangedEventArgs(this.oldViewState, newViewState, newOrReformattedLines, translatedLines);
			EventHandler<HexViewLayoutChangedEventArgs> layoutChanged = this.LayoutChanged;
			if (layoutChanged != null)
			{
				layoutChanged(this, layoutChangedEventArgs);
			}
			this.oldViewState = newViewState;
			foreach (PhysicalLine physicalLine in this.visiblePhysicalLines)
			{
				foreach (HexFormattedLine hexFormattedLine in physicalLine.Lines)
				{
					hexFormattedLine.SetChange(TextViewLineChange.None);
					hexFormattedLine.SetDeltaY(0.0);
				}
			}
			this.raisingLayoutChanged = false;
			this.mouseHoverHelper.OnLayoutChanged();
			if (this.ShouldQueueSpaceReservationStackRefresh(layoutChangedEventArgs))
			{
				this.QueueSpaceReservationStackRefresh();
			}
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x000A05F8 File Offset: 0x0009E7F8
		private bool ShouldQueueSpaceReservationStackRefresh(HexViewLayoutChangedEventArgs e)
		{
			return e.OldViewState.ViewportLeft != e.NewViewState.ViewportLeft || e.OldViewState.ViewportTop != e.NewViewState.ViewportTop || e.OldViewState.ViewportWidth != e.NewViewState.ViewportWidth || e.OldViewState.ViewportHeight != e.NewViewState.ViewportHeight;
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x000A0670 File Offset: 0x0009E870
		public override void Close()
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException();
			}
			this.mouseHoverHelper.OnClosed();
			this.StopRefreshTimer();
			this.RegisteredCommandElement.Unregister();
			this.isClosed = true;
			EventHandler closed = this.Closed;
			if (closed != null)
			{
				closed(this, EventArgs.Empty);
			}
			HexClassifier hexClassifier = this.aggregateClassifier;
			if (hexClassifier != null)
			{
				((IDisposable)hexClassifier).Dispose();
			}
			this.HexCaret.Dispose();
			this.HexSelection.Dispose();
			IDisposable disposable = this.FormattedLineSource as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
			this.physicalLineCache.Dispose();
			this.textLayer.Dispose();
			foreach (PhysicalLine physicalLine in this.visiblePhysicalLines)
			{
				physicalLine.Dispose();
			}
			this.visiblePhysicalLines.Clear();
			IDisposable disposable2 = this.__lineTransformProvider as IDisposable;
			if (disposable2 != null)
			{
				disposable2.Dispose();
			}
			this.canvas.Loaded -= this.WpfHexView_Loaded;
			this.Options.OptionChanged -= this.EditorOptions_OptionChanged;
			this.Buffer.ChangedLowPriority -= this.HexBuffer_ChangedLowPriority;
			this.Buffer.BufferSpanInvalidated -= this.Buffer_BufferSpanInvalidated;
			this.aggregateClassifier.ClassificationChanged -= this.AggregateClassifier_ClassificationChanged;
			this.hexAndAdornmentSequencer.SequenceChanged -= this.HexAndAdornmentSequencer_SequenceChanged;
			this.classificationFormatMap.ClassificationFormatMappingChanged -= this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
			this.spaceReservationStack.GotAggregateFocus -= this.SpaceReservationStack_GotAggregateFocus;
			this.spaceReservationStack.LostAggregateFocus -= this.SpaceReservationStack_LostAggregateFocus;
			this.hexCursorProviderInfoCollection.CursorChanged -= this.HexCursorProviderInfoCollection_CursorChanged;
			this.hexCursorProviderInfoCollection.Dispose();
			if (this.metroWindow != null)
			{
				this.metroWindow.WindowDpiChanged -= this.MetroWindow_WindowDpiChanged;
			}
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x000A08A4 File Offset: 0x0009EAA4
		private void InitializeOptions()
		{
			this.UpdateOption("WpfHexView/ZoomLevel");
			this.UpdateOption("WpfHexView/ForceClearTypeIfNeeded");
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x000A08BC File Offset: 0x0009EABC
		private void UpdateOption(string optionId)
		{
			if (this.IsClosed)
			{
				return;
			}
			uint num = <PrivateImplementationDetails>.ComputeStringHash(optionId);
			if (num <= 2464053184U)
			{
				if (num <= 1530779604U)
				{
					if (num <= 1081330025U)
					{
						if (num != 20486149U)
						{
							if (num != 1081330025U)
							{
								return;
							}
							if (!(optionId == "HexView/ShowValuesColumn"))
							{
								return;
							}
						}
						else if (!(optionId == "HexView/OffsetLowerCaseHex"))
						{
							return;
						}
					}
					else if (num != 1417848936U)
					{
						if (num != 1530779604U)
						{
							return;
						}
						if (!(optionId == "WpfHexView/ZoomLevel"))
						{
							return;
						}
						if (this.Roles.Contains("hex-Zoomable"))
						{
							this.ZoomLevel = this.Options.ZoomLevel();
							return;
						}
						return;
					}
					else if (!(optionId == "HexView/GroupSizeInBytes"))
					{
						return;
					}
				}
				else if (num <= 2354735340U)
				{
					if (num != 2004206052U)
					{
						if (num != 2354735340U)
						{
							return;
						}
						if (!(optionId == "HexView/BytesPerLine"))
						{
							return;
						}
					}
					else if (!(optionId == "HexView/ValuesLowerCaseHex"))
					{
						return;
					}
				}
				else if (num != 2456327842U)
				{
					if (num != 2464053184U)
					{
						return;
					}
					if (!(optionId == "HexView/ShowOffsetColumn"))
					{
						return;
					}
				}
				else if (!(optionId == "HexView/ShowAsciiColumn"))
				{
					return;
				}
			}
			else if (num <= 3044627144U)
			{
				if (num <= 2603282749U)
				{
					if (num != 2494660963U)
					{
						if (num != 2603282749U)
						{
							return;
						}
						if (!(optionId == "HexView/UseRelativePositions"))
						{
							return;
						}
					}
					else if (!(optionId == "HexView/OffsetBitSize"))
					{
						return;
					}
				}
				else if (num != 2765021757U)
				{
					if (num != 3044627144U)
					{
						return;
					}
					if (!(optionId == "HexView/HexValuesDisplayFormat"))
					{
						return;
					}
				}
				else if (!(optionId == "HexView/HexOffsetFormat"))
				{
					return;
				}
			}
			else if (num <= 4068090606U)
			{
				if (num != 3648210363U)
				{
					if (num != 4068090606U)
					{
						return;
					}
					if (!(optionId == "HexView/EndPosition"))
					{
						return;
					}
				}
				else if (!(optionId == "HexView/StartPosition"))
				{
					return;
				}
			}
			else if (num != 4176769207U)
			{
				if (num != 4184660374U)
				{
					return;
				}
				if (!(optionId == "HexView/BasePosition"))
				{
					return;
				}
			}
			else
			{
				if (!(optionId == "WpfHexView/ForceClearTypeIfNeeded"))
				{
					return;
				}
				this.UpdateForceClearTypeIfNeeded();
				return;
			}
			this.InvalidateHexBufferLineFormatter();
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x000A0AEF File Offset: 0x0009ECEF
		private void UpdateForceClearTypeIfNeeded()
		{
			TextFormattingUtilities.UpdateForceClearTypeIfNeeded(this.canvas, this.Options.IsForceClearTypeIfNeededEnabled(), this.classificationFormatMap);
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x000A0B0D File Offset: 0x0009ED0D
		public override HexViewLine GetHexViewLineContainingBufferPosition(HexBufferPoint bufferPosition)
		{
			return this.GetWpfHexViewLineContainingBufferPosition(bufferPosition);
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x000A0B18 File Offset: 0x0009ED18
		public override WpfHexViewLine GetWpfHexViewLineContainingBufferPosition(HexBufferPoint bufferPosition)
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (bufferPosition.Buffer != this.Buffer)
			{
				throw new ArgumentException();
			}
			foreach (PhysicalLine physicalLine in this.visiblePhysicalLines)
			{
				HexFormattedLine lline = physicalLine.FindFormattedLineByBufferPosition(bufferPosition);
				if (lline != null)
				{
					return lline;
				}
			}
			HexFormattedLine cachedLine = this.physicalLineCache.FindFormattedLineByBufferPosition(bufferPosition);
			if (cachedLine != null)
			{
				return cachedLine;
			}
			PhysicalLine physLine = this.CreatePhysicalLineNoCache(bufferPosition, this.ViewportWidth);
			this.physicalLineCache.Add(physLine);
			HexFormattedLine hexFormattedLine = physLine.FindFormattedLineByBufferPosition(bufferPosition);
			if (hexFormattedLine == null)
			{
				throw new InvalidOperationException();
			}
			return hexFormattedLine;
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x000A0BD4 File Offset: 0x0009EDD4
		private PhysicalLine CreatePhysicalLineNoCache(HexBufferPoint bufferPosition, double viewportWidthOverride)
		{
			if (bufferPosition.Buffer != this.Buffer)
			{
				throw new ArgumentException();
			}
			if (this.formattedLineSourceIsInvalidated)
			{
				this.CreateFormattedLineSource(viewportWidthOverride);
			}
			return WpfHexViewImpl.CreatePhysicalLineNoCache(this.BufferLines, this.FormattedLineSource, bufferPosition);
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x000A0C0C File Offset: 0x0009EE0C
		private static PhysicalLine CreatePhysicalLineNoCache(HexBufferLineFormatter bufferLines, HexFormattedLineSource formattedLineSource, HexBufferPoint bufferPosition)
		{
			HexBufferLine bufferLine = bufferLines.GetLineFromPosition(bufferPosition);
			HexFormattedLine formattedLine = formattedLineSource.FormatLineInVisualBuffer(bufferLine);
			return new PhysicalLine(new HexFormattedLine[]
			{
				formattedLine
			});
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x000A0C38 File Offset: 0x0009EE38
		public override void DisplayHexLineContainingBufferPosition(HexBufferPoint bufferPosition, double verticalDistance, ViewRelativePosition relativeTo, double? viewportWidthOverride, double? viewportHeightOverride, DisplayHexLineOptions options)
		{
			this.DisplayLines(bufferPosition, verticalDistance, relativeTo, viewportWidthOverride ?? this.ViewportWidth, viewportHeightOverride ?? this.ViewportHeight, options, null);
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x000A0C90 File Offset: 0x0009EE90
		private void DisplayLines(HexBufferPoint bufferPosition, double verticalDistance, ViewRelativePosition relativeTo, double viewportWidthOverride, double viewportHeightOverride, DisplayHexLineOptions options, double? newViewportTop)
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException();
			}
			HexBufferLineFormatter oldBufferLines = this.hexBufferLineFormatter;
			HexBufferLineFormatterOptions oldHexBufferLineFormatterOptions = this.hexBufferLineFormatterOptions;
			bool raiseBufferLinesChangedEvent = false;
			bool revalidateBufferPosition = false;
			this.canvas.Dispatcher.VerifyAccess();
			if (bufferPosition.Buffer != this.Buffer)
			{
				throw new ArgumentException();
			}
			if (relativeTo != ViewRelativePosition.Top && relativeTo != ViewRelativePosition.Bottom)
			{
				throw new ArgumentOutOfRangeException("relativeTo");
			}
			if (viewportHeightOverride < 0.0 || double.IsNaN(viewportHeightOverride))
			{
				throw new ArgumentOutOfRangeException("viewportHeightOverride");
			}
			if (viewportWidthOverride < 0.0 || double.IsNaN(viewportWidthOverride))
			{
				throw new ArgumentOutOfRangeException("viewportWidthOverride");
			}
			bool invalidateAllLines = false;
			if (this.recreateHexBufferLineFormatter)
			{
				invalidateAllLines = true;
			}
			if (viewportWidthOverride != this.lastViewportWidth || viewportWidthOverride != this.lastFormattedLineSourceViewportWidth)
			{
				invalidateAllLines = true;
				this.lastViewportWidth = viewportWidthOverride;
			}
			this.delayLayoutLinesInProgress = false;
			if (invalidateAllLines)
			{
				this.invalidatedRegions.Clear();
				this.invalidatedRegions.Add(new HexBufferSpan(new HexBufferPoint(this.Buffer, 0), new HexBufferPoint(this.Buffer, HexPosition.MaxEndPosition)));
			}
			NormalizedHexBufferSpanCollection regionsToInvalidate = new NormalizedHexBufferSpanCollection(this.invalidatedRegions);
			this.invalidatedRegions.Clear();
			if (this.invalidatedRegions.Capacity > 100)
			{
				this.invalidatedRegions.TrimExcess();
			}
			if (invalidateAllLines || this.formattedLineSourceIsInvalidated)
			{
				this.CreateFormattedLineSource(viewportWidthOverride);
				this.formattedLineSourceIsInvalidated = false;
				this.recreateHexBufferLineFormatter = true;
			}
			if (this.recreateHexBufferLineFormatter)
			{
				this.recreateHexBufferLineFormatter = false;
				raiseBufferLinesChangedEvent = true;
				if ((options & DisplayHexLineOptions.CanRecreateBufferLines) != DisplayHexLineOptions.None)
				{
					this.hexBufferLineFormatter = null;
					revalidateBufferPosition = true;
				}
			}
			HexLineTransformProvider lineTransformProvider = this.LineTransformProvider;
			if (this.InLayout)
			{
				throw new InvalidOperationException();
			}
			this.inLayout = true;
			IEnumerable<HexViewLine> collection;
			if (this.wpfHexViewLineCollection != null)
			{
				IEnumerable<HexViewLine> enumerable = this.wpfHexViewLineCollection;
				collection = enumerable;
			}
			else
			{
				IEnumerable<HexViewLine> enumerable = Array.Empty<HexViewLine>();
				collection = enumerable;
			}
			HashSet<HexViewLine> oldVisibleLines = new HashSet<HexViewLine>(collection);
			WpfHexViewLineCollectionImpl wpfHexViewLineCollectionImpl = this.wpfHexViewLineCollection;
			if (wpfHexViewLineCollectionImpl != null)
			{
				wpfHexViewLineCollectionImpl.Invalidate();
			}
			WpfHexViewImpl.LayoutHelper layoutHelper = new WpfHexViewImpl.LayoutHelper(this.BufferLines, lineTransformProvider, newViewportTop.GetValueOrDefault(), oldVisibleLines, this.GetValidCachedLines(regionsToInvalidate), this.FormattedLineSource);
			if (revalidateBufferPosition)
			{
				if (bufferPosition < this.BufferLines.BufferStart)
				{
					bufferPosition = this.BufferLines.BufferStart;
					relativeTo = ViewRelativePosition.Top;
					verticalDistance = 0.0;
				}
				else if (bufferPosition > this.BufferLines.BufferEnd)
				{
					bufferPosition = this.BufferLines.BufferEnd;
					relativeTo = ViewRelativePosition.Bottom;
					verticalDistance = 0.0;
				}
			}
			layoutHelper.LayoutLines(bufferPosition, relativeTo, verticalDistance, this.ViewportLeft, viewportWidthOverride, viewportHeightOverride);
			this.visiblePhysicalLines.AddRange(layoutHelper.AllVisiblePhysicalLines);
			this.wpfHexViewLineCollection = new WpfHexViewLineCollectionImpl(this, layoutHelper.AllVisibleLines);
			if (!this.InLayout)
			{
				throw new InvalidOperationException();
			}
			this.inLayout = false;
			this.textLayer.AddVisibleLines(layoutHelper.AllVisibleLines);
			WpfHexViewLine[] newOrReformattedLines = layoutHelper.NewOrReformattedLines.ToArray();
			WpfHexViewLine[] translatedLines = layoutHelper.TranslatedLines.ToArray();
			if (layoutHelper.NewViewportTop != this.viewportTop)
			{
				this.viewportTop = layoutHelper.NewViewportTop;
				Canvas.SetTop(this.normalAdornmentLayerCollection, -this.viewportTop);
			}
			if ((options & DisplayHexLineOptions.CanRecreateBufferLines) != DisplayHexLineOptions.None)
			{
				if (raiseBufferLinesChangedEvent)
				{
					this.RaiseBufferLinesChanged(oldBufferLines);
				}
			}
			else if (raiseBufferLinesChangedEvent && oldBufferLines == this.hexBufferLineFormatter && !this.GetHexBufferLineFormatterOptions().Equals(oldHexBufferLineFormatterOptions))
			{
				this.canvas.Dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(delegate()
				{
					if (oldBufferLines == this.hexBufferLineFormatter)
					{
						this.hexBufferLineFormatter = null;
						HexBufferLineFormatter bufferLines = this.BufferLines;
						this.RaiseBufferLinesChanged(oldBufferLines);
						HexViewLine line = this.wpfHexViewLineCollection.FirstVisibleLine;
						verticalDistance = line.Top - this.ViewportTop;
						bufferPosition = line.BufferStart;
						if (bufferPosition < this.BufferLines.BufferStart)
						{
							bufferPosition = this.BufferLines.BufferStart;
						}
						else if (bufferPosition > this.BufferLines.BufferEnd)
						{
							bufferPosition = this.BufferLines.BufferEnd;
						}
						this.DisplayLines(bufferPosition, verticalDistance, ViewRelativePosition.Top, this.ViewportWidth, this.ViewportHeight, DisplayHexLineOptions.CanRecreateBufferLines, new double?(this.ViewportTop));
					}
				}));
			}
			HexViewLine[] array = newOrReformattedLines;
			HexViewLine[] newOrReformattedLines2 = array;
			array = translatedLines;
			this.RaiseLayoutChanged(viewportWidthOverride, viewportHeightOverride, newOrReformattedLines2, array);
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x000A1054 File Offset: 0x0009F254
		private void RaiseBufferLinesChanged(HexBufferLineFormatter oldBufferLines)
		{
			HexBufferLineFormatter newBufferLines = this.BufferLines;
			EventHandler<BufferLinesChangedEventArgs> bufferLinesChanged = this.BufferLinesChanged;
			if (bufferLinesChanged == null)
			{
				return;
			}
			bufferLinesChanged(this, new BufferLinesChangedEventArgs(oldBufferLines, newBufferLines));
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x000A1080 File Offset: 0x0009F280
		private List<PhysicalLine> GetValidCachedLines(NormalizedHexBufferSpanCollection regionsToInvalidate)
		{
			List<PhysicalLine> lines = new List<PhysicalLine>(this.visiblePhysicalLines);
			lines.AddRange(this.physicalLineCache.TakeOwnership());
			this.visiblePhysicalLines.Clear();
			bool invalidateAll = false;
			if (regionsToInvalidate.Count == 1)
			{
				HexBufferSpan r = regionsToInvalidate[0];
				if (r.Start <= this.BufferLines.BufferStart && r.End >= this.BufferLines.BufferEnd)
				{
					invalidateAll = true;
				}
			}
			if (invalidateAll)
			{
				foreach (PhysicalLine physicalLine in lines)
				{
					physicalLine.Dispose();
				}
				lines.Clear();
				return lines;
			}
			HexBufferLineFormatter bufferLines = this.BufferLines;
			for (int i = lines.Count - 1; i >= 0; i--)
			{
				PhysicalLine line = lines[i];
				if (line.BufferLines != bufferLines || line.OverlapsWith(regionsToInvalidate))
				{
					line.Dispose();
					lines.RemoveAt(i);
				}
				else
				{
					line.UpdateIsLastLine();
				}
			}
			return lines;
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x000A11A0 File Offset: 0x0009F3A0
		public override HexAdornmentLayer GetAdornmentLayer(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			MetadataAndOrder<IAdornmentLayersMetadata>? info = this.adornmentLayerDefinitionService.GetLayerDefinition(name);
			if (info == null)
			{
				throw new ArgumentException("Adornment layer " + name + " doesn't exist");
			}
			switch (WpfHexViewImpl.GetLayerKind(info.Value.Metadata))
			{
			default:
				return this.normalAdornmentLayerCollection.GetAdornmentLayer(info.Value);
			case HexLayerKind.Overlay:
				return this.overlayAdornmentLayerCollection.GetAdornmentLayer(info.Value);
			case HexLayerKind.Underlay:
				return this.underlayAdornmentLayerCollection.GetAdornmentLayer(info.Value);
			}
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x000A1246 File Offset: 0x0009F446
		private static HexLayerKind GetLayerKind(IAdornmentLayersMetadata md)
		{
			if (md.IsOverlayLayer)
			{
				return HexLayerKind.Overlay;
			}
			return md.LayerKind;
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x000A1258 File Offset: 0x0009F458
		private void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
		{
			if (!this.IsClosed)
			{
				if (sizeInfo.PreviousSize.Height != sizeInfo.NewSize.Height)
				{
					EventHandler viewportHeightChanged = this.ViewportHeightChanged;
					if (viewportHeightChanged != null)
					{
						viewportHeightChanged(this, EventArgs.Empty);
					}
				}
				if (sizeInfo.PreviousSize.Width != sizeInfo.NewSize.Width)
				{
					EventHandler viewportWidthChanged = this.ViewportWidthChanged;
					if (viewportWidthChanged != null)
					{
						viewportWidthChanged(this, EventArgs.Empty);
					}
				}
				this.UpdateVisibleLines();
				this.RaiseLayoutChanged();
				this.InvalidateFormattedLineSource(false);
			}
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x000A12EA File Offset: 0x0009F4EA
		private void UpdateVisibleLines()
		{
			this.UpdateVisibleLines(this.ViewportWidth, this.ViewportHeight);
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x000A1300 File Offset: 0x0009F500
		private void UpdateVisibleLines(double viewportWidthOverride, double ViewportHeightOverride)
		{
			if (this.wpfHexViewLineCollection == null)
			{
				return;
			}
			foreach (HexViewLine hexViewLine in this.wpfHexViewLineCollection)
			{
				((HexFormattedLine)hexViewLine).SetVisibleArea(new Rect(this.ViewportLeft, this.ViewportTop, viewportWidthOverride, ViewportHeightOverride));
			}
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x000A136C File Offset: 0x0009F56C
		private void InitializeZoom()
		{
			Window window = Window.GetWindow(this.canvas);
			this.metroWindow = (window as MetroWindow);
			if (window != null && this.metroWindow == null)
			{
				return;
			}
			if (this.metroWindow == null)
			{
				this.canvas.Loaded += this.WpfHexView_Loaded;
				return;
			}
			this.metroWindow.WindowDpiChanged += this.MetroWindow_WindowDpiChanged;
			this.MetroWindow_WindowDpiChanged(this.metroWindow, EventArgs.Empty);
			EventHandler<ZoomLevelChangedEventArgs> zoomLevelChanged = this.ZoomLevelChanged;
			if (zoomLevelChanged == null)
			{
				return;
			}
			zoomLevelChanged(this, new ZoomLevelChangedEventArgs(this.ZoomLevel, this.canvas.LayoutTransform));
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x000A140C File Offset: 0x0009F60C
		private void WpfHexView_Loaded(object sender, RoutedEventArgs e)
		{
			this.canvas.Loaded -= this.WpfHexView_Loaded;
			Window window = Window.GetWindow(this.canvas);
			this.metroWindow = (window as MetroWindow);
			if (this.metroWindow == null)
			{
				return;
			}
			this.metroWindow.WindowDpiChanged += this.MetroWindow_WindowDpiChanged;
			this.MetroWindow_WindowDpiChanged(this.metroWindow, EventArgs.Empty);
			EventHandler<ZoomLevelChangedEventArgs> zoomLevelChanged = this.ZoomLevelChanged;
			if (zoomLevelChanged == null)
			{
				return;
			}
			zoomLevelChanged(this, new ZoomLevelChangedEventArgs(this.ZoomLevel, this.canvas.LayoutTransform));
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x000A14A0 File Offset: 0x0009F6A0
		private void MetroWindow_WindowDpiChanged(object sender, EventArgs e)
		{
			((MetroWindow)sender).SetScaleTransform(this.canvas, this.ZoomLevel / 100.0);
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x000A14C3 File Offset: 0x0009F6C3
		private HexLineTransformProvider LineTransformProvider
		{
			get
			{
				if (this.recreateLineTransformProvider)
				{
					this.__lineTransformProvider = this.lineTransformProviderService.Create(this, this.removeExtraTextLineVerticalPixels);
					this.recreateLineTransformProvider = false;
				}
				return this.__lineTransformProvider;
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06002632 RID: 9778 RVA: 0x000A14F2 File Offset: 0x0009F6F2
		public override HexLineTransformSource LineTransformSource
		{
			get
			{
				return this.thisHexLineTransformSource;
			}
		}

		// Token: 0x140000BB RID: 187
		// (add) Token: 0x06002633 RID: 9779 RVA: 0x000A14FA File Offset: 0x0009F6FA
		// (remove) Token: 0x06002634 RID: 9780 RVA: 0x000A1508 File Offset: 0x0009F708
		public override event EventHandler<HexMouseHoverEventArgs> MouseHover
		{
			add
			{
				this.mouseHoverHelper.MouseHover += value;
			}
			remove
			{
				this.mouseHoverHelper.MouseHover -= value;
			}
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x000A1516 File Offset: 0x0009F716
		public override HexSpaceReservationManager GetSpaceReservationManager(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.spaceReservationStack.GetSpaceReservationManager(name);
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x000A1532 File Offset: 0x0009F732
		public override void QueueSpaceReservationStackRefresh()
		{
			if (this.IsClosed)
			{
				return;
			}
			if (this.queueSpaceReservationStackRefreshInProgress)
			{
				return;
			}
			this.queueSpaceReservationStackRefreshInProgress = true;
			this.canvas.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				if (this.IsClosed)
				{
					return;
				}
				this.queueSpaceReservationStackRefreshInProgress = false;
				this.spaceReservationStack.Refresh();
			}));
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x000A156B File Offset: 0x0009F76B
		private void WpfHexView_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.QueueSpaceReservationStackRefresh();
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x000A1573 File Offset: 0x0009F773
		internal bool IsMouseOverOverlayLayerElement(MouseEventArgs e)
		{
			return this.overlayAdornmentLayerCollection.IsMouseOverOverlayLayerElement(e);
		}

		// Token: 0x140000BC RID: 188
		// (add) Token: 0x06002639 RID: 9785 RVA: 0x000A1584 File Offset: 0x0009F784
		// (remove) Token: 0x0600263A RID: 9786 RVA: 0x000A15BC File Offset: 0x0009F7BC
		public override event EventHandler<BufferLinesChangedEventArgs> BufferLinesChanged;

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x0600263B RID: 9787 RVA: 0x000A15F4 File Offset: 0x0009F7F4
		public override HexBufferLineFormatter BufferLines
		{
			get
			{
				if (this.hexBufferLineFormatter == null)
				{
					this.hexBufferLineFormatter = this.bufferLineProviderFactoryService.Create(this.Buffer, this.hexBufferLineFormatterOptions = this.GetHexBufferLineFormatterOptions());
				}
				return this.hexBufferLineFormatter;
			}
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x000A1635 File Offset: 0x0009F835
		private void InvalidateHexBufferLineFormatter()
		{
			this.canvas.Dispatcher.VerifyAccess();
			this.recreateHexBufferLineFormatter = true;
			this.DelayLayoutLines(true);
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x000A1658 File Offset: 0x0009F858
		private HexBufferLineFormatterOptions GetHexBufferLineFormatterOptions()
		{
			HexBufferLineFormatterOptions options = new HexBufferLineFormatterOptions();
			options.CharsPerLine = (int)((this.lastFormattedLineSourceViewportWidth - this.FormattedLineSource.BaseIndentation) / this.FormattedLineSource.ColumnWidth);
			options.BytesPerLine = this.Options.GetBytesPerLine();
			options.GroupSizeInBytes = this.Options.GetGroupSizeInBytes();
			options.ShowOffset = this.Options.ShowOffsetColumn();
			options.OffsetLowerCaseHex = this.Options.IsOffsetLowerCaseHexEnabled();
			options.OffsetFormat = this.Options.GetOffsetFormat();
			options.StartPosition = this.Options.GetStartPosition();
			options.EndPosition = this.Options.GetEndPosition();
			options.BasePosition = this.Options.GetBasePosition();
			options.UseRelativePositions = this.Options.UseRelativePositions();
			options.ShowValues = this.Options.ShowValuesColumn();
			options.ValuesLowerCaseHex = this.Options.IsValuesLowerCaseHexEnabled();
			options.OffsetBitSize = this.Options.GetOffsetBitSize();
			options.ValuesFormat = this.Options.GetValuesDisplayFormat();
			options.ShowAscii = this.Options.ShowAsciiColumn();
			options.ColumnOrder = new HexColumnType[]
			{
				HexColumnType.Offset,
				HexColumnType.Values,
				HexColumnType.Ascii
			};
			if (options.CharsPerLine <= 0)
			{
				options.CharsPerLine = 80;
			}
			if (options.BytesPerLine < HexBufferLineFormatterOptions.MinBytesPerLine)
			{
				options.BytesPerLine = 0;
			}
			else if (options.BytesPerLine > HexBufferLineFormatterOptions.MaxBytesPerLine)
			{
				options.BytesPerLine = HexBufferLineFormatterOptions.MaxBytesPerLine;
			}
			if (options.GroupSizeInBytes < 0)
			{
				options.GroupSizeInBytes = 0;
			}
			if (options.StartPosition >= HexPosition.MaxEndPosition)
			{
				options.StartPosition = 0;
			}
			if (options.EndPosition > HexPosition.MaxEndPosition)
			{
				options.EndPosition = HexPosition.MaxEndPosition;
			}
			if (options.StartPosition > options.EndPosition)
			{
				options.StartPosition = options.EndPosition;
			}
			if (options.BasePosition >= HexPosition.MaxEndPosition)
			{
				options.BasePosition = 0;
			}
			if (options.OffsetBitSize < HexBufferLineFormatterOptions.MinOffsetBitSize)
			{
				options.OffsetBitSize = HexBufferLineFormatterOptions.MinOffsetBitSize;
			}
			else if (options.OffsetBitSize > HexBufferLineFormatterOptions.MaxOffsetBitSize)
			{
				options.OffsetBitSize = HexBufferLineFormatterOptions.MaxOffsetBitSize;
			}
			if (options.OffsetFormat < HexOffsetFormat.Hex || options.OffsetFormat > HexOffsetFormat.HexAssembly)
			{
				options.OffsetFormat = HexOffsetFormat.Hex;
			}
			if (options.ValuesFormat < HexValuesDisplayFormat.HexByte || options.ValuesFormat > HexValuesDisplayFormat.DoubleBigEndian)
			{
				options.ValuesFormat = HexValuesDisplayFormat.HexByte;
			}
			return options;
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x000A18BF File Offset: 0x0009FABF
		public override void Refresh()
		{
			this.Buffer.Refresh();
		}

		// Token: 0x04000EB5 RID: 3765
		private HexFormattedLineSource formattedLineSource;

		// Token: 0x04000EB6 RID: 3766
		private bool inLayout;

		// Token: 0x04000EB7 RID: 3767
		private readonly Canvas canvas;

		// Token: 0x04000EB8 RID: 3768
		private readonly FormattedHexSourceFactoryService formattedHexSourceFactoryService;

		// Token: 0x04000EB9 RID: 3769
		private readonly HexClassifier aggregateClassifier;

		// Token: 0x04000EBA RID: 3770
		private readonly HexAndAdornmentSequencer hexAndAdornmentSequencer;

		// Token: 0x04000EBB RID: 3771
		private readonly HexBufferLineFormatterFactoryService bufferLineProviderFactoryService;

		// Token: 0x04000EBC RID: 3772
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x04000EBD RID: 3773
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x04000EBE RID: 3774
		private readonly HexSpaceReservationStack spaceReservationStack;

		// Token: 0x04000EBF RID: 3775
		private readonly HexAdornmentLayerDefinitionService adornmentLayerDefinitionService;

		// Token: 0x04000EC0 RID: 3776
		private readonly HexLineTransformProviderService lineTransformProviderService;

		// Token: 0x04000EC1 RID: 3777
		private readonly Lazy<WpfHexViewCreationListener, IDeferrableTextViewRoleMetadata>[] wpfHexViewCreationListeners;

		// Token: 0x04000EC2 RID: 3778
		private readonly Lazy<HexViewCreationListener, IDeferrableTextViewRoleMetadata>[] hexViewCreationListeners;

		// Token: 0x04000EC3 RID: 3779
		private readonly HexAdornmentLayerCollection normalAdornmentLayerCollection;

		// Token: 0x04000EC4 RID: 3780
		private readonly HexAdornmentLayerCollection overlayAdornmentLayerCollection;

		// Token: 0x04000EC5 RID: 3781
		private readonly HexAdornmentLayerCollection underlayAdornmentLayerCollection;

		// Token: 0x04000EC6 RID: 3782
		private readonly PhysicalLineCache physicalLineCache;

		// Token: 0x04000EC7 RID: 3783
		private readonly List<PhysicalLine> visiblePhysicalLines;

		// Token: 0x04000EC8 RID: 3784
		private readonly TextLayer textLayer;

		// Token: 0x04000EC9 RID: 3785
		private readonly WpfHexViewImpl.HexCursorProviderInfoCollection hexCursorProviderInfoCollection;

		// Token: 0x04000ECA RID: 3786
		[Export(typeof(HexAdornmentLayerDefinition))]
		[Name("hex-Text")]
		[Order(After = "hex-BottomLayer", Before = "hex-TopLayer")]
		[Order(After = "hex-Selection", Before = "hex-Caret")]
		private static readonly HexAdornmentLayerDefinition textAdornmentLayerDefinition;

		// Token: 0x04000ECB RID: 3787
		[Export(typeof(HexAdornmentLayerDefinition))]
		[Name("hex-Caret")]
		[Order(After = "hex-BottomLayer", Before = "hex-TopLayer")]
		[Order(After = "hex-Text")]
		private static readonly HexAdornmentLayerDefinition caretAdornmentLayerDefinition;

		// Token: 0x04000ECC RID: 3788
		[Export(typeof(HexAdornmentLayerDefinition))]
		[Name("hex-Selection")]
		[Order(After = "hex-BottomLayer", Before = "hex-TopLayer")]
		[Order(Before = "hex-Text")]
		private static readonly HexAdornmentLayerDefinition selectionAdornmentLayerDefinition;

		// Token: 0x04000ECD RID: 3789
		private DispatcherTimer screenRefreshTimer;

		// Token: 0x04000ECE RID: 3790
		private bool delayLayoutLinesInProgress;

		// Token: 0x04000ECF RID: 3791
		private readonly List<HexBufferSpan> invalidatedRegions;

		// Token: 0x04000ED0 RID: 3792
		private bool formattedLineSourceIsInvalidated;

		// Token: 0x04000ED1 RID: 3793
		private double lastFormattedLineSourceViewportWidth = double.NaN;

		// Token: 0x04000ED2 RID: 3794
		private bool hasKeyboardFocus;

		// Token: 0x04000ED3 RID: 3795
		private bool updateKeyboardFocusInProgress;

		// Token: 0x04000ED4 RID: 3796
		private double zoomLevel;

		// Token: 0x04000ED5 RID: 3797
		private WpfHexViewLineCollectionImpl wpfHexViewLineCollection;

		// Token: 0x04000ED6 RID: 3798
		private double viewportTop;

		// Token: 0x04000ED7 RID: 3799
		private double viewportLeft;

		// Token: 0x04000ED8 RID: 3800
		private HexViewState oldViewState;

		// Token: 0x04000ED9 RID: 3801
		private bool raisingLayoutChanged;

		// Token: 0x04000EDA RID: 3802
		private bool isClosed;

		// Token: 0x04000EDB RID: 3803
		private double lastViewportWidth = double.NaN;

		// Token: 0x04000EDC RID: 3804
		private MetroWindow metroWindow;

		// Token: 0x04000EDD RID: 3805
		private HexLineTransformProvider __lineTransformProvider;

		// Token: 0x04000EDE RID: 3806
		private bool recreateLineTransformProvider;

		// Token: 0x04000EDF RID: 3807
		private bool removeExtraTextLineVerticalPixels;

		// Token: 0x04000EE0 RID: 3808
		private readonly HexLineTransformSource thisHexLineTransformSource;

		// Token: 0x04000EE1 RID: 3809
		private readonly WpfHexViewImpl.MouseHoverHelper mouseHoverHelper;

		// Token: 0x04000EE2 RID: 3810
		private bool queueSpaceReservationStackRefreshInProgress;

		// Token: 0x04000EE4 RID: 3812
		private HexBufferLineFormatterOptions hexBufferLineFormatterOptions;

		// Token: 0x04000EE5 RID: 3813
		private HexBufferLineFormatter hexBufferLineFormatter;

		// Token: 0x04000EE6 RID: 3814
		private bool recreateHexBufferLineFormatter;

		// Token: 0x02000AB0 RID: 2736
		private sealed class HexViewCanvas : Canvas
		{
			// Token: 0x0600446E RID: 17518 RVA: 0x000FE7F4 File Offset: 0x000FC9F4
			public HexViewCanvas(WpfHexViewImpl owner)
			{
				this.owner = owner;
			}

			// Token: 0x0600446F RID: 17519 RVA: 0x000FE803 File Offset: 0x000FCA03
			protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
			{
				base.OnPropertyChanged(e);
				this.owner.OnPropertyChanged(e);
			}

			// Token: 0x06004470 RID: 17520 RVA: 0x000FE818 File Offset: 0x000FCA18
			protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
			{
				this.owner.OnIsKeyboardFocusWithinChanged(e);
				base.OnIsKeyboardFocusWithinChanged(e);
			}

			// Token: 0x06004471 RID: 17521 RVA: 0x000FE82D File Offset: 0x000FCA2D
			protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
			{
				this.owner.OnRenderSizeChanged(sizeInfo);
				base.OnRenderSizeChanged(sizeInfo);
			}

			// Token: 0x04001E5B RID: 7771
			private readonly WpfHexViewImpl owner;
		}

		// Token: 0x02000AB1 RID: 2737
		private sealed class HexCursorProviderInfoCollection
		{
			// Token: 0x170011E7 RID: 4583
			// (get) Token: 0x06004472 RID: 17522 RVA: 0x000FE844 File Offset: 0x000FCA44
			public Cursor Cursor
			{
				get
				{
					Cursor cursor = this.defaultCursor;
					double priority = double.NegativeInfinity;
					WpfHexViewImpl.HexCursorProviderInfoCollection.ProviderInfo[] array = this.providerInfos;
					for (int i = 0; i < array.Length; i++)
					{
						HexCursorInfo info = array[i].CursorInfo;
						if (info.Cursor != null && info.Priority > priority)
						{
							cursor = info.Cursor;
							priority = info.Priority;
						}
					}
					return cursor ?? this.defaultCursor;
				}
			}

			// Token: 0x140000F3 RID: 243
			// (add) Token: 0x06004473 RID: 17523 RVA: 0x000FE8B0 File Offset: 0x000FCAB0
			// (remove) Token: 0x06004474 RID: 17524 RVA: 0x000FE8E8 File Offset: 0x000FCAE8
			public event Action<Cursor> CursorChanged;

			// Token: 0x06004475 RID: 17525 RVA: 0x000FE920 File Offset: 0x000FCB20
			public HexCursorProviderInfoCollection(HexCursorProvider[] hexCursorProviders, Cursor defaultCursor)
			{
				this.providerInfos = (from a in hexCursorProviders
				select new WpfHexViewImpl.HexCursorProviderInfoCollection.ProviderInfo(a)).ToArray<WpfHexViewImpl.HexCursorProviderInfoCollection.ProviderInfo>();
				this.defaultCursor = defaultCursor;
				for (int i = 0; i < hexCursorProviders.Length; i++)
				{
					hexCursorProviders[i].CursorInfoChanged += this.Provider_CursorInfoChanged;
				}
				this.cachedCursor = this.Cursor;
			}

			// Token: 0x06004476 RID: 17526 RVA: 0x000FE99C File Offset: 0x000FCB9C
			private void Provider_CursorInfoChanged(object sender, EventArgs e)
			{
				WpfHexViewImpl.HexCursorProviderInfoCollection.ProviderInfo providerInfo = this.providerInfos.FirstOrDefault((WpfHexViewImpl.HexCursorProviderInfoCollection.ProviderInfo a) => a.Provider == sender);
				if (providerInfo == null)
				{
					return;
				}
				providerInfo.CursorInfo = providerInfo.Provider.CursorInfo;
				Cursor newCursor = this.Cursor;
				if (newCursor != this.cachedCursor)
				{
					this.cachedCursor = newCursor;
					Action<Cursor> cursorChanged = this.CursorChanged;
					if (cursorChanged == null)
					{
						return;
					}
					cursorChanged(this.cachedCursor);
				}
			}

			// Token: 0x06004477 RID: 17527 RVA: 0x000FEA10 File Offset: 0x000FCC10
			public void Dispose()
			{
				WpfHexViewImpl.HexCursorProviderInfoCollection.ProviderInfo[] array = this.providerInfos;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Provider.CursorInfoChanged -= this.Provider_CursorInfoChanged;
				}
			}

			// Token: 0x04001E5C RID: 7772
			private readonly WpfHexViewImpl.HexCursorProviderInfoCollection.ProviderInfo[] providerInfos;

			// Token: 0x04001E5D RID: 7773
			private readonly Cursor defaultCursor;

			// Token: 0x04001E5E RID: 7774
			private Cursor cachedCursor;

			// Token: 0x02000C8A RID: 3210
			private sealed class ProviderInfo
			{
				// Token: 0x17001366 RID: 4966
				// (get) Token: 0x06004D38 RID: 19768 RVA: 0x00115928 File Offset: 0x00113B28
				public HexCursorProvider Provider { get; }

				// Token: 0x17001367 RID: 4967
				// (get) Token: 0x06004D39 RID: 19769 RVA: 0x00115930 File Offset: 0x00113B30
				// (set) Token: 0x06004D3A RID: 19770 RVA: 0x00115938 File Offset: 0x00113B38
				public HexCursorInfo CursorInfo { get; set; }

				// Token: 0x06004D3B RID: 19771 RVA: 0x00115941 File Offset: 0x00113B41
				public ProviderInfo(HexCursorProvider provider)
				{
					this.Provider = provider;
					this.CursorInfo = provider.CursorInfo;
				}
			}
		}

		// Token: 0x02000AB2 RID: 2738
		private sealed class MyHexLineTransformSource : HexLineTransformSource
		{
			// Token: 0x06004478 RID: 17528 RVA: 0x000FEA4B File Offset: 0x000FCC4B
			public MyHexLineTransformSource(WpfHexViewImpl owner)
			{
				this.owner = owner;
			}

			// Token: 0x06004479 RID: 17529 RVA: 0x000FEA5A File Offset: 0x000FCC5A
			public override LineTransform GetLineTransform(HexViewLine line, double yPosition, ViewRelativePosition placement)
			{
				return this.owner.LineTransformProvider.GetLineTransform(line, yPosition, placement);
			}

			// Token: 0x04001E60 RID: 7776
			private readonly WpfHexViewImpl owner;
		}

		// Token: 0x02000AB3 RID: 2739
		private sealed class LayoutHelper
		{
			// Token: 0x170011E8 RID: 4584
			// (get) Token: 0x0600447A RID: 17530 RVA: 0x000FEA6F File Offset: 0x000FCC6F
			// (set) Token: 0x0600447B RID: 17531 RVA: 0x000FEA77 File Offset: 0x000FCC77
			public double NewViewportTop { get; private set; }

			// Token: 0x170011E9 RID: 4585
			// (get) Token: 0x0600447C RID: 17532 RVA: 0x000FEA80 File Offset: 0x000FCC80
			// (set) Token: 0x0600447D RID: 17533 RVA: 0x000FEA88 File Offset: 0x000FCC88
			public List<PhysicalLine> AllVisiblePhysicalLines { get; private set; }

			// Token: 0x170011EA RID: 4586
			// (get) Token: 0x0600447E RID: 17534 RVA: 0x000FEA91 File Offset: 0x000FCC91
			// (set) Token: 0x0600447F RID: 17535 RVA: 0x000FEA99 File Offset: 0x000FCC99
			public List<WpfHexViewLine> AllVisibleLines { get; private set; }

			// Token: 0x170011EB RID: 4587
			// (get) Token: 0x06004480 RID: 17536 RVA: 0x000FEAA2 File Offset: 0x000FCCA2
			// (set) Token: 0x06004481 RID: 17537 RVA: 0x000FEAAA File Offset: 0x000FCCAA
			public List<WpfHexViewLine> NewOrReformattedLines { get; private set; }

			// Token: 0x170011EC RID: 4588
			// (get) Token: 0x06004482 RID: 17538 RVA: 0x000FEAB3 File Offset: 0x000FCCB3
			// (set) Token: 0x06004483 RID: 17539 RVA: 0x000FEABB File Offset: 0x000FCCBB
			public List<WpfHexViewLine> TranslatedLines { get; private set; }

			// Token: 0x06004484 RID: 17540 RVA: 0x000FEAC4 File Offset: 0x000FCCC4
			public LayoutHelper(HexBufferLineFormatter bufferLines, HexLineTransformProvider lineTransformProvider, double newViewportTop, HashSet<HexViewLine> oldVisibleLines, List<PhysicalLine> oldLines, HexFormattedLineSource formattedLineSource)
			{
				this.bufferLines = bufferLines;
				this.lineTransformProvider = lineTransformProvider;
				this.requestedViewportTop = newViewportTop;
				this.oldLines = oldLines;
				this.formattedLineSource = formattedLineSource;
				this.toPhysicalLine = new Dictionary<HexFormattedLine, PhysicalLine>();
				this.oldVisibleLines = oldVisibleLines;
				foreach (PhysicalLine physLine in oldLines)
				{
					foreach (HexFormattedLine line in physLine.Lines)
					{
						this.toPhysicalLine[line] = physLine;
					}
				}
			}

			// Token: 0x06004485 RID: 17541 RVA: 0x000FEB74 File Offset: 0x000FCD74
			private double GetNewViewportTop(List<WpfHexViewImpl.LayoutHelper.LineInfo> infos, double tempViewportTop)
			{
				foreach (WpfHexViewImpl.LayoutHelper.LineInfo info in infos)
				{
					if (info.Line.VisibilityState != VisibilityState.Unattached)
					{
						return tempViewportTop - info.Y + info.Line.Top;
					}
				}
				return tempViewportTop;
			}

			// Token: 0x06004486 RID: 17542 RVA: 0x000FEBE8 File Offset: 0x000FCDE8
			public void LayoutLines(HexBufferPoint bufferPosition, ViewRelativePosition relativeTo, double verticalDistance, double viewportLeft, double viewportWidthOverride, double viewportHeightOverride)
			{
				this.NewViewportTop = this.requestedViewportTop;
				List<WpfHexViewImpl.LayoutHelper.LineInfo> infos = this.CreateLineInfos(bufferPosition, relativeTo, verticalDistance, viewportHeightOverride);
				if (infos[0].Y > this.NewViewportTop)
				{
					infos = this.CreateLineInfos(this.bufferLines.BufferSpan.Start, ViewRelativePosition.Top, 0.0, viewportHeightOverride);
				}
				WpfHexViewImpl.LayoutHelper.LineInfo firstInfo = infos[0];
				HexFormattedLine prevLine = this.AddLineTransform(this.GetLineBefore(firstInfo.Line), firstInfo.Y, ViewRelativePosition.Bottom);
				if (prevLine != null)
				{
					infos.Insert(0, new WpfHexViewImpl.LayoutHelper.LineInfo(prevLine, firstInfo.Y - prevLine.Height));
				}
				WpfHexViewImpl.LayoutHelper.LineInfo lastInfo = infos[infos.Count - 1];
				HexFormattedLine nextLine = this.AddLineTransform(this.GetLineAfter(lastInfo.Line), lastInfo.Y + lastInfo.Line.Height, ViewRelativePosition.Top);
				if (nextLine != null)
				{
					infos.Add(new WpfHexViewImpl.LayoutHelper.LineInfo(nextLine, lastInfo.Y + lastInfo.Line.Height));
				}
				HashSet<PhysicalLine> keptLines = new HashSet<PhysicalLine>();
				foreach (WpfHexViewImpl.LayoutHelper.LineInfo info in infos)
				{
					keptLines.Add(this.toPhysicalLine[info.Line]);
				}
				foreach (PhysicalLine physLine in this.toPhysicalLine.Values)
				{
					if (!keptLines.Contains(physLine))
					{
						physLine.Dispose();
					}
				}
				double newTop = this.GetNewViewportTop(infos, this.NewViewportTop);
				double delta = -this.NewViewportTop + newTop;
				this.NewViewportTop = newTop;
				HashSet<WpfHexViewLine> visibleLines = new HashSet<WpfHexViewLine>();
				Rect visibleArea = new Rect(viewportLeft, this.NewViewportTop, viewportWidthOverride, viewportHeightOverride);
				this.NewOrReformattedLines = new List<WpfHexViewLine>();
				this.TranslatedLines = new List<WpfHexViewLine>();
				this.AllVisibleLines = new List<WpfHexViewLine>();
				foreach (WpfHexViewImpl.LayoutHelper.LineInfo info2 in infos)
				{
					HexFormattedLine line = info2.Line;
					visibleLines.Add(line);
					this.AllVisibleLines.Add(line);
					double newLineTop = delta + info2.Y;
					if (!this.oldVisibleLines.Contains(line))
					{
						line.SetChange(TextViewLineChange.NewOrReformatted);
						line.SetDeltaY(0.0);
					}
					else
					{
						double deltaY = newLineTop - line.Top;
						line.SetDeltaY(deltaY);
						if (deltaY != 0.0 && line.Change == TextViewLineChange.None)
						{
							line.SetChange(TextViewLineChange.Translated);
						}
					}
					line.SetTop(newLineTop);
					line.SetVisibleArea(visibleArea);
					if (line.Change == TextViewLineChange.Translated)
					{
						this.TranslatedLines.Add(line);
					}
					else if (line.Change == TextViewLineChange.NewOrReformatted)
					{
						this.NewOrReformattedLines.Add(line);
					}
				}
				bool foundVisibleLine = false;
				foreach (WpfHexViewImpl.LayoutHelper.LineInfo info3 in infos)
				{
					if (visibleLines.Contains(info3.Line))
					{
						foundVisibleLine = true;
					}
					else
					{
						info3.Line.SetChange(TextViewLineChange.None);
						info3.Line.SetDeltaY(0.0);
						info3.Line.SetTop(foundVisibleLine ? double.PositiveInfinity : double.NegativeInfinity);
						info3.Line.SetVisibleArea(visibleArea);
					}
				}
				if (this.AllVisibleLines.Count == 0)
				{
					throw new InvalidOperationException();
				}
				this.AllVisiblePhysicalLines = new List<PhysicalLine>(keptLines);
			}

			// Token: 0x06004487 RID: 17543 RVA: 0x000FEFC8 File Offset: 0x000FD1C8
			private List<WpfHexViewImpl.LayoutHelper.LineInfo> CreateLineInfos(HexBufferPoint bufferPosition, ViewRelativePosition relativeTo, double verticalDistance, double viewportHeightOverride)
			{
				List<WpfHexViewImpl.LayoutHelper.LineInfo> lineInfos = new List<WpfHexViewImpl.LayoutHelper.LineInfo>();
				HexFormattedLine startLine = this.GetLine(bufferPosition);
				double newViewportBottom = this.NewViewportTop + viewportHeightOverride;
				double lineStartY;
				if (relativeTo == ViewRelativePosition.Top)
				{
					lineStartY = this.NewViewportTop + verticalDistance;
					this.AddLineTransform(startLine, lineStartY, ViewRelativePosition.Top);
				}
				else
				{
					lineStartY = this.NewViewportTop + viewportHeightOverride - verticalDistance;
					this.AddLineTransform(startLine, lineStartY, ViewRelativePosition.Bottom);
					lineStartY -= startLine.Height;
				}
				HexFormattedLine currentLine = startLine;
				double y = lineStartY;
				if (y + currentLine.Height > this.NewViewportTop)
				{
					for (;;)
					{
						lineInfos.Add(new WpfHexViewImpl.LayoutHelper.LineInfo(currentLine, y));
						if (y <= this.NewViewportTop)
						{
							break;
						}
						currentLine = this.AddLineTransform(this.GetLineBefore(currentLine), y, ViewRelativePosition.Bottom);
						if (currentLine == null)
						{
							break;
						}
						y -= currentLine.Height;
					}
					lineInfos.Reverse();
				}
				currentLine = startLine;
				for (y = lineStartY + currentLine.Height; y < newViewportBottom; y += currentLine.Height)
				{
					currentLine = this.AddLineTransform(this.GetLineAfter(currentLine), y, ViewRelativePosition.Top);
					if (currentLine == null)
					{
						break;
					}
					lineInfos.Add(new WpfHexViewImpl.LayoutHelper.LineInfo(currentLine, y));
				}
				if (lineInfos.Count == 0)
				{
					lineInfos.Add(new WpfHexViewImpl.LayoutHelper.LineInfo(startLine, this.NewViewportTop));
				}
				WpfHexViewImpl.LayoutHelper.LineInfo last = lineInfos[lineInfos.Count - 1];
				if (last.Y + last.Line.Height <= this.NewViewportTop)
				{
					this.NewViewportTop = last.Y;
				}
				WpfHexViewImpl.LayoutHelper.LineInfo first = lineInfos[0];
				if (first.Y >= newViewportBottom)
				{
					this.NewViewportTop = first.Y;
				}
				return lineInfos;
			}

			// Token: 0x06004488 RID: 17544 RVA: 0x000FF13C File Offset: 0x000FD33C
			private HexFormattedLine AddLineTransform(HexFormattedLine line, double yPosition, ViewRelativePosition placement)
			{
				if (line != null)
				{
					LineTransform lineTransform = this.lineTransformProvider.GetLineTransform(line, yPosition, placement);
					if (lineTransform != line.LineTransform)
					{
						line.SetLineTransform(lineTransform);
						line.SetChange(TextViewLineChange.NewOrReformatted);
					}
				}
				return line;
			}

			// Token: 0x06004489 RID: 17545 RVA: 0x000FF178 File Offset: 0x000FD378
			private HexFormattedLine GetLine(HexBufferPoint point)
			{
				return this.GetPhysicalLine(point).FindFormattedLineByBufferPosition(point);
			}

			// Token: 0x0600448A RID: 17546 RVA: 0x000FF188 File Offset: 0x000FD388
			private HexFormattedLine GetLineBefore(HexFormattedLine line)
			{
				PhysicalLine physLine = this.GetPhysicalLine(line);
				int index = physLine.IndexOf(line);
				if (index < 0)
				{
					throw new InvalidOperationException();
				}
				if (index > 0)
				{
					return physLine.Lines[index - 1];
				}
				if (physLine.BufferSpan.Start <= this.bufferLines.BufferSpan.Start)
				{
					return null;
				}
				physLine = this.GetPhysicalLine(physLine.BufferSpan.Start - 1);
				return physLine.Lines[physLine.Lines.Length - 1];
			}

			// Token: 0x0600448B RID: 17547 RVA: 0x000FF21C File Offset: 0x000FD41C
			private HexFormattedLine GetLineAfter(HexFormattedLine line)
			{
				PhysicalLine physLine = this.GetPhysicalLine(line);
				int index = physLine.IndexOf(line);
				if (index < 0)
				{
					throw new InvalidOperationException();
				}
				if (index + 1 < physLine.Lines.Length)
				{
					return physLine.Lines[index + 1];
				}
				if (physLine.IsLastLine)
				{
					return null;
				}
				physLine = this.GetPhysicalLine(physLine.BufferSpan.End);
				return physLine.Lines[0];
			}

			// Token: 0x0600448C RID: 17548 RVA: 0x000FF282 File Offset: 0x000FD482
			private PhysicalLine GetPhysicalLine(HexFormattedLine line)
			{
				return this.toPhysicalLine[line];
			}

			// Token: 0x0600448D RID: 17549 RVA: 0x000FF290 File Offset: 0x000FD490
			private PhysicalLine GetPhysicalLine(HexBufferPoint point)
			{
				foreach (PhysicalLine line in this.oldLines)
				{
					if (line.Contains(point))
					{
						return line;
					}
				}
				PhysicalLine result = WpfHexViewImpl.CreatePhysicalLineNoCache(this.bufferLines, this.formattedLineSource, point);
				foreach (HexFormattedLine line2 in result.Lines)
				{
					this.toPhysicalLine[line2] = result;
				}
				this.oldLines.Add(result);
				return result;
			}

			// Token: 0x04001E61 RID: 7777
			private readonly HexBufferLineFormatter bufferLines;

			// Token: 0x04001E62 RID: 7778
			private readonly HexLineTransformProvider lineTransformProvider;

			// Token: 0x04001E63 RID: 7779
			private readonly List<PhysicalLine> oldLines;

			// Token: 0x04001E64 RID: 7780
			private readonly HexFormattedLineSource formattedLineSource;

			// Token: 0x04001E65 RID: 7781
			private readonly Dictionary<HexFormattedLine, PhysicalLine> toPhysicalLine;

			// Token: 0x04001E66 RID: 7782
			private readonly HashSet<HexViewLine> oldVisibleLines;

			// Token: 0x04001E6C RID: 7788
			private readonly double requestedViewportTop;

			// Token: 0x02000C8D RID: 3213
			private readonly struct LineInfo
			{
				// Token: 0x17001368 RID: 4968
				// (get) Token: 0x06004D41 RID: 19777 RVA: 0x00115990 File Offset: 0x00113B90
				public HexFormattedLine Line { get; }

				// Token: 0x17001369 RID: 4969
				// (get) Token: 0x06004D42 RID: 19778 RVA: 0x00115998 File Offset: 0x00113B98
				public double Y { get; }

				// Token: 0x06004D43 RID: 19779 RVA: 0x001159A0 File Offset: 0x00113BA0
				public LineInfo(HexFormattedLine line, double y)
				{
					this.Line = line;
					this.Y = y;
				}
			}
		}

		// Token: 0x02000AB4 RID: 2740
		private sealed class MouseHoverHelper
		{
			// Token: 0x0600448E RID: 17550 RVA: 0x000FF33C File Offset: 0x000FD53C
			public MouseHoverHelper(WpfHexViewImpl owner)
			{
				this.owner = owner;
				this.handlers = new List<WpfHexViewImpl.MouseHoverHelper.MouseHoverHandler>();
				this.timer = new DispatcherTimer(DispatcherPriority.Normal, owner.VisualElement.Dispatcher);
				this.timer.Tick += this.Timer_Tick;
				owner.VisualElement.MouseDown += this.WpfHexView_MouseDown;
				owner.VisualElement.MouseLeftButtonDown += this.WpfHexView_MouseLeftButtonDown;
				owner.VisualElement.MouseRightButtonDown += this.WpfHexView_MouseRightButtonDown;
				owner.VisualElement.MouseLeave += this.WpfHexView_MouseLeave;
				owner.VisualElement.MouseMove += this.WpfHexView_MouseMove;
				owner.VisualElement.IsVisibleChanged += this.WpfHexView_IsVisibleChanged;
			}

			// Token: 0x0600448F RID: 17551 RVA: 0x000FF41C File Offset: 0x000FD61C
			private void WpfHexView_MouseMove(object sender, MouseEventArgs e)
			{
				if (this.owner.IsClosed || this.owner.IsMouseOverOverlayLayerElement(e))
				{
					this.ClearMouseHoverPositionAndStopTimer();
					return;
				}
				if (e.LeftButton != MouseButtonState.Released || e.RightButton != MouseButtonState.Released || e.MiddleButton != MouseButtonState.Released)
				{
					return;
				}
				HexMouseLocation loc = HexMouseLocation.TryCreateTextOnly(this.owner, e, false);
				WpfHexViewImpl.MouseHoverHelper.LinePosition? newPosition;
				if (loc == null)
				{
					newPosition = null;
				}
				else if (loc.Position > loc.HexViewLine.TextSpan.End)
				{
					newPosition = null;
				}
				else if (loc.HexViewLine.TextTop > loc.Point.Y || loc.Point.Y >= loc.HexViewLine.TextBottom)
				{
					newPosition = null;
				}
				else if (loc.HexViewLine.TextLeft > loc.Point.X || loc.Point.X >= loc.HexViewLine.TextRight)
				{
					newPosition = null;
				}
				else
				{
					newPosition = new WpfHexViewImpl.MouseHoverHelper.LinePosition?(new WpfHexViewImpl.MouseHoverHelper.LinePosition(loc.HexViewLine.BufferLine, loc.Position));
				}
				if (newPosition != this.position)
				{
					this.position = newPosition;
					this.StopTimer();
					foreach (WpfHexViewImpl.MouseHoverHelper.MouseHoverHandler mouseHoverHandler in this.handlers)
					{
						mouseHoverHandler.Raised = false;
					}
					this.UpdateTimer();
				}
			}

			// Token: 0x06004490 RID: 17552 RVA: 0x000FF5E0 File Offset: 0x000FD7E0
			private void WpfHexView_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
			{
				if (this.owner.IsClosed || !this.owner.VisualElement.IsVisible)
				{
					this.ClearMouseHoverPositionAndStopTimer();
					return;
				}
				this.UpdateTimer();
			}

			// Token: 0x06004491 RID: 17553 RVA: 0x000FF60E File Offset: 0x000FD80E
			private void WpfHexView_MouseDown(object sender, MouseButtonEventArgs e)
			{
				this.StopTimer();
			}

			// Token: 0x06004492 RID: 17554 RVA: 0x000FF616 File Offset: 0x000FD816
			private void WpfHexView_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
			{
				this.StopTimer();
			}

			// Token: 0x06004493 RID: 17555 RVA: 0x000FF61E File Offset: 0x000FD81E
			private void WpfHexView_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
			{
				this.StopTimer();
			}

			// Token: 0x06004494 RID: 17556 RVA: 0x000FF626 File Offset: 0x000FD826
			private void WpfHexView_MouseLeave(object sender, MouseEventArgs e)
			{
				this.ClearMouseHoverPositionAndStopTimer();
			}

			// Token: 0x140000F4 RID: 244
			// (add) Token: 0x06004495 RID: 17557 RVA: 0x000FF62E File Offset: 0x000FD82E
			// (remove) Token: 0x06004496 RID: 17558 RVA: 0x000FF65C File Offset: 0x000FD85C
			public event EventHandler<HexMouseHoverEventArgs> MouseHover
			{
				add
				{
					if (this.owner.IsClosed)
					{
						return;
					}
					if (value == null)
					{
						return;
					}
					this.handlers.Add(new WpfHexViewImpl.MouseHoverHelper.MouseHoverHandler(value));
					this.UpdateTimer();
				}
				remove
				{
					if (value == null)
					{
						return;
					}
					int i = 0;
					while (i < this.handlers.Count)
					{
						if (this.handlers[i].Handler == value)
						{
							this.handlers.RemoveAt(i);
							if (this.handlers.Count == 0)
							{
								this.ClearMouseHoverPositionAndStopTimer();
								return;
							}
							break;
						}
						else
						{
							i++;
						}
					}
				}
			}

			// Token: 0x06004497 RID: 17559 RVA: 0x000FF6BC File Offset: 0x000FD8BC
			private void ClearMouseHoverPositionAndStopTimer()
			{
				this.StopTimer();
				this.position = null;
			}

			// Token: 0x06004498 RID: 17560 RVA: 0x000FF6D0 File Offset: 0x000FD8D0
			private void StopTimer()
			{
				this.timer.Stop();
				this.timerStart = null;
			}

			// Token: 0x06004499 RID: 17561 RVA: 0x000FF6E4 File Offset: 0x000FD8E4
			private void Timer_Tick(object sender, EventArgs e)
			{
				if (!this.owner.IsClosed && this.owner.VisualElement.IsVisible)
				{
					WpfHexViewImpl.MouseHoverHelper.LinePosition? linePosition = this.position;
					if (linePosition != null && this.owner.BufferLines.BufferSpan.Contains(this.position.Value.Line.BufferSpan))
					{
						List<WpfHexViewImpl.MouseHoverHelper.MouseHoverHandler> list = this.GetHandlersToNotify();
						if (list != null)
						{
							HexMouseHoverEventArgs mhe = new HexMouseHoverEventArgs(this.owner, this.position.Value.Line, this.position.Value.Column);
							foreach (WpfHexViewImpl.MouseHoverHelper.MouseHoverHandler mouseHoverHandler in list)
							{
								mouseHoverHandler.Raised = true;
								mouseHoverHandler.Handler(this.owner, mhe);
							}
						}
						this.UpdateTimer();
						return;
					}
				}
				this.ClearMouseHoverPositionAndStopTimer();
			}

			// Token: 0x0600449A RID: 17562 RVA: 0x000FF7F0 File Offset: 0x000FD9F0
			private long GetElapsedTimerStartTicks()
			{
				if (this.timerStart == null)
				{
					return 0L;
				}
				return this.timerStart.ElapsedMilliseconds * 10000L;
			}

			// Token: 0x0600449B RID: 17563 RVA: 0x000FF810 File Offset: 0x000FDA10
			private List<WpfHexViewImpl.MouseHoverHelper.MouseHoverHandler> GetHandlersToNotify()
			{
				List<WpfHexViewImpl.MouseHoverHelper.MouseHoverHandler> list = null;
				long elapsedTicks = this.GetElapsedTimerStartTicks();
				foreach (WpfHexViewImpl.MouseHoverHelper.MouseHoverHandler h in this.handlers)
				{
					if (!h.Raised && h.DelayTicks - h.DelayTicks / 10L <= elapsedTicks)
					{
						if (list == null)
						{
							list = new List<WpfHexViewImpl.MouseHoverHelper.MouseHoverHandler>();
						}
						list.Add(h);
					}
				}
				return list;
			}

			// Token: 0x0600449C RID: 17564 RVA: 0x000FF894 File Offset: 0x000FDA94
			public void OnLayoutChanged()
			{
				this.ClearMouseHoverPositionAndStopTimer();
			}

			// Token: 0x0600449D RID: 17565 RVA: 0x000FF89C File Offset: 0x000FDA9C
			private void UpdateTimer()
			{
				long ticksLeft = this.GetTicksLeft();
				if (ticksLeft < 0L)
				{
					this.StopTimer();
					return;
				}
				if (this.timerStart == null)
				{
					this.timerStart = Stopwatch.StartNew();
				}
				this.timer.Interval = TimeSpan.FromTicks(Math.Max(10000L, ticksLeft));
				this.timer.Start();
			}

			// Token: 0x0600449E RID: 17566 RVA: 0x000FF8F8 File Offset: 0x000FDAF8
			private long GetTicksLeft()
			{
				WpfHexViewImpl.MouseHoverHelper.LinePosition? linePosition = this.position;
				if (linePosition == null)
				{
					return -1L;
				}
				bool found = false;
				long ticks = long.MaxValue;
				foreach (WpfHexViewImpl.MouseHoverHelper.MouseHoverHandler h in this.handlers)
				{
					if (!h.Raised)
					{
						ticks = Math.Min(h.DelayTicks, ticks);
						found = true;
					}
				}
				if (!found)
				{
					return -1L;
				}
				return Math.Max(1L, ticks - this.GetElapsedTimerStartTicks());
			}

			// Token: 0x0600449F RID: 17567 RVA: 0x000FF994 File Offset: 0x000FDB94
			public void OnClosed()
			{
				this.StopTimer();
				this.handlers.Clear();
				this.timer.Tick -= this.Timer_Tick;
				this.owner.VisualElement.MouseDown -= this.WpfHexView_MouseDown;
				this.owner.VisualElement.MouseLeftButtonDown -= this.WpfHexView_MouseLeftButtonDown;
				this.owner.VisualElement.MouseRightButtonDown -= this.WpfHexView_MouseRightButtonDown;
				this.owner.VisualElement.MouseLeave -= this.WpfHexView_MouseLeave;
				this.owner.VisualElement.MouseMove -= this.WpfHexView_MouseMove;
				this.owner.VisualElement.IsVisibleChanged -= this.WpfHexView_IsVisibleChanged;
			}

			// Token: 0x04001E6D RID: 7789
			private readonly WpfHexViewImpl owner;

			// Token: 0x04001E6E RID: 7790
			private readonly List<WpfHexViewImpl.MouseHoverHelper.MouseHoverHandler> handlers;

			// Token: 0x04001E6F RID: 7791
			private readonly DispatcherTimer timer;

			// Token: 0x04001E70 RID: 7792
			private WpfHexViewImpl.MouseHoverHelper.LinePosition? position;

			// Token: 0x04001E71 RID: 7793
			private Stopwatch timerStart;

			// Token: 0x02000C8E RID: 3214
			private readonly struct LinePosition : IEquatable<WpfHexViewImpl.MouseHoverHelper.LinePosition>
			{
				// Token: 0x1700136A RID: 4970
				// (get) Token: 0x06004D44 RID: 19780 RVA: 0x001159B0 File Offset: 0x00113BB0
				public HexBufferLine Line { get; }

				// Token: 0x1700136B RID: 4971
				// (get) Token: 0x06004D45 RID: 19781 RVA: 0x001159B8 File Offset: 0x00113BB8
				public int Column { get; }

				// Token: 0x06004D46 RID: 19782 RVA: 0x001159C0 File Offset: 0x00113BC0
				public LinePosition(HexBufferLine line, int column)
				{
					this.Line = line;
					this.Column = column;
				}

				// Token: 0x06004D47 RID: 19783 RVA: 0x001159D0 File Offset: 0x00113BD0
				public static bool operator ==(WpfHexViewImpl.MouseHoverHelper.LinePosition a, WpfHexViewImpl.MouseHoverHelper.LinePosition b)
				{
					return a.Equals(b);
				}

				// Token: 0x06004D48 RID: 19784 RVA: 0x001159DA File Offset: 0x00113BDA
				public static bool operator !=(WpfHexViewImpl.MouseHoverHelper.LinePosition a, WpfHexViewImpl.MouseHoverHelper.LinePosition b)
				{
					return !a.Equals(b);
				}

				// Token: 0x06004D49 RID: 19785 RVA: 0x001159E7 File Offset: 0x00113BE7
				public bool Equals(WpfHexViewImpl.MouseHoverHelper.LinePosition other)
				{
					return WpfHexViewImpl.MouseHoverHelper.LinePosition.EqualLines(this.Line, other.Line) && this.Column == other.Column;
				}

				// Token: 0x06004D4A RID: 19786 RVA: 0x00115A0E File Offset: 0x00113C0E
				public override bool Equals(object obj)
				{
					return obj is WpfHexViewImpl.MouseHoverHelper.LinePosition && this.Equals((WpfHexViewImpl.MouseHoverHelper.LinePosition)obj);
				}

				// Token: 0x06004D4B RID: 19787 RVA: 0x00115A28 File Offset: 0x00113C28
				public override int GetHashCode()
				{
					HexBufferLine line = this.Line;
					return ((line != null) ? line.GetHashCode() : 0) ^ this.Column.GetHashCode();
				}

				// Token: 0x06004D4C RID: 19788 RVA: 0x00115A58 File Offset: 0x00113C58
				private static bool EqualLines(HexBufferLine a, HexBufferLine b)
				{
					return a == b || (a != null && b != null && a.LineProvider == b.LineProvider && a.BufferSpan.Equals(b.BufferSpan));
				}
			}

			// Token: 0x02000C8F RID: 3215
			private sealed class MouseHoverHandler
			{
				// Token: 0x1700136C RID: 4972
				// (get) Token: 0x06004D4D RID: 19789 RVA: 0x00115A97 File Offset: 0x00113C97
				public long DelayTicks { get; }

				// Token: 0x1700136D RID: 4973
				// (get) Token: 0x06004D4E RID: 19790 RVA: 0x00115A9F File Offset: 0x00113C9F
				public EventHandler<HexMouseHoverEventArgs> Handler { get; }

				// Token: 0x1700136E RID: 4974
				// (get) Token: 0x06004D4F RID: 19791 RVA: 0x00115AA7 File Offset: 0x00113CA7
				// (set) Token: 0x06004D50 RID: 19792 RVA: 0x00115AAF File Offset: 0x00113CAF
				public bool Raised { get; set; }

				// Token: 0x06004D51 RID: 19793 RVA: 0x00115AB8 File Offset: 0x00113CB8
				public MouseHoverHandler(EventHandler<HexMouseHoverEventArgs> handler)
				{
					if (handler == null)
					{
						throw new ArgumentNullException("handler");
					}
					this.Handler = handler;
					HexMouseHoverAttribute attr = handler.Method.GetCustomAttributes(typeof(HexMouseHoverAttribute), false).FirstOrDefault<object>() as HexMouseHoverAttribute;
					this.DelayTicks = (long)Math.Max(50, (attr != null) ? attr.Delay : 150) * 10000L;
				}

				// Token: 0x04002472 RID: 9330
				private const int DEFAULT_DELAY_MILLISECS = 150;

				// Token: 0x04002473 RID: 9331
				private const int MIN_DELAY_MILLISECS = 50;
			}
		}
	}
}

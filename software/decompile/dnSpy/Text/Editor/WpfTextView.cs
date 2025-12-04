using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using dnSpy.Text.Classification;
using dnSpy.Text.Formatting;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Projection;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000178 RID: 376
	internal sealed class WpfTextView : Canvas, IDsWpfTextView, IWpfTextView, ITextView, IPropertyOwner, IDsTextView, ICommandTargetCollectionProvider, ILineTransformSource, IDsWpfTextViewImpl
	{
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x00038D34 File Offset: 0x00036F34
		public IBufferGraph BufferGraph { get; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x00038D3C File Offset: 0x00036F3C
		public PropertyCollection Properties { get; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x00038D44 File Offset: 0x00036F44
		public FrameworkElement VisualElement
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00038D47 File Offset: 0x00036F47
		public ITextViewRoleSet Roles { get; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x00038D4F File Offset: 0x00036F4F
		public IEditorOptions Options { get; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x00038D57 File Offset: 0x00036F57
		public ICommandTargetCollection CommandTarget
		{
			get
			{
				return this.RegisteredCommandElement.CommandTarget;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x00038D64 File Offset: 0x00036F64
		private IRegisteredCommandElement RegisteredCommandElement { get; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x00038D6C File Offset: 0x00036F6C
		public ITextCaret Caret
		{
			get
			{
				return this.TextCaret;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x00038D74 File Offset: 0x00036F74
		private TextCaret TextCaret { get; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x00038D7C File Offset: 0x00036F7C
		ITextSelection ITextView.Selection
		{
			get
			{
				return this.Selection;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00038D84 File Offset: 0x00036F84
		private TextSelection Selection { get; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x00038D8C File Offset: 0x00036F8C
		public IViewScroller ViewScroller { get; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x00038D94 File Offset: 0x00036F94
		public bool HasAggregateFocus
		{
			get
			{
				return base.IsKeyboardFocusWithin || this.spaceReservationStack.HasAggregateFocus;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x00038DAB File Offset: 0x00036FAB
		public bool IsMouseOverViewOrAdornments
		{
			get
			{
				return base.IsMouseOver || this.spaceReservationStack.IsMouseOver;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x00038DC2 File Offset: 0x00036FC2
		public ITextBuffer TextBuffer
		{
			get
			{
				return this.TextViewModel.EditBuffer;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x00038DCF File Offset: 0x00036FCF
		public ITextSnapshot TextSnapshot
		{
			get
			{
				return this.TextBuffer.CurrentSnapshot;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x00038DDC File Offset: 0x00036FDC
		public ITextSnapshot VisualSnapshot
		{
			get
			{
				return this.TextViewModel.VisualBuffer.CurrentSnapshot;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x00038DEE File Offset: 0x00036FEE
		public ITextDataModel TextDataModel
		{
			get
			{
				return this.TextViewModel.DataModel;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x00038DFB File Offset: 0x00036FFB
		public ITextViewModel TextViewModel { get; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x00038E03 File Offset: 0x00037003
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x00038E0B File Offset: 0x0003700B
		public bool IsClosed { get; set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00038E14 File Offset: 0x00037014
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x00038E1C File Offset: 0x0003701C
		public ITrackingSpan ProvisionalTextHighlight { get; set; }

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x06000C57 RID: 3159 RVA: 0x00038E28 File Offset: 0x00037028
		// (remove) Token: 0x06000C58 RID: 3160 RVA: 0x00038E60 File Offset: 0x00037060
		public event EventHandler GotAggregateFocus;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x06000C59 RID: 3161 RVA: 0x00038E98 File Offset: 0x00037098
		// (remove) Token: 0x06000C5A RID: 3162 RVA: 0x00038ED0 File Offset: 0x000370D0
		public event EventHandler LostAggregateFocus;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x06000C5B RID: 3163 RVA: 0x00038F08 File Offset: 0x00037108
		// (remove) Token: 0x06000C5C RID: 3164 RVA: 0x00038F40 File Offset: 0x00037140
		public event EventHandler Closed;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06000C5D RID: 3165 RVA: 0x00038F78 File Offset: 0x00037178
		// (remove) Token: 0x06000C5E RID: 3166 RVA: 0x00038FB0 File Offset: 0x000371B0
		public event EventHandler<BackgroundBrushChangedEventArgs> BackgroundBrushChanged;

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x06000C5F RID: 3167 RVA: 0x00038FE8 File Offset: 0x000371E8
		// (remove) Token: 0x06000C60 RID: 3168 RVA: 0x00039020 File Offset: 0x00037220
		public event EventHandler ViewportLeftChanged;

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06000C61 RID: 3169 RVA: 0x00039058 File Offset: 0x00037258
		// (remove) Token: 0x06000C62 RID: 3170 RVA: 0x00039090 File Offset: 0x00037290
		public event EventHandler ViewportHeightChanged;

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x06000C63 RID: 3171 RVA: 0x000390C8 File Offset: 0x000372C8
		// (remove) Token: 0x06000C64 RID: 3172 RVA: 0x00039100 File Offset: 0x00037300
		public event EventHandler ViewportWidthChanged;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x06000C65 RID: 3173 RVA: 0x00039138 File Offset: 0x00037338
		// (remove) Token: 0x06000C66 RID: 3174 RVA: 0x00039170 File Offset: 0x00037370
		public event EventHandler<TextViewLayoutChangedEventArgs> LayoutChanged;

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06000C67 RID: 3175 RVA: 0x000391A8 File Offset: 0x000373A8
		// (remove) Token: 0x06000C68 RID: 3176 RVA: 0x000391E0 File Offset: 0x000373E0
		public event EventHandler<ZoomLevelChangedEventArgs> ZoomLevelChanged;

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x00039215 File Offset: 0x00037415
		// (set) Token: 0x06000C6A RID: 3178 RVA: 0x0003921D File Offset: 0x0003741D
		public IFormattedLineSource FormattedLineSource { get; private set; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x00039226 File Offset: 0x00037426
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x0003922E File Offset: 0x0003742E
		public bool InLayout { get; private set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x00039237 File Offset: 0x00037437
		ITextViewLineCollection ITextView.TextViewLines
		{
			get
			{
				return this.TextViewLines;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x0003923F File Offset: 0x0003743F
		IWpfTextViewLineCollection IWpfTextView.TextViewLines
		{
			get
			{
				return this.TextViewLines;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00039248 File Offset: 0x00037448
		public double MaxTextRightCoordinate
		{
			get
			{
				double max = 0.0;
				ITextSnapshot snapshot = this.TextSnapshot;
				foreach (PhysicalLine p in this.visiblePhysicalLines)
				{
					if (p.BufferSpan.Snapshot == snapshot)
					{
						foreach (IFormattedLine i in p.Lines)
						{
							max = Math.Max(max, i.Right);
						}
					}
				}
				return max;
			}
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x00039304 File Offset: 0x00037504
		public WpfTextView(ITextViewModel textViewModel, ITextViewRoleSet roles, IEditorOptions parentOptions, IEditorOptionsFactoryService editorOptionsFactoryService, ICommandService commandService, ISmartIndentationService smartIndentationService, IFormattedTextSourceFactoryService formattedTextSourceFactoryService, IViewClassifierAggregatorService viewClassifierAggregatorService, ITextAndAdornmentSequencerFactoryService textAndAdornmentSequencerFactoryService, IClassificationFormatMapService classificationFormatMapService, IEditorFormatMapService editorFormatMapService, IAdornmentLayerDefinitionService adornmentLayerDefinitionService, ILineTransformProviderService lineTransformProviderService, ISpaceReservationStackProvider spaceReservationStackProvider, IWpfTextViewConnectionListenerServiceProvider wpfTextViewConnectionListenerServiceProvider, IBufferGraphFactoryService bufferGraphFactoryService, Lazy<IWpfTextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>[] wpfTextViewCreationListeners, Lazy<ITextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>[] textViewCreationListeners)
		{
			if (roles == null)
			{
				throw new ArgumentNullException("roles");
			}
			if (editorOptionsFactoryService == null)
			{
				throw new ArgumentNullException("editorOptionsFactoryService");
			}
			if (commandService == null)
			{
				throw new ArgumentNullException("commandService");
			}
			if (smartIndentationService == null)
			{
				throw new ArgumentNullException("smartIndentationService");
			}
			if (viewClassifierAggregatorService == null)
			{
				throw new ArgumentNullException("viewClassifierAggregatorService");
			}
			if (textAndAdornmentSequencerFactoryService == null)
			{
				throw new ArgumentNullException("textAndAdornmentSequencerFactoryService");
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
			if (wpfTextViewCreationListeners == null)
			{
				throw new ArgumentNullException("wpfTextViewCreationListeners");
			}
			if (textViewCreationListeners == null)
			{
				throw new ArgumentNullException("textViewCreationListeners");
			}
			if (wpfTextViewConnectionListenerServiceProvider == null)
			{
				throw new ArgumentNullException("wpfTextViewConnectionListenerServiceProvider");
			}
			if (bufferGraphFactoryService == null)
			{
				throw new ArgumentNullException("bufferGraphFactoryService");
			}
			this.mouseHoverHelper = new WpfTextView.MouseHoverHelper(this);
			this.physicalLineCache = new PhysicalLineCache(32);
			this.visiblePhysicalLines = new List<PhysicalLine>();
			this.invalidatedRegions = new List<SnapshotSpan>();
			if (formattedTextSourceFactoryService == null)
			{
				throw new ArgumentNullException("formattedTextSourceFactoryService");
			}
			this.formattedTextSourceFactoryService = formattedTextSourceFactoryService;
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
			this.wpfTextViewCreationListeners = (from a in wpfTextViewCreationListeners
			where roles.ContainsAny(a.Metadata.TextViewRoles)
			select a).ToArray<Lazy<IWpfTextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>>();
			this.textViewCreationListeners = (from a in textViewCreationListeners
			where roles.ContainsAny(a.Metadata.TextViewRoles)
			select a).ToArray<Lazy<ITextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>>();
			this.recreateLineTransformProvider = true;
			this.normalAdornmentLayerCollection = new AdornmentLayerCollection(this, LayerKind.Normal);
			this.overlayAdornmentLayerCollection = new AdornmentLayerCollection(this, LayerKind.Overlay);
			this.underlayAdornmentLayerCollection = new AdornmentLayerCollection(this, LayerKind.Underlay);
			base.IsVisibleChanged += this.WpfTextView_IsVisibleChanged;
			this.Properties = new PropertyCollection();
			if (textViewModel == null)
			{
				throw new ArgumentNullException("textViewModel");
			}
			this.TextViewModel = textViewModel;
			this.BufferGraph = bufferGraphFactoryService.CreateBufferGraph(this.TextViewModel.VisualBuffer);
			this.Roles = roles;
			this.Options = editorOptionsFactoryService.GetOptions(this);
			IEditorOptions options = this.Options;
			if (parentOptions == null)
			{
				throw new ArgumentNullException("parentOptions");
			}
			options.Parent = parentOptions;
			this.ViewScroller = new ViewScroller(this);
			this.hasKeyboardFocus = base.IsKeyboardFocusWithin;
			this.oldViewState = new ViewState(this);
			this.aggregateClassifier = viewClassifierAggregatorService.GetClassifier(this);
			this.textAndAdornmentSequencer = textAndAdornmentSequencerFactoryService.Create(this);
			this.classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap(this);
			this.editorFormatMap = editorFormatMapService.GetEditorFormatMap(this);
			this.spaceReservationStack = spaceReservationStackProvider.Create(this);
			this.textLayer = new TextLayer(this.GetAdornmentLayer("Text"));
			this.Selection = new TextSelection(this, this.GetAdornmentLayer("SelectionAndProvisionHighlight"), this.editorFormatMap);
			this.TextCaret = new TextCaret(this, this.GetAdornmentLayer("Caret"), smartIndentationService, this.classificationFormatMap);
			base.Children.Add(this.underlayAdornmentLayerCollection);
			base.Children.Add(this.normalAdornmentLayerCollection);
			base.Children.Add(this.overlayAdornmentLayerCollection);
			base.Cursor = Cursors.IBeam;
			base.Focusable = true;
			base.FocusVisualStyle = null;
			this.InitializeOptions();
			this.Options.OptionChanged += this.EditorOptions_OptionChanged;
			this.TextBuffer.ChangedLowPriority += this.TextBuffer_ChangedLowPriority;
			this.TextViewModel.DataModel.ContentTypeChanged += this.DataModel_ContentTypeChanged;
			this.aggregateClassifier.ClassificationChanged += this.AggregateClassifier_ClassificationChanged;
			this.textAndAdornmentSequencer.SequenceChanged += this.TextAndAdornmentSequencer_SequenceChanged;
			this.classificationFormatMap.ClassificationFormatMappingChanged += this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			this.editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
			this.spaceReservationStack.GotAggregateFocus += this.SpaceReservationStack_GotAggregateFocus;
			this.spaceReservationStack.LostAggregateFocus += this.SpaceReservationStack_LostAggregateFocus;
			this.UpdateBackground();
			this.CreateFormattedLineSource(this.ViewportWidth);
			this.InitializeZoom();
			this.UpdateRemoveExtraTextLineVerticalPixels();
			if (this.Roles.Contains("INTERACTIVE"))
			{
				this.RegisteredCommandElement = commandService.Register(this.VisualElement, this);
			}
			else
			{
				this.RegisteredCommandElement = NullRegisteredCommandElement.Instance;
			}
			wpfTextViewConnectionListenerServiceProvider.Create(this);
			this.NotifyTextViewCreated(this.TextViewModel.DataModel.ContentType, null);
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x000397E8 File Offset: 0x000379E8
		private void NotifyTextViewCreated(IContentType newContentType, IContentType oldContentType)
		{
			foreach (Lazy<IWpfTextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata> lz in this.wpfTextViewCreationListeners)
			{
				if ((oldContentType == null || !oldContentType.IsOfAnyType(lz.Metadata.ContentTypes)) && this.TextDataModel.ContentType.IsOfAnyType(lz.Metadata.ContentTypes))
				{
					lz.Value.TextViewCreated(this);
				}
			}
			foreach (Lazy<ITextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata> lz2 in this.textViewCreationListeners)
			{
				if ((oldContentType == null || !oldContentType.IsOfAnyType(lz2.Metadata.ContentTypes)) && this.TextDataModel.ContentType.IsOfAnyType(lz2.Metadata.ContentTypes))
				{
					lz2.Value.TextViewCreated(this);
				}
			}
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x000398A9 File Offset: 0x00037AA9
		void IDsWpfTextView.InvalidateClassifications(SnapshotSpan span)
		{
			base.Dispatcher.VerifyAccess();
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			this.InvalidateSpan(span);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x000398CC File Offset: 0x00037ACC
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
				this.screenRefreshTimer = new DispatcherTimer(TimeSpan.FromMilliseconds((double)ms), DispatcherPriority.Normal, new EventHandler(this.RefreshScreenHandler), base.Dispatcher);
				return;
			}
			this.RefreshScreen();
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00039928 File Offset: 0x00037B28
		private void RefreshScreen()
		{
			this.DelayLayoutLines(true);
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00039931 File Offset: 0x00037B31
		private void RefreshScreenHandler(object sender, EventArgs e)
		{
			this.StopRefreshTimer();
			this.RefreshScreen();
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0003993F File Offset: 0x00037B3F
		private void StopRefreshTimer()
		{
			DispatcherTimer dispatcherTimer = this.screenRefreshTimer;
			if (dispatcherTimer != null)
			{
				dispatcherTimer.Stop();
			}
			this.screenRefreshTimer = null;
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00039959 File Offset: 0x00037B59
		private void DataModel_ContentTypeChanged(object sender, TextDataModelContentTypeChangedEventArgs e)
		{
			this.recreateLineTransformProvider = true;
			this.InvalidateFormattedLineSource(true);
			this.NotifyTextViewCreated(e.AfterContentType, e.BeforeContentType);
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0003997C File Offset: 0x00037B7C
		private void TextBuffer_ChangedLowPriority(object sender, TextContentChangedEventArgs e)
		{
			foreach (ITextChange c in e.Changes)
			{
				if (c.OldSpan.Length > 0)
				{
					this.InvalidateSpan(new SnapshotSpan(e.Before, c.OldSpan));
				}
				if (c.NewSpan.Length > 0)
				{
					this.InvalidateSpan(new SnapshotSpan(e.After, c.NewSpan));
				}
			}
			this.InvalidateFormattedLineSource(false);
			if (this.Options.IsRefreshScreenOnChangeEnabled())
			{
				this.DelayScreenRefresh();
			}
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00039A2C File Offset: 0x00037C2C
		private void AggregateClassifier_ClassificationChanged(object sender, ClassificationChangedEventArgs e)
		{
			base.Dispatcher.BeginInvoke(new Action(delegate()
			{
				this.InvalidateSpan(e.ChangeSpan);
			}), DispatcherPriority.Normal, Array.Empty<object>());
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00039A6C File Offset: 0x00037C6C
		private void ClassificationFormatMap_ClassificationFormatMappingChanged(object sender, EventArgs e)
		{
			base.Dispatcher.BeginInvoke(new Action(delegate()
			{
				if (this.IsClosed)
				{
					return;
				}
				this.UpdateForceClearTypeIfNeeded();
				this.InvalidateFormattedLineSource(true);
			}), DispatcherPriority.Normal, Array.Empty<object>());
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00039A8D File Offset: 0x00037C8D
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if (e.ChangedItems.Contains("TextView Background"))
			{
				this.UpdateBackground();
			}
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00039AA8 File Offset: 0x00037CA8
		private void UpdateBackground()
		{
			ResourceDictionary bgProps = this.editorFormatMap.GetProperties("TextView Background");
			this.Background = ResourceDictionaryUtilities.GetBackgroundBrush(bgProps, SystemColors.WindowBrush);
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00039AD8 File Offset: 0x00037CD8
		private void TextAndAdornmentSequencer_SequenceChanged(object sender, TextAndAdornmentSequenceChangedEventArgs e)
		{
			base.Dispatcher.BeginInvoke(new Action(delegate()
			{
				this.InvalidateSpans(e.Span.GetSpans(this.TextBuffer));
			}), DispatcherPriority.Normal, Array.Empty<object>());
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00039B18 File Offset: 0x00037D18
		private void InvalidateSpans(IEnumerable<SnapshotSpan> spans)
		{
			base.Dispatcher.VerifyAccess();
			int count = this.invalidatedRegions.Count;
			this.invalidatedRegions.AddRange(spans);
			if (this.invalidatedRegions.Count != count)
			{
				this.DelayLayoutLines(false);
			}
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00039B5D File Offset: 0x00037D5D
		private void InvalidateSpan(SnapshotSpan span)
		{
			base.Dispatcher.VerifyAccess();
			this.invalidatedRegions.Add(span);
			this.DelayLayoutLines(false);
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00039B80 File Offset: 0x00037D80
		private void DelayLayoutLines(bool refreshAllLines = false)
		{
			base.Dispatcher.VerifyAccess();
			if (this.IsClosed)
			{
				return;
			}
			if (refreshAllLines)
			{
				this.invalidatedRegions.Clear();
				this.invalidatedRegions.Add(new SnapshotSpan(this.TextSnapshot, 0, this.TextSnapshot.Length));
			}
			if (this.delayLayoutLinesInProgress)
			{
				return;
			}
			this.delayLayoutLinesInProgress = true;
			base.Dispatcher.BeginInvoke(new Action(this.DelayLayoutLinesHandler), DispatcherPriority.DataBind, Array.Empty<object>());
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x00039BFF File Offset: 0x00037DFF
		private void DelayLayoutLinesHandler()
		{
			this.DoDelayDisplayLines();
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x00039C08 File Offset: 0x00037E08
		private void DoDelayDisplayLines()
		{
			base.Dispatcher.VerifyAccess();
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
			SnapshotPoint bufferPosition;
			if (this.wpfTextViewLineCollection == null)
			{
				verticalDistance = 0.0;
				bufferPosition = new SnapshotPoint(this.TextSnapshot, 0);
			}
			else
			{
				IWpfTextViewLine firstVisibleLine = this.wpfTextViewLineCollection.FirstVisibleLine;
				verticalDistance = firstVisibleLine.Top - this.ViewportTop;
				bufferPosition = firstVisibleLine.Start.TranslateTo(this.TextSnapshot, PointTrackingMode.Negative);
			}
			this.DisplayLines(bufferPosition, verticalDistance, ViewRelativePosition.Top, this.ViewportWidth, this.ViewportHeight, new double?(this.ViewportTop));
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00039CA9 File Offset: 0x00037EA9
		private void InvalidateFormattedLineSource(bool refreshAllLines)
		{
			base.Dispatcher.VerifyAccess();
			this.formattedLineSourceIsInvalidated = true;
			this.DelayLayoutLines(refreshAllLines);
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x00039CC4 File Offset: 0x00037EC4
		protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
		{
			base.OnPropertyChanged(e);
			if (e.Property == TextOptions.TextFormattingModeProperty || e.Property == TextOptions.TextRenderingModeProperty)
			{
				this.InvalidateFormattedLineSource(true);
			}
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00039CF0 File Offset: 0x00037EF0
		private void EditorOptions_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			this.UpdateOption(e.OptionId);
			if (e.OptionId == "TextView/WordWrapStyle")
			{
				if ((this.Options.WordWrapStyle() & WordWrapStyles.WordWrap) != WordWrapStyles.None)
				{
					this.ViewportLeft = 0.0;
				}
				this.InvalidateFormattedLineSource(true);
				return;
			}
			if (e.OptionId == "Tabs/TabSize")
			{
				this.InvalidateFormattedLineSource(true);
				return;
			}
			if (e.OptionId == "ITextView/RefreshScreenOnChange")
			{
				if (!this.Options.IsRefreshScreenOnChangeEnabled())
				{
					this.StopRefreshTimer();
					return;
				}
			}
			else
			{
				if (e.OptionId == "ITextView/EnableColorization")
				{
					this.InvalidateFormattedLineSource(true);
					return;
				}
				if (e.OptionId == "ITextView/RemoveExtraTextLineVerticalPixels")
				{
					this.UpdateRemoveExtraTextLineVerticalPixels();
				}
			}
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00039DB4 File Offset: 0x00037FB4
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

		// Token: 0x06000C87 RID: 3207 RVA: 0x00039DEC File Offset: 0x00037FEC
		private void CreateFormattedLineSource(double viewportWidthOverride)
		{
			this.lastFormattedLineSourceViewportWidth = viewportWidthOverride;
			WordWrapStyles wordWrapStyle = this.Options.WordWrapStyle();
			bool flag = (wordWrapStyle & WordWrapStyles.WordWrap) > WordWrapStyles.None;
			bool isAutoIndent = flag && (wordWrapStyle & WordWrapStyles.AutoIndent) > WordWrapStyles.None;
			double wordWrapWidth = flag ? viewportWidthOverride : 0.0;
			double maxAutoIndent = isAutoIndent ? (viewportWidthOverride / 4.0) : 0.0;
			bool useDisplayMode = TextOptions.GetTextFormattingMode(this) == TextFormattingMode.Display;
			IClassifier classifier = this.Options.IsColorizationEnabled() ? this.aggregateClassifier : NullClassifier.Instance;
			int tabSize = this.Options.GetTabSize();
			tabSize = Math.Max(1, tabSize);
			tabSize = Math.Min(60, tabSize);
			IDisposable disposable = this.FormattedLineSource as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
			this.FormattedLineSource = this.formattedTextSourceFactoryService.Create(this.TextSnapshot, this.VisualSnapshot, tabSize, 2.0, wordWrapWidth, maxAutoIndent, useDisplayMode, classifier, this.textAndAdornmentSequencer, this.classificationFormatMap, (wordWrapStyle & (WordWrapStyles.WordWrap | WordWrapStyles.VisibleGlyphs)) == (WordWrapStyles.WordWrap | WordWrapStyles.VisibleGlyphs));
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00039EE7 File Offset: 0x000380E7
		protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
		{
			this.UpdateKeyboardFocus();
			base.OnIsKeyboardFocusWithinChanged(e);
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00039EF6 File Offset: 0x000380F6
		private void SpaceReservationStack_GotAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateKeyboardFocus();
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00039EFE File Offset: 0x000380FE
		private void SpaceReservationStack_LostAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateKeyboardFocus();
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00039F06 File Offset: 0x00038106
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
			base.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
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

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x00039F3A File Offset: 0x0003813A
		// (set) Token: 0x06000C8D RID: 3213 RVA: 0x00039F42 File Offset: 0x00038142
		public new Brush Background
		{
			get
			{
				return base.Background;
			}
			set
			{
				if (base.Background != value)
				{
					base.Background = value;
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

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00039F73 File Offset: 0x00038173
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x00039F7C File Offset: 0x0003817C
		public double ZoomLevel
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
					metroWindow.SetScaleTransform(this, this.zoomLevel / 100.0);
				}
				EventHandler<ZoomLevelChangedEventArgs> zoomLevelChanged = this.ZoomLevelChanged;
				if (zoomLevelChanged != null)
				{
					zoomLevelChanged(this, new ZoomLevelChangedEventArgs(newValue, base.LayoutTransform));
				}
				DsImage.SetZoom(this.VisualElement, this.zoomLevel / 100.0);
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x0003A04D File Offset: 0x0003824D
		private WpfTextViewLineCollection TextViewLines
		{
			get
			{
				if (this.InLayout)
				{
					throw new InvalidOperationException();
				}
				if (this.delayLayoutLinesInProgress && !this.raisingLayoutChanged)
				{
					this.DoDelayDisplayLines();
				}
				return this.wpfTextViewLineCollection;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x0003A079 File Offset: 0x00038279
		public double LineHeight
		{
			get
			{
				return this.FormattedLineSource.LineHeight;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x0003A086 File Offset: 0x00038286
		public double ViewportTop
		{
			get
			{
				return this.viewportTop;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x0003A08E File Offset: 0x0003828E
		public double ViewportBottom
		{
			get
			{
				return this.ViewportTop + this.ViewportHeight;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x0003A09D File Offset: 0x0003829D
		public double ViewportRight
		{
			get
			{
				return this.ViewportLeft + this.ViewportWidth;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0003A0AC File Offset: 0x000382AC
		public double ViewportWidth
		{
			get
			{
				return base.ActualWidth;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0003A0B4 File Offset: 0x000382B4
		public double ViewportHeight
		{
			get
			{
				return base.ActualHeight;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x0003A0BC File Offset: 0x000382BC
		// (set) Token: 0x06000C98 RID: 3224 RVA: 0x0003A0C4 File Offset: 0x000382C4
		public double ViewportLeft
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
				if ((this.Options.WordWrapStyle() & WordWrapStyles.WordWrap) != WordWrapStyles.None)
				{
					left = 0.0;
				}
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

		// Token: 0x06000C99 RID: 3225 RVA: 0x0003A162 File Offset: 0x00038362
		private void RaiseLayoutChanged()
		{
			this.RaiseLayoutChanged(this.ViewportWidth, this.ViewportHeight, Array.Empty<ITextViewLine>(), Array.Empty<ITextViewLine>());
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x0003A180 File Offset: 0x00038380
		private void RaiseLayoutChanged(double effectiveViewportWidth, double effectiveViewportHeight, ITextViewLine[] newOrReformattedLines, ITextViewLine[] translatedLines)
		{
			if (this.IsClosed)
			{
				return;
			}
			this.raisingLayoutChanged = true;
			ViewState newViewState = new ViewState(this, effectiveViewportWidth, effectiveViewportHeight);
			TextViewLayoutChangedEventArgs layoutChangedEventArgs = new TextViewLayoutChangedEventArgs(this.oldViewState, newViewState, newOrReformattedLines, translatedLines);
			EventHandler<TextViewLayoutChangedEventArgs> layoutChanged = this.LayoutChanged;
			if (layoutChanged != null)
			{
				layoutChanged(this, layoutChangedEventArgs);
			}
			this.oldViewState = newViewState;
			foreach (PhysicalLine physicalLine in this.visiblePhysicalLines)
			{
				foreach (IFormattedLine formattedLine in physicalLine.Lines)
				{
					formattedLine.SetChange(TextViewLineChange.None);
					formattedLine.SetDeltaY(0.0);
				}
			}
			this.raisingLayoutChanged = false;
			this.mouseHoverHelper.OnLayoutChanged();
			if (this.ShouldQueueSpaceReservationStackRefresh(layoutChangedEventArgs))
			{
				this.QueueSpaceReservationStackRefresh();
			}
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x0003A278 File Offset: 0x00038478
		private bool ShouldQueueSpaceReservationStackRefresh(TextViewLayoutChangedEventArgs e)
		{
			return e.OldViewState.ViewportLeft != e.NewViewState.ViewportLeft || e.OldViewState.ViewportTop != e.NewViewState.ViewportTop || e.OldViewState.ViewportWidth != e.NewViewState.ViewportWidth || e.OldViewState.ViewportHeight != e.NewViewState.ViewportHeight;
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x0003A2F0 File Offset: 0x000384F0
		public void Close()
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException();
			}
			this.mouseHoverHelper.OnClosed();
			this.StopRefreshTimer();
			this.RegisteredCommandElement.Unregister();
			this.TextViewModel.Dispose();
			this.IsClosed = true;
			EventHandler closed = this.Closed;
			if (closed != null)
			{
				closed(this, EventArgs.Empty);
			}
			IDisposable disposable = this.aggregateClassifier as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
			this.TextCaret.Dispose();
			this.Selection.Dispose();
			IDisposable disposable2 = this.FormattedLineSource as IDisposable;
			if (disposable2 != null)
			{
				disposable2.Dispose();
			}
			this.physicalLineCache.Dispose();
			this.textLayer.Dispose();
			foreach (PhysicalLine physicalLine in this.visiblePhysicalLines)
			{
				physicalLine.Dispose();
			}
			this.visiblePhysicalLines.Clear();
			IDisposable disposable3 = this.__lineTransformProvider as IDisposable;
			if (disposable3 != null)
			{
				disposable3.Dispose();
			}
			base.Loaded -= this.WpfTextView_Loaded;
			this.Options.OptionChanged -= this.EditorOptions_OptionChanged;
			this.TextBuffer.ChangedLowPriority -= this.TextBuffer_ChangedLowPriority;
			this.TextViewModel.DataModel.ContentTypeChanged -= this.DataModel_ContentTypeChanged;
			this.aggregateClassifier.ClassificationChanged -= this.AggregateClassifier_ClassificationChanged;
			this.textAndAdornmentSequencer.SequenceChanged -= this.TextAndAdornmentSequencer_SequenceChanged;
			this.classificationFormatMap.ClassificationFormatMappingChanged -= this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
			this.spaceReservationStack.GotAggregateFocus -= this.SpaceReservationStack_GotAggregateFocus;
			this.spaceReservationStack.LostAggregateFocus -= this.SpaceReservationStack_LostAggregateFocus;
			if (this.metroWindow != null)
			{
				this.metroWindow.WindowDpiChanged -= this.MetroWindow_WindowDpiChanged;
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x0003A514 File Offset: 0x00038714
		private void InitializeOptions()
		{
			this.UpdateOption("TextView/ZoomLevel");
			this.UpdateOption("IWpfTextView/ForceClearTypeIfNeeded");
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0003A52C File Offset: 0x0003872C
		private void UpdateOption(string optionId)
		{
			if (this.IsClosed)
			{
				return;
			}
			if (optionId == "TextView/ZoomLevel")
			{
				if (this.Roles.Contains("ZOOMABLE"))
				{
					this.ZoomLevel = this.Options.ZoomLevel();
					return;
				}
			}
			else if (optionId == "IWpfTextView/ForceClearTypeIfNeeded")
			{
				this.UpdateForceClearTypeIfNeeded();
			}
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0003A586 File Offset: 0x00038786
		private void UpdateForceClearTypeIfNeeded()
		{
			TextFormattingUtilities.UpdateForceClearTypeIfNeeded(this, this.Options.IsForceClearTypeIfNeededEnabled(), this.classificationFormatMap);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0003A5A0 File Offset: 0x000387A0
		private bool IsVisiblePhysicalLinesSnapshot(ITextSnapshot snapshot)
		{
			return this.visiblePhysicalLines.Count != 0 && this.visiblePhysicalLines[0].BufferSpan.Snapshot == snapshot;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0003A5D8 File Offset: 0x000387D8
		ITextViewLine ITextView.GetTextViewLineContainingBufferPosition(SnapshotPoint bufferPosition)
		{
			return this.GetTextViewLineContainingBufferPosition(bufferPosition);
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x0003A5E4 File Offset: 0x000387E4
		public IWpfTextViewLine GetTextViewLineContainingBufferPosition(SnapshotPoint bufferPosition)
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException();
			}
			if (bufferPosition.Snapshot != this.TextSnapshot)
			{
				throw new ArgumentException();
			}
			if (this.delayLayoutLinesInProgress && !this.IsVisiblePhysicalLinesSnapshot(bufferPosition.Snapshot))
			{
				this.DoDelayDisplayLines();
			}
			if (this.IsVisiblePhysicalLinesSnapshot(bufferPosition.Snapshot))
			{
				foreach (PhysicalLine physicalLine in this.visiblePhysicalLines)
				{
					IFormattedLine lline = physicalLine.FindFormattedLineByBufferPosition(bufferPosition);
					if (lline != null)
					{
						return lline;
					}
				}
			}
			IFormattedLine cachedLine = this.physicalLineCache.FindFormattedLineByBufferPosition(bufferPosition);
			if (cachedLine != null)
			{
				return cachedLine;
			}
			PhysicalLine physLine = this.CreatePhysicalLineNoCache(bufferPosition, this.ViewportWidth);
			this.physicalLineCache.Add(physLine);
			IFormattedLine formattedLine = physLine.FindFormattedLineByBufferPosition(bufferPosition);
			if (formattedLine == null)
			{
				throw new InvalidOperationException();
			}
			return formattedLine;
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0003A6CC File Offset: 0x000388CC
		private PhysicalLine CreatePhysicalLineNoCache(SnapshotPoint bufferPosition, double viewportWidthOverride)
		{
			if (bufferPosition.Snapshot != this.TextSnapshot)
			{
				throw new ArgumentException();
			}
			if (this.formattedLineSourceIsInvalidated || this.FormattedLineSource.SourceTextSnapshot != this.TextSnapshot)
			{
				this.CreateFormattedLineSource(viewportWidthOverride);
			}
			return WpfTextView.CreatePhysicalLineNoCache(this.FormattedLineSource, this.TextViewModel, this.VisualSnapshot, bufferPosition);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0003A728 File Offset: 0x00038928
		private static PhysicalLine CreatePhysicalLineNoCache(IFormattedLineSource formattedLineSource, ITextViewModel textViewModel, ITextSnapshot visualSnapshot, SnapshotPoint bufferPosition)
		{
			Collection<IFormattedLine> lines = formattedLineSource.FormatLineInVisualBuffer(textViewModel.GetNearestPointInVisualSnapshot(bufferPosition, visualSnapshot, PointTrackingMode.Positive).GetContainingLine());
			return new PhysicalLine(bufferPosition.GetContainingLine(), lines);
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0003A75C File Offset: 0x0003895C
		public void DisplayTextLineContainingBufferPosition(SnapshotPoint bufferPosition, double verticalDistance, ViewRelativePosition relativeTo)
		{
			this.DisplayTextLineContainingBufferPosition(bufferPosition, verticalDistance, relativeTo, null, null);
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0003A784 File Offset: 0x00038984
		public void DisplayTextLineContainingBufferPosition(SnapshotPoint bufferPosition, double verticalDistance, ViewRelativePosition relativeTo, double? viewportWidthOverride, double? viewportHeightOverride)
		{
			this.DisplayLines(bufferPosition, verticalDistance, relativeTo, viewportWidthOverride ?? this.ViewportWidth, viewportHeightOverride ?? this.ViewportHeight, null);
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0003A7DC File Offset: 0x000389DC
		private void DisplayLines(SnapshotPoint bufferPosition, double verticalDistance, ViewRelativePosition relativeTo, double viewportWidthOverride, double viewportHeightOverride, double? newViewportTop)
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException();
			}
			base.Dispatcher.VerifyAccess();
			if (bufferPosition.Snapshot != this.TextSnapshot)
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
			if (viewportWidthOverride != this.lastViewportWidth || viewportWidthOverride != this.lastFormattedLineSourceViewportWidth)
			{
				invalidateAllLines = true;
				this.lastViewportWidth = viewportWidthOverride;
			}
			this.delayLayoutLinesInProgress = false;
			if (invalidateAllLines)
			{
				this.invalidatedRegions.Clear();
				this.invalidatedRegions.Add(new SnapshotSpan(this.TextSnapshot, 0, this.TextSnapshot.Length));
			}
			NormalizedSnapshotSpanCollection regionsToInvalidate = new NormalizedSnapshotSpanCollection(from a in this.invalidatedRegions
			select a.TranslateTo(this.TextSnapshot, SpanTrackingMode.EdgeInclusive));
			this.invalidatedRegions.Clear();
			if (this.invalidatedRegions.Capacity > 100)
			{
				this.invalidatedRegions.TrimExcess();
			}
			if (this.FormattedLineSource.SourceTextSnapshot != this.TextSnapshot || this.FormattedLineSource.TopTextSnapshot != this.VisualSnapshot)
			{
				invalidateAllLines = true;
			}
			if (invalidateAllLines || this.formattedLineSourceIsInvalidated)
			{
				this.CreateFormattedLineSource(viewportWidthOverride);
				this.formattedLineSourceIsInvalidated = false;
			}
			ILineTransformProvider lineTransformProvider = this.LineTransformProvider;
			if (this.InLayout)
			{
				throw new InvalidOperationException();
			}
			this.InLayout = true;
			IEnumerable<ITextViewLine> collection;
			if (this.wpfTextViewLineCollection != null)
			{
				IList<ITextViewLine> list = this.wpfTextViewLineCollection;
				collection = list;
			}
			else
			{
				IList<ITextViewLine> list = Array.Empty<ITextViewLine>();
				collection = list;
			}
			HashSet<ITextViewLine> oldVisibleLines = new HashSet<ITextViewLine>(collection);
			WpfTextViewLineCollection wpfTextViewLineCollection = this.wpfTextViewLineCollection;
			if (wpfTextViewLineCollection != null)
			{
				wpfTextViewLineCollection.Invalidate();
			}
			WpfTextView.LayoutHelper layoutHelper = new WpfTextView.LayoutHelper(lineTransformProvider, newViewportTop.GetValueOrDefault(), oldVisibleLines, this.GetValidCachedLines(regionsToInvalidate), this.FormattedLineSource, this.TextViewModel, this.VisualSnapshot, this.TextSnapshot);
			layoutHelper.LayoutLines(bufferPosition, relativeTo, verticalDistance, this.ViewportLeft, viewportWidthOverride, viewportHeightOverride);
			this.visiblePhysicalLines.AddRange(layoutHelper.AllVisiblePhysicalLines);
			this.wpfTextViewLineCollection = new WpfTextViewLineCollection(this, this.TextSnapshot, layoutHelper.AllVisibleLines);
			if (!this.InLayout)
			{
				throw new InvalidOperationException();
			}
			this.InLayout = false;
			this.textLayer.AddVisibleLines(layoutHelper.AllVisibleLines);
			IWpfTextViewLine[] newOrReformattedLines = layoutHelper.NewOrReformattedLines.ToArray();
			IWpfTextViewLine[] translatedLines = layoutHelper.TranslatedLines.ToArray();
			if (layoutHelper.NewViewportTop != this.viewportTop)
			{
				this.viewportTop = layoutHelper.NewViewportTop;
				Canvas.SetTop(this.normalAdornmentLayerCollection, -this.viewportTop);
			}
			ITextViewLine[] array = newOrReformattedLines;
			ITextViewLine[] newOrReformattedLines2 = array;
			array = translatedLines;
			this.RaiseLayoutChanged(viewportWidthOverride, viewportHeightOverride, newOrReformattedLines2, array);
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0003AA80 File Offset: 0x00038C80
		private List<PhysicalLine> GetValidCachedLines(NormalizedSnapshotSpanCollection regionsToInvalidate)
		{
			List<PhysicalLine> lines = new List<PhysicalLine>(this.visiblePhysicalLines);
			lines.AddRange(this.physicalLineCache.TakeOwnership());
			this.visiblePhysicalLines.Clear();
			bool invalidateAll = false;
			if (regionsToInvalidate.Count == 1)
			{
				SnapshotSpan r = regionsToInvalidate[0];
				if (r.Start.Position == 0 && r.End.Position == r.Snapshot.Length)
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
			for (int i = lines.Count - 1; i >= 0; i--)
			{
				PhysicalLine line = lines[i];
				if (line.TranslateTo(this.VisualSnapshot, this.TextSnapshot) || line.OverlapsWith(regionsToInvalidate))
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

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0003ABA0 File Offset: 0x00038DA0
		public SnapshotSpan GetTextElementSpan(SnapshotPoint point)
		{
			if (point.Snapshot != this.TextSnapshot)
			{
				throw new ArgumentException();
			}
			return this.GetTextViewLineContainingBufferPosition(point).GetTextElementSpan(point);
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0003ABC4 File Offset: 0x00038DC4
		public IAdornmentLayer GetAdornmentLayer(string name)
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
			switch (WpfTextView.GetLayerKind(info.Value.Metadata))
			{
			default:
				return this.normalAdornmentLayerCollection.GetAdornmentLayer(info.Value);
			case LayerKind.Overlay:
				return this.overlayAdornmentLayerCollection.GetAdornmentLayer(info.Value);
			case LayerKind.Underlay:
				return this.underlayAdornmentLayerCollection.GetAdornmentLayer(info.Value);
			}
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x0003AC6A File Offset: 0x00038E6A
		private static LayerKind GetLayerKind(IAdornmentLayersMetadata md)
		{
			if (md.IsOverlayLayer)
			{
				return LayerKind.Overlay;
			}
			return md.LayerKind;
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0003AC7C File Offset: 0x00038E7C
		protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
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
					if ((this.Options.WordWrapStyle() & WordWrapStyles.WordWrap) != WordWrapStyles.None)
					{
						this.InvalidateFormattedLineSource(true);
					}
				}
				this.UpdateVisibleLines();
				this.RaiseLayoutChanged();
				this.InvalidateFormattedLineSource(false);
			}
			base.OnRenderSizeChanged(sizeInfo);
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0003AD2E File Offset: 0x00038F2E
		private void UpdateVisibleLines()
		{
			this.UpdateVisibleLines(this.ViewportWidth, this.ViewportHeight);
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0003AD44 File Offset: 0x00038F44
		private void UpdateVisibleLines(double viewportWidthOverride, double ViewportHeightOverride)
		{
			if (this.wpfTextViewLineCollection == null)
			{
				return;
			}
			foreach (ITextViewLine textViewLine in this.wpfTextViewLineCollection)
			{
				((IFormattedLine)textViewLine).SetVisibleArea(new Rect(this.ViewportLeft, this.ViewportTop, viewportWidthOverride, ViewportHeightOverride));
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0003ADB0 File Offset: 0x00038FB0
		private void InitializeZoom()
		{
			Window window = Window.GetWindow(this);
			this.metroWindow = (window as MetroWindow);
			if (window != null && this.metroWindow == null)
			{
				return;
			}
			if (this.metroWindow == null)
			{
				base.Loaded += this.WpfTextView_Loaded;
				return;
			}
			this.metroWindow.WindowDpiChanged += this.MetroWindow_WindowDpiChanged;
			this.MetroWindow_WindowDpiChanged(this.metroWindow, EventArgs.Empty);
			EventHandler<ZoomLevelChangedEventArgs> zoomLevelChanged = this.ZoomLevelChanged;
			if (zoomLevelChanged == null)
			{
				return;
			}
			zoomLevelChanged(this, new ZoomLevelChangedEventArgs(this.ZoomLevel, base.LayoutTransform));
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x0003AE44 File Offset: 0x00039044
		private void WpfTextView_Loaded(object sender, RoutedEventArgs e)
		{
			base.Loaded -= this.WpfTextView_Loaded;
			Window window = Window.GetWindow(this);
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
			zoomLevelChanged(this, new ZoomLevelChangedEventArgs(this.ZoomLevel, base.LayoutTransform));
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0003AEC9 File Offset: 0x000390C9
		private void MetroWindow_WindowDpiChanged(object sender, EventArgs e)
		{
			((MetroWindow)sender).SetScaleTransform(this, this.ZoomLevel / 100.0);
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x0003AEE7 File Offset: 0x000390E7
		private ILineTransformProvider LineTransformProvider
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

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0003AF16 File Offset: 0x00039116
		public ILineTransformSource LineTransformSource
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0003AF19 File Offset: 0x00039119
		LineTransform ILineTransformSource.GetLineTransform(ITextViewLine line, double yPosition, ViewRelativePosition placement)
		{
			return this.LineTransformProvider.GetLineTransform(line, yPosition, placement);
		}

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06000CB5 RID: 3253 RVA: 0x0003AF29 File Offset: 0x00039129
		// (remove) Token: 0x06000CB6 RID: 3254 RVA: 0x0003AF37 File Offset: 0x00039137
		public event EventHandler<MouseHoverEventArgs> MouseHover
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

		// Token: 0x06000CB7 RID: 3255 RVA: 0x0003AF45 File Offset: 0x00039145
		public ISpaceReservationManager GetSpaceReservationManager(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return this.spaceReservationStack.GetSpaceReservationManager(name);
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x0003AF61 File Offset: 0x00039161
		public void QueueSpaceReservationStackRefresh()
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
			base.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				if (this.IsClosed)
				{
					return;
				}
				this.queueSpaceReservationStackRefreshInProgress = false;
				this.spaceReservationStack.Refresh();
			}));
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0003AF95 File Offset: 0x00039195
		private void WpfTextView_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this.QueueSpaceReservationStackRefresh();
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0003AF9D File Offset: 0x0003919D
		public bool IsMouseOverOverlayLayerElement(MouseEventArgs e)
		{
			return this.overlayAdornmentLayerCollection.IsMouseOverOverlayLayerElement(e);
		}

		// Token: 0x04000456 RID: 1110
		private readonly IFormattedTextSourceFactoryService formattedTextSourceFactoryService;

		// Token: 0x04000457 RID: 1111
		private readonly IClassifier aggregateClassifier;

		// Token: 0x04000458 RID: 1112
		private readonly ITextAndAdornmentSequencer textAndAdornmentSequencer;

		// Token: 0x04000459 RID: 1113
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x0400045A RID: 1114
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x0400045B RID: 1115
		private readonly ISpaceReservationStack spaceReservationStack;

		// Token: 0x0400045C RID: 1116
		private readonly IAdornmentLayerDefinitionService adornmentLayerDefinitionService;

		// Token: 0x0400045D RID: 1117
		private readonly ILineTransformProviderService lineTransformProviderService;

		// Token: 0x0400045E RID: 1118
		private readonly Lazy<IWpfTextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>[] wpfTextViewCreationListeners;

		// Token: 0x0400045F RID: 1119
		private readonly Lazy<ITextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>[] textViewCreationListeners;

		// Token: 0x04000460 RID: 1120
		private readonly AdornmentLayerCollection normalAdornmentLayerCollection;

		// Token: 0x04000461 RID: 1121
		private readonly AdornmentLayerCollection overlayAdornmentLayerCollection;

		// Token: 0x04000462 RID: 1122
		private readonly AdornmentLayerCollection underlayAdornmentLayerCollection;

		// Token: 0x04000463 RID: 1123
		private readonly PhysicalLineCache physicalLineCache;

		// Token: 0x04000464 RID: 1124
		private readonly List<PhysicalLine> visiblePhysicalLines;

		// Token: 0x04000465 RID: 1125
		private readonly TextLayer textLayer;

		// Token: 0x04000466 RID: 1126
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("Text")]
		[Order(After = "dnSpy-BottomLayer", Before = "dnSpy-TopLayer")]
		[Order(After = "SelectionAndProvisionHighlight", Before = "Caret")]
		private static readonly AdornmentLayerDefinition textAdornmentLayerDefinition;

		// Token: 0x04000467 RID: 1127
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("Caret")]
		[Order(After = "dnSpy-BottomLayer", Before = "dnSpy-TopLayer")]
		[Order(After = "Text")]
		private static readonly AdornmentLayerDefinition caretAdornmentLayerDefinition;

		// Token: 0x04000468 RID: 1128
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("SelectionAndProvisionHighlight")]
		[Order(After = "dnSpy-BottomLayer", Before = "dnSpy-TopLayer")]
		[Order(Before = "Text")]
		private static readonly AdornmentLayerDefinition selectionAdornmentLayerDefinition;

		// Token: 0x04000469 RID: 1129
		private DispatcherTimer screenRefreshTimer;

		// Token: 0x0400046A RID: 1130
		private bool delayLayoutLinesInProgress;

		// Token: 0x0400046B RID: 1131
		private readonly List<SnapshotSpan> invalidatedRegions;

		// Token: 0x0400046C RID: 1132
		private bool formattedLineSourceIsInvalidated;

		// Token: 0x0400046D RID: 1133
		private double lastFormattedLineSourceViewportWidth = double.NaN;

		// Token: 0x0400046E RID: 1134
		private bool hasKeyboardFocus;

		// Token: 0x0400046F RID: 1135
		private bool updateKeyboardFocusInProgress;

		// Token: 0x04000470 RID: 1136
		private double zoomLevel;

		// Token: 0x04000471 RID: 1137
		private WpfTextViewLineCollection wpfTextViewLineCollection;

		// Token: 0x04000472 RID: 1138
		private double viewportTop;

		// Token: 0x04000473 RID: 1139
		private double viewportLeft;

		// Token: 0x04000474 RID: 1140
		private ViewState oldViewState;

		// Token: 0x04000475 RID: 1141
		private bool raisingLayoutChanged;

		// Token: 0x04000476 RID: 1142
		private double lastViewportWidth = double.NaN;

		// Token: 0x04000477 RID: 1143
		private MetroWindow metroWindow;

		// Token: 0x04000478 RID: 1144
		private ILineTransformProvider __lineTransformProvider;

		// Token: 0x04000479 RID: 1145
		private bool recreateLineTransformProvider;

		// Token: 0x0400047A RID: 1146
		private bool removeExtraTextLineVerticalPixels;

		// Token: 0x0400047B RID: 1147
		private readonly WpfTextView.MouseHoverHelper mouseHoverHelper;

		// Token: 0x0400047C RID: 1148
		private bool queueSpaceReservationStackRefreshInProgress;

		// Token: 0x0200081B RID: 2075
		private sealed class LayoutHelper
		{
			// Token: 0x17001096 RID: 4246
			// (get) Token: 0x06003CFB RID: 15611 RVA: 0x000EAA76 File Offset: 0x000E8C76
			// (set) Token: 0x06003CFC RID: 15612 RVA: 0x000EAA7E File Offset: 0x000E8C7E
			public double NewViewportTop { get; private set; }

			// Token: 0x17001097 RID: 4247
			// (get) Token: 0x06003CFD RID: 15613 RVA: 0x000EAA87 File Offset: 0x000E8C87
			// (set) Token: 0x06003CFE RID: 15614 RVA: 0x000EAA8F File Offset: 0x000E8C8F
			public List<PhysicalLine> AllVisiblePhysicalLines { get; private set; }

			// Token: 0x17001098 RID: 4248
			// (get) Token: 0x06003CFF RID: 15615 RVA: 0x000EAA98 File Offset: 0x000E8C98
			// (set) Token: 0x06003D00 RID: 15616 RVA: 0x000EAAA0 File Offset: 0x000E8CA0
			public List<IWpfTextViewLine> AllVisibleLines { get; private set; }

			// Token: 0x17001099 RID: 4249
			// (get) Token: 0x06003D01 RID: 15617 RVA: 0x000EAAA9 File Offset: 0x000E8CA9
			// (set) Token: 0x06003D02 RID: 15618 RVA: 0x000EAAB1 File Offset: 0x000E8CB1
			public List<IWpfTextViewLine> NewOrReformattedLines { get; private set; }

			// Token: 0x1700109A RID: 4250
			// (get) Token: 0x06003D03 RID: 15619 RVA: 0x000EAABA File Offset: 0x000E8CBA
			// (set) Token: 0x06003D04 RID: 15620 RVA: 0x000EAAC2 File Offset: 0x000E8CC2
			public List<IWpfTextViewLine> TranslatedLines { get; private set; }

			// Token: 0x06003D05 RID: 15621 RVA: 0x000EAACC File Offset: 0x000E8CCC
			public LayoutHelper(ILineTransformProvider lineTransformProvider, double newViewportTop, HashSet<ITextViewLine> oldVisibleLines, List<PhysicalLine> oldLines, IFormattedLineSource formattedLineSource, ITextViewModel textViewModel, ITextSnapshot visualSnapshot, ITextSnapshot editSnapshot)
			{
				this.lineTransformProvider = lineTransformProvider;
				this.requestedViewportTop = newViewportTop;
				this.oldLines = oldLines;
				this.formattedLineSource = formattedLineSource;
				this.textViewModel = textViewModel;
				this.visualSnapshot = visualSnapshot;
				this.toPhysicalLine = new Dictionary<IFormattedLine, PhysicalLine>();
				this.oldVisibleLines = oldVisibleLines;
				foreach (PhysicalLine physLine in oldLines)
				{
					physLine.TranslateLinesTo(visualSnapshot, editSnapshot);
					foreach (IFormattedLine line in physLine.Lines)
					{
						this.toPhysicalLine[line] = physLine;
					}
				}
			}

			// Token: 0x06003D06 RID: 15622 RVA: 0x000EABA8 File Offset: 0x000E8DA8
			private double GetNewViewportTop(List<WpfTextView.LayoutHelper.LineInfo> infos, double tempViewportTop)
			{
				foreach (WpfTextView.LayoutHelper.LineInfo info in infos)
				{
					if (info.Line.VisibilityState != VisibilityState.Unattached)
					{
						return tempViewportTop - info.Y + info.Line.Top;
					}
				}
				return tempViewportTop;
			}

			// Token: 0x06003D07 RID: 15623 RVA: 0x000EAC1C File Offset: 0x000E8E1C
			public void LayoutLines(SnapshotPoint bufferPosition, ViewRelativePosition relativeTo, double verticalDistance, double viewportLeft, double viewportWidthOverride, double viewportHeightOverride)
			{
				this.NewViewportTop = this.requestedViewportTop;
				List<WpfTextView.LayoutHelper.LineInfo> infos = this.CreateLineInfos(bufferPosition, relativeTo, verticalDistance, viewportHeightOverride);
				if (infos[0].Y > this.NewViewportTop)
				{
					infos = this.CreateLineInfos(new SnapshotPoint(bufferPosition.Snapshot, 0), ViewRelativePosition.Top, 0.0, viewportHeightOverride);
				}
				WpfTextView.LayoutHelper.LineInfo firstInfo = infos[0];
				IFormattedLine prevLine = this.AddLineTransform(this.GetLineBefore(firstInfo.Line), firstInfo.Y, ViewRelativePosition.Bottom);
				if (prevLine != null)
				{
					infos.Insert(0, new WpfTextView.LayoutHelper.LineInfo(prevLine, firstInfo.Y - prevLine.Height));
				}
				WpfTextView.LayoutHelper.LineInfo lastInfo = infos[infos.Count - 1];
				IFormattedLine nextLine = this.AddLineTransform(this.GetLineAfter(lastInfo.Line), lastInfo.Y + lastInfo.Line.Height, ViewRelativePosition.Top);
				if (nextLine != null)
				{
					infos.Add(new WpfTextView.LayoutHelper.LineInfo(nextLine, lastInfo.Y + lastInfo.Line.Height));
				}
				HashSet<PhysicalLine> keptLines = new HashSet<PhysicalLine>();
				foreach (WpfTextView.LayoutHelper.LineInfo info in infos)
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
				HashSet<IWpfTextViewLine> visibleLines = new HashSet<IWpfTextViewLine>();
				Rect visibleArea = new Rect(viewportLeft, this.NewViewportTop, viewportWidthOverride, viewportHeightOverride);
				this.NewOrReformattedLines = new List<IWpfTextViewLine>();
				this.TranslatedLines = new List<IWpfTextViewLine>();
				this.AllVisibleLines = new List<IWpfTextViewLine>();
				foreach (WpfTextView.LayoutHelper.LineInfo info2 in infos)
				{
					IFormattedLine line = info2.Line;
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
				foreach (WpfTextView.LayoutHelper.LineInfo info3 in infos)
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

			// Token: 0x06003D08 RID: 15624 RVA: 0x000EAFF4 File Offset: 0x000E91F4
			private List<WpfTextView.LayoutHelper.LineInfo> CreateLineInfos(SnapshotPoint bufferPosition, ViewRelativePosition relativeTo, double verticalDistance, double viewportHeightOverride)
			{
				List<WpfTextView.LayoutHelper.LineInfo> lineInfos = new List<WpfTextView.LayoutHelper.LineInfo>();
				IFormattedLine startLine = this.GetLine(bufferPosition);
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
				IFormattedLine currentLine = startLine;
				double y = lineStartY;
				if (y + currentLine.Height > this.NewViewportTop)
				{
					for (;;)
					{
						lineInfos.Add(new WpfTextView.LayoutHelper.LineInfo(currentLine, y));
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
					lineInfos.Add(new WpfTextView.LayoutHelper.LineInfo(currentLine, y));
				}
				if (lineInfos.Count == 0)
				{
					lineInfos.Add(new WpfTextView.LayoutHelper.LineInfo(startLine, this.NewViewportTop));
				}
				WpfTextView.LayoutHelper.LineInfo last = lineInfos[lineInfos.Count - 1];
				if (last.Y + last.Line.Height <= this.NewViewportTop)
				{
					this.NewViewportTop = last.Y;
				}
				WpfTextView.LayoutHelper.LineInfo first = lineInfos[0];
				if (first.Y >= newViewportBottom)
				{
					this.NewViewportTop = first.Y;
				}
				return lineInfos;
			}

			// Token: 0x06003D09 RID: 15625 RVA: 0x000EB168 File Offset: 0x000E9368
			private IFormattedLine AddLineTransform(IFormattedLine line, double yPosition, ViewRelativePosition placement)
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

			// Token: 0x06003D0A RID: 15626 RVA: 0x000EB1A4 File Offset: 0x000E93A4
			private IFormattedLine GetLine(SnapshotPoint point)
			{
				return this.GetPhysicalLine(point).FindFormattedLineByBufferPosition(point);
			}

			// Token: 0x06003D0B RID: 15627 RVA: 0x000EB1B4 File Offset: 0x000E93B4
			private IFormattedLine GetLineBefore(IFormattedLine line)
			{
				PhysicalLine physLine = this.GetPhysicalLine(line);
				int index = physLine.Lines.IndexOf(line);
				if (index < 0)
				{
					throw new InvalidOperationException();
				}
				if (index > 0)
				{
					return physLine.Lines[index - 1];
				}
				if (physLine.BufferSpan.Start.Position == 0)
				{
					return null;
				}
				physLine = this.GetPhysicalLine(physLine.BufferSpan.Start - 1);
				return physLine.Lines[physLine.Lines.Count - 1];
			}

			// Token: 0x06003D0C RID: 15628 RVA: 0x000EB240 File Offset: 0x000E9440
			private IFormattedLine GetLineAfter(IFormattedLine line)
			{
				PhysicalLine physLine = this.GetPhysicalLine(line);
				int index = physLine.Lines.IndexOf(line);
				if (index < 0)
				{
					throw new InvalidOperationException();
				}
				if (index + 1 < physLine.Lines.Count)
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

			// Token: 0x06003D0D RID: 15629 RVA: 0x000EB2B6 File Offset: 0x000E94B6
			private PhysicalLine GetPhysicalLine(IFormattedLine line)
			{
				return this.toPhysicalLine[line];
			}

			// Token: 0x06003D0E RID: 15630 RVA: 0x000EB2C4 File Offset: 0x000E94C4
			private PhysicalLine GetPhysicalLine(SnapshotPoint point)
			{
				foreach (PhysicalLine line in this.oldLines)
				{
					if (line.Contains(point))
					{
						return line;
					}
				}
				PhysicalLine result = WpfTextView.CreatePhysicalLineNoCache(this.formattedLineSource, this.textViewModel, this.visualSnapshot, point);
				foreach (IFormattedLine line2 in result.Lines)
				{
					this.toPhysicalLine[line2] = result;
				}
				this.oldLines.Add(result);
				return result;
			}

			// Token: 0x0400195C RID: 6492
			private readonly ILineTransformProvider lineTransformProvider;

			// Token: 0x0400195D RID: 6493
			private readonly List<PhysicalLine> oldLines;

			// Token: 0x0400195E RID: 6494
			private readonly IFormattedLineSource formattedLineSource;

			// Token: 0x0400195F RID: 6495
			private readonly ITextViewModel textViewModel;

			// Token: 0x04001960 RID: 6496
			private readonly ITextSnapshot visualSnapshot;

			// Token: 0x04001961 RID: 6497
			private readonly Dictionary<IFormattedLine, PhysicalLine> toPhysicalLine;

			// Token: 0x04001962 RID: 6498
			private readonly HashSet<ITextViewLine> oldVisibleLines;

			// Token: 0x04001968 RID: 6504
			private readonly double requestedViewportTop;

			// Token: 0x02000C78 RID: 3192
			private readonly struct LineInfo
			{
				// Token: 0x17001353 RID: 4947
				// (get) Token: 0x06004CED RID: 19693 RVA: 0x00114E43 File Offset: 0x00113043
				public IFormattedLine Line { get; }

				// Token: 0x17001354 RID: 4948
				// (get) Token: 0x06004CEE RID: 19694 RVA: 0x00114E4B File Offset: 0x0011304B
				public double Y { get; }

				// Token: 0x06004CEF RID: 19695 RVA: 0x00114E53 File Offset: 0x00113053
				public LineInfo(IFormattedLine line, double y)
				{
					this.Line = line;
					this.Y = y;
				}
			}
		}

		// Token: 0x0200081C RID: 2076
		private sealed class MouseHoverHelper
		{
			// Token: 0x06003D0F RID: 15631 RVA: 0x000EB390 File Offset: 0x000E9590
			public MouseHoverHelper(WpfTextView owner)
			{
				this.owner = owner;
				this.handlers = new List<WpfTextView.MouseHoverHelper.MouseHoverHandler>();
				this.timer = new DispatcherTimer(DispatcherPriority.Normal, owner.Dispatcher);
				this.timer.Tick += this.Timer_Tick;
				owner.MouseDown += this.WpfTextView_MouseDown;
				owner.MouseLeftButtonDown += this.WpfTextView_MouseLeftButtonDown;
				owner.MouseRightButtonDown += this.WpfTextView_MouseRightButtonDown;
				owner.MouseLeave += this.WpfTextView_MouseLeave;
				owner.MouseMove += this.WpfTextView_MouseMove;
				owner.IsVisibleChanged += this.WpfTextView_IsVisibleChanged;
			}

			// Token: 0x06003D10 RID: 15632 RVA: 0x000EB44C File Offset: 0x000E964C
			private void WpfTextView_MouseMove(object sender, MouseEventArgs e)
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
				MouseLocation loc = MouseLocation.TryCreateTextOnly(this.owner, e, false);
				int? newPosition;
				if (loc == null)
				{
					newPosition = null;
				}
				else if (loc.Position.IsInVirtualSpace)
				{
					newPosition = null;
				}
				else if (loc.TextViewLine.TextTop > loc.Point.Y || loc.Point.Y >= loc.TextViewLine.TextBottom)
				{
					newPosition = null;
				}
				else if (loc.TextViewLine.TextLeft > loc.Point.X || loc.Point.X >= loc.TextViewLine.TextRight)
				{
					newPosition = null;
				}
				else
				{
					int pos = loc.Position.Position.Position;
					if (loc.Affinity == PositionAffinity.Predecessor && pos != 0)
					{
						pos--;
					}
					newPosition = new int?(pos);
				}
				int? num = newPosition;
				int? num2 = this.position;
				if (!(num.GetValueOrDefault() == num2.GetValueOrDefault() & num != null == (num2 != null)))
				{
					this.position = newPosition;
					this.StopTimer();
					foreach (WpfTextView.MouseHoverHelper.MouseHoverHandler mouseHoverHandler in this.handlers)
					{
						mouseHoverHandler.Raised = false;
					}
					this.UpdateTimer();
				}
			}

			// Token: 0x06003D11 RID: 15633 RVA: 0x000EB60C File Offset: 0x000E980C
			private void WpfTextView_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
			{
				if (this.owner.IsClosed || !this.owner.IsVisible)
				{
					this.ClearMouseHoverPositionAndStopTimer();
					return;
				}
				this.UpdateTimer();
			}

			// Token: 0x06003D12 RID: 15634 RVA: 0x000EB635 File Offset: 0x000E9835
			private void WpfTextView_MouseDown(object sender, MouseButtonEventArgs e)
			{
				this.StopTimer();
			}

			// Token: 0x06003D13 RID: 15635 RVA: 0x000EB63D File Offset: 0x000E983D
			private void WpfTextView_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
			{
				this.StopTimer();
			}

			// Token: 0x06003D14 RID: 15636 RVA: 0x000EB645 File Offset: 0x000E9845
			private void WpfTextView_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
			{
				this.StopTimer();
			}

			// Token: 0x06003D15 RID: 15637 RVA: 0x000EB64D File Offset: 0x000E984D
			private void WpfTextView_MouseLeave(object sender, MouseEventArgs e)
			{
				this.ClearMouseHoverPositionAndStopTimer();
			}

			// Token: 0x140000F0 RID: 240
			// (add) Token: 0x06003D16 RID: 15638 RVA: 0x000EB655 File Offset: 0x000E9855
			// (remove) Token: 0x06003D17 RID: 15639 RVA: 0x000EB680 File Offset: 0x000E9880
			public event EventHandler<MouseHoverEventArgs> MouseHover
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
					this.handlers.Add(new WpfTextView.MouseHoverHelper.MouseHoverHandler(value));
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

			// Token: 0x06003D18 RID: 15640 RVA: 0x000EB6E0 File Offset: 0x000E98E0
			private void ClearMouseHoverPositionAndStopTimer()
			{
				this.StopTimer();
				this.position = null;
			}

			// Token: 0x06003D19 RID: 15641 RVA: 0x000EB6F4 File Offset: 0x000E98F4
			private void StopTimer()
			{
				this.timer.Stop();
				this.timerStart = null;
			}

			// Token: 0x06003D1A RID: 15642 RVA: 0x000EB708 File Offset: 0x000E9908
			private void Timer_Tick(object sender, EventArgs e)
			{
				if (!this.owner.IsClosed && this.owner.IsVisible)
				{
					int? num = this.position;
					if (num != null && this.position.Value <= this.owner.TextSnapshot.Length)
					{
						List<WpfTextView.MouseHoverHelper.MouseHoverHandler> list = this.GetHandlersToNotify();
						if (list != null)
						{
							MouseHoverEventArgs mhe = new MouseHoverEventArgs(this.owner, this.position.Value, this.owner.BufferGraph.CreateMappingPoint(new SnapshotPoint(this.owner.TextSnapshot, this.position.Value), PointTrackingMode.Positive));
							foreach (WpfTextView.MouseHoverHelper.MouseHoverHandler mouseHoverHandler in list)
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

			// Token: 0x06003D1B RID: 15643 RVA: 0x000EB80C File Offset: 0x000E9A0C
			private long GetElapsedTimerStartTicks()
			{
				if (this.timerStart == null)
				{
					return 0L;
				}
				return this.timerStart.ElapsedMilliseconds * 10000L;
			}

			// Token: 0x06003D1C RID: 15644 RVA: 0x000EB82C File Offset: 0x000E9A2C
			private List<WpfTextView.MouseHoverHelper.MouseHoverHandler> GetHandlersToNotify()
			{
				List<WpfTextView.MouseHoverHelper.MouseHoverHandler> list = null;
				long elapsedTicks = this.GetElapsedTimerStartTicks();
				foreach (WpfTextView.MouseHoverHelper.MouseHoverHandler h in this.handlers)
				{
					if (!h.Raised && h.DelayTicks - h.DelayTicks / 10L <= elapsedTicks)
					{
						if (list == null)
						{
							list = new List<WpfTextView.MouseHoverHelper.MouseHoverHandler>();
						}
						list.Add(h);
					}
				}
				return list;
			}

			// Token: 0x06003D1D RID: 15645 RVA: 0x000EB8B0 File Offset: 0x000E9AB0
			public void OnLayoutChanged()
			{
				this.ClearMouseHoverPositionAndStopTimer();
			}

			// Token: 0x06003D1E RID: 15646 RVA: 0x000EB8B8 File Offset: 0x000E9AB8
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

			// Token: 0x06003D1F RID: 15647 RVA: 0x000EB914 File Offset: 0x000E9B14
			private long GetTicksLeft()
			{
				int? num = this.position;
				if (num == null)
				{
					return -1L;
				}
				bool found = false;
				long ticks = long.MaxValue;
				foreach (WpfTextView.MouseHoverHelper.MouseHoverHandler h in this.handlers)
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

			// Token: 0x06003D20 RID: 15648 RVA: 0x000EB9B0 File Offset: 0x000E9BB0
			public void OnClosed()
			{
				this.StopTimer();
				this.handlers.Clear();
				this.timer.Tick -= this.Timer_Tick;
				this.owner.MouseDown -= this.WpfTextView_MouseDown;
				this.owner.MouseLeftButtonDown -= this.WpfTextView_MouseLeftButtonDown;
				this.owner.MouseRightButtonDown -= this.WpfTextView_MouseRightButtonDown;
				this.owner.MouseLeave -= this.WpfTextView_MouseLeave;
				this.owner.MouseMove -= this.WpfTextView_MouseMove;
				this.owner.IsVisibleChanged -= this.WpfTextView_IsVisibleChanged;
			}

			// Token: 0x04001969 RID: 6505
			private readonly WpfTextView owner;

			// Token: 0x0400196A RID: 6506
			private readonly List<WpfTextView.MouseHoverHelper.MouseHoverHandler> handlers;

			// Token: 0x0400196B RID: 6507
			private readonly DispatcherTimer timer;

			// Token: 0x0400196C RID: 6508
			private int? position;

			// Token: 0x0400196D RID: 6509
			private Stopwatch timerStart;

			// Token: 0x02000C79 RID: 3193
			private sealed class MouseHoverHandler
			{
				// Token: 0x17001355 RID: 4949
				// (get) Token: 0x06004CF0 RID: 19696 RVA: 0x00114E63 File Offset: 0x00113063
				public long DelayTicks { get; }

				// Token: 0x17001356 RID: 4950
				// (get) Token: 0x06004CF1 RID: 19697 RVA: 0x00114E6B File Offset: 0x0011306B
				public EventHandler<MouseHoverEventArgs> Handler { get; }

				// Token: 0x17001357 RID: 4951
				// (get) Token: 0x06004CF2 RID: 19698 RVA: 0x00114E73 File Offset: 0x00113073
				// (set) Token: 0x06004CF3 RID: 19699 RVA: 0x00114E7B File Offset: 0x0011307B
				public bool Raised { get; set; }

				// Token: 0x06004CF4 RID: 19700 RVA: 0x00114E84 File Offset: 0x00113084
				public MouseHoverHandler(EventHandler<MouseHoverEventArgs> handler)
				{
					if (handler == null)
					{
						throw new ArgumentNullException("handler");
					}
					this.Handler = handler;
					MouseHoverAttribute attr = handler.Method.GetCustomAttributes(typeof(MouseHoverAttribute), false).FirstOrDefault<object>() as MouseHoverAttribute;
					this.DelayTicks = (long)Math.Max(50, (attr != null) ? attr.Delay : 150) * 10000L;
				}

				// Token: 0x04002431 RID: 9265
				private const int DEFAULT_DELAY_MILLISECS = 150;

				// Token: 0x04002432 RID: 9266
				private const int MIN_DELAY_MILLISECS = 50;
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Operations;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Themes;
using dnSpy.Hex.Formatting;
using dnSpy.Hex.MEF;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200042D RID: 1069
	[Export(typeof(HexEditorFactoryService))]
	internal sealed class HexEditorFactoryServiceImpl : HexEditorFactoryService
	{
		// Token: 0x140000A0 RID: 160
		// (add) Token: 0x060023DE RID: 9182 RVA: 0x00095328 File Offset: 0x00093528
		// (remove) Token: 0x060023DF RID: 9183 RVA: 0x00095360 File Offset: 0x00093560
		public override event EventHandler<HexViewCreatedEventArgs> HexViewCreated;

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x060023E0 RID: 9184 RVA: 0x00095395 File Offset: 0x00093595
		public override ITextViewRoleSet AllPredefinedRoles
		{
			get
			{
				return new TextViewRoleSet(HexEditorFactoryServiceImpl.allPredefinedRolesList);
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x060023E1 RID: 9185 RVA: 0x000953A1 File Offset: 0x000935A1
		public override ITextViewRoleSet DefaultRoles
		{
			get
			{
				return new TextViewRoleSet(HexEditorFactoryServiceImpl.defaultRolesList);
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x060023E2 RID: 9186 RVA: 0x000953AD File Offset: 0x000935AD
		public override ITextViewRoleSet NoRoles
		{
			get
			{
				return new TextViewRoleSet(Array.Empty<string>());
			}
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x000953BC File Offset: 0x000935BC
		[ImportingConstructor]
		private HexEditorFactoryServiceImpl(HexEditorOptionsFactoryService hexEditorOptionsFactoryService, ICommandService commandService, [ImportMany] IEnumerable<Lazy<WpfHexViewCreationListener, IDeferrableTextViewRoleMetadata>> wpfHexViewCreationListeners, [ImportMany] IEnumerable<Lazy<HexViewCreationListener, IDeferrableTextViewRoleMetadata>> hexViewCreationListeners, [ImportMany] IEnumerable<Lazy<HexEditorFactoryServiceListener>> hexEditorFactoryServiceListeners, FormattedHexSourceFactoryService formattedHexSourceFactoryService, HexViewClassifierAggregatorService hexViewClassifierAggregatorService, HexAndAdornmentSequencerFactoryService hexAndAdornmentSequencerFactoryService, HexClassificationFormatMapService classificationFormatMapService, HexEditorFormatMapService editorFormatMapService, HexAdornmentLayerDefinitionService adornmentLayerDefinitionService, HexLineTransformProviderService lineTransformProviderService, WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider, IMenuService menuService, HexEditorOperationsFactoryService editorOperationsFactoryService, HexSpaceReservationStackProvider spaceReservationStackProvider, HexBufferLineFormatterFactoryService hexBufferLineFormatterFactoryService, IClassificationTypeRegistryService classificationTypeRegistryService, IThemeService themeService, [ImportMany] IEnumerable<Lazy<HexCursorProviderFactory, ITextViewRoleMetadata>> hexCursorProviderFactories)
		{
			this.hexEditorOptionsFactoryService = hexEditorOptionsFactoryService;
			this.commandService = commandService;
			this.wpfHexViewCreationListeners = wpfHexViewCreationListeners.ToArray<Lazy<WpfHexViewCreationListener, IDeferrableTextViewRoleMetadata>>();
			this.hexViewCreationListeners = hexViewCreationListeners.ToArray<Lazy<HexViewCreationListener, IDeferrableTextViewRoleMetadata>>();
			this.hexEditorFactoryServiceListeners = hexEditorFactoryServiceListeners.ToArray<Lazy<HexEditorFactoryServiceListener>>();
			this.formattedHexSourceFactoryService = formattedHexSourceFactoryService;
			this.hexViewClassifierAggregatorService = hexViewClassifierAggregatorService;
			this.hexAndAdornmentSequencerFactoryService = hexAndAdornmentSequencerFactoryService;
			this.classificationFormatMapService = classificationFormatMapService;
			this.editorFormatMapService = editorFormatMapService;
			this.adornmentLayerDefinitionService = adornmentLayerDefinitionService;
			this.lineTransformProviderService = lineTransformProviderService;
			this.wpfHexViewMarginProviderCollectionProvider = wpfHexViewMarginProviderCollectionProvider;
			this.menuService = menuService;
			this.editorOperationsFactoryService = editorOperationsFactoryService;
			this.spaceReservationStackProvider = spaceReservationStackProvider;
			this.hexBufferLineFormatterFactoryService = hexBufferLineFormatterFactoryService;
			this.classificationTypeRegistryService = classificationTypeRegistryService;
			this.themeService = themeService;
			this.hexCursorProviderFactories = hexCursorProviderFactories.ToArray<Lazy<HexCursorProviderFactory, ITextViewRoleMetadata>>();
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x00095480 File Offset: 0x00093680
		public override WpfHexView Create(HexBuffer buffer, HexViewCreatorOptions options)
		{
			return this.Create(buffer, this.DefaultRoles, this.hexEditorOptionsFactoryService.GlobalOptions, options);
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x0009549B File Offset: 0x0009369B
		public override WpfHexView Create(HexBuffer buffer, ITextViewRoleSet roles, HexViewCreatorOptions options)
		{
			return this.Create(buffer, roles, this.hexEditorOptionsFactoryService.GlobalOptions, options);
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x000954B4 File Offset: 0x000936B4
		public override WpfHexView Create(HexBuffer buffer, ITextViewRoleSet roles, IEditorOptions parentOptions, HexViewCreatorOptions options)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (roles == null)
			{
				throw new ArgumentNullException("roles");
			}
			if (parentOptions == null)
			{
				throw new ArgumentNullException("parentOptions");
			}
			WpfHexViewImpl wpfHexView = new WpfHexViewImpl(buffer, roles, parentOptions, this.hexEditorOptionsFactoryService, this.commandService, this.formattedHexSourceFactoryService, this.hexViewClassifierAggregatorService, this.hexAndAdornmentSequencerFactoryService, this.hexBufferLineFormatterFactoryService, this.classificationFormatMapService, this.editorFormatMapService, this.adornmentLayerDefinitionService, this.lineTransformProviderService, this.spaceReservationStackProvider, this.wpfHexViewCreationListeners, this.hexViewCreationListeners, this.classificationTypeRegistryService, this.hexCursorProviderFactories);
			Guid? guid = (options != null) ? options.MenuGuid : null;
			if (guid != null)
			{
				HexEditorFactoryServiceImpl.GuidObjectsProvider guidObjectsProvider = new HexEditorFactoryServiceImpl.GuidObjectsProvider(wpfHexView, options.CreateGuidObjects);
				this.menuService.InitializeContextMenu(wpfHexView.VisualElement, options.MenuGuid.Value, guidObjectsProvider, new HexContextMenuInitializer(wpfHexView), null);
			}
			EventHandler<HexViewCreatedEventArgs> hexViewCreated = this.HexViewCreated;
			if (hexViewCreated != null)
			{
				hexViewCreated(this, new HexViewCreatedEventArgs(wpfHexView));
			}
			foreach (Lazy<HexEditorFactoryServiceListener> lazy in this.hexEditorFactoryServiceListeners)
			{
				lazy.Value.HexViewCreated(wpfHexView);
			}
			return wpfHexView;
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x00095610 File Offset: 0x00093810
		public override WpfHexViewHost CreateHost(WpfHexView wpfHexView, bool setFocus)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			return new WpfHexViewHostImpl(this.wpfHexViewMarginProviderCollectionProvider, wpfHexView, this.editorOperationsFactoryService, this.themeService, setFocus);
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x00095639 File Offset: 0x00093839
		public override ITextViewRoleSet CreateTextViewRoleSet(IEnumerable<string> roles)
		{
			return new TextViewRoleSet(roles);
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x00095641 File Offset: 0x00093841
		public override ITextViewRoleSet CreateTextViewRoleSet(params string[] roles)
		{
			return new TextViewRoleSet(roles);
		}

		// Token: 0x04000DDE RID: 3550
		private readonly HexEditorOptionsFactoryService hexEditorOptionsFactoryService;

		// Token: 0x04000DDF RID: 3551
		private readonly ICommandService commandService;

		// Token: 0x04000DE0 RID: 3552
		private readonly Lazy<WpfHexViewCreationListener, IDeferrableTextViewRoleMetadata>[] wpfHexViewCreationListeners;

		// Token: 0x04000DE1 RID: 3553
		private readonly Lazy<HexViewCreationListener, IDeferrableTextViewRoleMetadata>[] hexViewCreationListeners;

		// Token: 0x04000DE2 RID: 3554
		private readonly IEnumerable<Lazy<HexEditorFactoryServiceListener>> hexEditorFactoryServiceListeners;

		// Token: 0x04000DE3 RID: 3555
		private readonly FormattedHexSourceFactoryService formattedHexSourceFactoryService;

		// Token: 0x04000DE4 RID: 3556
		private readonly HexViewClassifierAggregatorService hexViewClassifierAggregatorService;

		// Token: 0x04000DE5 RID: 3557
		private readonly HexAndAdornmentSequencerFactoryService hexAndAdornmentSequencerFactoryService;

		// Token: 0x04000DE6 RID: 3558
		private readonly HexClassificationFormatMapService classificationFormatMapService;

		// Token: 0x04000DE7 RID: 3559
		private readonly HexEditorFormatMapService editorFormatMapService;

		// Token: 0x04000DE8 RID: 3560
		private readonly HexAdornmentLayerDefinitionService adornmentLayerDefinitionService;

		// Token: 0x04000DE9 RID: 3561
		private readonly HexLineTransformProviderService lineTransformProviderService;

		// Token: 0x04000DEA RID: 3562
		private readonly WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider;

		// Token: 0x04000DEB RID: 3563
		private readonly IMenuService menuService;

		// Token: 0x04000DEC RID: 3564
		private readonly HexEditorOperationsFactoryService editorOperationsFactoryService;

		// Token: 0x04000DED RID: 3565
		private readonly HexSpaceReservationStackProvider spaceReservationStackProvider;

		// Token: 0x04000DEE RID: 3566
		private readonly HexBufferLineFormatterFactoryService hexBufferLineFormatterFactoryService;

		// Token: 0x04000DEF RID: 3567
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;

		// Token: 0x04000DF0 RID: 3568
		private readonly IThemeService themeService;

		// Token: 0x04000DF1 RID: 3569
		private readonly Lazy<HexCursorProviderFactory, ITextViewRoleMetadata>[] hexCursorProviderFactories;

		// Token: 0x04000DF2 RID: 3570
		private static readonly string[] allPredefinedRolesList = new string[]
		{
			"hex-Analyzable",
			"hex-Debuggable",
			"hex-Document",
			"hex-Editable",
			"hex-Interactive",
			"hex-PrimaryDocument",
			"hex-Structured",
			"hex-Zoomable",
			"hex-CanHaveBackgroundImage",
			"hex-CanHaveCurrentLineHighlighter",
			"hex-CanHaveColumnLineSeparator",
			"hex-CanHighlightActiveColumn"
		};

		// Token: 0x04000DF3 RID: 3571
		private static readonly string[] defaultRolesList = new string[]
		{
			"hex-Analyzable",
			"hex-Document",
			"hex-Editable",
			"hex-Interactive",
			"hex-Structured",
			"hex-Zoomable",
			"hex-CanHaveBackgroundImage",
			"hex-CanHaveCurrentLineHighlighter",
			"hex-CanHaveColumnLineSeparator",
			"hex-CanHighlightActiveColumn"
		};

		// Token: 0x02000A8E RID: 2702
		private sealed class GuidObjectsProvider : IGuidObjectsProvider
		{
			// Token: 0x060043C1 RID: 17345 RVA: 0x000FC875 File Offset: 0x000FAA75
			public GuidObjectsProvider(WpfHexView wpfHexView, Func<GuidObjectsProviderArgs, IEnumerable<GuidObject>> createGuidObjects)
			{
				this.wpfHexView = wpfHexView;
				this.createGuidObjects = createGuidObjects;
			}

			// Token: 0x060043C2 RID: 17346 RVA: 0x000FC88B File Offset: 0x000FAA8B
			public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
			{
				yield return new GuidObject(MenuConstants.GUIDOBJ_WPF_HEXVIEW_GUID, this.wpfHexView);
				yield return new GuidObject(MenuConstants.GUIDOBJ_HEXEDITORPOSITION_GUID, this.wpfHexView.Caret.Position);
				if (this.createGuidObjects != null)
				{
					foreach (GuidObject guidObject in this.createGuidObjects(args))
					{
						yield return guidObject;
					}
					IEnumerator<GuidObject> enumerator = null;
				}
				yield break;
				yield break;
			}

			// Token: 0x04001DC4 RID: 7620
			private readonly WpfHexView wpfHexView;

			// Token: 0x04001DC5 RID: 7621
			private readonly Func<GuidObjectsProviderArgs, IEnumerable<GuidObject>> createGuidObjects;
		}
	}
}

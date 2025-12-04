using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Text.Editor.Operations;
using dnSpy.Contracts.Themes;
using dnSpy.Text.Formatting;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Text.Projection;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000157 RID: 343
	[Export(typeof(ITextEditorFactoryService))]
	[Export(typeof(IDsTextEditorFactoryService))]
	internal sealed class TextEditorFactoryService : IDsTextEditorFactoryService, ITextEditorFactoryService
	{
		// Token: 0x14000037 RID: 55
		// (add) Token: 0x06000B5F RID: 2911 RVA: 0x00034BD8 File Offset: 0x00032DD8
		// (remove) Token: 0x06000B60 RID: 2912 RVA: 0x00034C10 File Offset: 0x00032E10
		public event EventHandler<TextViewCreatedEventArgs> TextViewCreated;

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00034C45 File Offset: 0x00032E45
		public ITextViewRoleSet AllPredefinedRoles
		{
			get
			{
				return new TextViewRoleSet(TextEditorFactoryService.allPredefinedRolesList);
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x00034C51 File Offset: 0x00032E51
		public ITextViewRoleSet DefaultRoles
		{
			get
			{
				return new TextViewRoleSet(TextEditorFactoryService.defaultRolesList);
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x00034C5D File Offset: 0x00032E5D
		public ITextViewRoleSet NoRoles
		{
			get
			{
				return new TextViewRoleSet(Array.Empty<string>());
			}
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x00034C6C File Offset: 0x00032E6C
		[ImportingConstructor]
		private TextEditorFactoryService(ITextBufferFactoryService textBufferFactoryService, IEditorOptionsFactoryService editorOptionsFactoryService, ICommandService commandService, ISmartIndentationService smartIndentationService, [ImportMany] IEnumerable<Lazy<IWpfTextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>> wpfTextViewCreationListeners, [ImportMany] IEnumerable<Lazy<ITextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>> textViewCreationListeners, IFormattedTextSourceFactoryService formattedTextSourceFactoryService, IViewClassifierAggregatorService viewClassifierAggregatorService, ITextAndAdornmentSequencerFactoryService textAndAdornmentSequencerFactoryService, IClassificationFormatMapService classificationFormatMapService, IEditorFormatMapService editorFormatMapService, IAdornmentLayerDefinitionService adornmentLayerDefinitionService, ILineTransformProviderService lineTransformProviderService, IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider, IMenuService menuService, IEditorOperationsFactoryService editorOperationsFactoryService, ISpaceReservationStackProvider spaceReservationStackProvider, IWpfTextViewConnectionListenerServiceProvider wpfTextViewConnectionListenerServiceProvider, IBufferGraphFactoryService bufferGraphFactoryService, [ImportMany] IEnumerable<Lazy<ITextViewModelProvider, IContentTypeAndTextViewRoleMetadata>> textViewModelProviders, IContentTypeRegistryService contentTypeRegistryService, IThemeService themeService, Lazy<ITextViewUndoManagerProvider> textViewUndoManagerProvider)
		{
			this.textBufferFactoryService = textBufferFactoryService;
			this.editorOptionsFactoryService = editorOptionsFactoryService;
			this.commandService = commandService;
			this.smartIndentationService = smartIndentationService;
			this.wpfTextViewCreationListeners = wpfTextViewCreationListeners.ToArray<Lazy<IWpfTextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>>();
			this.textViewCreationListeners = textViewCreationListeners.ToArray<Lazy<ITextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>>();
			this.formattedTextSourceFactoryService = formattedTextSourceFactoryService;
			this.viewClassifierAggregatorService = viewClassifierAggregatorService;
			this.textAndAdornmentSequencerFactoryService = textAndAdornmentSequencerFactoryService;
			this.classificationFormatMapService = classificationFormatMapService;
			this.editorFormatMapService = editorFormatMapService;
			this.adornmentLayerDefinitionService = adornmentLayerDefinitionService;
			this.lineTransformProviderService = lineTransformProviderService;
			this.wpfTextViewMarginProviderCollectionProvider = wpfTextViewMarginProviderCollectionProvider;
			this.menuService = menuService;
			this.editorOperationsFactoryService = editorOperationsFactoryService;
			this.spaceReservationStackProvider = spaceReservationStackProvider;
			this.wpfTextViewConnectionListenerServiceProvider = wpfTextViewConnectionListenerServiceProvider;
			this.bufferGraphFactoryService = bufferGraphFactoryService;
			this.textViewModelProviders = textViewModelProviders.ToArray<Lazy<ITextViewModelProvider, IContentTypeAndTextViewRoleMetadata>>();
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.themeService = themeService;
			this.textViewUndoManagerProvider = textViewUndoManagerProvider;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x00034D43 File Offset: 0x00032F43
		public IWpfTextView CreateTextView()
		{
			return this.CreateTextView(null);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00034D4C File Offset: 0x00032F4C
		public IDsWpfTextView CreateTextView(TextViewCreatorOptions options)
		{
			return this.CreateTextView(this.textBufferFactoryService.CreateTextBuffer(), this.DefaultRoles, options);
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00034D66 File Offset: 0x00032F66
		public IWpfTextView CreateTextView(ITextBuffer textBuffer)
		{
			return this.CreateTextView(textBuffer, null);
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x00034D70 File Offset: 0x00032F70
		public IDsWpfTextView CreateTextView(ITextBuffer textBuffer, TextViewCreatorOptions options)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			return this.CreateTextView(new TextDataModel(textBuffer), this.DefaultRoles, this.editorOptionsFactoryService.GlobalOptions, options);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x00034D9E File Offset: 0x00032F9E
		public IWpfTextView CreateTextView(ITextBuffer textBuffer, ITextViewRoleSet roles)
		{
			return this.CreateTextView(textBuffer, roles, null);
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00034DA9 File Offset: 0x00032FA9
		public IDsWpfTextView CreateTextView(ITextBuffer textBuffer, ITextViewRoleSet roles, TextViewCreatorOptions options)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			if (roles == null)
			{
				throw new ArgumentNullException("roles");
			}
			return this.CreateTextView(new TextDataModel(textBuffer), roles, this.editorOptionsFactoryService.GlobalOptions, options);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00034DE0 File Offset: 0x00032FE0
		public IWpfTextView CreateTextView(ITextBuffer textBuffer, ITextViewRoleSet roles, IEditorOptions parentOptions)
		{
			return this.CreateTextView(textBuffer, roles, parentOptions, null);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00034DEC File Offset: 0x00032FEC
		public IDsWpfTextView CreateTextView(ITextBuffer textBuffer, ITextViewRoleSet roles, IEditorOptions parentOptions, TextViewCreatorOptions options)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			if (roles == null)
			{
				throw new ArgumentNullException("roles");
			}
			if (parentOptions == null)
			{
				throw new ArgumentNullException("parentOptions");
			}
			return this.CreateTextView(new TextDataModel(textBuffer), roles, parentOptions, options);
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00034E28 File Offset: 0x00033028
		public IWpfTextView CreateTextView(ITextDataModel dataModel, ITextViewRoleSet roles, IEditorOptions parentOptions)
		{
			return this.CreateTextView(dataModel, roles, parentOptions, null);
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00034E34 File Offset: 0x00033034
		public IDsWpfTextView CreateTextView(ITextDataModel dataModel, ITextViewRoleSet roles, IEditorOptions parentOptions, TextViewCreatorOptions options)
		{
			if (dataModel == null)
			{
				throw new ArgumentNullException("dataModel");
			}
			if (roles == null)
			{
				throw new ArgumentNullException("roles");
			}
			if (parentOptions == null)
			{
				throw new ArgumentNullException("parentOptions");
			}
			return this.CreateTextView(this.CreateTextViewModel(dataModel, roles), roles, parentOptions, options);
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00034E74 File Offset: 0x00033074
		private ITextViewModel CreateTextViewModel(ITextDataModel dataModel, ITextViewRoleSet roles)
		{
			if (this.providerSelector == null)
			{
				this.providerSelector = new ProviderSelector<ITextViewModelProvider, IContentTypeAndTextViewRoleMetadata>(this.contentTypeRegistryService, this.textViewModelProviders);
			}
			IContentType contentType = dataModel.ContentType;
			foreach (Lazy<ITextViewModelProvider, IContentTypeAndTextViewRoleMetadata> lazy in this.providerSelector.GetProviders(contentType))
			{
				ITextViewModel model = lazy.Value.CreateTextViewModel(dataModel, roles);
				if (model != null)
				{
					return model;
				}
			}
			return new TextViewModel(dataModel);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x00034F04 File Offset: 0x00033104
		public IWpfTextView CreateTextView(ITextViewModel viewModel, ITextViewRoleSet roles, IEditorOptions parentOptions)
		{
			return this.CreateTextView(viewModel, roles, parentOptions, null);
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00034F10 File Offset: 0x00033110
		public IDsWpfTextView CreateTextView(ITextViewModel viewModel, ITextViewRoleSet roles, IEditorOptions parentOptions, TextViewCreatorOptions options)
		{
			if (viewModel == null)
			{
				throw new ArgumentNullException("viewModel");
			}
			if (roles == null)
			{
				throw new ArgumentNullException("roles");
			}
			if (parentOptions == null)
			{
				throw new ArgumentNullException("parentOptions");
			}
			return this.CreateTextViewImpl(viewModel, roles, parentOptions, options);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00034F48 File Offset: 0x00033148
		private IDsWpfTextView CreateTextViewImpl(ITextViewModel textViewModel, ITextViewRoleSet roles, IEditorOptions parentOptions, TextViewCreatorOptions options)
		{
			WpfTextView wpfTextView = new WpfTextView(textViewModel, roles, parentOptions, this.editorOptionsFactoryService, this.commandService, this.smartIndentationService, this.formattedTextSourceFactoryService, this.viewClassifierAggregatorService, this.textAndAdornmentSequencerFactoryService, this.classificationFormatMapService, this.editorFormatMapService, this.adornmentLayerDefinitionService, this.lineTransformProviderService, this.spaceReservationStackProvider, this.wpfTextViewConnectionListenerServiceProvider, this.bufferGraphFactoryService, this.wpfTextViewCreationListeners, this.textViewCreationListeners);
			Guid? guid = (options != null) ? options.MenuGuid : null;
			if (guid != null)
			{
				TextEditorFactoryService.GuidObjectsProvider guidObjectsProvider = new TextEditorFactoryService.GuidObjectsProvider(wpfTextView, options.CreateGuidObjects);
				this.menuService.InitializeContextMenu(wpfTextView.VisualElement, options.MenuGuid.Value, guidObjectsProvider, new ContextMenuInitializer(wpfTextView), null);
			}
			if (options == null || options.EnableUndoHistory)
			{
				this.textViewUndoManagerProvider.Value.GetTextViewUndoManager(wpfTextView);
			}
			EventHandler<TextViewCreatedEventArgs> textViewCreated = this.TextViewCreated;
			if (textViewCreated != null)
			{
				textViewCreated(this, new TextViewCreatedEventArgs(wpfTextView));
			}
			return wpfTextView;
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x00035054 File Offset: 0x00033254
		public IWpfTextViewHost CreateTextViewHost(IWpfTextView wpfTextView, bool setFocus)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			IDsWpfTextView dsWpfTextView = wpfTextView as IDsWpfTextView;
			if (dsWpfTextView == null)
			{
				throw new ArgumentException("Only IDsWpfTextViews are allowed.");
			}
			return this.CreateTextViewHost(dsWpfTextView, setFocus);
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0003508C File Offset: 0x0003328C
		public IDsWpfTextViewHost CreateTextViewHost(IDsWpfTextView wpfTextView, bool setFocus)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			return new WpfTextViewHost(this.wpfTextViewMarginProviderCollectionProvider, wpfTextView, this.editorOperationsFactoryService, this.themeService, setFocus);
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x000350B5 File Offset: 0x000332B5
		public ITextViewRoleSet CreateTextViewRoleSet(IEnumerable<string> roles)
		{
			return new TextViewRoleSet(roles);
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x000350BD File Offset: 0x000332BD
		public ITextViewRoleSet CreateTextViewRoleSet(params string[] roles)
		{
			return new TextViewRoleSet(roles);
		}

		// Token: 0x040003DE RID: 990
		private readonly ITextBufferFactoryService textBufferFactoryService;

		// Token: 0x040003DF RID: 991
		private readonly IEditorOptionsFactoryService editorOptionsFactoryService;

		// Token: 0x040003E0 RID: 992
		private readonly ICommandService commandService;

		// Token: 0x040003E1 RID: 993
		private readonly ISmartIndentationService smartIndentationService;

		// Token: 0x040003E2 RID: 994
		private readonly Lazy<IWpfTextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>[] wpfTextViewCreationListeners;

		// Token: 0x040003E3 RID: 995
		private readonly Lazy<ITextViewCreationListener, IDeferrableContentTypeAndTextViewRoleMetadata>[] textViewCreationListeners;

		// Token: 0x040003E4 RID: 996
		private readonly IFormattedTextSourceFactoryService formattedTextSourceFactoryService;

		// Token: 0x040003E5 RID: 997
		private readonly IViewClassifierAggregatorService viewClassifierAggregatorService;

		// Token: 0x040003E6 RID: 998
		private readonly ITextAndAdornmentSequencerFactoryService textAndAdornmentSequencerFactoryService;

		// Token: 0x040003E7 RID: 999
		private readonly IClassificationFormatMapService classificationFormatMapService;

		// Token: 0x040003E8 RID: 1000
		private readonly IEditorFormatMapService editorFormatMapService;

		// Token: 0x040003E9 RID: 1001
		private readonly IAdornmentLayerDefinitionService adornmentLayerDefinitionService;

		// Token: 0x040003EA RID: 1002
		private readonly ILineTransformProviderService lineTransformProviderService;

		// Token: 0x040003EB RID: 1003
		private readonly IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider;

		// Token: 0x040003EC RID: 1004
		private readonly IMenuService menuService;

		// Token: 0x040003ED RID: 1005
		private readonly IEditorOperationsFactoryService editorOperationsFactoryService;

		// Token: 0x040003EE RID: 1006
		private readonly ISpaceReservationStackProvider spaceReservationStackProvider;

		// Token: 0x040003EF RID: 1007
		private readonly IWpfTextViewConnectionListenerServiceProvider wpfTextViewConnectionListenerServiceProvider;

		// Token: 0x040003F0 RID: 1008
		private readonly IBufferGraphFactoryService bufferGraphFactoryService;

		// Token: 0x040003F1 RID: 1009
		private readonly Lazy<ITextViewModelProvider, IContentTypeAndTextViewRoleMetadata>[] textViewModelProviders;

		// Token: 0x040003F2 RID: 1010
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x040003F3 RID: 1011
		private readonly IThemeService themeService;

		// Token: 0x040003F4 RID: 1012
		private readonly Lazy<ITextViewUndoManagerProvider> textViewUndoManagerProvider;

		// Token: 0x040003F5 RID: 1013
		private ProviderSelector<ITextViewModelProvider, IContentTypeAndTextViewRoleMetadata> providerSelector;

		// Token: 0x040003F6 RID: 1014
		private static readonly string[] allPredefinedRolesList = new string[]
		{
			"ANALYZABLE",
			"DEBUGGABLE",
			"DOCUMENT",
			"EDITABLE",
			"INTERACTIVE",
			"PRIMARYDOCUMENT",
			"STRUCTURED",
			"ZOOMABLE"
		};

		// Token: 0x040003F7 RID: 1015
		private static readonly string[] defaultRolesList = new string[]
		{
			"ANALYZABLE",
			"DOCUMENT",
			"EDITABLE",
			"INTERACTIVE",
			"STRUCTURED",
			"ZOOMABLE"
		};

		// Token: 0x0200080E RID: 2062
		private sealed class GuidObjectsProvider : IGuidObjectsProvider
		{
			// Token: 0x06003CBA RID: 15546 RVA: 0x000EA004 File Offset: 0x000E8204
			public GuidObjectsProvider(IWpfTextView wpfTextView, Func<GuidObjectsProviderArgs, IEnumerable<GuidObject>> createGuidObjects)
			{
				this.wpfTextView = wpfTextView;
				this.createGuidObjects = createGuidObjects;
			}

			// Token: 0x06003CBB RID: 15547 RVA: 0x000EA01A File Offset: 0x000E821A
			public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
			{
				yield return new GuidObject(MenuConstants.GUIDOBJ_WPF_TEXTVIEW_GUID, this.wpfTextView);
				TextEditorPosition loc = this.wpfTextView.GetTextEditorPosition(args.OpenedFromKeyboard);
				if (loc != null)
				{
					yield return new GuidObject(MenuConstants.GUIDOBJ_TEXTEDITORPOSITION_GUID, loc);
				}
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

			// Token: 0x0400192D RID: 6445
			private readonly IWpfTextView wpfTextView;

			// Token: 0x0400192E RID: 6446
			private readonly Func<GuidObjectsProviderArgs, IEnumerable<GuidObject>> createGuidObjects;
		}
	}
}

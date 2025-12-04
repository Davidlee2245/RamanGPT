using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.Settings.Groups;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Groups
{
	// Token: 0x020000A3 RID: 163
	[Export(typeof(ITextViewOptionsGroupService))]
	[Export(typeof(ITextViewOptionsGroupServiceImpl))]
	internal sealed class TextViewOptionsGroupService : ITextViewOptionsGroupServiceImpl, ITextViewOptionsGroupService
	{
		// Token: 0x06000623 RID: 1571 RVA: 0x0001B8DC File Offset: 0x00019ADC
		[ImportingConstructor]
		private TextViewOptionsGroupService(ISettingsService settingsService, IContentTypeRegistryService contentTypeRegistryService, [ImportMany] IEnumerable<Lazy<ITextViewOptionsGroupNameProvider, ITextViewOptionsGroupNameProviderMetadata>> textViewOptionsGroupNameProviders, [ImportMany] IEnumerable<Lazy<IContentTypeOptionDefinitionProvider, IContentTypeOptionDefinitionProviderMetadata>> contentTypeOptionDefinitionProviders)
		{
			this.nameToGroup = new Dictionary<string, TextViewOptionsGroup>(StringComparer.Ordinal);
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.textViewOptionsGroupNameProviders = (from a in textViewOptionsGroupNameProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<ITextViewOptionsGroupNameProvider, ITextViewOptionsGroupNameProviderMetadata>>();
			this.contentTypeOptionDefinitionProviders = (from a in contentTypeOptionDefinitionProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IContentTypeOptionDefinitionProvider, IContentTypeOptionDefinitionProviderMetadata>>();
			this.optionsStorage = new OptionsStorage(settingsService);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001B973 File Offset: 0x00019B73
		ITextViewOptionsGroup ITextViewOptionsGroupService.GetGroup(string name)
		{
			return this.GetGroup(name);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0001B97C File Offset: 0x00019B7C
		private TextViewOptionsGroup GetGroup(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			TextViewOptionsGroup group;
			if (!this.nameToGroup.TryGetValue(name, out group))
			{
				ContentTypeOptionDefinition[] defaultOptions = this.GetDefaultOptions(name);
				this.nameToGroup.Add(name, group = new TextViewOptionsGroup(name, this.contentTypeRegistryService, defaultOptions, this.optionsStorage));
			}
			return group;
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001B9D4 File Offset: 0x00019BD4
		private ContentTypeOptionDefinition[] GetDefaultOptions(string groupName)
		{
			List<ContentTypeOptionDefinition> options = new List<ContentTypeOptionDefinition>();
			foreach (Lazy<IContentTypeOptionDefinitionProvider, IContentTypeOptionDefinitionProviderMetadata> lz in this.contentTypeOptionDefinitionProviders)
			{
				if (!(lz.Metadata.Group != groupName))
				{
					options.AddRange(lz.Value.GetOptions());
				}
			}
			return (from a in options
			where a.ContentType != null && a.Name != null && a.Type != null
			select a).ToArray<ContentTypeOptionDefinition>();
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001BA50 File Offset: 0x00019C50
		void ITextViewOptionsGroupServiceImpl.TextViewCreated(ITextView textView)
		{
			IWpfTextView wpfTextView = textView as IWpfTextView;
			if (wpfTextView == null)
			{
				return;
			}
			if (wpfTextView.IsClosed)
			{
				return;
			}
			Lazy<ITextViewOptionsGroupNameProvider, ITextViewOptionsGroupNameProviderMetadata>[] array = this.textViewOptionsGroupNameProviders;
			for (int i = 0; i < array.Length; i++)
			{
				string name = array[i].Value.TryGetGroupName(wpfTextView);
				if (name != null)
				{
					this.GetGroup(name).TextViewCreated(wpfTextView);
					return;
				}
			}
		}

		// Token: 0x040001D3 RID: 467
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x040001D4 RID: 468
		private readonly Lazy<ITextViewOptionsGroupNameProvider, ITextViewOptionsGroupNameProviderMetadata>[] textViewOptionsGroupNameProviders;

		// Token: 0x040001D5 RID: 469
		private readonly Lazy<IContentTypeOptionDefinitionProvider, IContentTypeOptionDefinitionProviderMetadata>[] contentTypeOptionDefinitionProviders;

		// Token: 0x040001D6 RID: 470
		private readonly Dictionary<string, TextViewOptionsGroup> nameToGroup;

		// Token: 0x040001D7 RID: 471
		private readonly OptionsStorage optionsStorage;
	}
}

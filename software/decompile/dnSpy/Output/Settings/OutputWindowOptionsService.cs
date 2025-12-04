using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.Groups;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Output.Settings
{
	// Token: 0x0200025E RID: 606
	[Export(typeof(IOutputWindowOptionsService))]
	internal sealed class OutputWindowOptionsService : IOutputWindowOptionsService
	{
		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001644 RID: 5700 RVA: 0x00058DD4 File Offset: 0x00056FD4
		public IOutputWindowOptions Default { get; }

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06001645 RID: 5701 RVA: 0x00058DDC File Offset: 0x00056FDC
		// (remove) Token: 0x06001646 RID: 5702 RVA: 0x00058E14 File Offset: 0x00057014
		public event EventHandler<OptionChangedEventArgs> OptionChanged;

		// Token: 0x06001647 RID: 5703 RVA: 0x00058E4C File Offset: 0x0005704C
		[ImportingConstructor]
		private OutputWindowOptionsService(ITextViewOptionsGroupService textViewOptionsGroupService, IContentTypeRegistryService contentTypeRegistryService)
		{
			ITextViewOptionsGroup group = textViewOptionsGroupService.GetGroup("OutputWindow");
			group.TextViewOptionChanged += this.TextViewOptionsGroup_TextViewOptionChanged;
			this.Default = new OutputWindowOptions(group, contentTypeRegistryService.GetContentType("any"));
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x00058E94 File Offset: 0x00057094
		private void TextViewOptionsGroup_TextViewOptionChanged(object sender, TextViewOptionChangedEventArgs e)
		{
			EventHandler<OptionChangedEventArgs> optionChanged = this.OptionChanged;
			if (optionChanged == null)
			{
				return;
			}
			optionChanged(this, new OptionChangedEventArgs(e.ContentType, e.OptionId));
		}
	}
}

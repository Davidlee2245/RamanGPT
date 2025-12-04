using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000EB RID: 235
	[Export(typeof(IEditorOptionsFactoryService))]
	internal sealed class EditorOptionsFactoryService : IEditorOptionsFactoryService
	{
		// Token: 0x1700024B RID: 587
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0002443F File Offset: 0x0002263F
		IEditorOptions IEditorOptionsFactoryService.GlobalOptions
		{
			get
			{
				return this.GlobalOptions;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x00024447 File Offset: 0x00022647
		internal EditorOptions GlobalOptions { get; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x0002444F File Offset: 0x0002264F
		internal IEnumerable<EditorOptionDefinition> EditorOptionDefinitions
		{
			get
			{
				return this.editorOptionDefinitions.Values;
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0002445C File Offset: 0x0002265C
		[ImportingConstructor]
		private EditorOptionsFactoryService([ImportMany] IEnumerable<EditorOptionDefinition> editorOptionDefinitions)
		{
			this.editorOptionDefinitions = new Dictionary<string, EditorOptionDefinition>();
			foreach (EditorOptionDefinition o in editorOptionDefinitions)
			{
				this.editorOptionDefinitions[o.Name] = o;
			}
			this.GlobalOptions = new EditorOptions(this, null, null);
			this.GlobalOptions.SetOptionValue<WordWrapStyles>(DefaultTextViewOptions.WordWrapStyleId, WordWrapStyles.WordWrap | WordWrapStyles.VisibleGlyphs | WordWrapStyles.AutoIndent);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x000244E0 File Offset: 0x000226E0
		public IEditorOptions CreateOptions()
		{
			return new EditorOptions(this, this.GlobalOptions, null);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x000244F0 File Offset: 0x000226F0
		public IEditorOptions GetOptions(IPropertyOwner scope)
		{
			if (scope == null)
			{
				throw new ArgumentNullException("scope");
			}
			return scope.Properties.GetOrCreateSingletonProperty<EditorOptions>(typeof(IEditorOptions), () => new EditorOptions(this, this.GlobalOptions, scope));
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0002454A File Offset: 0x0002274A
		internal EditorOptionDefinition GetOption(string optionId)
		{
			return this.editorOptionDefinitions[optionId];
		}

		// Token: 0x04000297 RID: 663
		private readonly Dictionary<string, EditorOptionDefinition> editorOptionDefinitions;
	}
}

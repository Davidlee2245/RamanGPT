using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200042F RID: 1071
	[Export(typeof(HexEditorOptionsFactoryService))]
	internal sealed class HexEditorOptionsFactoryServiceImpl : HexEditorOptionsFactoryService
	{
		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x060023FF RID: 9215 RVA: 0x00095C13 File Offset: 0x00093E13
		public override IEditorOptions GlobalOptions
		{
			get
			{
				return this.HexGlobalOptions;
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06002400 RID: 9216 RVA: 0x00095C1B File Offset: 0x00093E1B
		internal HexEditorOptions HexGlobalOptions { get; }

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06002401 RID: 9217 RVA: 0x00095C23 File Offset: 0x00093E23
		internal IEnumerable<EditorOptionDefinition> EditorOptionDefinitions
		{
			get
			{
				return this.editorOptionDefinitions.Values;
			}
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x00095C30 File Offset: 0x00093E30
		[ImportingConstructor]
		private HexEditorOptionsFactoryServiceImpl([ImportMany] IEnumerable<HexEditorOptionDefinition> editorOptionDefinitions)
		{
			this.editorOptionDefinitions = new Dictionary<string, HexEditorOptionDefinition>();
			foreach (HexEditorOptionDefinition o in editorOptionDefinitions)
			{
				this.editorOptionDefinitions[o.Name] = o;
			}
			this.HexGlobalOptions = new HexEditorOptions(this, null, null);
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x00095CA4 File Offset: 0x00093EA4
		public override IEditorOptions CreateOptions()
		{
			return new HexEditorOptions(this, this.HexGlobalOptions, null);
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x00095CB4 File Offset: 0x00093EB4
		public override IEditorOptions GetOptions(IPropertyOwner scope)
		{
			if (scope == null)
			{
				throw new ArgumentNullException("scope");
			}
			return scope.Properties.GetOrCreateSingletonProperty<HexEditorOptions>(typeof(IEditorOptions), () => new HexEditorOptions(this, this.HexGlobalOptions, scope));
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x00095D0E File Offset: 0x00093F0E
		internal EditorOptionDefinition GetOption(string optionId)
		{
			return this.editorOptionDefinitions[optionId];
		}

		// Token: 0x04000DFB RID: 3579
		private readonly Dictionary<string, HexEditorOptionDefinition> editorOptionDefinitions;
	}
}

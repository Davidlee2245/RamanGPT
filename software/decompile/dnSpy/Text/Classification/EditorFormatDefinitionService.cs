using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001B9 RID: 441
	[Export(typeof(IEditorFormatDefinitionService))]
	internal sealed class EditorFormatDefinitionService : IEditorFormatDefinitionService
	{
		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x00041FE9 File Offset: 0x000401E9
		public Lazy<EditorFormatDefinition, IEditorFormatMetadata>[] EditorFormatDefinitions { get; }

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x00041FF1 File Offset: 0x000401F1
		public Lazy<EditorFormatDefinition, IClassificationFormatMetadata>[] ClassificationFormatDefinitions { get; }

		// Token: 0x06000EB0 RID: 3760 RVA: 0x00041FFC File Offset: 0x000401FC
		[ImportingConstructor]
		private EditorFormatDefinitionService([ImportMany] IEnumerable<Lazy<EditorFormatDefinition, IEditorFormatMetadata>> editorFormatDefinitions, [ImportMany] IEnumerable<Lazy<EditorFormatDefinition, IClassificationFormatMetadata>> classificationFormatDefinitions)
		{
			this.EditorFormatDefinitions = (from a in editorFormatDefinitions
			where EditorFormatDefinitionService.Filter(a.Metadata.Name)
			select a).ToArray<Lazy<EditorFormatDefinition, IEditorFormatMetadata>>();
			this.ClassificationFormatDefinitions = (from a in Orderer.Order<EditorFormatDefinition, IClassificationFormatMetadata>(classificationFormatDefinitions)
			where EditorFormatDefinitionService.Filter(a.Metadata.Name)
			select a).ToArray<Lazy<EditorFormatDefinition, IClassificationFormatMetadata>>();
			this.toLazy = new Dictionary<string, Lazy<EditorFormatDefinition, IEditorFormatMetadata>>(StringComparer.OrdinalIgnoreCase);
			foreach (Lazy<EditorFormatDefinition, IEditorFormatMetadata> e in this.EditorFormatDefinitions)
			{
				string name = e.Metadata.Name;
				Lazy<EditorFormatDefinition, IEditorFormatMetadata> lz;
				if (this.toLazy.TryGetValue(name, out lz))
				{
					if (e.Metadata.Priority > lz.Metadata.Priority)
					{
						this.toLazy[name] = e;
					}
				}
				else
				{
					this.toLazy.Add(name, e);
				}
			}
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x000420EE File Offset: 0x000402EE
		private static bool Filter(string s)
		{
			return s != "Low Priority" && s != "Default Priority" && s != "High Priority";
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00042118 File Offset: 0x00040318
		public EditorFormatDefinition GetDefinition(string key)
		{
			Lazy<EditorFormatDefinition, IEditorFormatMetadata> lazy;
			if (!this.toLazy.TryGetValue(key, out lazy))
			{
				return null;
			}
			return lazy.Value;
		}

		// Token: 0x0400052F RID: 1327
		private readonly Dictionary<string, Lazy<EditorFormatDefinition, IEditorFormatMetadata>> toLazy;
	}
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001A9 RID: 425
	internal sealed class CategoryEditorFormatMap : IEditorFormatMap
	{
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x000408D1 File Offset: 0x0003EAD1
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x000408D9 File Offset: 0x0003EAD9
		public bool IsInBatchUpdate { get; private set; }

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06000E65 RID: 3685 RVA: 0x000408E4 File Offset: 0x0003EAE4
		// (remove) Token: 0x06000E66 RID: 3686 RVA: 0x0004091C File Offset: 0x0003EB1C
		public event EventHandler<FormatItemsEventArgs> FormatMappingChanged;

		// Token: 0x06000E67 RID: 3687 RVA: 0x00040954 File Offset: 0x0003EB54
		public CategoryEditorFormatMap(Dispatcher dispatcher, IEditorFormatDefinitionService editorFormatDefinitionService)
		{
			if (dispatcher == null)
			{
				throw new ArgumentNullException("dispatcher");
			}
			this.dispatcher = dispatcher;
			if (editorFormatDefinitionService == null)
			{
				throw new ArgumentNullException("editorFormatDefinitionService");
			}
			this.editorFormatDefinitionService = editorFormatDefinitionService;
			this.batchChanges = new HashSet<string>(StringComparer.Ordinal);
			this.resourceDicts = new Dictionary<string, ResourceDictionary>(StringComparer.Ordinal);
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x000409B3 File Offset: 0x0003EBB3
		public void BeginBatchUpdate()
		{
			this.dispatcher.VerifyAccess();
			if (this.IsInBatchUpdate)
			{
				throw new InvalidOperationException();
			}
			this.IsInBatchUpdate = true;
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x000409D8 File Offset: 0x0003EBD8
		public void EndBatchUpdate()
		{
			this.dispatcher.VerifyAccess();
			if (!this.IsInBatchUpdate)
			{
				throw new InvalidOperationException();
			}
			this.IsInBatchUpdate = false;
			if (!this.startedEndBatchUpdateCore && this.batchChanges.Count > 0)
			{
				this.startedEndBatchUpdateCore = true;
				this.dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(this.EndBatchUpdateCore));
			}
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x00040A3C File Offset: 0x0003EC3C
		private void EndBatchUpdateCore()
		{
			this.startedEndBatchUpdateCore = false;
			if (this.batchChanges.Count == 0)
			{
				return;
			}
			string[] array = this.batchChanges.ToArray<string>();
			this.batchChanges.Clear();
			EventHandler<FormatItemsEventArgs> formatMappingChanged = this.FormatMappingChanged;
			if (formatMappingChanged == null)
			{
				return;
			}
			formatMappingChanged(this, new FormatItemsEventArgs(new ReadOnlyCollection<string>(array)));
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x00040A94 File Offset: 0x0003EC94
		public ResourceDictionary GetProperties(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			ResourceDictionary resDict;
			if (this.resourceDicts.TryGetValue(key, out resDict))
			{
				return resDict;
			}
			EditorFormatDefinition definition = this.editorFormatDefinitionService.GetDefinition(key);
			resDict = (((definition != null) ? definition.CreateResourceDictionary() : null) ?? new ResourceDictionary());
			this.resourceDicts.Add(key, resDict);
			return resDict;
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00040AF1 File Offset: 0x0003ECF1
		public void AddProperties(string key, ResourceDictionary properties)
		{
			this.SetProperties(key, properties);
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00040AFC File Offset: 0x0003ECFC
		public void SetProperties(string key, ResourceDictionary properties)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.resourceDicts[key] = properties;
			if (this.IsInBatchUpdate)
			{
				this.batchChanges.Add(key);
				return;
			}
			EventHandler<FormatItemsEventArgs> formatMappingChanged = this.FormatMappingChanged;
			if (formatMappingChanged == null)
			{
				return;
			}
			formatMappingChanged(this, new FormatItemsEventArgs(new ReadOnlyCollection<string>(new string[]
			{
				key
			})));
		}

		// Token: 0x04000507 RID: 1287
		private readonly Dispatcher dispatcher;

		// Token: 0x04000508 RID: 1288
		private readonly IEditorFormatDefinitionService editorFormatDefinitionService;

		// Token: 0x04000509 RID: 1289
		private readonly HashSet<string> batchChanges;

		// Token: 0x0400050A RID: 1290
		private readonly Dictionary<string, ResourceDictionary> resourceDicts;

		// Token: 0x0400050B RID: 1291
		private bool startedEndBatchUpdateCore;
	}
}

using System;
using System.Collections.Generic;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000612 RID: 1554
	internal sealed class DocumentViewerContentFactory : IDocumentViewerContentFactory
	{
		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06002FA8 RID: 12200 RVA: 0x000C0382 File Offset: 0x000BE582
		public IDocumentViewerOutput Output
		{
			get
			{
				if (this.documentViewerOutput == null)
				{
					throw new InvalidOperationException();
				}
				return this.documentViewerOutput;
			}
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x000C0398 File Offset: 0x000BE598
		public DocumentViewerContentFactory(Lazy<IDocumentViewerPostProcessor, IDocumentViewerPostProcessorMetadata>[] documentViewerPostProcessors, Lazy<IDocumentViewerCustomDataProvider, IDocumentViewerCustomDataProviderMetadata>[] documentViewerCustomDataProviders)
		{
			if (documentViewerPostProcessors == null)
			{
				throw new ArgumentNullException("documentViewerPostProcessors");
			}
			this.documentViewerPostProcessors = documentViewerPostProcessors;
			if (documentViewerCustomDataProviders == null)
			{
				throw new ArgumentNullException("documentViewerCustomDataProviders");
			}
			this.documentViewerCustomDataProviders = documentViewerCustomDataProviders;
			this.documentViewerOutput = DocumentViewerOutput.Create();
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x000C03D8 File Offset: 0x000BE5D8
		public DocumentViewerContent CreateContent(IDocumentViewer documentViewer, IContentType contentType)
		{
			if (this.documentViewerOutput == null)
			{
				throw new InvalidOperationException();
			}
			if (documentViewer == null)
			{
				throw new ArgumentNullException("documentViewer");
			}
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			this.documentViewerOutput.SetStatePostProcessing();
			using (DocumentViewerContentFactory.DocumentViewerPostProcessorContext context = new DocumentViewerContentFactory.DocumentViewerPostProcessorContext(this.documentViewerOutput, documentViewer, this.documentViewerOutput.GetCachedText(), contentType))
			{
				Lazy<IDocumentViewerPostProcessor, IDocumentViewerPostProcessorMetadata>[] array = this.documentViewerPostProcessors;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Value.PostProcess(context);
				}
			}
			this.documentViewerOutput.SetStateCustomDataProviders();
			DocumentViewerContent result;
			using (DocumentViewerContentFactory.DocumentViewerCustomDataContext context2 = new DocumentViewerContentFactory.DocumentViewerCustomDataContext(documentViewer, this.documentViewerOutput.GetCachedText(), contentType, this.documentViewerOutput.GetCustomDataDictionary()))
			{
				Lazy<IDocumentViewerCustomDataProvider, IDocumentViewerCustomDataProviderMetadata>[] array2 = this.documentViewerCustomDataProviders;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].Value.OnCustomData(context2);
				}
				DocumentViewerOutput documentViewerOutput = this.documentViewerOutput;
				this.documentViewerOutput = null;
				result = documentViewerOutput.CreateContent(context2.GetResultDictionary());
			}
			return result;
		}

		// Token: 0x04001234 RID: 4660
		private readonly Lazy<IDocumentViewerPostProcessor, IDocumentViewerPostProcessorMetadata>[] documentViewerPostProcessors;

		// Token: 0x04001235 RID: 4661
		private readonly Lazy<IDocumentViewerCustomDataProvider, IDocumentViewerCustomDataProviderMetadata>[] documentViewerCustomDataProviders;

		// Token: 0x04001236 RID: 4662
		private DocumentViewerOutput documentViewerOutput;

		// Token: 0x02000BAC RID: 2988
		private sealed class DocumentViewerCustomDataContext : IDocumentViewerCustomDataContext, IDisposable
		{
			// Token: 0x170012A4 RID: 4772
			// (get) Token: 0x06004949 RID: 18761 RVA: 0x0010C7A5 File Offset: 0x0010A9A5
			public string Text
			{
				get
				{
					return this.text;
				}
			}

			// Token: 0x170012A5 RID: 4773
			// (get) Token: 0x0600494A RID: 18762 RVA: 0x0010C7AD File Offset: 0x0010A9AD
			public IDocumentViewer DocumentViewer
			{
				get
				{
					return this.documentViewer;
				}
			}

			// Token: 0x170012A6 RID: 4774
			// (get) Token: 0x0600494B RID: 18763 RVA: 0x0010C7B5 File Offset: 0x0010A9B5
			public IContentType ContentType { get; }

			// Token: 0x0600494C RID: 18764 RVA: 0x0010C7BD File Offset: 0x0010A9BD
			public DocumentViewerCustomDataContext(IDocumentViewer documentViewer, string text, IContentType contentType, Dictionary<string, object> customDataDict)
			{
				this.documentViewer = documentViewer;
				this.text = text;
				this.ContentType = contentType;
				this.customDataDict = customDataDict;
				this.resultDict = new Dictionary<string, object>(StringComparer.Ordinal);
			}

			// Token: 0x0600494D RID: 18765 RVA: 0x0010C7F2 File Offset: 0x0010A9F2
			internal Dictionary<string, object> GetResultDictionary()
			{
				return this.resultDict;
			}

			// Token: 0x0600494E RID: 18766 RVA: 0x0010C7FC File Offset: 0x0010A9FC
			public void AddCustomData(string id, object data)
			{
				if (this.customDataDict == null)
				{
					throw new ObjectDisposedException("IDocumentViewerCustomDataContext");
				}
				if (id == null)
				{
					throw new ArgumentNullException("id");
				}
				if (this.resultDict.ContainsKey(id))
				{
					throw new InvalidOperationException("AddCustomData() can only be called once with the same id");
				}
				this.resultDict.Add(id, data);
			}

			// Token: 0x0600494F RID: 18767 RVA: 0x0010C850 File Offset: 0x0010AA50
			public TData[] GetData<TData>(string id)
			{
				if (this.customDataDict == null)
				{
					throw new ObjectDisposedException("IDocumentViewerCustomDataContext");
				}
				if (id == null)
				{
					throw new ArgumentNullException("id");
				}
				object listObj;
				if (!this.customDataDict.TryGetValue(id, out listObj))
				{
					return Array.Empty<TData>();
				}
				return ((List<TData>)listObj).ToArray();
			}

			// Token: 0x06004950 RID: 18768 RVA: 0x0010C89F File Offset: 0x0010AA9F
			public void Dispose()
			{
				this.text = null;
				this.documentViewer = null;
				this.customDataDict = null;
				this.resultDict = null;
			}

			// Token: 0x040021DC RID: 8668
			private string text;

			// Token: 0x040021DD RID: 8669
			private IDocumentViewer documentViewer;

			// Token: 0x040021DE RID: 8670
			private Dictionary<string, object> customDataDict;

			// Token: 0x040021DF RID: 8671
			private Dictionary<string, object> resultDict;
		}

		// Token: 0x02000BAD RID: 2989
		private sealed class DocumentViewerPostProcessorContext : IDocumentViewerPostProcessorContext, IDisposable
		{
			// Token: 0x170012A7 RID: 4775
			// (get) Token: 0x06004951 RID: 18769 RVA: 0x0010C8BD File Offset: 0x0010AABD
			public string Text
			{
				get
				{
					return this.text;
				}
			}

			// Token: 0x170012A8 RID: 4776
			// (get) Token: 0x06004952 RID: 18770 RVA: 0x0010C8C5 File Offset: 0x0010AAC5
			public IDocumentViewerOutput DocumentViewerOutput
			{
				get
				{
					return this.documentViewerOutput;
				}
			}

			// Token: 0x170012A9 RID: 4777
			// (get) Token: 0x06004953 RID: 18771 RVA: 0x0010C8CD File Offset: 0x0010AACD
			public IDocumentViewer DocumentViewer
			{
				get
				{
					return this.documentViewer;
				}
			}

			// Token: 0x170012AA RID: 4778
			// (get) Token: 0x06004954 RID: 18772 RVA: 0x0010C8D5 File Offset: 0x0010AAD5
			public IContentType ContentType { get; }

			// Token: 0x06004955 RID: 18773 RVA: 0x0010C8DD File Offset: 0x0010AADD
			public DocumentViewerPostProcessorContext(IDocumentViewerOutput documentViewerOutput, IDocumentViewer documentViewer, string text, IContentType contentType)
			{
				this.documentViewerOutput = documentViewerOutput;
				this.documentViewer = documentViewer;
				this.text = text;
				this.ContentType = contentType;
			}

			// Token: 0x06004956 RID: 18774 RVA: 0x0010C902 File Offset: 0x0010AB02
			public void Dispose()
			{
				this.text = null;
				this.documentViewer = null;
				this.documentViewerOutput = null;
			}

			// Token: 0x040021E1 RID: 8673
			private string text;

			// Token: 0x040021E2 RID: 8674
			private IDocumentViewerOutput documentViewerOutput;

			// Token: 0x040021E3 RID: 8675
			private IDocumentViewer documentViewer;
		}
	}
}

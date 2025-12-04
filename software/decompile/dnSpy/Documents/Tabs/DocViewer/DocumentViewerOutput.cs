using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200061A RID: 1562
	internal sealed class DocumentViewerOutput : IDocumentViewerOutput, IDecompilerOutput
	{
		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x06003000 RID: 12288 RVA: 0x000C27C7 File Offset: 0x000C09C7
		public bool CanBeCached
		{
			get
			{
				this.VerifyNotCreated();
				return this.canBeCached;
			}
		}

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x06003001 RID: 12289 RVA: 0x000C27D5 File Offset: 0x000C09D5
		int IDecompilerOutput.Length
		{
			get
			{
				this.VerifyNotCreated();
				return this.stringBuilder.Length;
			}
		}

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06003002 RID: 12290 RVA: 0x000C27E8 File Offset: 0x000C09E8
		public int NextPosition
		{
			get
			{
				this.VerifyNotCreated();
				return this.stringBuilder.Length + (this.addIndent ? this.indenter.String.Length : 0);
			}
		}

		// Token: 0x06003003 RID: 12291 RVA: 0x000C2817 File Offset: 0x000C0A17
		internal string GetCachedText()
		{
			if (this.cachedText == null)
			{
				throw new InvalidOperationException();
			}
			return this.cachedText;
		}

		// Token: 0x06003004 RID: 12292 RVA: 0x000C282D File Offset: 0x000C0A2D
		internal static DocumentViewerOutput Create()
		{
			return new DocumentViewerOutput();
		}

		// Token: 0x06003005 RID: 12293 RVA: 0x000C2834 File Offset: 0x000C0A34
		private DocumentViewerOutput()
		{
			this.state = DocumentViewerOutput.State.GeneratingContent;
			this.cachedTextColorsCollection = new CachedTextColorsCollection();
			this.stringBuilder = new StringBuilder();
			this.referenceBuilder = SpanDataCollectionBuilder<ReferenceInfo>.CreateBuilder();
			this.canBeCached = true;
			this.customDataDict = new Dictionary<string, object>(StringComparer.Ordinal);
			this.indenter = new Indenter(4, 4, true);
		}

		// Token: 0x06003006 RID: 12294 RVA: 0x000C289B File Offset: 0x000C0A9B
		private void VerifyGeneratingOrPostProcessing()
		{
			if (this.state != DocumentViewerOutput.State.GeneratingContent && this.state != DocumentViewerOutput.State.PostProcessing)
			{
				throw new InvalidOperationException("You can't call this method now");
			}
		}

		// Token: 0x06003007 RID: 12295 RVA: 0x000C28B9 File Offset: 0x000C0AB9
		private void VerifyNotCreated()
		{
			if (this.state == DocumentViewerOutput.State.ContentCreated)
			{
				throw new InvalidOperationException("You can't call this method, content has been created");
			}
		}

		// Token: 0x06003008 RID: 12296 RVA: 0x000C28CF File Offset: 0x000C0ACF
		private void VerifyState(DocumentViewerOutput.State expectedState)
		{
			if (this.state != expectedState)
			{
				throw new InvalidOperationException("You can't call this method now");
			}
		}

		// Token: 0x06003009 RID: 12297 RVA: 0x000C28E5 File Offset: 0x000C0AE5
		internal void SetStatePostProcessing()
		{
			this.VerifyState(DocumentViewerOutput.State.GeneratingContent);
			this.cachedText = this.stringBuilder.ToString();
			this.state = DocumentViewerOutput.State.PostProcessing;
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x000C2906 File Offset: 0x000C0B06
		internal void SetStateCustomDataProviders()
		{
			this.VerifyState(DocumentViewerOutput.State.PostProcessing);
			this.state = DocumentViewerOutput.State.CustomDataProviders;
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x000C2916 File Offset: 0x000C0B16
		internal Dictionary<string, object> GetCustomDataDictionary()
		{
			this.VerifyState(DocumentViewerOutput.State.CustomDataProviders);
			return this.customDataDict;
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x000C2925 File Offset: 0x000C0B25
		internal DocumentViewerContent CreateContent(Dictionary<string, object> dataDict)
		{
			this.VerifyState(DocumentViewerOutput.State.CustomDataProviders);
			this.state = DocumentViewerOutput.State.ContentCreated;
			return new DocumentViewerContent(this.cachedText, this.cachedTextColorsCollection, this.referenceBuilder.Create(), dataDict);
		}

		// Token: 0x0600300D RID: 12301 RVA: 0x000C2952 File Offset: 0x000C0B52
		void IDocumentViewerOutput.DisableCaching()
		{
			this.VerifyGeneratingOrPostProcessing();
			this.canBeCached = false;
		}

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x0600300E RID: 12302 RVA: 0x000C2961 File Offset: 0x000C0B61
		bool IDecompilerOutput.UsesCustomData
		{
			get
			{
				this.VerifyNotCreated();
				return true;
			}
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x000C296C File Offset: 0x000C0B6C
		public void AddCustomData<TData>(string id, TData data)
		{
			this.VerifyGeneratingOrPostProcessing();
			object listObj;
			List<TData> list;
			if (this.customDataDict.TryGetValue(id, out listObj))
			{
				list = (List<TData>)listObj;
			}
			else
			{
				this.customDataDict.Add(id, list = new List<TData>());
			}
			list.Add(data);
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x000C29B2 File Offset: 0x000C0BB2
		public void IncreaseIndent()
		{
			this.VerifyState(DocumentViewerOutput.State.GeneratingContent);
			this.indenter.IncreaseIndent();
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x000C29C6 File Offset: 0x000C0BC6
		public void DecreaseIndent()
		{
			this.VerifyState(DocumentViewerOutput.State.GeneratingContent);
			this.indenter.DecreaseIndent();
		}

		// Token: 0x06003012 RID: 12306 RVA: 0x000C29DA File Offset: 0x000C0BDA
		public void WriteLine()
		{
			this.VerifyState(DocumentViewerOutput.State.GeneratingContent);
			this.addIndent = true;
			this.cachedTextColorsCollection.Append(BoxedTextColor.Text, Environment.NewLine);
			this.stringBuilder.Append(Environment.NewLine);
		}

		// Token: 0x06003013 RID: 12307 RVA: 0x000C2A10 File Offset: 0x000C0C10
		private void AddIndent()
		{
			if (!this.addIndent)
			{
				return;
			}
			this.addIndent = false;
			this.AddText(this.indenter.String, BoxedTextColor.Text);
		}

		// Token: 0x06003014 RID: 12308 RVA: 0x000C2A38 File Offset: 0x000C0C38
		private void AddText(string text, object color)
		{
			this.VerifyState(DocumentViewerOutput.State.GeneratingContent);
			if (this.addIndent)
			{
				this.AddIndent();
			}
			this.stringBuilder.Append(text);
			this.cachedTextColorsCollection.Append(color, text);
		}

		// Token: 0x06003015 RID: 12309 RVA: 0x000C2A69 File Offset: 0x000C0C69
		private void AddText(string text, int index, int length, object color)
		{
			this.VerifyState(DocumentViewerOutput.State.GeneratingContent);
			if (this.addIndent)
			{
				this.AddIndent();
			}
			this.stringBuilder.Append(text, index, length);
			this.cachedTextColorsCollection.Append(color, text, index, length);
		}

		// Token: 0x06003016 RID: 12310 RVA: 0x000C2A9F File Offset: 0x000C0C9F
		public void Write(string text, object color)
		{
			this.AddText(text, color);
		}

		// Token: 0x06003017 RID: 12311 RVA: 0x000C2AA9 File Offset: 0x000C0CA9
		public void Write(string text, int index, int length, object color)
		{
			this.AddText(text, index, length, color);
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x000C2AB6 File Offset: 0x000C0CB6
		public void Write(string text, object reference, DecompilerReferenceFlags flags, object color)
		{
			this.Write(text, 0, text.Length, reference, flags, color);
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x000C2ACC File Offset: 0x000C0CCC
		public void Write(string text, int index, int length, object reference, DecompilerReferenceFlags flags, object color)
		{
			this.VerifyState(DocumentViewerOutput.State.GeneratingContent);
			if (this.addIndent)
			{
				this.AddIndent();
			}
			if (reference == null)
			{
				this.AddText(text, index, length, color);
				return;
			}
			this.referenceBuilder.Add(new Span(this.stringBuilder.Length, length), new ReferenceInfo(reference, flags));
			this.AddText(text, index, length, color);
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x000C2B30 File Offset: 0x000C0D30
		public void AddUIElement(Func<UIElement> createElement)
		{
			this.VerifyState(DocumentViewerOutput.State.GeneratingContent);
			if (createElement == null)
			{
				throw new ArgumentNullException("createElement");
			}
			if (this.addIndent)
			{
				this.AddIndent();
			}
			this.canBeCached = false;
			this.AddCustomData<DocumentViewerUIElement>("DocumentViewerUIElement-CustomDataId", new DocumentViewerUIElement(this.NextPosition, createElement));
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x000C2B80 File Offset: 0x000C0D80
		public void AddButton(string buttonText, Action clickHandler)
		{
			this.VerifyState(DocumentViewerOutput.State.GeneratingContent);
			if (buttonText == null)
			{
				throw new ArgumentNullException("buttonText");
			}
			if (clickHandler == null)
			{
				throw new ArgumentNullException("clickHandler");
			}
			RoutedEventHandler <>9__1;
			this.AddUIElement(delegate
			{
				Button button = new Button();
				button.Content = buttonText;
				button.SetResourceReference(FrameworkElement.StyleProperty, "TextEditorButton");
				RoutedEventHandler value;
				if ((value = <>9__1) == null)
				{
					value = (<>9__1 = delegate(object s, RoutedEventArgs e)
					{
						e.Handled = true;
						clickHandler();
					});
				}
				button.Click += value;
				return button;
			});
		}

		// Token: 0x04001258 RID: 4696
		private readonly CachedTextColorsCollection cachedTextColorsCollection;

		// Token: 0x04001259 RID: 4697
		private readonly StringBuilder stringBuilder;

		// Token: 0x0400125A RID: 4698
		private readonly Dictionary<string, object> customDataDict;

		// Token: 0x0400125B RID: 4699
		private readonly Indenter indenter;

		// Token: 0x0400125C RID: 4700
		private DocumentViewerOutput.State state;

		// Token: 0x0400125D RID: 4701
		private SpanDataCollectionBuilder<ReferenceInfo> referenceBuilder;

		// Token: 0x0400125E RID: 4702
		private bool canBeCached;

		// Token: 0x0400125F RID: 4703
		private bool addIndent = true;

		// Token: 0x04001260 RID: 4704
		private string cachedText;

		// Token: 0x02000BBB RID: 3003
		private enum State
		{
			// Token: 0x0400221F RID: 8735
			GeneratingContent,
			// Token: 0x04002220 RID: 8736
			PostProcessing,
			// Token: 0x04002221 RID: 8737
			CustomDataProviders,
			// Token: 0x04002222 RID: 8738
			ContentCreated
		}
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Disassembly.Viewer;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Documents.Tabs.DocViewer;
using dnSpy.Properties;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Disassembly.Viewer
{
	// Token: 0x02000699 RID: 1689
	internal sealed class DisassemblyDocumentTabContent : DocumentTabContent, IDisposable
	{
		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x0600337A RID: 13178 RVA: 0x000CD454 File Offset: 0x000CB654
		public override string Title { get; }

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x0600337B RID: 13179 RVA: 0x000CD45C File Offset: 0x000CB65C
		public override object ToolTip { get; }

		// Token: 0x0600337C RID: 13180 RVA: 0x000CD464 File Offset: 0x000CB664
		public DisassemblyDocumentTabContent(IDocumentViewerContentFactoryProvider documentViewerContentFactoryProvider, IContentType contentType, DisassemblyContentProvider contentProvider)
		{
			this.documentViewerContentFactoryProvider = documentViewerContentFactoryProvider;
			this.contentProvider = contentProvider;
			this.asmContentType = contentType;
			this.Title = (contentProvider.Title ?? dnSpy_Resources.Disassembly_TabTitle);
			this.ToolTip = contentProvider.Description;
			contentProvider.OnContentChanged += this.DisassemblyContentProvider_OnContentChanged;
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x000CD4BF File Offset: 0x000CB6BF
		private void DisassemblyContentProvider_OnContentChanged(object sender, EventArgs e)
		{
			if (this.disposed)
			{
				return;
			}
			this.cachedDocumentViewerContent = null;
			if (this.isVisible)
			{
				this.Refresh();
			}
		}

		// Token: 0x0600337E RID: 13182 RVA: 0x000CD4E0 File Offset: 0x000CB6E0
		private void Refresh()
		{
			IDocumentTab tab = base.DocumentTab;
			if (tab != null)
			{
				tab.DocumentTabService.Refresh(new IDocumentTab[]
				{
					tab
				});
			}
		}

		// Token: 0x0600337F RID: 13183 RVA: 0x000CD50C File Offset: 0x000CB70C
		public override DocumentTabContent Clone()
		{
			return new DisassemblyDocumentTabContent(this.documentViewerContentFactoryProvider, this.asmContentType, this.contentProvider.Clone());
		}

		// Token: 0x06003380 RID: 13184 RVA: 0x000CD52A File Offset: 0x000CB72A
		public override DocumentTabUIContext CreateUIContext(IDocumentTabUIContextLocator locator)
		{
			return (DocumentTabUIContext)locator.Get<IDocumentViewer>();
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x000CD538 File Offset: 0x000CB738
		public override void OnShow(IShowContext ctx)
		{
			this.isVisible = true;
			IDocumentViewer documentViewer = (IDocumentViewer)ctx.UIContext;
			if (this.cachedDocumentViewerContent == null)
			{
				ValueTuple<DocumentViewerContent, IContentType> valueTuple = this.CreateContent(documentViewer);
				this.cachedDocumentViewerContent = valueTuple.Item1;
				this.cachedContentType = valueTuple.Item2;
			}
			documentViewer.SetContent(this.cachedDocumentViewerContent, this.cachedContentType);
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x000CD594 File Offset: 0x000CB794
		[return: TupleElementNames(new string[]
		{
			"content",
			"contentType"
		})]
		private ValueTuple<DocumentViewerContent, IContentType> CreateContent(IDocumentViewer documentViewer)
		{
			IDocumentViewerContentFactory factory = this.documentViewerContentFactoryProvider.Create();
			DisassemblyContent disasmContent = this.contentProvider.GetContent();
			IDocumentViewerOutput output = factory.Output;
			Stack<ValueTuple<int, char>> bracesStack = new Stack<ValueTuple<int, char>>();
			foreach (DisassemblyText info in disasmContent.Text)
			{
				string text = info.Text;
				if (info.Reference != null)
				{
					output.Write(text, info.Reference, DisassemblyDocumentTabContent.ToDecompilerReferenceFlags(info.ReferenceFlags), info.Color);
				}
				else
				{
					output.Write(text, info.Color);
				}
				int i = 0;
				while (i < text.Length)
				{
					char c = text[i];
					if (c == '\n')
					{
						bracesStack.Clear();
					}
					int pos = output.NextPosition - text.Length + i;
					char opening = '\0';
					CodeBracesRangeFlags flags = CodeBracesRangeFlags.BraceKind_None;
					if (c <= '>')
					{
						if (c <= ')')
						{
							if (c == '(')
							{
								goto IL_108;
							}
							if (c == ')')
							{
								opening = '(';
								flags = CodeBracesRangeFlags.BraceKind_Parentheses;
							}
						}
						else
						{
							if (c == '<')
							{
								goto IL_108;
							}
							if (c == '>')
							{
								opening = '<';
								flags = CodeBracesRangeFlags.BraceKind_AngleBrackets;
							}
						}
					}
					else if (c <= ']')
					{
						if (c == '[')
						{
							goto IL_108;
						}
						if (c == ']')
						{
							opening = '[';
							flags = CodeBracesRangeFlags.BraceKind_SquareBrackets;
						}
					}
					else
					{
						if (c == '{')
						{
							goto IL_108;
						}
						if (c == '}')
						{
							opening = '{';
							flags = CodeBracesRangeFlags.BraceKind_CurlyBraces;
						}
					}
					IL_13B:
					if (bracesStack.Count > 0 && bracesStack.Peek().Item2 == opening)
					{
						int startPos = bracesStack.Pop().Item1;
						output.AddBracePair(new TextSpan(startPos, 1), new TextSpan(pos, 1), flags);
					}
					i++;
					continue;
					IL_108:
					bracesStack.Push(new ValueTuple<int, char>(pos, c));
					goto IL_13B;
				}
			}
			IContentType contentType = this.GetContentType(disasmContent.Kind);
			return new ValueTuple<DocumentViewerContent, IContentType>(factory.CreateContent(documentViewer, contentType), contentType);
		}

		// Token: 0x06003383 RID: 13187 RVA: 0x000CD75D File Offset: 0x000CB95D
		private IContentType GetContentType(DisassemblyContentKind kind)
		{
			return this.asmContentType;
		}

		// Token: 0x06003384 RID: 13188 RVA: 0x000CD768 File Offset: 0x000CB968
		private static DecompilerReferenceFlags ToDecompilerReferenceFlags(DisassemblyReferenceFlags referenceFlags)
		{
			DecompilerReferenceFlags flags = DecompilerReferenceFlags.None;
			if ((referenceFlags & DisassemblyReferenceFlags.Definition) != DisassemblyReferenceFlags.None)
			{
				flags |= DecompilerReferenceFlags.Definition;
			}
			if ((referenceFlags & DisassemblyReferenceFlags.Local) != DisassemblyReferenceFlags.None)
			{
				flags |= DecompilerReferenceFlags.Local;
			}
			if ((referenceFlags & DisassemblyReferenceFlags.IsWrite) != DisassemblyReferenceFlags.None)
			{
				flags |= DecompilerReferenceFlags.IsWrite;
			}
			if ((referenceFlags & DisassemblyReferenceFlags.Hidden) != DisassemblyReferenceFlags.None)
			{
				flags |= DecompilerReferenceFlags.Hidden;
			}
			if ((referenceFlags & DisassemblyReferenceFlags.NoFollow) != DisassemblyReferenceFlags.None)
			{
				flags |= DecompilerReferenceFlags.NoFollow;
			}
			return flags;
		}

		// Token: 0x06003385 RID: 13189 RVA: 0x000CD7A7 File Offset: 0x000CB9A7
		public override void OnHide()
		{
			this.isVisible = false;
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x000CD7B0 File Offset: 0x000CB9B0
		public void Dispose()
		{
			this.disposed = true;
			this.contentProvider.OnContentChanged -= this.DisassemblyContentProvider_OnContentChanged;
			this.contentProvider.Dispose();
		}

		// Token: 0x040013E1 RID: 5089
		private readonly IDocumentViewerContentFactoryProvider documentViewerContentFactoryProvider;

		// Token: 0x040013E2 RID: 5090
		private readonly DisassemblyContentProvider contentProvider;

		// Token: 0x040013E3 RID: 5091
		private readonly IContentType asmContentType;

		// Token: 0x040013E4 RID: 5092
		private DocumentViewerContent cachedDocumentViewerContent;

		// Token: 0x040013E5 RID: 5093
		private IContentType cachedContentType;

		// Token: 0x040013E6 RID: 5094
		private bool isVisible;

		// Token: 0x040013E7 RID: 5095
		private bool disposed;
	}
}

using System;
using System.Diagnostics.CodeAnalysis;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Search;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Search
{
	// Token: 0x02000229 RID: 553
	internal class SearchResult : ViewModelBase, ISearchResult, ISearchResultReferenceProvider, IComparable<ISearchResult>, IMDTokenNode
	{
		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001245 RID: 4677 RVA: 0x00052B06 File Offset: 0x00050D06
		IMDTokenProvider IMDTokenNode.Reference
		{
			get
			{
				return this.Reference2;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x00052B0E File Offset: 0x00050D0E
		private IMDTokenProvider Reference2
		{
			get
			{
				return this.Object as IMDTokenProvider;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x00052B1C File Offset: 0x00050D1C
		public object Reference
		{
			get
			{
				string ns = this.Object as string;
				if (ns != null)
				{
					return new NamespaceRef(this.Document, ns);
				}
				DocumentTreeNodeData node = this.Object as DocumentTreeNodeData;
				if (node != null)
				{
					return node;
				}
				return this.Reference2;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x00052B5C File Offset: 0x00050D5C
		// (set) Token: 0x06001249 RID: 4681 RVA: 0x00052B64 File Offset: 0x00050D64
		public SearchResultContext Context { get; set; }

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x00052B6D File Offset: 0x00050D6D
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x00052B75 File Offset: 0x00050D75
		public object Object { get; set; }

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x00052B7E File Offset: 0x00050D7E
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x00052B86 File Offset: 0x00050D86
		public object NameObject { get; set; }

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x00052B8F File Offset: 0x00050D8F
		// (set) Token: 0x0600124F RID: 4687 RVA: 0x00052B97 File Offset: 0x00050D97
		public ImageReference ObjectImageReference { get; set; }

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x00052BA0 File Offset: 0x00050DA0
		// (set) Token: 0x06001251 RID: 4689 RVA: 0x00052BA8 File Offset: 0x00050DA8
		public object LocationObject { get; set; }

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x00052BB1 File Offset: 0x00050DB1
		// (set) Token: 0x06001253 RID: 4691 RVA: 0x00052BB9 File Offset: 0x00050DB9
		public ImageReference LocationImageReference { get; set; }

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x00052BC2 File Offset: 0x00050DC2
		// (set) Token: 0x06001255 RID: 4693 RVA: 0x00052BCA File Offset: 0x00050DCA
		public IDsDocument Document { get; set; }

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x00052BD3 File Offset: 0x00050DD3
		// (set) Token: 0x06001257 RID: 4695 RVA: 0x00052BDB File Offset: 0x00050DDB
		public object ObjectInfo { get; set; }

		// Token: 0x06001258 RID: 4696 RVA: 0x00052BE4 File Offset: 0x00050DE4
		public void RefreshUI()
		{
			base.OnPropertyChanged("NameUI");
			base.OnPropertyChanged("LocationUI");
			base.OnPropertyChanged("ToolTip");
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x00052C08 File Offset: 0x00050E08
		public string ToolTip
		{
			get
			{
				IDsDocument dsDocument = this.Document;
				if (dsDocument == null)
				{
					return null;
				}
				ModuleDef module = dsDocument.ModuleDef;
				if (module == null)
				{
					return dsDocument.Filename;
				}
				if (!string.IsNullOrWhiteSpace(module.Location))
				{
					return module.Location;
				}
				if (!string.IsNullOrWhiteSpace(module.Name))
				{
					return module.Name;
				}
				if (module.Assembly != null && !string.IsNullOrWhiteSpace(module.Assembly.Name))
				{
					return module.Assembly.Name;
				}
				return null;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600125A RID: 4698 RVA: 0x00052C95 File Offset: 0x00050E95
		public object NameUI
		{
			get
			{
				return this.CreateUI(this.NameObject, false);
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x00052CA4 File Offset: 0x00050EA4
		public object LocationUI
		{
			get
			{
				return this.CreateUI(this.LocationObject, true);
			}
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x00052CB4 File Offset: 0x00050EB4
		public override string ToString()
		{
			StringBuilderTextColorOutput output = new StringBuilderTextColorOutput();
			this.CreateUI(output, this.NameObject, false);
			return output.ToString();
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00052CDC File Offset: 0x00050EDC
		private object CreateUI(object o, bool includeNamespace)
		{
			TextClassifierTextColorWriter writer = SearchResult.Cache.GetWriter();
			object result;
			try
			{
				this.CreateUI(writer, o, includeNamespace);
				TextClassifierContext context = new TextClassifierContext(writer.Text, string.Empty, this.Context.SyntaxHighlight, writer.Colors);
				result = this.Context.TextElementProvider.CreateTextElement(this.Context.ClassificationFormatMap, context, "Search", TextElementFlags.FilterOutNewLines);
			}
			finally
			{
				SearchResult.Cache.FreeWriter(writer);
			}
			return result;
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00052D58 File Offset: 0x00050F58
		private void CreateUI(ITextColorWriter output, object o, bool includeNamespace)
		{
			NamespaceSearchResult ns = o as NamespaceSearchResult;
			if (ns != null)
			{
				output.WriteNamespace(ns.Namespace);
				return;
			}
			TypeDef td = o as TypeDef;
			if (td != null)
			{
				this.Context.Decompiler.WriteType(output, td, includeNamespace, null);
				return;
			}
			MethodDef md = o as MethodDef;
			if (md != null)
			{
				object methodNameColor = this.Context.Decompiler.MetadataTextColorProvider.GetColor(md);
				output.Write(methodNameColor, IdentifierEscaper.Escape(md.Name));
				ImplMap implMap = md.ImplMap;
				if (implMap != null && !UTF8String.IsNullOrEmpty(implMap.Name) && implMap.Name != md.Name)
				{
					output.WriteSpace<ITextColorWriter>();
					output.Write(BoxedTextColor.Punctuation, "(");
					output.Write(methodNameColor, IdentifierEscaper.Escape(implMap.Name));
					output.Write(BoxedTextColor.Punctuation, ")");
				}
				return;
			}
			FieldDef fd = o as FieldDef;
			if (fd != null)
			{
				output.Write(this.Context.Decompiler.MetadataTextColorProvider.GetColor(fd), IdentifierEscaper.Escape(fd.Name));
				return;
			}
			PropertyDef pd = o as PropertyDef;
			if (pd != null)
			{
				output.Write(this.Context.Decompiler.MetadataTextColorProvider.GetColor(pd), IdentifierEscaper.Escape(pd.Name));
				return;
			}
			EventDef ed = o as EventDef;
			if (ed != null)
			{
				output.Write(this.Context.Decompiler.MetadataTextColorProvider.GetColor(ed), IdentifierEscaper.Escape(ed.Name));
				return;
			}
			AssemblyDef asm = o as AssemblyDef;
			if (asm != null)
			{
				output.Write(asm);
				return;
			}
			ModuleDef mod = o as ModuleDef;
			if (mod != null)
			{
				output.WriteModule(mod.FullName);
				return;
			}
			AssemblyRef asmRef = o as AssemblyRef;
			if (asmRef != null)
			{
				output.Write(asmRef);
				return;
			}
			ModuleRef modRef = o as ModuleRef;
			if (modRef != null)
			{
				output.WriteModule(modRef.FullName);
				return;
			}
			ParamDef paramDef = o as ParamDef;
			if (paramDef != null)
			{
				output.Write(BoxedTextColor.Parameter, IdentifierEscaper.Escape(paramDef.Name));
				return;
			}
			IDsDocument document = o as IDsDocument;
			if (document != null)
			{
				output.Write(BoxedTextColor.Text, document.GetShortName());
				return;
			}
			ResourceNode resNode = o as ResourceNode;
			if (resNode != null)
			{
				output.WriteFilename(resNode.Name);
				return;
			}
			ResourceElementNode resElNode = o as ResourceElementNode;
			if (resElNode != null)
			{
				output.WriteFilename(resElNode.Name);
				return;
			}
			ErrorMessage em = o as ErrorMessage;
			if (em != null)
			{
				output.Write(em.Color, em.Text);
				return;
			}
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00052FF6 File Offset: 0x000511F6
		public static SearchResult CreateMessage(SearchResultContext context, string msg, object color, bool first)
		{
			return new MessageSearchResult(msg, color, first)
			{
				Context = context
			};
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x00053008 File Offset: 0x00051208
		public int CompareTo([AllowNull] ISearchResult other)
		{
			if (other == null)
			{
				return -1;
			}
			int o = SearchResult.GetOrder(this);
			int o2 = SearchResult.GetOrder(other);
			int d = o.CompareTo(o2);
			if (d != 0)
			{
				return d;
			}
			SearchResult sr = other as SearchResult;
			return StringComparer.CurrentCultureIgnoreCase.Compare(this.GetCompareString(), (sr == null) ? other.ToString() : sr.GetCompareString());
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x00053060 File Offset: 0x00051260
		private static int GetOrder(ISearchResult other)
		{
			MessageSearchResult mr = other as MessageSearchResult;
			if (mr != null)
			{
				return mr.Order;
			}
			return 0;
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x00053080 File Offset: 0x00051280
		private string GetCompareString()
		{
			string result;
			if ((result = this.compareString) == null)
			{
				result = (this.compareString = this.ToString());
			}
			return result;
		}

		// Token: 0x040007C4 RID: 1988
		private string compareString;

		// Token: 0x020009B7 RID: 2487
		private static class Cache
		{
			// Token: 0x06003FDD RID: 16349 RVA: 0x000F000F File Offset: 0x000EE20F
			public static TextClassifierTextColorWriter GetWriter()
			{
				return SearchResult.Cache.writer;
			}

			// Token: 0x06003FDE RID: 16350 RVA: 0x000F0016 File Offset: 0x000EE216
			public static void FreeWriter(TextClassifierTextColorWriter writer)
			{
				writer.Clear();
			}

			// Token: 0x04001A7D RID: 6781
			private static readonly TextClassifierTextColorWriter writer = new TextClassifierTextColorWriter();
		}
	}
}

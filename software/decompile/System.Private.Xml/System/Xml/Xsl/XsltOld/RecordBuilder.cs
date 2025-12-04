using System;
using System.Collections;
using System.Text;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200048B RID: 1163
	internal sealed class RecordBuilder
	{
		// Token: 0x06002F80 RID: 12160 RVA: 0x00163C50 File Offset: 0x00162850
		internal RecordBuilder(IRecordOutput output, XmlNameTable nameTable)
		{
			this._output = output;
			this._nameTable = ((nameTable != null) ? nameTable : new NameTable());
			this._atoms = new OutKeywords(this._nameTable);
			this._scopeManager = new OutputScopeManager(this._nameTable, this._atoms);
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06002F81 RID: 12161 RVA: 0x00163CCF File Offset: 0x001628CF
		// (set) Token: 0x06002F82 RID: 12162 RVA: 0x00163CD7 File Offset: 0x001628D7
		internal int OutputState
		{
			get
			{
				return this._outputState;
			}
			set
			{
				this._outputState = value;
			}
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06002F83 RID: 12163 RVA: 0x00163CE0 File Offset: 0x001628E0
		// (set) Token: 0x06002F84 RID: 12164 RVA: 0x00163CE8 File Offset: 0x001628E8
		internal RecordBuilder Next
		{
			get
			{
				return this._next;
			}
			set
			{
				this._next = value;
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06002F85 RID: 12165 RVA: 0x00163CF1 File Offset: 0x001628F1
		internal IRecordOutput Output
		{
			get
			{
				return this._output;
			}
		}

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06002F86 RID: 12166 RVA: 0x00163CF9 File Offset: 0x001628F9
		internal BuilderInfo MainNode
		{
			get
			{
				return this._mainNode;
			}
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06002F87 RID: 12167 RVA: 0x00163D01 File Offset: 0x00162901
		internal ArrayList AttributeList
		{
			get
			{
				return this._attributeList;
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06002F88 RID: 12168 RVA: 0x00163D09 File Offset: 0x00162909
		internal int AttributeCount
		{
			get
			{
				return this._attributeCount;
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06002F89 RID: 12169 RVA: 0x00163D11 File Offset: 0x00162911
		internal OutputScopeManager Manager
		{
			get
			{
				return this._scopeManager;
			}
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x00163D19 File Offset: 0x00162919
		private void ValueAppend(string s, bool disableOutputEscaping)
		{
			this._currentInfo.ValueAppend(s, disableOutputEscaping);
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x00163D28 File Offset: 0x00162928
		private bool CanOutput(int state)
		{
			if (this._recordState == 0 || (state & 8192) == 0)
			{
				return true;
			}
			this._recordState = 2;
			this.FinalizeRecord();
			this.SetEmptyFlag(state);
			return this._output.RecordDone(this) == Processor.OutputResult.Continue;
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x00163D60 File Offset: 0x00162960
		internal Processor.OutputResult BeginEvent(int state, XPathNodeType nodeType, string prefix, string name, string nspace, bool empty, object htmlProps, bool search)
		{
			if (!this.CanOutput(state))
			{
				return Processor.OutputResult.Overflow;
			}
			this.AdjustDepth(state);
			this.ResetRecord(state);
			this.PopElementScope();
			prefix = ((prefix != null) ? this._nameTable.Add(prefix) : this._atoms.Empty);
			name = ((name != null) ? this._nameTable.Add(name) : this._atoms.Empty);
			nspace = ((nspace != null) ? this._nameTable.Add(nspace) : this._atoms.Empty);
			switch (nodeType)
			{
			case XPathNodeType.Element:
				this._mainNode.htmlProps = (htmlProps as HtmlElementProps);
				this._mainNode.search = search;
				this.BeginElement(prefix, name, nspace, empty);
				break;
			case XPathNodeType.Attribute:
				this.BeginAttribute(prefix, name, nspace, htmlProps, search);
				break;
			case XPathNodeType.Namespace:
				this.BeginNamespace(name, nspace);
				break;
			case XPathNodeType.ProcessingInstruction:
				if (!this.BeginProcessingInstruction(prefix, name, nspace))
				{
					return Processor.OutputResult.Error;
				}
				break;
			case XPathNodeType.Comment:
				this.BeginComment();
				break;
			}
			return this.CheckRecordBegin(state);
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x00163E84 File Offset: 0x00162A84
		internal Processor.OutputResult TextEvent(int state, string text, bool disableOutputEscaping)
		{
			if (!this.CanOutput(state))
			{
				return Processor.OutputResult.Overflow;
			}
			this.AdjustDepth(state);
			this.ResetRecord(state);
			this.PopElementScope();
			if ((state & 8192) != 0)
			{
				this._currentInfo.Depth = this._recordDepth;
				this._currentInfo.NodeType = XmlNodeType.Text;
			}
			this.ValueAppend(text, disableOutputEscaping);
			return this.CheckRecordBegin(state);
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x00163EE8 File Offset: 0x00162AE8
		internal Processor.OutputResult EndEvent(int state, XPathNodeType nodeType)
		{
			if (!this.CanOutput(state))
			{
				return Processor.OutputResult.Overflow;
			}
			this.AdjustDepth(state);
			this.PopElementScope();
			this._popScope = ((state & 65536) != 0);
			if ((state & 4096) != 0 && this._mainNode.IsEmptyTag)
			{
				return Processor.OutputResult.Continue;
			}
			this.ResetRecord(state);
			if ((state & 8192) != 0 && nodeType == XPathNodeType.Element)
			{
				this.EndElement();
			}
			return this.CheckRecordEnd(state);
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x00163F56 File Offset: 0x00162B56
		internal void Reset()
		{
			if (this._recordState == 2)
			{
				this._recordState = 0;
			}
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x00163F68 File Offset: 0x00162B68
		internal void TheEnd()
		{
			if (this._recordState == 1)
			{
				this._recordState = 2;
				this.FinalizeRecord();
				this._output.RecordDone(this);
			}
			this._output.TheEnd();
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x00163F98 File Offset: 0x00162B98
		private int FindAttribute(string name, string nspace, ref string prefix)
		{
			for (int i = 0; i < this._attributeCount; i++)
			{
				BuilderInfo builderInfo = (BuilderInfo)this._attributeList[i];
				if (Ref.Equal(builderInfo.LocalName, name))
				{
					if (Ref.Equal(builderInfo.NamespaceURI, nspace))
					{
						return i;
					}
					if (Ref.Equal(builderInfo.Prefix, prefix))
					{
						prefix = string.Empty;
					}
				}
			}
			return -1;
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x00164000 File Offset: 0x00162C00
		private void BeginElement(string prefix, string name, string nspace, bool empty)
		{
			this._currentInfo.NodeType = XmlNodeType.Element;
			this._currentInfo.Prefix = prefix;
			this._currentInfo.LocalName = name;
			this._currentInfo.NamespaceURI = nspace;
			this._currentInfo.Depth = this._recordDepth;
			this._currentInfo.IsEmptyTag = empty;
			this._scopeManager.PushScope(name, nspace, prefix);
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x0016406C File Offset: 0x00162C6C
		private void EndElement()
		{
			OutputScope currentElementScope = this._scopeManager.CurrentElementScope;
			this._currentInfo.NodeType = XmlNodeType.EndElement;
			this._currentInfo.Prefix = currentElementScope.Prefix;
			this._currentInfo.LocalName = currentElementScope.Name;
			this._currentInfo.NamespaceURI = currentElementScope.Namespace;
			this._currentInfo.Depth = this._recordDepth;
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x001640D8 File Offset: 0x00162CD8
		private int NewAttribute()
		{
			if (this._attributeCount >= this._attributeList.Count)
			{
				this._attributeList.Add(new BuilderInfo());
			}
			int attributeCount = this._attributeCount;
			this._attributeCount = attributeCount + 1;
			return attributeCount;
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x0016411C File Offset: 0x00162D1C
		private void BeginAttribute(string prefix, string name, string nspace, object htmlAttrProps, bool search)
		{
			int num = this.FindAttribute(name, nspace, ref prefix);
			if (num == -1)
			{
				num = this.NewAttribute();
			}
			BuilderInfo builderInfo = (BuilderInfo)this._attributeList[num];
			builderInfo.Initialize(prefix, name, nspace);
			builderInfo.Depth = this._recordDepth;
			builderInfo.NodeType = XmlNodeType.Attribute;
			builderInfo.htmlAttrProps = (htmlAttrProps as HtmlAttributeProps);
			builderInfo.search = search;
			this._currentInfo = builderInfo;
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x0016418C File Offset: 0x00162D8C
		private void BeginNamespace(string name, string nspace)
		{
			bool flag = false;
			if (Ref.Equal(name, this._atoms.Empty))
			{
				if (!Ref.Equal(nspace, this._scopeManager.DefaultNamespace) && !Ref.Equal(this._mainNode.NamespaceURI, this._atoms.Empty))
				{
					this.DeclareNamespace(nspace, name);
				}
			}
			else
			{
				string text = this._scopeManager.ResolveNamespace(name, out flag);
				if (text != null)
				{
					if (!Ref.Equal(nspace, text) && !flag)
					{
						this.DeclareNamespace(nspace, name);
					}
				}
				else
				{
					this.DeclareNamespace(nspace, name);
				}
			}
			this._currentInfo = this._dummy;
			this._currentInfo.NodeType = XmlNodeType.Attribute;
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x00164230 File Offset: 0x00162E30
		private bool BeginProcessingInstruction(string prefix, string name, string nspace)
		{
			this._currentInfo.NodeType = XmlNodeType.ProcessingInstruction;
			this._currentInfo.Prefix = prefix;
			this._currentInfo.LocalName = name;
			this._currentInfo.NamespaceURI = nspace;
			this._currentInfo.Depth = this._recordDepth;
			return true;
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x0016427F File Offset: 0x00162E7F
		private void BeginComment()
		{
			this._currentInfo.NodeType = XmlNodeType.Comment;
			this._currentInfo.Depth = this._recordDepth;
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x001642A0 File Offset: 0x00162EA0
		private void AdjustDepth(int state)
		{
			int num = state & 768;
			if (num == 256)
			{
				this._recordDepth++;
				return;
			}
			if (num != 512)
			{
				return;
			}
			this._recordDepth--;
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x001642E4 File Offset: 0x00162EE4
		private void ResetRecord(int state)
		{
			if ((state & 8192) != 0)
			{
				this._attributeCount = 0;
				this._namespaceCount = 0;
				this._currentInfo = this._mainNode;
				this._currentInfo.Initialize(this._atoms.Empty, this._atoms.Empty, this._atoms.Empty);
				this._currentInfo.NodeType = XmlNodeType.None;
				this._currentInfo.IsEmptyTag = false;
				this._currentInfo.htmlProps = null;
				this._currentInfo.htmlAttrProps = null;
			}
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x00164370 File Offset: 0x00162F70
		private void PopElementScope()
		{
			if (this._popScope)
			{
				this._scopeManager.PopScope();
				this._popScope = false;
			}
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x0016438C File Offset: 0x00162F8C
		private Processor.OutputResult CheckRecordBegin(int state)
		{
			if ((state & 16384) != 0)
			{
				this._recordState = 2;
				this.FinalizeRecord();
				this.SetEmptyFlag(state);
				return this._output.RecordDone(this);
			}
			this._recordState = 1;
			return Processor.OutputResult.Continue;
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x001643C0 File Offset: 0x00162FC0
		private Processor.OutputResult CheckRecordEnd(int state)
		{
			if ((state & 16384) != 0)
			{
				this._recordState = 2;
				this.FinalizeRecord();
				this.SetEmptyFlag(state);
				return this._output.RecordDone(this);
			}
			return Processor.OutputResult.Continue;
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x001643ED File Offset: 0x00162FED
		private void SetEmptyFlag(int state)
		{
			if ((state & 1024) != 0)
			{
				this._mainNode.IsEmptyTag = false;
			}
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x00164404 File Offset: 0x00163004
		private void AnalyzeSpaceLang()
		{
			for (int i = 0; i < this._attributeCount; i++)
			{
				BuilderInfo builderInfo = (BuilderInfo)this._attributeList[i];
				if (Ref.Equal(builderInfo.Prefix, this._atoms.Xml))
				{
					OutputScope currentElementScope = this._scopeManager.CurrentElementScope;
					if (Ref.Equal(builderInfo.LocalName, this._atoms.Lang))
					{
						currentElementScope.Lang = builderInfo.Value;
					}
					else if (Ref.Equal(builderInfo.LocalName, this._atoms.Space))
					{
						currentElementScope.Space = RecordBuilder.TranslateXmlSpace(builderInfo.Value);
					}
				}
			}
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x001644B0 File Offset: 0x001630B0
		private void FixupElement()
		{
			if (Ref.Equal(this._mainNode.NamespaceURI, this._atoms.Empty))
			{
				this._mainNode.Prefix = this._atoms.Empty;
			}
			if (Ref.Equal(this._mainNode.Prefix, this._atoms.Empty))
			{
				if (!Ref.Equal(this._mainNode.NamespaceURI, this._scopeManager.DefaultNamespace))
				{
					this.DeclareNamespace(this._mainNode.NamespaceURI, this._mainNode.Prefix);
				}
			}
			else
			{
				bool flag = false;
				string text = this._scopeManager.ResolveNamespace(this._mainNode.Prefix, out flag);
				if (text != null)
				{
					if (!Ref.Equal(this._mainNode.NamespaceURI, text))
					{
						if (flag)
						{
							this._mainNode.Prefix = this.GetPrefixForNamespace(this._mainNode.NamespaceURI);
						}
						else
						{
							this.DeclareNamespace(this._mainNode.NamespaceURI, this._mainNode.Prefix);
						}
					}
				}
				else
				{
					this.DeclareNamespace(this._mainNode.NamespaceURI, this._mainNode.Prefix);
				}
			}
			OutputScope currentElementScope = this._scopeManager.CurrentElementScope;
			currentElementScope.Prefix = this._mainNode.Prefix;
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x001645F8 File Offset: 0x001631F8
		private void FixupAttributes(int attributeCount)
		{
			for (int i = 0; i < attributeCount; i++)
			{
				BuilderInfo builderInfo = (BuilderInfo)this._attributeList[i];
				if (Ref.Equal(builderInfo.NamespaceURI, this._atoms.Empty))
				{
					builderInfo.Prefix = this._atoms.Empty;
				}
				else if (Ref.Equal(builderInfo.Prefix, this._atoms.Empty))
				{
					builderInfo.Prefix = this.GetPrefixForNamespace(builderInfo.NamespaceURI);
				}
				else
				{
					bool flag = false;
					string text = this._scopeManager.ResolveNamespace(builderInfo.Prefix, out flag);
					if (text != null)
					{
						if (!Ref.Equal(builderInfo.NamespaceURI, text))
						{
							if (flag)
							{
								builderInfo.Prefix = this.GetPrefixForNamespace(builderInfo.NamespaceURI);
							}
							else
							{
								this.DeclareNamespace(builderInfo.NamespaceURI, builderInfo.Prefix);
							}
						}
					}
					else
					{
						this.DeclareNamespace(builderInfo.NamespaceURI, builderInfo.Prefix);
					}
				}
			}
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x001646E8 File Offset: 0x001632E8
		private void AppendNamespaces()
		{
			for (int i = this._namespaceCount - 1; i >= 0; i--)
			{
				BuilderInfo builderInfo = (BuilderInfo)this._attributeList[this.NewAttribute()];
				builderInfo.Initialize((BuilderInfo)this._namespaceList[i]);
			}
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x00164738 File Offset: 0x00163338
		private void AnalyzeComment()
		{
			StringBuilder stringBuilder = null;
			string value = this._mainNode.Value;
			bool flag = false;
			int i = 0;
			int num = 0;
			while (i < value.Length)
			{
				char c = value[i];
				if (c == '-')
				{
					if (flag)
					{
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder(value, num, i, 2 * value.Length);
						}
						else
						{
							stringBuilder.Append(value, num, i - num);
						}
						stringBuilder.Append(" -");
						num = i + 1;
					}
					flag = true;
				}
				else
				{
					flag = false;
				}
				i++;
			}
			if (stringBuilder != null)
			{
				if (num < value.Length)
				{
					stringBuilder.Append(value, num, value.Length - num);
				}
				if (flag)
				{
					stringBuilder.Append(' ');
				}
				this._mainNode.Value = stringBuilder.ToString();
				return;
			}
			if (flag)
			{
				this._mainNode.ValueAppend(" ", false);
			}
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x0016480C File Offset: 0x0016340C
		private void AnalyzeProcessingInstruction()
		{
			StringBuilder stringBuilder = null;
			string value = this._mainNode.Value;
			bool flag = false;
			int i = 0;
			int num = 0;
			while (i < value.Length)
			{
				char c = value[i];
				if (c != '>')
				{
					flag = (c == '?');
				}
				else
				{
					if (flag)
					{
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder(value, num, i, 2 * value.Length);
						}
						else
						{
							stringBuilder.Append(value, num, i - num);
						}
						stringBuilder.Append(" >");
						num = i + 1;
					}
					flag = false;
				}
				i++;
			}
			if (stringBuilder != null)
			{
				if (num < value.Length)
				{
					stringBuilder.Append(value, num, value.Length - num);
				}
				this._mainNode.Value = stringBuilder.ToString();
			}
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x001648C8 File Offset: 0x001634C8
		private void FinalizeRecord()
		{
			XmlNodeType nodeType = this._mainNode.NodeType;
			if (nodeType == XmlNodeType.Element)
			{
				int attributeCount = this._attributeCount;
				this.FixupElement();
				this.FixupAttributes(attributeCount);
				this.AnalyzeSpaceLang();
				this.AppendNamespaces();
				return;
			}
			if (nodeType == XmlNodeType.ProcessingInstruction)
			{
				this.AnalyzeProcessingInstruction();
				return;
			}
			if (nodeType != XmlNodeType.Comment)
			{
				return;
			}
			this.AnalyzeComment();
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x0016491C File Offset: 0x0016351C
		private int NewNamespace()
		{
			if (this._namespaceCount >= this._namespaceList.Count)
			{
				this._namespaceList.Add(new BuilderInfo());
			}
			int namespaceCount = this._namespaceCount;
			this._namespaceCount = namespaceCount + 1;
			return namespaceCount;
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x00164960 File Offset: 0x00163560
		private void DeclareNamespace(string nspace, string prefix)
		{
			int index = this.NewNamespace();
			BuilderInfo builderInfo = (BuilderInfo)this._namespaceList[index];
			if (prefix == this._atoms.Empty)
			{
				builderInfo.Initialize(this._atoms.Empty, this._atoms.Xmlns, this._atoms.XmlnsNamespace);
			}
			else
			{
				builderInfo.Initialize(this._atoms.Xmlns, prefix, this._atoms.XmlnsNamespace);
			}
			builderInfo.Depth = this._recordDepth;
			builderInfo.NodeType = XmlNodeType.Attribute;
			builderInfo.Value = nspace;
			this._scopeManager.PushNamespace(prefix, nspace);
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x00164A08 File Offset: 0x00163608
		private string DeclareNewNamespace(string nspace)
		{
			string text = this._scopeManager.GeneratePrefix("xp_{0}");
			this.DeclareNamespace(nspace, text);
			return text;
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x00164A30 File Offset: 0x00163630
		internal string GetPrefixForNamespace(string nspace)
		{
			string result = null;
			if (this._scopeManager.FindPrefix(nspace, out result))
			{
				return result;
			}
			return this.DeclareNewNamespace(nspace);
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x00164A58 File Offset: 0x00163658
		private static XmlSpace TranslateXmlSpace(string space)
		{
			if (space == "default")
			{
				return XmlSpace.Default;
			}
			if (space == "preserve")
			{
				return XmlSpace.Preserve;
			}
			return XmlSpace.None;
		}

		// Token: 0x04001A65 RID: 6757
		private int _outputState;

		// Token: 0x04001A66 RID: 6758
		private RecordBuilder _next;

		// Token: 0x04001A67 RID: 6759
		private readonly IRecordOutput _output;

		// Token: 0x04001A68 RID: 6760
		private readonly XmlNameTable _nameTable;

		// Token: 0x04001A69 RID: 6761
		private readonly OutKeywords _atoms;

		// Token: 0x04001A6A RID: 6762
		private readonly OutputScopeManager _scopeManager;

		// Token: 0x04001A6B RID: 6763
		private readonly BuilderInfo _mainNode = new BuilderInfo();

		// Token: 0x04001A6C RID: 6764
		private readonly ArrayList _attributeList = new ArrayList();

		// Token: 0x04001A6D RID: 6765
		private int _attributeCount;

		// Token: 0x04001A6E RID: 6766
		private readonly ArrayList _namespaceList = new ArrayList();

		// Token: 0x04001A6F RID: 6767
		private int _namespaceCount;

		// Token: 0x04001A70 RID: 6768
		private readonly BuilderInfo _dummy = new BuilderInfo();

		// Token: 0x04001A71 RID: 6769
		private BuilderInfo _currentInfo;

		// Token: 0x04001A72 RID: 6770
		private bool _popScope;

		// Token: 0x04001A73 RID: 6771
		private int _recordState;

		// Token: 0x04001A74 RID: 6772
		private int _recordDepth;
	}
}

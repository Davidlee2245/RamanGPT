using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml.XPath;
using System.Xml.Xsl.XsltOld.Debugger;
using MS.Internal.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000485 RID: 1157
	internal sealed class Processor : IXsltProcessor
	{
		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06002F09 RID: 12041 RVA: 0x0016233C File Offset: 0x00160F3C
		internal XPathNavigator Current
		{
			get
			{
				ActionFrame actionFrame = (ActionFrame)this._actionStack.Peek();
				if (actionFrame == null)
				{
					return null;
				}
				return actionFrame.Node;
			}
		}

		// Token: 0x17000CEA RID: 3306
		// (set) Token: 0x06002F0A RID: 12042 RVA: 0x00162365 File Offset: 0x00160F65
		internal Processor.ExecResult ExecutionResult
		{
			set
			{
				this._execResult = value;
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06002F0B RID: 12043 RVA: 0x0016236E File Offset: 0x00160F6E
		internal Stylesheet Stylesheet
		{
			get
			{
				return this._stylesheet;
			}
		}

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06002F0C RID: 12044 RVA: 0x00162376 File Offset: 0x00160F76
		internal XmlResolver Resolver
		{
			get
			{
				return this._resolver;
			}
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06002F0D RID: 12045 RVA: 0x0016237E File Offset: 0x00160F7E
		internal ArrayList SortArray
		{
			get
			{
				return this._sortArray;
			}
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06002F0E RID: 12046 RVA: 0x00162386 File Offset: 0x00160F86
		internal Key[] KeyList
		{
			get
			{
				return this._keyList;
			}
		}

		// Token: 0x06002F0F RID: 12047 RVA: 0x00162390 File Offset: 0x00160F90
		internal XPathNavigator GetNavigator(Uri ruri)
		{
			XPathNavigator xpathNavigator;
			if (this._documentCache != null)
			{
				xpathNavigator = (this._documentCache[ruri] as XPathNavigator);
				if (xpathNavigator != null)
				{
					return xpathNavigator.Clone();
				}
			}
			else
			{
				this._documentCache = new Hashtable();
			}
			object entity = this._resolver.GetEntity(ruri, null, null);
			if (entity is Stream)
			{
				xpathNavigator = ((IXPathNavigable)Compiler.LoadDocument(new XmlTextReaderImpl(ruri.ToString(), (Stream)entity)
				{
					XmlResolver = this._resolver
				})).CreateNavigator();
			}
			else
			{
				if (!(entity is XPathNavigator))
				{
					throw XsltException.Create(SR.Xslt_CantResolve, new string[]
					{
						ruri.ToString()
					});
				}
				xpathNavigator = (XPathNavigator)entity;
			}
			this._documentCache[ruri] = xpathNavigator.Clone();
			return xpathNavigator;
		}

		// Token: 0x06002F10 RID: 12048 RVA: 0x0016244F File Offset: 0x0016104F
		internal void AddSort(Sort sortinfo)
		{
			this._sortArray.Add(sortinfo);
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x0016245E File Offset: 0x0016105E
		internal void InitSortArray()
		{
			if (this._sortArray == null)
			{
				this._sortArray = new ArrayList();
				return;
			}
			this._sortArray.Clear();
		}

		// Token: 0x06002F12 RID: 12050 RVA: 0x00162480 File Offset: 0x00161080
		internal object GetGlobalParameter(XmlQualifiedName qname)
		{
			object obj = this._args.GetParam(qname.Name, qname.Namespace);
			if (obj == null)
			{
				return null;
			}
			if (!(obj is XPathNodeIterator) && !(obj is XPathNavigator) && !(obj is bool) && !(obj is double) && !(obj is string))
			{
				if (obj is short || obj is ushort || obj is int || obj is uint || obj is long || obj is ulong || obj is float || obj is decimal)
				{
					obj = XmlConvert.ToXPathDouble(obj);
				}
				else
				{
					obj = obj.ToString();
				}
			}
			return obj;
		}

		// Token: 0x06002F13 RID: 12051 RVA: 0x00162528 File Offset: 0x00161128
		internal object GetExtensionObject(string nsUri)
		{
			return this._args.GetExtensionObject(nsUri);
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x00162536 File Offset: 0x00161136
		internal object GetScriptObject(string nsUri)
		{
			return this._scriptExtensions[nsUri];
		}

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06002F15 RID: 12053 RVA: 0x00162544 File Offset: 0x00161144
		internal RootAction RootAction
		{
			get
			{
				return this._rootAction;
			}
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06002F16 RID: 12054 RVA: 0x0016254C File Offset: 0x0016114C
		internal XPathNavigator Document
		{
			get
			{
				return this._document;
			}
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x00162554 File Offset: 0x00161154
		internal StringBuilder GetSharedStringBuilder()
		{
			if (this._sharedStringBuilder == null)
			{
				this._sharedStringBuilder = new StringBuilder();
			}
			else
			{
				this._sharedStringBuilder.Length = 0;
			}
			return this._sharedStringBuilder;
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal void ReleaseSharedStringBuilder()
		{
		}

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06002F19 RID: 12057 RVA: 0x0016257D File Offset: 0x0016117D
		internal ArrayList NumberList
		{
			get
			{
				if (this._numberList == null)
				{
					this._numberList = new ArrayList();
				}
				return this._numberList;
			}
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06002F1A RID: 12058 RVA: 0x00162598 File Offset: 0x00161198
		internal IXsltDebugger Debugger
		{
			get
			{
				return this._debugger;
			}
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06002F1B RID: 12059 RVA: 0x001625A0 File Offset: 0x001611A0
		internal XsltOutput Output
		{
			get
			{
				return this._output;
			}
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x001625A8 File Offset: 0x001611A8
		public Processor(XPathNavigator doc, XsltArgumentList args, XmlResolver resolver, Stylesheet stylesheet, List<TheQuery> queryStore, RootAction rootAction, IXsltDebugger debugger)
		{
			this._stylesheet = stylesheet;
			this._queryStore = queryStore;
			this._rootAction = rootAction;
			this._queryList = new Query[queryStore.Count];
			for (int i = 0; i < queryStore.Count; i++)
			{
				this._queryList[i] = Query.Clone(queryStore[i].CompiledQuery.QueryTree);
			}
			this._xsm = new StateMachine();
			this._document = doc;
			this._builder = null;
			this._actionStack = new HWStack(10);
			this._output = this._rootAction.Output;
			this._resolver = (resolver ?? XmlNullResolver.Singleton);
			this._args = (args ?? new XsltArgumentList());
			this._debugger = debugger;
			if (this._debugger != null)
			{
				this._debuggerStack = new HWStack(10, 1000);
				this._templateLookup = new TemplateLookupActionDbg();
			}
			if (this._rootAction.KeyList != null)
			{
				this._keyList = new Key[this._rootAction.KeyList.Count];
				for (int j = 0; j < this._keyList.Length; j++)
				{
					this._keyList[j] = this._rootAction.KeyList[j].Clone();
				}
			}
			this._scriptExtensions = new Hashtable(this._stylesheet.ScriptObjectTypes.Count);
			foreach (object obj in this._stylesheet.ScriptObjectTypes)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				if (this.GetExtensionObject(text) != null)
				{
					throw XsltException.Create(SR.Xslt_ScriptDub, new string[]
					{
						text
					});
				}
				this._scriptExtensions.Add(text, Activator.CreateInstance((Type)dictionaryEntry.Value, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, null, null));
			}
			this.PushActionFrame(this._rootAction, null);
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x001627D0 File Offset: 0x001613D0
		public ReaderOutput StartReader()
		{
			ReaderOutput readerOutput = new ReaderOutput(this);
			this._builder = new RecordBuilder(readerOutput, this._nameTable);
			return readerOutput;
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x001627F8 File Offset: 0x001613F8
		public void Execute(Stream stream)
		{
			IRecordOutput output = null;
			switch (this._output.Method)
			{
			case XsltOutput.OutputMethod.Xml:
			case XsltOutput.OutputMethod.Html:
			case XsltOutput.OutputMethod.Other:
			case XsltOutput.OutputMethod.Unknown:
				output = new TextOutput(this, stream);
				break;
			case XsltOutput.OutputMethod.Text:
				output = new TextOnlyOutput(this, stream);
				break;
			}
			this._builder = new RecordBuilder(output, this._nameTable);
			this.Execute();
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x0016285C File Offset: 0x0016145C
		public void Execute(TextWriter writer)
		{
			IRecordOutput output = null;
			switch (this._output.Method)
			{
			case XsltOutput.OutputMethod.Xml:
			case XsltOutput.OutputMethod.Html:
			case XsltOutput.OutputMethod.Other:
			case XsltOutput.OutputMethod.Unknown:
				output = new TextOutput(this, writer);
				break;
			case XsltOutput.OutputMethod.Text:
				output = new TextOnlyOutput(this, writer);
				break;
			}
			this._builder = new RecordBuilder(output, this._nameTable);
			this.Execute();
		}

		// Token: 0x06002F20 RID: 12064 RVA: 0x001628BD File Offset: 0x001614BD
		public void Execute(XmlWriter writer)
		{
			this._builder = new RecordBuilder(new WriterOutput(this, writer), this._nameTable);
			this.Execute();
		}

		// Token: 0x06002F21 RID: 12065 RVA: 0x001628E0 File Offset: 0x001614E0
		internal void Execute()
		{
			while (this._execResult == Processor.ExecResult.Continue)
			{
				ActionFrame actionFrame = (ActionFrame)this._actionStack.Peek();
				if (actionFrame == null)
				{
					this._builder.TheEnd();
					this.ExecutionResult = Processor.ExecResult.Done;
					break;
				}
				if (actionFrame.Execute(this))
				{
					this._actionStack.Pop();
				}
			}
			if (this._execResult == Processor.ExecResult.Interrupt)
			{
				this._execResult = Processor.ExecResult.Continue;
			}
		}

		// Token: 0x06002F22 RID: 12066 RVA: 0x00162944 File Offset: 0x00161544
		internal ActionFrame PushNewFrame()
		{
			ActionFrame actionFrame = (ActionFrame)this._actionStack.Peek();
			ActionFrame actionFrame2 = (ActionFrame)this._actionStack.Push();
			if (actionFrame2 == null)
			{
				actionFrame2 = new ActionFrame();
				this._actionStack.AddToTop(actionFrame2);
			}
			if (actionFrame != null)
			{
				actionFrame2.Inherit(actionFrame);
			}
			return actionFrame2;
		}

		// Token: 0x06002F23 RID: 12067 RVA: 0x00162994 File Offset: 0x00161594
		internal void PushActionFrame(Action action, XPathNodeIterator nodeSet)
		{
			ActionFrame actionFrame = this.PushNewFrame();
			actionFrame.Init(action, nodeSet);
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x001629B0 File Offset: 0x001615B0
		internal void PushActionFrame(ActionFrame container)
		{
			this.PushActionFrame(container, container.NodeSet);
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x001629C0 File Offset: 0x001615C0
		internal void PushActionFrame(ActionFrame container, XPathNodeIterator nodeSet)
		{
			ActionFrame actionFrame = this.PushNewFrame();
			actionFrame.Init(container, nodeSet);
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x001629DC File Offset: 0x001615DC
		internal void PushTemplateLookup(XPathNodeIterator nodeSet, XmlQualifiedName mode, Stylesheet importsOf)
		{
			this._templateLookup.Initialize(mode, importsOf);
			this.PushActionFrame(this._templateLookup, nodeSet);
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x001629F8 File Offset: 0x001615F8
		internal string GetQueryExpression(int key)
		{
			return this._queryStore[key].CompiledQuery.Expression;
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x00162A10 File Offset: 0x00161610
		internal Query GetCompiledQuery(int key)
		{
			TheQuery theQuery = this._queryStore[key];
			theQuery.CompiledQuery.CheckErrors();
			Query query = Query.Clone(this._queryList[key]);
			query.SetXsltContext(new XsltCompileContext(theQuery._ScopeManager, this));
			return query;
		}

		// Token: 0x06002F29 RID: 12073 RVA: 0x00162A56 File Offset: 0x00161656
		internal Query GetValueQuery(int key)
		{
			return this.GetValueQuery(key, null);
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x00162A60 File Offset: 0x00161660
		internal Query GetValueQuery(int key, XsltCompileContext context)
		{
			TheQuery theQuery = this._queryStore[key];
			theQuery.CompiledQuery.CheckErrors();
			Query query = this._queryList[key];
			if (context == null)
			{
				context = new XsltCompileContext(theQuery._ScopeManager, this);
			}
			else
			{
				context.Reinitialize(theQuery._ScopeManager, this);
			}
			query.SetXsltContext(context);
			return query;
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x00162AB6 File Offset: 0x001616B6
		private XsltCompileContext GetValueOfContext()
		{
			if (this._valueOfContext == null)
			{
				this._valueOfContext = new XsltCompileContext();
			}
			return this._valueOfContext;
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x00162AD1 File Offset: 0x001616D1
		private XsltCompileContext GetMatchesContext()
		{
			if (this._matchesContext == null)
			{
				this._matchesContext = new XsltCompileContext();
			}
			return this._matchesContext;
		}

		// Token: 0x06002F2D RID: 12077 RVA: 0x00162AEC File Offset: 0x001616EC
		internal string ValueOf(ActionFrame context, int key)
		{
			Query valueQuery = this.GetValueQuery(key, this.GetValueOfContext());
			object obj = valueQuery.Evaluate(context.NodeSet);
			string result;
			if (obj is XPathNodeIterator)
			{
				XPathNavigator xpathNavigator = valueQuery.Advance();
				result = ((xpathNavigator != null) ? this.ValueOf(xpathNavigator) : string.Empty);
			}
			else
			{
				result = XmlConvert.ToXPathString(obj);
			}
			return result;
		}

		// Token: 0x06002F2E RID: 12078 RVA: 0x00162B40 File Offset: 0x00161740
		internal string ValueOf(XPathNavigator n)
		{
			if (this._stylesheet.Whitespace && n.NodeType == XPathNodeType.Element)
			{
				StringBuilder sharedStringBuilder = this.GetSharedStringBuilder();
				this.ElementValueWithoutWS(n, sharedStringBuilder);
				this.ReleaseSharedStringBuilder();
				return sharedStringBuilder.ToString();
			}
			return n.Value;
		}

		// Token: 0x06002F2F RID: 12079 RVA: 0x00162B88 File Offset: 0x00161788
		private void ElementValueWithoutWS(XPathNavigator nav, StringBuilder builder)
		{
			bool flag = this.Stylesheet.PreserveWhiteSpace(this, nav);
			if (nav.MoveToFirstChild())
			{
				do
				{
					switch (nav.NodeType)
					{
					case XPathNodeType.Element:
						this.ElementValueWithoutWS(nav, builder);
						break;
					case XPathNodeType.Text:
					case XPathNodeType.SignificantWhitespace:
						builder.Append(nav.Value);
						break;
					case XPathNodeType.Whitespace:
						if (flag)
						{
							builder.Append(nav.Value);
						}
						break;
					}
				}
				while (nav.MoveToNext());
				nav.MoveToParent();
			}
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x00162C0C File Offset: 0x0016180C
		internal XPathNodeIterator StartQuery(XPathNodeIterator context, int key)
		{
			Query compiledQuery = this.GetCompiledQuery(key);
			object obj = compiledQuery.Evaluate(context);
			if (obj is XPathNodeIterator)
			{
				return new XPathSelectionIterator(context.Current, compiledQuery);
			}
			throw XsltException.Create(SR.XPath_NodeSetExpected, Array.Empty<string>());
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x00162C4D File Offset: 0x0016184D
		internal object Evaluate(ActionFrame context, int key)
		{
			return this.GetValueQuery(key).Evaluate(context.NodeSet);
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x00162C64 File Offset: 0x00161864
		internal object RunQuery(ActionFrame context, int key)
		{
			Query compiledQuery = this.GetCompiledQuery(key);
			object obj = compiledQuery.Evaluate(context.NodeSet);
			XPathNodeIterator xpathNodeIterator = obj as XPathNodeIterator;
			if (xpathNodeIterator != null)
			{
				return new XPathArrayIterator(xpathNodeIterator);
			}
			return obj;
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x00162C98 File Offset: 0x00161898
		internal string EvaluateString(ActionFrame context, int key)
		{
			object obj = this.Evaluate(context, key);
			string text = null;
			if (obj != null)
			{
				text = XmlConvert.ToXPathString(obj);
			}
			if (text == null)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x00162CC4 File Offset: 0x001618C4
		internal bool EvaluateBoolean(ActionFrame context, int key)
		{
			object obj = this.Evaluate(context, key);
			if (obj == null)
			{
				return false;
			}
			XPathNavigator xpathNavigator = obj as XPathNavigator;
			if (xpathNavigator == null)
			{
				return Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
			}
			return Convert.ToBoolean(xpathNavigator.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x00162D08 File Offset: 0x00161908
		internal bool Matches(XPathNavigator context, int key)
		{
			Query valueQuery = this.GetValueQuery(key, this.GetMatchesContext());
			bool result;
			try
			{
				bool flag = valueQuery.MatchNode(context) != null;
				result = flag;
			}
			catch (XPathException)
			{
				throw XsltException.Create(SR.Xslt_InvalidPattern, new string[]
				{
					this.GetQueryExpression(key)
				});
			}
			return result;
		}

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06002F36 RID: 12086 RVA: 0x00162D60 File Offset: 0x00161960
		internal XmlNameTable NameTable
		{
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06002F37 RID: 12087 RVA: 0x00162D68 File Offset: 0x00161968
		internal bool CanContinue
		{
			get
			{
				return this._execResult == Processor.ExecResult.Continue;
			}
		}

		// Token: 0x06002F38 RID: 12088 RVA: 0x00162D73 File Offset: 0x00161973
		internal void ResetOutput()
		{
			this._builder.Reset();
		}

		// Token: 0x06002F39 RID: 12089 RVA: 0x00162D80 File Offset: 0x00161980
		internal bool BeginEvent(XPathNodeType nodeType, string prefix, string name, string nspace, bool empty)
		{
			return this.BeginEvent(nodeType, prefix, name, nspace, empty, null, true);
		}

		// Token: 0x06002F3A RID: 12090 RVA: 0x00162D94 File Offset: 0x00161994
		internal bool BeginEvent(XPathNodeType nodeType, string prefix, string name, string nspace, bool empty, object htmlProps, bool search)
		{
			int num = this._xsm.BeginOutlook(nodeType);
			if (this._ignoreLevel > 0 || num == 16)
			{
				this._ignoreLevel++;
				return true;
			}
			switch (this._builder.BeginEvent(num, nodeType, prefix, name, nspace, empty, htmlProps, search))
			{
			case Processor.OutputResult.Continue:
				this._xsm.Begin(nodeType);
				return true;
			case Processor.OutputResult.Interrupt:
				this._xsm.Begin(nodeType);
				this.ExecutionResult = Processor.ExecResult.Interrupt;
				return true;
			case Processor.OutputResult.Overflow:
				this.ExecutionResult = Processor.ExecResult.Interrupt;
				return false;
			case Processor.OutputResult.Error:
				this._ignoreLevel++;
				return true;
			case Processor.OutputResult.Ignore:
				return true;
			default:
				return true;
			}
		}

		// Token: 0x06002F3B RID: 12091 RVA: 0x00162E41 File Offset: 0x00161A41
		internal bool TextEvent(string text)
		{
			return this.TextEvent(text, false);
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x00162E4C File Offset: 0x00161A4C
		internal bool TextEvent(string text, bool disableOutputEscaping)
		{
			if (this._ignoreLevel > 0)
			{
				return true;
			}
			int state = this._xsm.BeginOutlook(XPathNodeType.Text);
			switch (this._builder.TextEvent(state, text, disableOutputEscaping))
			{
			case Processor.OutputResult.Continue:
				this._xsm.Begin(XPathNodeType.Text);
				return true;
			case Processor.OutputResult.Interrupt:
				this._xsm.Begin(XPathNodeType.Text);
				this.ExecutionResult = Processor.ExecResult.Interrupt;
				return true;
			case Processor.OutputResult.Overflow:
				this.ExecutionResult = Processor.ExecResult.Interrupt;
				return false;
			case Processor.OutputResult.Error:
			case Processor.OutputResult.Ignore:
				return true;
			default:
				return true;
			}
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x00162ED0 File Offset: 0x00161AD0
		internal bool EndEvent(XPathNodeType nodeType)
		{
			if (this._ignoreLevel > 0)
			{
				this._ignoreLevel--;
				return true;
			}
			int state = this._xsm.EndOutlook(nodeType);
			switch (this._builder.EndEvent(state, nodeType))
			{
			case Processor.OutputResult.Continue:
				this._xsm.End(nodeType);
				return true;
			case Processor.OutputResult.Interrupt:
				this._xsm.End(nodeType);
				this.ExecutionResult = Processor.ExecResult.Interrupt;
				return true;
			case Processor.OutputResult.Overflow:
				this.ExecutionResult = Processor.ExecResult.Interrupt;
				return false;
			}
			return true;
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x00162F5C File Offset: 0x00161B5C
		internal bool CopyBeginEvent(XPathNavigator node, bool emptyflag)
		{
			switch (node.NodeType)
			{
			case XPathNodeType.Element:
			case XPathNodeType.Attribute:
			case XPathNodeType.ProcessingInstruction:
			case XPathNodeType.Comment:
				return this.BeginEvent(node.NodeType, node.Prefix, node.LocalName, node.NamespaceURI, emptyflag);
			case XPathNodeType.Namespace:
				return this.BeginEvent(XPathNodeType.Namespace, null, node.LocalName, node.Value, false);
			}
			return true;
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x00162FD8 File Offset: 0x00161BD8
		internal bool CopyTextEvent(XPathNavigator node)
		{
			switch (node.NodeType)
			{
			case XPathNodeType.Attribute:
			case XPathNodeType.Text:
			case XPathNodeType.SignificantWhitespace:
			case XPathNodeType.Whitespace:
			case XPathNodeType.ProcessingInstruction:
			case XPathNodeType.Comment:
			{
				string value = node.Value;
				return this.TextEvent(value);
			}
			}
			return true;
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x0016302C File Offset: 0x00161C2C
		internal bool CopyEndEvent(XPathNavigator node)
		{
			switch (node.NodeType)
			{
			case XPathNodeType.Element:
			case XPathNodeType.Attribute:
			case XPathNodeType.Namespace:
			case XPathNodeType.ProcessingInstruction:
			case XPathNodeType.Comment:
				return this.EndEvent(node.NodeType);
			}
			return true;
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x00163080 File Offset: 0x00161C80
		internal static bool IsRoot(XPathNavigator navigator)
		{
			if (navigator.NodeType == XPathNodeType.Root)
			{
				return true;
			}
			if (navigator.NodeType == XPathNodeType.Element)
			{
				XPathNavigator xpathNavigator = navigator.Clone();
				xpathNavigator.MoveToRoot();
				return xpathNavigator.IsSamePosition(navigator);
			}
			return false;
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x001630B8 File Offset: 0x00161CB8
		internal void PushOutput(IRecordOutput output)
		{
			this._builder.OutputState = this._xsm.State;
			RecordBuilder builder = this._builder;
			this._builder = new RecordBuilder(output, this._nameTable);
			this._builder.Next = builder;
			this._xsm.Reset();
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x0016310C File Offset: 0x00161D0C
		internal IRecordOutput PopOutput()
		{
			RecordBuilder builder = this._builder;
			this._builder = builder.Next;
			this._xsm.State = this._builder.OutputState;
			builder.TheEnd();
			return builder.Output;
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x0016314E File Offset: 0x00161D4E
		internal bool SetDefaultOutput(XsltOutput.OutputMethod method)
		{
			if (this.Output.Method != method)
			{
				this._output = this._output.CreateDerivedOutput(method);
				return true;
			}
			return false;
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x00163174 File Offset: 0x00161D74
		internal object GetVariableValue(VariableAction variable)
		{
			int varKey = variable.VarKey;
			if (!variable.IsGlobal)
			{
				return ((ActionFrame)this._actionStack.Peek()).GetVariable(varKey);
			}
			ActionFrame actionFrame = (ActionFrame)this._actionStack[0];
			object variable2 = actionFrame.GetVariable(varKey);
			if (variable2 == VariableAction.BeingComputedMark)
			{
				throw XsltException.Create(SR.Xslt_CircularReference, new string[]
				{
					variable.NameStr
				});
			}
			if (variable2 != null)
			{
				return variable2;
			}
			int length = this._actionStack.Length;
			ActionFrame actionFrame2 = this.PushNewFrame();
			actionFrame2.Inherit(actionFrame);
			actionFrame2.Init(variable, actionFrame.NodeSet);
			do
			{
				bool flag = ((ActionFrame)this._actionStack.Peek()).Execute(this);
				if (flag)
				{
					this._actionStack.Pop();
				}
			}
			while (length < this._actionStack.Length);
			return actionFrame.GetVariable(varKey);
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x00163254 File Offset: 0x00161E54
		internal void SetParameter(XmlQualifiedName name, object value)
		{
			ActionFrame actionFrame = (ActionFrame)this._actionStack[this._actionStack.Length - 2];
			actionFrame.SetParameter(name, value);
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x00163288 File Offset: 0x00161E88
		internal void ResetParams()
		{
			ActionFrame actionFrame = (ActionFrame)this._actionStack[this._actionStack.Length - 1];
			actionFrame.ResetParams();
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x001632BC File Offset: 0x00161EBC
		internal object GetParameter(XmlQualifiedName name)
		{
			ActionFrame actionFrame = (ActionFrame)this._actionStack[this._actionStack.Length - 3];
			return actionFrame.GetParameter(name);
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x001632EE File Offset: 0x00161EEE
		internal void PopDebuggerStack()
		{
			this._debuggerStack.Pop();
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x001632FC File Offset: 0x00161EFC
		internal XmlQualifiedName GetPreviousMode()
		{
			return ((Processor.DebuggerFrame)this._debuggerStack[this._debuggerStack.Length - 2]).currentMode;
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x00163320 File Offset: 0x00161F20
		internal void SetCurrentMode(XmlQualifiedName mode)
		{
			((Processor.DebuggerFrame)this._debuggerStack[this._debuggerStack.Length - 1]).currentMode = mode;
		}

		// Token: 0x04001A30 RID: 6704
		private Processor.ExecResult _execResult;

		// Token: 0x04001A31 RID: 6705
		private readonly Stylesheet _stylesheet;

		// Token: 0x04001A32 RID: 6706
		private readonly RootAction _rootAction;

		// Token: 0x04001A33 RID: 6707
		private readonly Key[] _keyList;

		// Token: 0x04001A34 RID: 6708
		private readonly List<TheQuery> _queryStore;

		// Token: 0x04001A35 RID: 6709
		private readonly XPathNavigator _document;

		// Token: 0x04001A36 RID: 6710
		private readonly HWStack _actionStack;

		// Token: 0x04001A37 RID: 6711
		private readonly HWStack _debuggerStack;

		// Token: 0x04001A38 RID: 6712
		private StringBuilder _sharedStringBuilder;

		// Token: 0x04001A39 RID: 6713
		private int _ignoreLevel;

		// Token: 0x04001A3A RID: 6714
		private readonly StateMachine _xsm;

		// Token: 0x04001A3B RID: 6715
		private RecordBuilder _builder;

		// Token: 0x04001A3C RID: 6716
		private XsltOutput _output;

		// Token: 0x04001A3D RID: 6717
		private readonly XmlNameTable _nameTable = new NameTable();

		// Token: 0x04001A3E RID: 6718
		private readonly XmlResolver _resolver;

		// Token: 0x04001A3F RID: 6719
		private readonly XsltArgumentList _args;

		// Token: 0x04001A40 RID: 6720
		private readonly Hashtable _scriptExtensions;

		// Token: 0x04001A41 RID: 6721
		private ArrayList _numberList;

		// Token: 0x04001A42 RID: 6722
		private readonly TemplateLookupAction _templateLookup = new TemplateLookupAction();

		// Token: 0x04001A43 RID: 6723
		private readonly IXsltDebugger _debugger;

		// Token: 0x04001A44 RID: 6724
		private readonly Query[] _queryList;

		// Token: 0x04001A45 RID: 6725
		private ArrayList _sortArray;

		// Token: 0x04001A46 RID: 6726
		private Hashtable _documentCache;

		// Token: 0x04001A47 RID: 6727
		private XsltCompileContext _valueOfContext;

		// Token: 0x04001A48 RID: 6728
		private XsltCompileContext _matchesContext;

		// Token: 0x02000486 RID: 1158
		internal enum ExecResult
		{
			// Token: 0x04001A4A RID: 6730
			Continue,
			// Token: 0x04001A4B RID: 6731
			Interrupt,
			// Token: 0x04001A4C RID: 6732
			Done
		}

		// Token: 0x02000487 RID: 1159
		internal enum OutputResult
		{
			// Token: 0x04001A4E RID: 6734
			Continue,
			// Token: 0x04001A4F RID: 6735
			Interrupt,
			// Token: 0x04001A50 RID: 6736
			Overflow,
			// Token: 0x04001A51 RID: 6737
			Error,
			// Token: 0x04001A52 RID: 6738
			Ignore
		}

		// Token: 0x02000488 RID: 1160
		internal class DebuggerFrame
		{
			// Token: 0x04001A53 RID: 6739
			internal XmlQualifiedName currentMode;
		}
	}
}

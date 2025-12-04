using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.Runtime;
using System.Xml.Xsl.XPath;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000421 RID: 1057
	internal class QilGenerator : IErrorHelper, IXPathEnvironment, IFocus
	{
		// Token: 0x06002B02 RID: 11010 RVA: 0x0014A2FE File Offset: 0x00148EFE
		public static QilExpression CompileStylesheet(Compiler compiler)
		{
			return new QilGenerator(compiler.IsDebug).Compile(compiler);
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x0014A314 File Offset: 0x00148F14
		private QilGenerator(bool debug)
		{
			this._scope = new CompilerScopeManager<QilIterator>();
			this._outputScope = new OutputScopeManager();
			this._prefixesInUse = new HybridDictionary();
			this._f = new XsltQilFactory(new QilFactory(), debug);
			this._xpathBuilder = new XPathBuilder(this);
			this._xpathParser = new XPathParser<QilNode>();
			this._ptrnBuilder = new XPathPatternBuilder(this);
			this._ptrnParser = new XPathPatternParser();
			this._refReplacer = new ReferenceReplacer(this._f.BaseFactory);
			this._invkGen = new InvokeGenerator(this._f, debug);
			this._matcherBuilder = new MatcherBuilder(this._f, this._refReplacer, this._invkGen);
			this._singlFocus = new SingletonFocus(this._f);
			this._funcFocus = default(FunctionFocus);
			this._curLoop = new LoopFocus(this._f);
			this._strConcat = new QilStrConcatenator(this._f);
			this._varHelper = new QilGenerator.VariableHelper(this._f);
			this._elementOrDocumentType = XmlQueryTypeFactory.DocumentOrElement;
			this._textOrAttributeType = XmlQueryTypeFactory.NodeChoice(XmlNodeKindFlags.Attribute | XmlNodeKindFlags.Text);
			this._nameCurrent = this._f.QName("current", "urn:schemas-microsoft-com:xslt-debug");
			this._namePosition = this._f.QName("position", "urn:schemas-microsoft-com:xslt-debug");
			this._nameLast = this._f.QName("last", "urn:schemas-microsoft-com:xslt-debug");
			this._nameNamespaces = this._f.QName("namespaces", "urn:schemas-microsoft-com:xslt-debug");
			this._nameInit = this._f.QName("init", "urn:schemas-microsoft-com:xslt-debug");
			this._formatterCnt = 0;
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06002B04 RID: 11012 RVA: 0x0014A4E2 File Offset: 0x001490E2
		private bool IsDebug
		{
			get
			{
				return this._compiler.IsDebug;
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06002B05 RID: 11013 RVA: 0x0014A4EF File Offset: 0x001490EF
		private bool EvaluateFuncCalls
		{
			get
			{
				return !this.IsDebug;
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06002B06 RID: 11014 RVA: 0x0014A4EF File Offset: 0x001490EF
		private bool InferXPathTypes
		{
			get
			{
				return !this.IsDebug;
			}
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x0014A4FC File Offset: 0x001490FC
		private QilExpression Compile(Compiler compiler)
		{
			this._compiler = compiler;
			this._functions = this._f.FunctionList();
			this._extPars = this._f.GlobalParameterList();
			this._gloVars = this._f.GlobalVariableList();
			this._nsVars = this._f.GlobalVariableList();
			new XslAstRewriter().Rewrite(compiler);
			if (!this.IsDebug)
			{
				new XslAstAnalyzer().Analyze(compiler);
			}
			this.CreateGlobalVarPars();
			try
			{
				this.CompileKeys();
				this.CompileAndSortMatches(compiler.Root.Imports[0]);
				this.PrecompileProtoTemplatesHeaders();
				this.CompileGlobalVariables();
				foreach (ProtoTemplate tmpl in compiler.AllTemplates)
				{
					this.CompileProtoTemplate(tmpl);
				}
			}
			catch (XslLoadException ex)
			{
				ex.SetSourceLineInfo(this._lastScope.SourceLine);
				throw;
			}
			catch (Exception ex2)
			{
				if (!XmlException.IsCatchableException(ex2))
				{
					throw;
				}
				throw new XslLoadException(ex2, this._lastScope.SourceLine);
			}
			this.CompileInitializationCode();
			QilNode root = this.CompileRootExpression(compiler.StartApplyTemplates);
			foreach (ProtoTemplate protoTemplate in compiler.AllTemplates)
			{
				foreach (QilNode qilNode in protoTemplate.Function.Arguments)
				{
					QilParameter qilParameter = (QilParameter)qilNode;
					if (!this.IsDebug || qilParameter.Name.Equals(this._nameNamespaces))
					{
						qilParameter.DefaultValue = null;
					}
				}
			}
			Dictionary<string, Type> scriptClasses = compiler.Scripts.ScriptClasses;
			List<EarlyBoundInfo> list = new List<EarlyBoundInfo>(scriptClasses.Count);
			foreach (KeyValuePair<string, Type> keyValuePair in scriptClasses)
			{
				if (keyValuePair.Value != null)
				{
					list.Add(new EarlyBoundInfo(keyValuePair.Key, keyValuePair.Value));
				}
			}
			QilExpression qilExpression = this._f.QilExpression(root, this._f.BaseFactory);
			qilExpression.EarlyBoundTypes = list;
			qilExpression.FunctionList = this._functions;
			qilExpression.GlobalParameterList = this._extPars;
			qilExpression.GlobalVariableList = this._gloVars;
			qilExpression.WhitespaceRules = compiler.WhitespaceRules;
			qilExpression.IsDebug = this.IsDebug;
			qilExpression.DefaultWriterSettings = compiler.Output.Settings;
			QilDepthChecker.Check(qilExpression);
			return qilExpression;
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x0014A7DC File Offset: 0x001493DC
		private QilNode InvokeOnCurrentNodeChanged()
		{
			return this._f.Loop(this._f.Let(this._f.InvokeOnCurrentNodeChanged(this._curLoop.GetCurrent())), this._f.Sequence());
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x0014A824 File Offset: 0x00149424
		private void CompileInitializationCode()
		{
			QilNode qilNode = this._f.Int32(0);
			if (this._formatNumberDynamicUsed || this.IsDebug)
			{
				bool flag = false;
				foreach (DecimalFormatDecl decimalFormatDecl in this._compiler.DecimalFormats)
				{
					qilNode = this._f.Add(qilNode, this._f.InvokeRegisterDecimalFormat(decimalFormatDecl));
					flag |= (decimalFormatDecl.Name == DecimalFormatDecl.Default.Name);
				}
				if (!flag)
				{
					qilNode = this._f.Add(qilNode, this._f.InvokeRegisterDecimalFormat(DecimalFormatDecl.Default));
				}
			}
			foreach (string nsUri in this._compiler.Scripts.ScriptClasses.Keys)
			{
				qilNode = this._f.Add(qilNode, this._f.InvokeCheckScriptNamespace(nsUri));
			}
			if (qilNode.NodeType == QilNodeType.Add)
			{
				QilFunction qilFunction = this._f.Function(this._f.FormalParameterList(), qilNode, this._f.True());
				qilFunction.DebugName = "Init";
				this._functions.Add(qilFunction);
				QilNode qilNode2 = this._f.Invoke(qilFunction, this._f.ActualParameterList());
				if (this.IsDebug)
				{
					qilNode2 = this._f.TypeAssert(qilNode2, XmlQueryTypeFactory.ItemS);
				}
				QilIterator qilIterator = this._f.Let(qilNode2);
				qilIterator.DebugName = this._nameInit.ToString();
				this._gloVars.Insert(0, qilIterator);
			}
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x0014A9F8 File Offset: 0x001495F8
		private QilNode CompileRootExpression(XslNode applyTmpls)
		{
			this._singlFocus.SetFocus(SingletonFocusType.InitialContextNode);
			QilNode child = this.GenerateApply(this._compiler.Root, applyTmpls);
			this._singlFocus.SetFocus(null);
			return this._f.DocumentCtor(child);
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x0014AA3C File Offset: 0x0014963C
		private QilList EnterScope(XslNode node)
		{
			this._lastScope = node;
			this._xslVersion = node.XslVersion;
			if (this._scope.EnterScope(node.Namespaces))
			{
				return this.BuildDebuggerNamespaces();
			}
			return null;
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x0014AA6C File Offset: 0x0014966C
		private void ExitScope()
		{
			this._scope.ExitScope();
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x0014AA7C File Offset: 0x0014967C
		private QilList BuildDebuggerNamespaces()
		{
			if (this.IsDebug)
			{
				QilList qilList = this._f.BaseFactory.Sequence();
				foreach (CompilerScopeManager<QilIterator>.ScopeRecord scopeRecord in this._scope)
				{
					qilList.Add(this._f.NamespaceDecl(this._f.String(scopeRecord.ncName), this._f.String(scopeRecord.nsUri)));
				}
				return qilList;
			}
			return null;
		}

		// Token: 0x06002B0E RID: 11022 RVA: 0x0014AAF7 File Offset: 0x001496F7
		private QilNode GetCurrentNode()
		{
			if (this._curLoop.IsFocusSet)
			{
				return this._curLoop.GetCurrent();
			}
			if (this._funcFocus.IsFocusSet)
			{
				return this._funcFocus.GetCurrent();
			}
			return this._singlFocus.GetCurrent();
		}

		// Token: 0x06002B0F RID: 11023 RVA: 0x0014AB36 File Offset: 0x00149736
		private QilNode GetCurrentPosition()
		{
			if (this._curLoop.IsFocusSet)
			{
				return this._curLoop.GetPosition();
			}
			if (this._funcFocus.IsFocusSet)
			{
				return this._funcFocus.GetPosition();
			}
			return this._singlFocus.GetPosition();
		}

		// Token: 0x06002B10 RID: 11024 RVA: 0x0014AB75 File Offset: 0x00149775
		private QilNode GetLastPosition()
		{
			if (this._curLoop.IsFocusSet)
			{
				return this._curLoop.GetLast();
			}
			if (this._funcFocus.IsFocusSet)
			{
				return this._funcFocus.GetLast();
			}
			return this._singlFocus.GetLast();
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x0014ABB4 File Offset: 0x001497B4
		private XmlQueryType ChooseBestType(VarPar var)
		{
			if (this.IsDebug || !this.InferXPathTypes)
			{
				return XmlQueryTypeFactory.ItemS;
			}
			XslFlags xslFlags = var.Flags & XslFlags.TypeFilter;
			if (xslFlags <= (XslFlags.Node | XslFlags.Nodeset))
			{
				if (xslFlags <= XslFlags.Node)
				{
					switch (xslFlags)
					{
					case XslFlags.String:
						return XmlQueryTypeFactory.StringX;
					case XslFlags.Number:
						return XmlQueryTypeFactory.DoubleX;
					case XslFlags.String | XslFlags.Number:
						break;
					case XslFlags.Boolean:
						return XmlQueryTypeFactory.BooleanX;
					default:
						if (xslFlags == XslFlags.Node)
						{
							return XmlQueryTypeFactory.NodeNotRtf;
						}
						break;
					}
				}
				else
				{
					if (xslFlags == XslFlags.Nodeset)
					{
						return XmlQueryTypeFactory.NodeNotRtfS;
					}
					if (xslFlags == (XslFlags.Node | XslFlags.Nodeset))
					{
						return XmlQueryTypeFactory.NodeNotRtfS;
					}
				}
			}
			else if (xslFlags <= (XslFlags.Node | XslFlags.Rtf))
			{
				if (xslFlags == XslFlags.Rtf)
				{
					return XmlQueryTypeFactory.Node;
				}
				if (xslFlags == (XslFlags.Node | XslFlags.Rtf))
				{
					return XmlQueryTypeFactory.Node;
				}
			}
			else
			{
				if (xslFlags == (XslFlags.Nodeset | XslFlags.Rtf))
				{
					return XmlQueryTypeFactory.NodeS;
				}
				if (xslFlags == (XslFlags.Node | XslFlags.Nodeset | XslFlags.Rtf))
				{
					return XmlQueryTypeFactory.NodeS;
				}
			}
			return XmlQueryTypeFactory.ItemS;
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x0014AC74 File Offset: 0x00149874
		private QilIterator GetNsVar(QilList nsList)
		{
			foreach (QilNode qilNode in this._nsVars)
			{
				QilIterator qilIterator = (QilIterator)qilNode;
				QilList qilList = (QilList)qilIterator.Binding;
				if (qilList.Count == nsList.Count)
				{
					bool flag = true;
					for (int i = 0; i < nsList.Count; i++)
					{
						if (((QilLiteral)((QilBinary)nsList[i]).Right).Value != ((QilLiteral)((QilBinary)qilList[i]).Right).Value || ((QilLiteral)((QilBinary)nsList[i]).Left).Value != ((QilLiteral)((QilBinary)qilList[i]).Left).Value)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						return qilIterator;
					}
				}
			}
			QilIterator qilIterator2 = this._f.Let(nsList);
			qilIterator2.DebugName = this._f.QName("ns" + this._nsVars.Count.ToString(), "urn:schemas-microsoft-com:xslt-debug").ToString();
			this._gloVars.Add(qilIterator2);
			this._nsVars.Add(qilIterator2);
			return qilIterator2;
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x0014ADE4 File Offset: 0x001499E4
		private void PrecompileProtoTemplatesHeaders()
		{
			List<VarPar> list = null;
			Dictionary<VarPar, Template> dictionary = null;
			Dictionary<VarPar, QilFunction> dictionary2 = null;
			foreach (ProtoTemplate protoTemplate in this._compiler.AllTemplates)
			{
				QilList qilList = this._f.FormalParameterList();
				XslFlags xslFlags = (!this.IsDebug) ? protoTemplate.Flags : XslFlags.FocusFilter;
				QilList qilList2 = this.EnterScope(protoTemplate);
				if ((xslFlags & XslFlags.Current) != XslFlags.None)
				{
					qilList.Add(this.CreateXslParam(this.CloneName(this._nameCurrent), XmlQueryTypeFactory.NodeNotRtf));
				}
				if ((xslFlags & XslFlags.Position) != XslFlags.None)
				{
					qilList.Add(this.CreateXslParam(this.CloneName(this._namePosition), XmlQueryTypeFactory.DoubleX));
				}
				if ((xslFlags & XslFlags.Last) != XslFlags.None)
				{
					qilList.Add(this.CreateXslParam(this.CloneName(this._nameLast), XmlQueryTypeFactory.DoubleX));
				}
				if (this.IsDebug && qilList2 != null)
				{
					QilParameter qilParameter = this.CreateXslParam(this.CloneName(this._nameNamespaces), XmlQueryTypeFactory.NamespaceS);
					qilParameter.DefaultValue = this.GetNsVar(qilList2);
					qilList.Add(qilParameter);
				}
				Template template = protoTemplate as Template;
				if (template != null)
				{
					this._funcFocus.StartFocus(qilList, xslFlags);
					for (int i = 0; i < protoTemplate.Content.Count; i++)
					{
						XslNode xslNode = protoTemplate.Content[i];
						if (xslNode.NodeType != XslNodeType.Text)
						{
							if (xslNode.NodeType != XslNodeType.Param)
							{
								break;
							}
							VarPar varPar = (VarPar)xslNode;
							this.EnterScope(varPar);
							if (this._scope.IsLocalVariable(varPar.Name.LocalName, varPar.Name.NamespaceUri))
							{
								this.ReportError(SR.Xslt_DupLocalVariable, new string[]
								{
									varPar.Name.QualifiedName
								});
							}
							QilParameter qilParameter2 = this.CreateXslParam(varPar.Name, this.ChooseBestType(varPar));
							if (this.IsDebug)
							{
								qilParameter2.Annotation = varPar;
							}
							else if ((varPar.DefValueFlags & XslFlags.HasCalls) == XslFlags.None)
							{
								qilParameter2.DefaultValue = this.CompileVarParValue(varPar);
							}
							else
							{
								QilList qilList3 = this._f.FormalParameterList();
								QilList qilList4 = this._f.ActualParameterList();
								for (int j = 0; j < qilList.Count; j++)
								{
									QilParameter qilParameter3 = this._f.Parameter(qilList[j].XmlType);
									qilParameter3.DebugName = ((QilParameter)qilList[j]).DebugName;
									qilParameter3.Name = this.CloneName(((QilParameter)qilList[j]).Name);
									QilGenerator.SetLineInfo(qilParameter3, qilList[j].SourceLine);
									qilList3.Add(qilParameter3);
									qilList4.Add(qilList[j]);
								}
								varPar.Flags |= (template.Flags & XslFlags.FocusFilter);
								QilFunction qilFunction = this._f.Function(qilList3, this._f.Boolean((varPar.DefValueFlags & XslFlags.SideEffects) > XslFlags.None), this.ChooseBestType(varPar));
								qilFunction.SourceLine = SourceLineInfo.NoSource;
								qilFunction.DebugName = "<xsl:param name=\"" + varPar.Name.QualifiedName + "\">";
								qilParameter2.DefaultValue = this._f.Invoke(qilFunction, qilList4);
								if (list == null)
								{
									list = new List<VarPar>();
									dictionary = new Dictionary<VarPar, Template>();
									dictionary2 = new Dictionary<VarPar, QilFunction>();
								}
								list.Add(varPar);
								dictionary.Add(varPar, template);
								dictionary2.Add(varPar, qilFunction);
							}
							QilGenerator.SetLineInfo(qilParameter2, varPar.SourceLine);
							this.ExitScope();
							this._scope.AddVariable(varPar.Name, qilParameter2);
							qilList.Add(qilParameter2);
						}
					}
					this._funcFocus.StopFocus();
				}
				this.ExitScope();
				protoTemplate.Function = this._f.Function(qilList, this._f.Boolean((protoTemplate.Flags & XslFlags.SideEffects) > XslFlags.None), (protoTemplate is AttributeSet) ? XmlQueryTypeFactory.AttributeS : XmlQueryTypeFactory.NodeNotRtfS);
				protoTemplate.Function.DebugName = protoTemplate.GetDebugName();
				QilGenerator.SetLineInfo(protoTemplate.Function, protoTemplate.SourceLine ?? SourceLineInfo.NoSource);
				this._functions.Add(protoTemplate.Function);
			}
			if (list != null)
			{
				foreach (VarPar varPar2 in list)
				{
					Template node = dictionary[varPar2];
					QilFunction qilFunction2 = dictionary2[varPar2];
					this._funcFocus.StartFocus(qilFunction2.Arguments, varPar2.Flags);
					this.EnterScope(node);
					this.EnterScope(varPar2);
					foreach (QilNode qilNode in qilFunction2.Arguments)
					{
						QilParameter qilParameter4 = (QilParameter)qilNode;
						this._scope.AddVariable(qilParameter4.Name, qilParameter4);
					}
					qilFunction2.Definition = this.CompileVarParValue(varPar2);
					QilGenerator.SetLineInfo(qilFunction2.Definition, varPar2.SourceLine);
					this.ExitScope();
					this.ExitScope();
					this._funcFocus.StopFocus();
					this._functions.Add(qilFunction2);
				}
			}
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x0014B3C4 File Offset: 0x00149FC4
		private QilParameter CreateXslParam(QilName name, XmlQueryType xt)
		{
			QilParameter qilParameter = this._f.Parameter(xt);
			qilParameter.DebugName = name.ToString();
			qilParameter.Name = name;
			return qilParameter;
		}

		// Token: 0x06002B15 RID: 11029 RVA: 0x0014B3F4 File Offset: 0x00149FF4
		private void CompileProtoTemplate(ProtoTemplate tmpl)
		{
			this.EnterScope(tmpl);
			this._funcFocus.StartFocus(tmpl.Function.Arguments, (!this.IsDebug) ? tmpl.Flags : XslFlags.FocusFilter);
			foreach (QilNode qilNode in tmpl.Function.Arguments)
			{
				QilParameter qilParameter = (QilParameter)qilNode;
				if (qilParameter.Name.NamespaceUri != "urn:schemas-microsoft-com:xslt-debug")
				{
					if (this.IsDebug)
					{
						VarPar node = (VarPar)qilParameter.Annotation;
						QilList nsList = this.EnterScope(node);
						qilParameter.DefaultValue = this.CompileVarParValue(node);
						this.ExitScope();
						qilParameter.DefaultValue = this.SetDebugNs(qilParameter.DefaultValue, nsList);
					}
					this._scope.AddVariable(qilParameter.Name, qilParameter);
				}
			}
			tmpl.Function.Definition = this.CompileInstructions(tmpl.Content);
			this._funcFocus.StopFocus();
			this.ExitScope();
		}

		// Token: 0x06002B16 RID: 11030 RVA: 0x0014B50C File Offset: 0x0014A10C
		private QilList InstructionList()
		{
			return this._f.BaseFactory.Sequence();
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x0014B51E File Offset: 0x0014A11E
		private QilNode CompileInstructions(IList<XslNode> instructions)
		{
			return this.CompileInstructions(instructions, 0, this.InstructionList());
		}

		// Token: 0x06002B18 RID: 11032 RVA: 0x0014B52E File Offset: 0x0014A12E
		private QilNode CompileInstructions(IList<XslNode> instructions, int from)
		{
			return this.CompileInstructions(instructions, from, this.InstructionList());
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x0014B53E File Offset: 0x0014A13E
		private QilNode CompileInstructions(IList<XslNode> instructions, QilList content)
		{
			return this.CompileInstructions(instructions, 0, content);
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x0014B54C File Offset: 0x0014A14C
		private QilNode CompileInstructions(IList<XslNode> instructions, int from, QilList content)
		{
			for (int i = from; i < instructions.Count; i++)
			{
				XslNode xslNode = instructions[i];
				XslNodeType nodeType = xslNode.NodeType;
				if (nodeType != XslNodeType.Param)
				{
					QilList nsList = this.EnterScope(xslNode);
					QilNode qilNode;
					switch (nodeType)
					{
					case XslNodeType.ApplyImports:
						qilNode = this.CompileApplyImports(xslNode);
						break;
					case XslNodeType.ApplyTemplates:
						qilNode = this.CompileApplyTemplates((XslNodeEx)xslNode);
						break;
					case XslNodeType.Attribute:
						qilNode = this.CompileAttribute((NodeCtor)xslNode);
						break;
					case XslNodeType.AttributeSet:
					case XslNodeType.Key:
					case XslNodeType.Otherwise:
					case XslNodeType.Param:
					case XslNodeType.Sort:
					case XslNodeType.Template:
						goto IL_1FD;
					case XslNodeType.CallTemplate:
						qilNode = this.CompileCallTemplate((XslNodeEx)xslNode);
						break;
					case XslNodeType.Choose:
						qilNode = this.CompileChoose(xslNode);
						break;
					case XslNodeType.Comment:
						qilNode = this.CompileComment(xslNode);
						break;
					case XslNodeType.Copy:
						qilNode = this.CompileCopy(xslNode);
						break;
					case XslNodeType.CopyOf:
						qilNode = this.CompileCopyOf(xslNode);
						break;
					case XslNodeType.Element:
						qilNode = this.CompileElement((NodeCtor)xslNode);
						break;
					case XslNodeType.Error:
						qilNode = this.CompileError(xslNode);
						break;
					case XslNodeType.ForEach:
						qilNode = this.CompileForEach((XslNodeEx)xslNode);
						break;
					case XslNodeType.If:
						qilNode = this.CompileIf(xslNode);
						break;
					case XslNodeType.List:
						qilNode = this.CompileList(xslNode);
						break;
					case XslNodeType.LiteralAttribute:
						qilNode = this.CompileLiteralAttribute(xslNode);
						break;
					case XslNodeType.LiteralElement:
						qilNode = this.CompileLiteralElement(xslNode);
						break;
					case XslNodeType.Message:
						qilNode = this.CompileMessage(xslNode);
						break;
					case XslNodeType.Nop:
						qilNode = this.CompileNop(xslNode);
						break;
					case XslNodeType.Number:
						qilNode = this.CompileNumber((Number)xslNode);
						break;
					case XslNodeType.PI:
						qilNode = this.CompilePI(xslNode);
						break;
					case XslNodeType.Text:
						qilNode = this.CompileText((Text)xslNode);
						break;
					case XslNodeType.UseAttributeSet:
						qilNode = this.CompileUseAttributeSet(xslNode);
						break;
					case XslNodeType.ValueOf:
						qilNode = this.CompileValueOf(xslNode);
						break;
					case XslNodeType.ValueOfDoe:
						qilNode = this.CompileValueOfDoe(xslNode);
						break;
					case XslNodeType.Variable:
						qilNode = this.CompileVariable(xslNode);
						break;
					default:
						goto IL_1FD;
					}
					IL_200:
					this.ExitScope();
					if (qilNode.NodeType != QilNodeType.Sequence || qilNode.Count != 0)
					{
						if (nodeType != XslNodeType.LiteralAttribute && nodeType != XslNodeType.UseAttributeSet)
						{
							this.SetLineInfoCheck(qilNode, xslNode.SourceLine);
						}
						qilNode = this.SetDebugNs(qilNode, nsList);
						if (nodeType == XslNodeType.Variable)
						{
							QilIterator qilIterator = this._f.Let(qilNode);
							qilIterator.DebugName = xslNode.Name.ToString();
							this._scope.AddVariable(xslNode.Name, qilIterator);
							qilNode = this._f.Loop(qilIterator, this.CompileInstructions(instructions, i + 1));
							i = instructions.Count;
						}
						content.Add(qilNode);
						goto IL_2A1;
					}
					goto IL_2A1;
					IL_1FD:
					qilNode = null;
					goto IL_200;
				}
				IL_2A1:;
			}
			if (!this.IsDebug && content.Count == 1)
			{
				return content[0];
			}
			return content;
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x0014B824 File Offset: 0x0014A424
		private QilNode CompileList(XslNode node)
		{
			return this.CompileInstructions(node.Content);
		}

		// Token: 0x06002B1C RID: 11036 RVA: 0x0014B832 File Offset: 0x0014A432
		private QilNode CompileNop(XslNode node)
		{
			return this._f.Nop(this._f.Sequence());
		}

		// Token: 0x06002B1D RID: 11037 RVA: 0x0014B84C File Offset: 0x0014A44C
		private void AddNsDecl(QilList content, string prefix, string nsUri)
		{
			if (this._outputScope.LookupNamespace(prefix) == nsUri)
			{
				return;
			}
			this._outputScope.AddNamespace(prefix, nsUri);
			content.Add(this._f.NamespaceDecl(this._f.String(prefix), this._f.String(nsUri)));
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x0014B8A4 File Offset: 0x0014A4A4
		private QilNode CompileLiteralElement(XslNode node)
		{
			bool flag = true;
			QilName name;
			string prefix;
			string namespaceUri;
			QilList content;
			for (;;)
			{
				IL_02:
				this._prefixesInUse.Clear();
				name = node.Name;
				prefix = name.Prefix;
				namespaceUri = name.NamespaceUri;
				this._compiler.ApplyNsAliases(ref prefix, ref namespaceUri);
				if (flag)
				{
					this._prefixesInUse.Add(prefix, namespaceUri);
				}
				else
				{
					prefix = name.Prefix;
				}
				this._outputScope.PushScope();
				content = this.InstructionList();
				foreach (CompilerScopeManager<QilIterator>.ScopeRecord scopeRecord in this._scope)
				{
					string ncName = scopeRecord.ncName;
					string nsUri = scopeRecord.nsUri;
					if (nsUri != "http://www.w3.org/1999/XSL/Transform" && !this._scope.IsExNamespace(nsUri))
					{
						this._compiler.ApplyNsAliases(ref ncName, ref nsUri);
						if (flag)
						{
							if (this._prefixesInUse.Contains(ncName))
							{
								if ((string)this._prefixesInUse[ncName] != nsUri)
								{
									this._outputScope.PopScope();
									flag = false;
									goto IL_02;
								}
							}
							else
							{
								this._prefixesInUse.Add(ncName, nsUri);
							}
						}
						else
						{
							ncName = scopeRecord.ncName;
						}
						this.AddNsDecl(content, ncName, nsUri);
					}
				}
				break;
			}
			QilNode content2 = this.CompileInstructions(node.Content, content);
			this._outputScope.PopScope();
			name.Prefix = prefix;
			name.NamespaceUri = namespaceUri;
			return this._f.ElementCtor(name, content2);
		}

		// Token: 0x06002B1F RID: 11039 RVA: 0x0014BA14 File Offset: 0x0014A614
		private QilNode CompileElement(NodeCtor node)
		{
			QilNode qilNode = this.CompileStringAvt(node.NsAvt);
			QilNode qilNode2 = this.CompileStringAvt(node.NameAvt);
			QilNode name;
			if (qilNode2.NodeType == QilNodeType.LiteralString && (qilNode == null || qilNode.NodeType == QilNodeType.LiteralString))
			{
				string qname = (QilLiteral)qilNode2;
				string prefix;
				string local;
				bool flag = this._compiler.ParseQName(qname, out prefix, out local, this);
				string uri;
				if (qilNode == null)
				{
					uri = (flag ? this.ResolvePrefix(false, prefix) : this._compiler.CreatePhantomNamespace());
				}
				else
				{
					uri = (QilLiteral)qilNode;
				}
				name = this._f.QName(local, uri, prefix);
			}
			else if (qilNode != null)
			{
				name = this._f.StrParseQName(qilNode2, qilNode);
			}
			else
			{
				name = this.ResolveQNameDynamic(false, qilNode2);
			}
			this._outputScope.PushScope();
			this._outputScope.InvalidateAllPrefixes();
			QilNode content = this.CompileInstructions(node.Content);
			this._outputScope.PopScope();
			return this._f.ElementCtor(name, content);
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x0014BB0C File Offset: 0x0014A70C
		private QilNode CompileLiteralAttribute(XslNode node)
		{
			QilName name = node.Name;
			string prefix = name.Prefix;
			string namespaceUri = name.NamespaceUri;
			if (prefix.Length != 0)
			{
				this._compiler.ApplyNsAliases(ref prefix, ref namespaceUri);
			}
			name.Prefix = prefix;
			name.NamespaceUri = namespaceUri;
			return this._f.AttributeCtor(name, this.CompileTextAvt(node.Select));
		}

		// Token: 0x06002B21 RID: 11041 RVA: 0x0014BB6C File Offset: 0x0014A76C
		private QilNode CompileAttribute(NodeCtor node)
		{
			QilNode qilNode = this.CompileStringAvt(node.NsAvt);
			QilNode qilNode2 = this.CompileStringAvt(node.NameAvt);
			bool flag = false;
			QilNode name;
			if (qilNode2.NodeType == QilNodeType.LiteralString && (qilNode == null || qilNode.NodeType == QilNodeType.LiteralString))
			{
				string text = (QilLiteral)qilNode2;
				string prefix;
				string text2;
				bool flag2 = this._compiler.ParseQName(text, out prefix, out text2, this);
				string text3;
				if (qilNode == null)
				{
					text3 = (flag2 ? this.ResolvePrefix(true, prefix) : this._compiler.CreatePhantomNamespace());
				}
				else
				{
					text3 = (QilLiteral)qilNode;
					flag = true;
				}
				if (text == "xmlns" || (text2 == "xmlns" && text3.Length == 0))
				{
					this.ReportError(SR.Xslt_XmlnsAttr, new string[]
					{
						"name",
						text
					});
				}
				name = this._f.QName(text2, text3, prefix);
			}
			else if (qilNode != null)
			{
				name = this._f.StrParseQName(qilNode2, qilNode);
			}
			else
			{
				name = this.ResolveQNameDynamic(true, qilNode2);
			}
			if (flag)
			{
				this._outputScope.InvalidateNonDefaultPrefixes();
			}
			return this._f.AttributeCtor(name, this.CompileInstructions(node.Content));
		}

		// Token: 0x06002B22 RID: 11042 RVA: 0x0014BC9C File Offset: 0x0014A89C
		private QilNode ExtractText(string source, ref int pos)
		{
			int num = pos;
			this._unescapedText.Length = 0;
			int i;
			for (i = pos; i < source.Length; i++)
			{
				char c = source[i];
				if (c == '{' || c == '}')
				{
					if (i + 1 < source.Length && source[i + 1] == c)
					{
						i++;
						this._unescapedText.Append(source, num, i - num);
						num = i + 1;
					}
					else
					{
						if (c == '{')
						{
							break;
						}
						pos = source.Length;
						if (this._xslVersion != XslVersion.ForwardsCompatible)
						{
							this.ReportError(SR.Xslt_SingleRightBraceInAvt, new string[]
							{
								source
							});
							return null;
						}
						return this._f.Error(this._lastScope.SourceLine, SR.Xslt_SingleRightBraceInAvt, new string[]
						{
							source
						});
					}
				}
			}
			pos = i;
			if (this._unescapedText.Length != 0)
			{
				this._unescapedText.Append(source, num, i - num);
				return this._f.String(this._unescapedText.ToString());
			}
			if (i <= num)
			{
				return null;
			}
			return this._f.String(source.Substring(num, i - num));
		}

		// Token: 0x06002B23 RID: 11043 RVA: 0x0014BDC0 File Offset: 0x0014A9C0
		private QilNode CompileAvt(string source)
		{
			QilList qilList = this._f.BaseFactory.Sequence();
			int i = 0;
			while (i < source.Length)
			{
				QilNode qilNode = this.ExtractText(source, ref i);
				if (qilNode != null)
				{
					qilList.Add(qilNode);
				}
				if (i < source.Length)
				{
					i++;
					QilNode n = this.CompileXPathExpressionWithinAvt(source, ref i);
					qilList.Add(this._f.ConvertToString(n));
				}
			}
			if (qilList.Count == 1)
			{
				return qilList[0];
			}
			return qilList;
		}

		// Token: 0x06002B24 RID: 11044 RVA: 0x0014BE3A File Offset: 0x0014AA3A
		[return: NotNullIfNotNull("avt")]
		private QilNode CompileStringAvt(string avt)
		{
			if (avt == null)
			{
				return null;
			}
			if (avt.IndexOfAny(QilGenerator.s_curlyBraces) == -1)
			{
				return this._f.String(avt);
			}
			return this._f.StrConcat(this.CompileAvt(avt));
		}

		// Token: 0x06002B25 RID: 11045 RVA: 0x0014BE70 File Offset: 0x0014AA70
		private QilNode CompileTextAvt(string avt)
		{
			if (avt.IndexOfAny(QilGenerator.s_curlyBraces) == -1)
			{
				return this._f.TextCtor(this._f.String(avt));
			}
			QilNode qilNode = this.CompileAvt(avt);
			if (qilNode.NodeType == QilNodeType.Sequence)
			{
				QilList qilList = this.InstructionList();
				foreach (QilNode content in qilNode)
				{
					qilList.Add(this._f.TextCtor(content));
				}
				return qilList;
			}
			return this._f.TextCtor(qilNode);
		}

		// Token: 0x06002B26 RID: 11046 RVA: 0x0014BF10 File Offset: 0x0014AB10
		private QilNode CompileText(Text node)
		{
			if (node.Hints == SerializationHints.None)
			{
				return this._f.TextCtor(this._f.String(node.Select));
			}
			return this._f.RawTextCtor(this._f.String(node.Select));
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x0014BF60 File Offset: 0x0014AB60
		private QilNode CompilePI(XslNode node)
		{
			QilNode qilNode = this.CompileStringAvt(node.Select);
			if (qilNode.NodeType == QilNodeType.LiteralString)
			{
				string name = (QilLiteral)qilNode;
				this._compiler.ValidatePiName(name, this);
			}
			return this._f.PICtor(qilNode, this.CompileInstructions(node.Content));
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x0014BFB5 File Offset: 0x0014ABB5
		private QilNode CompileComment(XslNode node)
		{
			return this._f.CommentCtor(this.CompileInstructions(node.Content));
		}

		// Token: 0x06002B29 RID: 11049 RVA: 0x0014BFCE File Offset: 0x0014ABCE
		private QilNode CompileError(XslNode node)
		{
			return this._f.Error(this._f.String(node.Select));
		}

		// Token: 0x06002B2A RID: 11050 RVA: 0x0014BFEC File Offset: 0x0014ABEC
		private QilNode WrapLoopBody(ISourceLineInfo before, QilNode expr, ISourceLineInfo after)
		{
			if (this.IsDebug)
			{
				return this._f.Sequence(new QilNode[]
				{
					QilGenerator.SetLineInfo(this.InvokeOnCurrentNodeChanged(), before),
					expr,
					QilGenerator.SetLineInfo(this._f.Nop(this._f.Sequence()), after)
				});
			}
			return expr;
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x0014C048 File Offset: 0x0014AC48
		private QilNode CompileForEach(XslNodeEx node)
		{
			IList<XslNode> content = node.Content;
			LoopFocus curLoop = this._curLoop;
			QilIterator focus = this._f.For(this.CompileNodeSetExpression(node.Select));
			this._curLoop.SetFocus(focus);
			int varScope = this._varHelper.StartVariables();
			this._curLoop.Sort(this.CompileSorts(content, ref curLoop));
			QilNode qilNode = this.CompileInstructions(content);
			qilNode = this.WrapLoopBody(node.ElemNameLi, qilNode, node.EndTagLi);
			qilNode = this.AddCurrentPositionLast(qilNode);
			qilNode = this._curLoop.ConstructLoop(qilNode);
			qilNode = this._varHelper.FinishVariables(qilNode, varScope);
			this._curLoop = curLoop;
			return qilNode;
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x0014C0F0 File Offset: 0x0014ACF0
		private QilNode CompileApplyTemplates(XslNodeEx node)
		{
			IList<XslNode> content = node.Content;
			int varScope = this._varHelper.StartVariables();
			QilIterator qilIterator = this._f.Let(this.CompileNodeSetExpression(node.Select));
			this._varHelper.AddVariable(qilIterator);
			for (int i = 0; i < content.Count; i++)
			{
				VarPar varPar = content[i] as VarPar;
				if (varPar != null)
				{
					this.CompileWithParam(varPar);
					QilNode value = varPar.Value;
					if (this.IsDebug || (!(value is QilIterator) && !(value is QilLiteral)))
					{
						QilIterator qilIterator2 = this._f.Let(value);
						qilIterator2.DebugName = this._f.QName("with-param " + varPar.Name.QualifiedName, "urn:schemas-microsoft-com:xslt-debug").ToString();
						this._varHelper.AddVariable(qilIterator2);
						varPar.Value = qilIterator2;
					}
				}
			}
			LoopFocus curLoop = this._curLoop;
			QilIterator focus = this._f.For(qilIterator);
			this._curLoop.SetFocus(focus);
			this._curLoop.Sort(this.CompileSorts(content, ref curLoop));
			QilNode qilNode = this.GenerateApply(this._compiler.Root, node);
			qilNode = this.WrapLoopBody(node.ElemNameLi, qilNode, node.EndTagLi);
			qilNode = this.AddCurrentPositionLast(qilNode);
			qilNode = this._curLoop.ConstructLoop(qilNode);
			this._curLoop = curLoop;
			return this._varHelper.FinishVariables(qilNode, varScope);
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x0014C271 File Offset: 0x0014AE71
		private QilNode CompileApplyImports(XslNode node)
		{
			return this.GenerateApply((StylesheetLevel)node.Arg, node);
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x0014C288 File Offset: 0x0014AE88
		private QilNode CompileCallTemplate(XslNodeEx node)
		{
			int varScope = this._varHelper.StartVariables();
			IList<XslNode> content = node.Content;
			foreach (XslNode xslNode in content)
			{
				VarPar varPar = (VarPar)xslNode;
				this.CompileWithParam(varPar);
				if (this.IsDebug)
				{
					QilNode value = varPar.Value;
					QilIterator qilIterator = this._f.Let(value);
					qilIterator.DebugName = this._f.QName("with-param " + varPar.Name.QualifiedName, "urn:schemas-microsoft-com:xslt-debug").ToString();
					this._varHelper.AddVariable(qilIterator);
					varPar.Value = qilIterator;
				}
			}
			Template template;
			QilNode qilNode;
			if (this._compiler.NamedTemplates.TryGetValue(node.Name, out template))
			{
				qilNode = this._invkGen.GenerateInvoke(template.Function, this.AddRemoveImplicitArgs(node.Content, template.Flags));
			}
			else
			{
				if (!this._compiler.IsPhantomName(node.Name))
				{
					this._compiler.ReportError(node.SourceLine, SR.Xslt_InvalidCallTemplate, new string[]
					{
						node.Name.QualifiedName
					});
				}
				qilNode = this._f.Sequence();
			}
			if (content.Count > 0)
			{
				qilNode = QilGenerator.SetLineInfo(qilNode, node.ElemNameLi);
			}
			qilNode = this._varHelper.FinishVariables(qilNode, varScope);
			if (this.IsDebug)
			{
				return this._f.Nop(qilNode);
			}
			return qilNode;
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x0014C41C File Offset: 0x0014B01C
		private QilNode CompileUseAttributeSet(XslNode node)
		{
			this._outputScope.InvalidateAllPrefixes();
			AttributeSet attributeSet;
			if (this._compiler.AttributeSets.TryGetValue(node.Name, out attributeSet))
			{
				return this._invkGen.GenerateInvoke(attributeSet.Function, this.AddRemoveImplicitArgs(node.Content, attributeSet.Flags));
			}
			if (!this._compiler.IsPhantomName(node.Name))
			{
				this._compiler.ReportError(node.SourceLine, SR.Xslt_NoAttributeSet, new string[]
				{
					node.Name.QualifiedName
				});
			}
			return this._f.Sequence();
		}

		// Token: 0x06002B30 RID: 11056 RVA: 0x0014C4BC File Offset: 0x0014B0BC
		private QilNode CompileCopy(XslNode copy)
		{
			QilNode currentNode = this.GetCurrentNode();
			if ((currentNode.XmlType.NodeKinds & (XmlNodeKindFlags.Attribute | XmlNodeKindFlags.Namespace)) != XmlNodeKindFlags.None)
			{
				this._outputScope.InvalidateAllPrefixes();
			}
			if (currentNode.XmlType.NodeKinds == XmlNodeKindFlags.Element)
			{
				QilList qilList = this.InstructionList();
				qilList.Add(this._f.XPathNamespace(currentNode));
				this._outputScope.PushScope();
				this._outputScope.InvalidateAllPrefixes();
				QilNode content = this.CompileInstructions(copy.Content, qilList);
				this._outputScope.PopScope();
				return this._f.ElementCtor(this._f.NameOf(currentNode), content);
			}
			if (currentNode.XmlType.NodeKinds == XmlNodeKindFlags.Document)
			{
				return this.CompileInstructions(copy.Content);
			}
			if ((currentNode.XmlType.NodeKinds & (XmlNodeKindFlags.Document | XmlNodeKindFlags.Element)) == XmlNodeKindFlags.None)
			{
				return currentNode;
			}
			return this._f.XsltCopy(currentNode, this.CompileInstructions(copy.Content));
		}

		// Token: 0x06002B31 RID: 11057 RVA: 0x0014C5A0 File Offset: 0x0014B1A0
		private QilNode CompileCopyOf(XslNode node)
		{
			QilNode qilNode = this.CompileXPathExpression(node.Select);
			if (qilNode.XmlType.IsNode)
			{
				if ((qilNode.XmlType.NodeKinds & (XmlNodeKindFlags.Attribute | XmlNodeKindFlags.Namespace)) != XmlNodeKindFlags.None)
				{
					this._outputScope.InvalidateAllPrefixes();
				}
				if (qilNode.XmlType.IsNotRtf && (qilNode.XmlType.NodeKinds & XmlNodeKindFlags.Document) == XmlNodeKindFlags.None)
				{
					return qilNode;
				}
				if (qilNode.XmlType.IsSingleton)
				{
					return this._f.XsltCopyOf(qilNode);
				}
				QilIterator expr;
				return this._f.Loop(expr = this._f.For(qilNode), this._f.XsltCopyOf(expr));
			}
			else
			{
				if (qilNode.XmlType.IsAtomicValue)
				{
					return this._f.TextCtor(this._f.ConvertToString(qilNode));
				}
				this._outputScope.InvalidateAllPrefixes();
				QilIterator expr2;
				return this._f.Loop(expr2 = this._f.For(qilNode), this._f.Conditional(this._f.IsType(expr2, XmlQueryTypeFactory.Node), this._f.XsltCopyOf(this._f.TypeAssert(expr2, XmlQueryTypeFactory.Node)), this._f.TextCtor(this._f.XsltConvert(expr2, XmlQueryTypeFactory.StringX))));
			}
		}

		// Token: 0x06002B32 RID: 11058 RVA: 0x0014C6DD File Offset: 0x0014B2DD
		private QilNode CompileValueOf(XslNode valueOf)
		{
			return this._f.TextCtor(this._f.ConvertToString(this.CompileXPathExpression(valueOf.Select)));
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x0014C701 File Offset: 0x0014B301
		private QilNode CompileValueOfDoe(XslNode valueOf)
		{
			return this._f.RawTextCtor(this._f.ConvertToString(this.CompileXPathExpression(valueOf.Select)));
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x0014C725 File Offset: 0x0014B325
		private QilNode CompileWhen(XslNode whenNode, QilNode otherwise)
		{
			return this._f.Conditional(this._f.ConvertToBoolean(this.CompileXPathExpression(whenNode.Select)), this.CompileInstructions(whenNode.Content), otherwise);
		}

		// Token: 0x06002B35 RID: 11061 RVA: 0x0014C756 File Offset: 0x0014B356
		private QilNode CompileIf(XslNode ifNode)
		{
			return this.CompileWhen(ifNode, this.InstructionList());
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x0014C768 File Offset: 0x0014B368
		private QilNode CompileChoose(XslNode node)
		{
			IList<XslNode> content = node.Content;
			QilNode qilNode = null;
			int num = content.Count - 1;
			while (0 <= num)
			{
				XslNode xslNode = content[num];
				QilList nsList = this.EnterScope(xslNode);
				if (xslNode.NodeType == XslNodeType.Otherwise)
				{
					qilNode = this.CompileInstructions(xslNode.Content);
				}
				else
				{
					qilNode = this.CompileWhen(xslNode, qilNode ?? this.InstructionList());
				}
				this.ExitScope();
				this.SetLineInfoCheck(qilNode, xslNode.SourceLine);
				qilNode = this.SetDebugNs(qilNode, nsList);
				num--;
			}
			if (qilNode == null)
			{
				return this._f.Sequence();
			}
			if (!this.IsDebug)
			{
				return qilNode;
			}
			return this._f.Sequence(qilNode);
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x0014C810 File Offset: 0x0014B410
		private QilNode CompileMessage(XslNode node)
		{
			string uri = this._lastScope.SourceLine.Uri;
			QilNode qilNode = this._f.RtfCtor(this.CompileInstructions(node.Content), this._f.String(uri));
			qilNode = this._f.InvokeOuterXml(qilNode);
			if (!(bool)node.Arg)
			{
				return this._f.Warning(qilNode);
			}
			QilIterator text;
			return this._f.Loop(text = this._f.Let(qilNode), this._f.Sequence(this._f.Warning(text), this._f.Error(text)));
		}

		// Token: 0x06002B38 RID: 11064 RVA: 0x0014C8B8 File Offset: 0x0014B4B8
		private QilNode CompileVariable(XslNode node)
		{
			if (this._scope.IsLocalVariable(node.Name.LocalName, node.Name.NamespaceUri))
			{
				this.ReportError(SR.Xslt_DupLocalVariable, new string[]
				{
					node.Name.QualifiedName
				});
			}
			return this.CompileVarParValue(node);
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x0014C910 File Offset: 0x0014B510
		private QilNode CompileVarParValue(XslNode node)
		{
			string uri = this._lastScope.SourceLine.Uri;
			IList<XslNode> content = node.Content;
			string select = node.Select;
			QilNode qilNode;
			if (select != null)
			{
				QilList qilList = this.InstructionList();
				qilList.Add(this.CompileXPathExpression(select));
				qilNode = this.CompileInstructions(content, qilList);
			}
			else if (content.Count != 0)
			{
				this._outputScope.PushScope();
				this._outputScope.InvalidateAllPrefixes();
				qilNode = this._f.RtfCtor(this.CompileInstructions(content), this._f.String(uri));
				this._outputScope.PopScope();
			}
			else
			{
				qilNode = this._f.String(string.Empty);
			}
			if (this.IsDebug)
			{
				qilNode = this._f.TypeAssert(qilNode, XmlQueryTypeFactory.ItemS);
			}
			return qilNode;
		}

		// Token: 0x06002B3A RID: 11066 RVA: 0x0014C9D8 File Offset: 0x0014B5D8
		private void CompileWithParam(VarPar withParam)
		{
			QilList nsList = this.EnterScope(withParam);
			QilNode qilNode = this.CompileVarParValue(withParam);
			this.ExitScope();
			QilGenerator.SetLineInfo(qilNode, withParam.SourceLine);
			qilNode = this.SetDebugNs(qilNode, nsList);
			withParam.Value = qilNode;
		}

		// Token: 0x06002B3B RID: 11067 RVA: 0x0014CA18 File Offset: 0x0014B618
		private QilNode CompileSorts(IList<XslNode> content, ref LoopFocus parentLoop)
		{
			QilList qilList = this._f.BaseFactory.SortKeyList();
			int i = 0;
			while (i < content.Count)
			{
				Sort sort = content[i] as Sort;
				if (sort != null)
				{
					this.CompileSort(sort, qilList, ref parentLoop);
					content.RemoveAt(i);
				}
				else
				{
					i++;
				}
			}
			if (qilList.Count == 0)
			{
				return null;
			}
			return qilList;
		}

		// Token: 0x06002B3C RID: 11068 RVA: 0x0014CA74 File Offset: 0x0014B674
		private QilNode CompileLangAttribute(string attValue, bool fwdCompat)
		{
			QilNode qilNode = this.CompileStringAvt(attValue);
			if (qilNode != null)
			{
				if (qilNode.NodeType == QilNodeType.LiteralString)
				{
					string lang = (QilLiteral)qilNode;
					string a = XsltLibrary.LangToNameInternal(lang, fwdCompat, this);
					if (a == "")
					{
						qilNode = null;
					}
				}
				else
				{
					QilIterator qilIterator;
					qilNode = this._f.Loop(qilIterator = this._f.Let(qilNode), this._f.Conditional(this._f.Eq(this._f.InvokeLangToLcid(qilIterator, fwdCompat), this._f.Int32(127)), this._f.String(string.Empty), qilIterator));
				}
			}
			return qilNode;
		}

		// Token: 0x06002B3D RID: 11069 RVA: 0x0014CB1B File Offset: 0x0014B71B
		private QilNode CompileLangAttributeToLcid(string attValue, bool fwdCompat)
		{
			return this.CompileLangToLcid(this.CompileStringAvt(attValue), fwdCompat);
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x0014CB2C File Offset: 0x0014B72C
		private QilNode CompileLangToLcid(QilNode lang, bool fwdCompat)
		{
			if (lang == null)
			{
				return this._f.Double(127.0);
			}
			if (lang.NodeType == QilNodeType.LiteralString)
			{
				return this._f.String(XsltLibrary.LangToNameInternal((QilLiteral)lang, fwdCompat, this));
			}
			return this._f.XsltConvert(this._f.InvokeLangToLcid(lang, fwdCompat), XmlQueryTypeFactory.DoubleX);
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x0014CB98 File Offset: 0x0014B798
		private void CompileDataTypeAttribute(string attValue, bool fwdCompat, ref QilNode select, out QilNode select2)
		{
			QilNode qilNode = this.CompileStringAvt(attValue);
			if (qilNode != null)
			{
				if (qilNode.NodeType != QilNodeType.LiteralString)
				{
					QilIterator qilIterator;
					qilNode = this._f.Loop(qilIterator = this._f.Let(qilNode), this._f.Conditional(this._f.Eq(qilIterator, this._f.String("number")), this._f.False(), this._f.Conditional(this._f.Eq(qilIterator, this._f.String("text")), this._f.True(), fwdCompat ? this._f.True() : this._f.Loop(this._f.Let(this.ResolveQNameDynamic(true, qilIterator)), this._f.Error(this._lastScope.SourceLine, SR.Xslt_BistateAttribute, new string[]
					{
						"data-type",
						"text",
						"number"
					})))));
					QilIterator qilIterator2 = this._f.Let(qilNode);
					this._varHelper.AddVariable(qilIterator2);
					select2 = select.DeepClone(this._f.BaseFactory);
					select = this._f.Conditional(qilIterator2, this._f.ConvertToString(select), this._f.String(string.Empty));
					select2 = this._f.Conditional(qilIterator2, this._f.Double(0.0), this._f.ConvertToNumber(select2));
					return;
				}
				string text = (QilLiteral)qilNode;
				if (text == "number")
				{
					select = this._f.ConvertToNumber(select);
					select2 = null;
					return;
				}
				if (!(text == "text") && !fwdCompat)
				{
					string prefix;
					string text3;
					string text2 = this._compiler.ParseQName(text, out prefix, out text3, this) ? this.ResolvePrefix(true, prefix) : this._compiler.CreatePhantomNamespace();
					int length = text2.Length;
					this.ReportError(SR.Xslt_BistateAttribute, new string[]
					{
						"data-type",
						"text",
						"number"
					});
				}
			}
			select = this._f.ConvertToString(select);
			select2 = null;
		}

		// Token: 0x06002B40 RID: 11072 RVA: 0x0014CDF8 File Offset: 0x0014B9F8
		[return: NotNullIfNotNull("attName")]
		private QilNode CompileOrderAttribute(string attName, string attValue, string value0, string value1, bool fwdCompat)
		{
			QilNode qilNode = this.CompileStringAvt(attValue);
			if (qilNode != null)
			{
				if (qilNode.NodeType == QilNodeType.LiteralString)
				{
					string a = (QilLiteral)qilNode;
					if (a == value1)
					{
						qilNode = this._f.String("1");
					}
					else
					{
						if (a != value0 && !fwdCompat)
						{
							this.ReportError(SR.Xslt_BistateAttribute, new string[]
							{
								attName,
								value0,
								value1
							});
						}
						qilNode = this._f.String("0");
					}
				}
				else
				{
					QilIterator left;
					qilNode = this._f.Loop(left = this._f.Let(qilNode), this._f.Conditional(this._f.Eq(left, this._f.String(value1)), this._f.String("1"), fwdCompat ? this._f.String("0") : this._f.Conditional(this._f.Eq(left, this._f.String(value0)), this._f.String("0"), this._f.Error(this._lastScope.SourceLine, SR.Xslt_BistateAttribute, new string[]
					{
						attName,
						value0,
						value1
					}))));
				}
			}
			return qilNode;
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x0014CF50 File Offset: 0x0014BB50
		private void CompileSort(Sort sort, QilList keyList, ref LoopFocus parentLoop)
		{
			this.EnterScope(sort);
			bool forwardsCompatible = sort.ForwardsCompatible;
			QilNode qilNode = this.CompileXPathExpression(sort.Select);
			QilNode value;
			QilNode qilNode2;
			QilNode qilNode3;
			QilNode qilNode4;
			if (sort.Lang != null || sort.DataType != null || sort.Order != null || sort.CaseOrder != null)
			{
				LoopFocus curLoop = this._curLoop;
				this._curLoop = parentLoop;
				value = this.CompileLangAttribute(sort.Lang, forwardsCompatible);
				this.CompileDataTypeAttribute(sort.DataType, forwardsCompatible, ref qilNode, out qilNode2);
				qilNode3 = this.CompileOrderAttribute("order", sort.Order, "ascending", "descending", forwardsCompatible);
				qilNode4 = this.CompileOrderAttribute("case-order", sort.CaseOrder, "lower-first", "upper-first", forwardsCompatible);
				this._curLoop = curLoop;
			}
			else
			{
				qilNode = this._f.ConvertToString(qilNode);
				value = (qilNode2 = (qilNode3 = (qilNode4 = null)));
			}
			this._strConcat.Reset();
			this._strConcat.Append("http://collations.microsoft.com");
			this._strConcat.Append('/');
			this._strConcat.Append(value);
			char value2 = '?';
			if (qilNode3 != null)
			{
				this._strConcat.Append(value2);
				this._strConcat.Append("descendingOrder=");
				this._strConcat.Append(qilNode3);
				value2 = '&';
			}
			if (qilNode4 != null)
			{
				this._strConcat.Append(value2);
				this._strConcat.Append("upperFirst=");
				this._strConcat.Append(qilNode4);
			}
			QilNode qilNode5 = this._strConcat.ToQil();
			QilSortKey node = this._f.SortKey(qilNode, qilNode5);
			keyList.Add(node);
			if (qilNode2 != null)
			{
				node = this._f.SortKey(qilNode2, qilNode5.DeepClone(this._f.BaseFactory));
				keyList.Add(node);
			}
			this.ExitScope();
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x0014D11C File Offset: 0x0014BD1C
		private QilNode MatchPattern(QilNode pattern, QilIterator testNode)
		{
			if (pattern.NodeType == QilNodeType.Error)
			{
				return pattern;
			}
			QilList qilList;
			if (pattern.NodeType == QilNodeType.Sequence)
			{
				qilList = (QilList)pattern;
			}
			else
			{
				qilList = this._f.BaseFactory.Sequence();
				qilList.Add(pattern);
			}
			QilNode qilNode = this._f.False();
			int num = qilList.Count - 1;
			while (0 <= num)
			{
				QilLoop qilLoop = (QilLoop)qilList[num];
				qilNode = this._f.Or(this._refReplacer.Replace(qilLoop.Body, qilLoop.Variable, testNode), qilNode);
				num--;
			}
			return qilNode;
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x0014D1B4 File Offset: 0x0014BDB4
		private QilNode MatchCountPattern(QilNode countPattern, QilIterator testNode)
		{
			if (countPattern != null)
			{
				return this.MatchPattern(countPattern, testNode);
			}
			QilNode currentNode = this.GetCurrentNode();
			XmlNodeKindFlags nodeKinds = currentNode.XmlType.NodeKinds;
			if ((nodeKinds & nodeKinds - 1) != XmlNodeKindFlags.None)
			{
				return this._f.InvokeIsSameNodeSort(testNode, currentNode);
			}
			if (nodeKinds <= XmlNodeKindFlags.Text)
			{
				QilNode left;
				switch (nodeKinds)
				{
				case XmlNodeKindFlags.Document:
					return this._f.IsType(testNode, XmlQueryTypeFactory.Document);
				case XmlNodeKindFlags.Element:
					left = this._f.IsType(testNode, XmlQueryTypeFactory.Element);
					break;
				case XmlNodeKindFlags.Document | XmlNodeKindFlags.Element:
					goto IL_154;
				case XmlNodeKindFlags.Attribute:
					left = this._f.IsType(testNode, XmlQueryTypeFactory.Attribute);
					break;
				default:
					if (nodeKinds != XmlNodeKindFlags.Text)
					{
						goto IL_154;
					}
					return this._f.IsType(testNode, XmlQueryTypeFactory.Text);
				}
				return this._f.And(left, this._f.And(this._f.Eq(this._f.LocalNameOf(testNode), this._f.LocalNameOf(currentNode)), this._f.Eq(this._f.NamespaceUriOf(testNode), this._f.NamespaceUriOf(this.GetCurrentNode()))));
			}
			if (nodeKinds == XmlNodeKindFlags.Comment)
			{
				return this._f.IsType(testNode, XmlQueryTypeFactory.Comment);
			}
			if (nodeKinds == XmlNodeKindFlags.PI)
			{
				return this._f.And(this._f.IsType(testNode, XmlQueryTypeFactory.PI), this._f.Eq(this._f.LocalNameOf(testNode), this._f.LocalNameOf(currentNode)));
			}
			if (nodeKinds == XmlNodeKindFlags.Namespace)
			{
				return this._f.And(this._f.IsType(testNode, XmlQueryTypeFactory.Namespace), this._f.Eq(this._f.LocalNameOf(testNode), this._f.LocalNameOf(currentNode)));
			}
			IL_154:
			return this._f.False();
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x0014D384 File Offset: 0x0014BF84
		private QilNode PlaceMarker(QilNode countPattern, QilNode fromPattern, bool multiple)
		{
			QilNode countPattern2 = (countPattern != null) ? countPattern.DeepClone(this._f.BaseFactory) : null;
			QilIterator qilIterator;
			QilNode qilNode = this._f.Filter(qilIterator = this._f.For(this._f.AncestorOrSelf(this.GetCurrentNode())), this.MatchCountPattern(countPattern, qilIterator));
			QilNode qilNode2;
			if (multiple)
			{
				qilNode2 = this._f.DocOrderDistinct(qilNode);
			}
			else
			{
				qilNode2 = this._f.Filter(qilIterator = this._f.For(qilNode), this._f.Eq(this._f.PositionOf(qilIterator), this._f.Int32(1)));
			}
			QilNode binding;
			QilIterator qilIterator2;
			if (fromPattern == null)
			{
				binding = qilNode2;
			}
			else
			{
				QilNode binding2 = this._f.Filter(qilIterator = this._f.For(this._f.AncestorOrSelf(this.GetCurrentNode())), this.MatchPattern(fromPattern, qilIterator));
				QilNode binding3 = this._f.Filter(qilIterator = this._f.For(binding2), this._f.Eq(this._f.PositionOf(qilIterator), this._f.Int32(1)));
				binding = this._f.Loop(qilIterator = this._f.For(binding3), this._f.Filter(qilIterator2 = this._f.For(qilNode2), this._f.Before(qilIterator, qilIterator2)));
			}
			return this._f.Loop(qilIterator2 = this._f.For(binding), this._f.Add(this._f.Int32(1), this._f.Length(this._f.Filter(qilIterator = this._f.For(this._f.PrecedingSibling(qilIterator2)), this.MatchCountPattern(countPattern2, qilIterator)))));
		}

		// Token: 0x06002B45 RID: 11077 RVA: 0x0014D560 File Offset: 0x0014C160
		private QilNode PlaceMarkerAny(QilNode countPattern, QilNode fromPattern)
		{
			QilNode child;
			QilIterator qilIterator2;
			if (fromPattern == null)
			{
				QilNode binding = this._f.NodeRange(this._f.Root(this.GetCurrentNode()), this.GetCurrentNode());
				QilIterator qilIterator;
				child = this._f.Filter(qilIterator = this._f.For(binding), this.MatchCountPattern(countPattern, qilIterator));
			}
			else
			{
				QilIterator qilIterator;
				QilNode binding2 = this._f.Filter(qilIterator = this._f.For(this._f.Preceding(this.GetCurrentNode())), this.MatchPattern(fromPattern, qilIterator));
				QilNode binding3 = this._f.Filter(qilIterator = this._f.For(binding2), this._f.Eq(this._f.PositionOf(qilIterator), this._f.Int32(1)));
				QilIterator right;
				child = this._f.Loop(qilIterator = this._f.For(binding3), this._f.Filter(right = this._f.For(this._f.Filter(qilIterator2 = this._f.For(this._f.NodeRange(qilIterator, this.GetCurrentNode())), this.MatchCountPattern(countPattern, qilIterator2))), this._f.Not(this._f.Is(qilIterator, right))));
			}
			return this._f.Loop(qilIterator2 = this._f.Let(this._f.Length(child)), this._f.Conditional(this._f.Eq(qilIterator2, this._f.Int32(0)), this._f.Sequence(), qilIterator2));
		}

		// Token: 0x06002B46 RID: 11078 RVA: 0x0014D708 File Offset: 0x0014C308
		private QilNode CompileLetterValueAttribute(string attValue, bool fwdCompat)
		{
			QilNode qilNode = this.CompileStringAvt(attValue);
			if (qilNode == null)
			{
				return this._f.String("default");
			}
			if (qilNode.NodeType == QilNodeType.LiteralString)
			{
				string a = (QilLiteral)qilNode;
				if (a != "alphabetic" && a != "traditional")
				{
					if (fwdCompat)
					{
						return this._f.String("default");
					}
					this.ReportError(SR.Xslt_BistateAttribute, new string[]
					{
						"letter-value",
						"alphabetic",
						"traditional"
					});
				}
				return qilNode;
			}
			QilIterator qilIterator = this._f.Let(qilNode);
			return this._f.Loop(qilIterator, this._f.Conditional(this._f.Or(this._f.Eq(qilIterator, this._f.String("alphabetic")), this._f.Eq(qilIterator, this._f.String("traditional"))), qilIterator, fwdCompat ? this._f.String("default") : this._f.Error(this._lastScope.SourceLine, SR.Xslt_BistateAttribute, new string[]
			{
				"letter-value",
				"alphabetic",
				"traditional"
			})));
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x0014D85C File Offset: 0x0014C45C
		private QilNode CompileGroupingSeparatorAttribute(string attValue, bool fwdCompat)
		{
			QilNode qilNode = this.CompileStringAvt(attValue);
			if (qilNode == null)
			{
				qilNode = this._f.String(string.Empty);
			}
			else if (qilNode.NodeType == QilNodeType.LiteralString)
			{
				string text = (QilLiteral)qilNode;
				if (text.Length != 1)
				{
					if (!fwdCompat)
					{
						this.ReportError(SR.Xslt_CharAttribute, new string[]
						{
							"grouping-separator"
						});
					}
					qilNode = this._f.String(string.Empty);
				}
			}
			else
			{
				QilIterator qilIterator = this._f.Let(qilNode);
				qilNode = this._f.Loop(qilIterator, this._f.Conditional(this._f.Eq(this._f.StrLength(qilIterator), this._f.Int32(1)), qilIterator, fwdCompat ? this._f.String(string.Empty) : this._f.Error(this._lastScope.SourceLine, SR.Xslt_CharAttribute, new string[]
				{
					"grouping-separator"
				})));
			}
			return qilNode;
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x0014D968 File Offset: 0x0014C568
		private QilNode CompileGroupingSizeAttribute(string attValue, bool fwdCompat)
		{
			QilNode qilNode = this.CompileStringAvt(attValue);
			if (qilNode == null)
			{
				return this._f.Double(0.0);
			}
			if (qilNode.NodeType != QilNodeType.LiteralString)
			{
				QilIterator qilIterator = this._f.Let(this._f.ConvertToNumber(qilNode));
				return this._f.Loop(qilIterator, this._f.Conditional(this._f.And(this._f.Lt(this._f.Double(0.0), qilIterator), this._f.Lt(qilIterator, this._f.Double(2147483647.0))), qilIterator, this._f.Double(0.0)));
			}
			string s = (QilLiteral)qilNode;
			double num = XsltFunctions.Round(XPathConvert.StringToDouble(s));
			if (0.0 <= num && num <= 2147483647.0)
			{
				return this._f.Double(num);
			}
			return this._f.Double(0.0);
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x0014DA80 File Offset: 0x0014C680
		private QilNode CompileNumber(Number num)
		{
			QilNode value;
			if (num.Value != null)
			{
				value = this._f.ConvertToNumber(this.CompileXPathExpression(num.Value));
			}
			else
			{
				QilNode countPattern = (num.Count != null) ? this.CompileNumberPattern(num.Count) : null;
				QilNode fromPattern = (num.From != null) ? this.CompileNumberPattern(num.From) : null;
				NumberLevel level = num.Level;
				if (level != NumberLevel.Single)
				{
					if (level != NumberLevel.Multiple)
					{
						value = this.PlaceMarkerAny(countPattern, fromPattern);
					}
					else
					{
						value = this.PlaceMarker(countPattern, fromPattern, true);
					}
				}
				else
				{
					value = this.PlaceMarker(countPattern, fromPattern, false);
				}
			}
			bool forwardsCompatible = num.ForwardsCompatible;
			return this._f.TextCtor(this._f.InvokeNumberFormat(value, this.CompileStringAvt(num.Format), this.CompileLangAttributeToLcid(num.Lang, forwardsCompatible), this.CompileLetterValueAttribute(num.LetterValue, forwardsCompatible), this.CompileGroupingSeparatorAttribute(num.GroupingSeparator, forwardsCompatible), this.CompileGroupingSizeAttribute(num.GroupingSize, forwardsCompatible)));
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x0014DB74 File Offset: 0x0014C774
		private void CompileAndSortMatches(Stylesheet sheet)
		{
			foreach (Template template in sheet.Templates)
			{
				if (template.Match != null)
				{
					this.EnterScope(template);
					QilNode qilNode = this.CompileMatchPattern(template.Match);
					if (qilNode.NodeType == QilNodeType.Sequence)
					{
						QilList qilList = (QilList)qilNode;
						for (int i = 0; i < qilList.Count; i++)
						{
							sheet.AddTemplateMatch(template, (QilLoop)qilList[i]);
						}
					}
					else
					{
						sheet.AddTemplateMatch(template, (QilLoop)qilNode);
					}
					this.ExitScope();
				}
			}
			sheet.SortTemplateMatches();
			foreach (Stylesheet sheet2 in sheet.Imports)
			{
				this.CompileAndSortMatches(sheet2);
			}
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x0014DC5C File Offset: 0x0014C85C
		private void CompileKeys()
		{
			for (int i = 0; i < this._compiler.Keys.Count; i++)
			{
				foreach (Key key in this._compiler.Keys[i])
				{
					this.EnterScope(key);
					QilParameter qilParameter = this._f.Parameter(XmlQueryTypeFactory.NodeNotRtf);
					this._singlFocus.SetFocus(qilParameter);
					QilIterator qilIterator = this._f.For(this._f.OptimizeBarrier(this.CompileKeyMatch(key.Match)));
					this._singlFocus.SetFocus(qilIterator);
					QilIterator qilIterator2 = this._f.For(this.CompileKeyUse(key));
					qilIterator2 = this._f.For(this._f.OptimizeBarrier(this._f.Loop(qilIterator2, this._f.ConvertToString(qilIterator2))));
					QilParameter qilParameter2 = this._f.Parameter(XmlQueryTypeFactory.StringX);
					QilFunction qilFunction = this._f.Function(this._f.FormalParameterList(qilParameter, qilParameter2), this._f.Filter(qilIterator, this._f.Not(this._f.IsEmpty(this._f.Filter(qilIterator2, this._f.Eq(qilIterator2, qilParameter2))))), this._f.False());
					qilFunction.DebugName = key.GetDebugName();
					QilGenerator.SetLineInfo(qilFunction, key.SourceLine);
					key.Function = qilFunction;
					this._functions.Add(qilFunction);
					this.ExitScope();
				}
			}
			this._singlFocus.SetFocus(null);
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x0014DE3C File Offset: 0x0014CA3C
		private void CreateGlobalVarPars()
		{
			foreach (VarPar varPar in this._compiler.ExternalPars)
			{
				this.CreateGlobalVarPar(varPar);
			}
			foreach (VarPar varPar2 in this._compiler.GlobalVars)
			{
				this.CreateGlobalVarPar(varPar2);
			}
		}

		// Token: 0x06002B4D RID: 11085 RVA: 0x0014DEDC File Offset: 0x0014CADC
		private void CreateGlobalVarPar(VarPar varPar)
		{
			XmlQueryType t = this.ChooseBestType(varPar);
			QilIterator qilIterator;
			if (varPar.NodeType == XslNodeType.Variable)
			{
				qilIterator = this._f.Let(this._f.Unknown(t));
			}
			else
			{
				qilIterator = this._f.Parameter(null, varPar.Name, t);
			}
			qilIterator.DebugName = varPar.Name.ToString();
			varPar.Value = qilIterator;
			QilGenerator.SetLineInfo(qilIterator, varPar.SourceLine);
			this._scope.AddVariable(varPar.Name, qilIterator);
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x0014DF60 File Offset: 0x0014CB60
		private void CompileGlobalVariables()
		{
			this._singlFocus.SetFocus(SingletonFocusType.InitialDocumentNode);
			foreach (VarPar varPar in this._compiler.ExternalPars)
			{
				this._extPars.Add(this.CompileGlobalVarPar(varPar));
			}
			foreach (VarPar varPar2 in this._compiler.GlobalVars)
			{
				this._gloVars.Add(this.CompileGlobalVarPar(varPar2));
			}
			this._singlFocus.SetFocus(null);
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x0014E030 File Offset: 0x0014CC30
		private QilIterator CompileGlobalVarPar(VarPar varPar)
		{
			QilIterator qilIterator = (QilIterator)varPar.Value;
			QilList nsList = this.EnterScope(varPar);
			QilNode qilNode = this.CompileVarParValue(varPar);
			QilGenerator.SetLineInfo(qilNode, qilIterator.SourceLine);
			qilNode = this.AddCurrentPositionLast(qilNode);
			qilNode = this.SetDebugNs(qilNode, nsList);
			qilIterator.SourceLine = SourceLineInfo.NoSource;
			qilIterator.Binding = qilNode;
			this.ExitScope();
			return qilIterator;
		}

		// Token: 0x06002B50 RID: 11088 RVA: 0x0014E090 File Offset: 0x0014CC90
		private void ReportErrorInXPath(XslLoadException e)
		{
			XPathCompileException ex = e as XPathCompileException;
			string text = (ex != null) ? ex.FormatDetailedMessage() : e.Message;
			this._compiler.ReportError(this._lastScope.SourceLine, SR.Xml_UserException, new string[]
			{
				text
			});
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x0014E0DB File Offset: 0x0014CCDB
		private QilNode PhantomXPathExpression()
		{
			return this._f.TypeAssert(this._f.Sequence(), XmlQueryTypeFactory.ItemS);
		}

		// Token: 0x06002B52 RID: 11090 RVA: 0x0014E0F8 File Offset: 0x0014CCF8
		private QilNode PhantomKeyMatch()
		{
			return this._f.TypeAssert(this._f.Sequence(), XmlQueryTypeFactory.NodeNotRtfS);
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x0014E118 File Offset: 0x0014CD18
		private QilNode CompileXPathExpression(string expr)
		{
			this.SetEnvironmentFlags(true, true, true);
			QilNode qilNode;
			if (expr == null)
			{
				qilNode = this.PhantomXPathExpression();
			}
			else
			{
				try
				{
					XPathScanner scanner = new XPathScanner(expr);
					qilNode = this._xpathParser.Parse(scanner, this._xpathBuilder, LexKind.Eof);
				}
				catch (XslLoadException ex)
				{
					if (this._xslVersion != XslVersion.ForwardsCompatible)
					{
						this.ReportErrorInXPath(ex);
					}
					qilNode = this._f.Error(this._f.String(ex.Message));
				}
			}
			if (qilNode is QilIterator)
			{
				qilNode = this._f.Nop(qilNode);
			}
			return qilNode;
		}

		// Token: 0x06002B54 RID: 11092 RVA: 0x0014E1B0 File Offset: 0x0014CDB0
		private QilNode CompileNodeSetExpression(string expr)
		{
			QilNode qilNode = this._f.TryEnsureNodeSet(this.CompileXPathExpression(expr));
			if (qilNode == null)
			{
				XPathCompileException ex = new XPathCompileException(expr, 0, expr.Length, SR.XPath_NodeSetExpected, null);
				if (this._xslVersion != XslVersion.ForwardsCompatible)
				{
					this.ReportErrorInXPath(ex);
				}
				qilNode = this._f.Error(this._f.String(ex.Message));
			}
			return qilNode;
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x0014E218 File Offset: 0x0014CE18
		private QilNode CompileXPathExpressionWithinAvt(string expr, ref int pos)
		{
			int num = pos;
			this.SetEnvironmentFlags(true, true, true);
			QilNode qilNode;
			try
			{
				XPathScanner xpathScanner = new XPathScanner(expr, pos);
				qilNode = this._xpathParser.Parse(xpathScanner, this._xpathBuilder, LexKind.RBrace);
				pos = xpathScanner.LexStart + 1;
			}
			catch (XslLoadException ex)
			{
				if (this._xslVersion != XslVersion.ForwardsCompatible)
				{
					this.ReportErrorInXPath(ex);
				}
				qilNode = this._f.Error(this._f.String(ex.Message));
				pos = expr.Length;
			}
			if (qilNode is QilIterator)
			{
				qilNode = this._f.Nop(qilNode);
			}
			return qilNode;
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x0014E2BC File Offset: 0x0014CEBC
		private QilNode CompileMatchPattern(string pttrn)
		{
			this.SetEnvironmentFlags(false, false, true);
			QilNode qilNode;
			try
			{
				XPathScanner scanner = new XPathScanner(pttrn);
				qilNode = this._ptrnParser.Parse(scanner, this._ptrnBuilder);
			}
			catch (XslLoadException ex)
			{
				if (this._xslVersion != XslVersion.ForwardsCompatible)
				{
					this.ReportErrorInXPath(ex);
				}
				qilNode = this._f.Loop(this._f.For(this._ptrnBuilder.FixupNode), this._f.Error(this._f.String(ex.Message)));
				XPathPatternBuilder.SetPriority(qilNode, 0.5);
			}
			return qilNode;
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x0014E360 File Offset: 0x0014CF60
		private QilNode CompileNumberPattern(string pttrn)
		{
			this.SetEnvironmentFlags(true, false, true);
			QilNode result;
			try
			{
				XPathScanner scanner = new XPathScanner(pttrn);
				result = this._ptrnParser.Parse(scanner, this._ptrnBuilder);
			}
			catch (XslLoadException ex)
			{
				if (this._xslVersion != XslVersion.ForwardsCompatible)
				{
					this.ReportErrorInXPath(ex);
				}
				result = this._f.Error(this._f.String(ex.Message));
			}
			return result;
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x0014E3D4 File Offset: 0x0014CFD4
		private QilNode CompileKeyMatch(string pttrn)
		{
			if (this._keyMatchBuilder == null)
			{
				this._keyMatchBuilder = new KeyMatchBuilder(this);
			}
			this.SetEnvironmentFlags(false, false, false);
			QilNode result;
			if (pttrn == null)
			{
				result = this.PhantomKeyMatch();
			}
			else
			{
				try
				{
					XPathScanner scanner = new XPathScanner(pttrn);
					result = this._ptrnParser.Parse(scanner, this._keyMatchBuilder);
				}
				catch (XslLoadException ex)
				{
					if (this._xslVersion != XslVersion.ForwardsCompatible)
					{
						this.ReportErrorInXPath(ex);
					}
					result = this._f.Error(this._f.String(ex.Message));
				}
			}
			return result;
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x0014E468 File Offset: 0x0014D068
		private QilNode CompileKeyUse(Key key)
		{
			string use = key.Use;
			this.SetEnvironmentFlags(false, true, false);
			QilNode qilNode;
			if (use == null)
			{
				qilNode = this._f.Error(this._f.String(XslLoadException.CreateMessage(key.SourceLine, SR.Xslt_MissingAttribute, new string[]
				{
					"use"
				})));
			}
			else
			{
				try
				{
					XPathScanner scanner = new XPathScanner(use);
					qilNode = this._xpathParser.Parse(scanner, this._xpathBuilder, LexKind.Eof);
				}
				catch (XslLoadException ex)
				{
					if (this._xslVersion != XslVersion.ForwardsCompatible)
					{
						this.ReportErrorInXPath(ex);
					}
					qilNode = this._f.Error(this._f.String(ex.Message));
				}
			}
			if (qilNode is QilIterator)
			{
				qilNode = this._f.Nop(qilNode);
			}
			return qilNode;
		}

		// Token: 0x06002B5A RID: 11098 RVA: 0x0014E534 File Offset: 0x0014D134
		private QilNode ResolveQNameDynamic(bool ignoreDefaultNs, QilNode qilName)
		{
			QilList qilList = this._f.BaseFactory.Sequence();
			if (ignoreDefaultNs)
			{
				qilList.Add(this._f.NamespaceDecl(this._f.String(string.Empty), this._f.String(string.Empty)));
			}
			foreach (CompilerScopeManager<QilIterator>.ScopeRecord scopeRecord in this._scope)
			{
				string ncName = scopeRecord.ncName;
				string nsUri = scopeRecord.nsUri;
				if (!ignoreDefaultNs || ncName.Length != 0)
				{
					qilList.Add(this._f.NamespaceDecl(this._f.String(ncName), this._f.String(nsUri)));
				}
			}
			return this._f.StrParseQName(qilName, qilList);
		}

		// Token: 0x06002B5B RID: 11099 RVA: 0x0014E5F6 File Offset: 0x0014D1F6
		private QilNode GenerateApply(StylesheetLevel sheet, XslNode node)
		{
			if (this._compiler.Settings.CheckOnly)
			{
				return this._f.Sequence();
			}
			return this.InvokeApplyFunction(sheet, node.Name, node.Content);
		}

		// Token: 0x06002B5C RID: 11100 RVA: 0x0014E62C File Offset: 0x0014D22C
		private void SetArg(IList<XslNode> args, int pos, QilName name, QilNode value)
		{
			VarPar varPar;
			if (args.Count <= pos || args[pos].Name != name)
			{
				varPar = AstFactory.WithParam(name);
				args.Insert(pos, varPar);
			}
			else
			{
				varPar = (VarPar)args[pos];
			}
			varPar.Value = value;
		}

		// Token: 0x06002B5D RID: 11101 RVA: 0x0014E67C File Offset: 0x0014D27C
		private IList<XslNode> AddRemoveImplicitArgs(IList<XslNode> args, XslFlags flags)
		{
			if (this.IsDebug)
			{
				flags = XslFlags.FocusFilter;
			}
			if ((flags & XslFlags.FocusFilter) != XslFlags.None)
			{
				if (args == null || args.IsReadOnly)
				{
					args = new List<XslNode>(3);
				}
				int num = 0;
				if ((flags & XslFlags.Current) != XslFlags.None)
				{
					this.SetArg(args, num++, this._nameCurrent, this.GetCurrentNode());
				}
				if ((flags & XslFlags.Position) != XslFlags.None)
				{
					this.SetArg(args, num++, this._namePosition, this.GetCurrentPosition());
				}
				if ((flags & XslFlags.Last) != XslFlags.None)
				{
					this.SetArg(args, num++, this._nameLast, this.GetLastPosition());
				}
			}
			return args;
		}

		// Token: 0x06002B5E RID: 11102 RVA: 0x0014E71C File Offset: 0x0014D31C
		private bool FillupInvokeArgs(IList<QilNode> formalArgs, IList<XslNode> actualArgs, QilList invokeArgs)
		{
			if (actualArgs.Count != formalArgs.Count)
			{
				return false;
			}
			invokeArgs.Clear();
			for (int i = 0; i < formalArgs.Count; i++)
			{
				QilName name = ((QilParameter)formalArgs[i]).Name;
				XmlQueryType xmlType = formalArgs[i].XmlType;
				QilNode qilNode = null;
				int j = 0;
				while (j < actualArgs.Count)
				{
					VarPar varPar = (VarPar)actualArgs[j];
					if (name.Equals(varPar.Name))
					{
						QilNode value = varPar.Value;
						XmlQueryType xmlType2 = value.XmlType;
						if (xmlType2 != xmlType && (!xmlType2.IsNode || !xmlType.IsNode || !xmlType2.IsSubtypeOf(xmlType)))
						{
							return false;
						}
						qilNode = value;
						break;
					}
					else
					{
						j++;
					}
				}
				if (qilNode == null)
				{
					return false;
				}
				invokeArgs.Add(qilNode);
			}
			return true;
		}

		// Token: 0x06002B5F RID: 11103 RVA: 0x0014E7F8 File Offset: 0x0014D3F8
		private QilNode InvokeApplyFunction(StylesheetLevel sheet, QilName mode, IList<XslNode> actualArgs)
		{
			XslFlags xslFlags;
			if (!sheet.ModeFlags.TryGetValue(mode, out xslFlags))
			{
				xslFlags = XslFlags.None;
			}
			xslFlags |= XslFlags.Current;
			actualArgs = this.AddRemoveImplicitArgs(actualArgs, xslFlags);
			QilList qilList = this._f.ActualParameterList();
			QilFunction qilFunction = null;
			List<QilFunction> list;
			if (!sheet.ApplyFunctions.TryGetValue(mode, out list))
			{
				list = (sheet.ApplyFunctions[mode] = new List<QilFunction>());
			}
			foreach (QilFunction qilFunction2 in list)
			{
				if (this.FillupInvokeArgs(qilFunction2.Arguments, actualArgs, qilList))
				{
					qilFunction = qilFunction2;
					break;
				}
			}
			if (qilFunction == null)
			{
				qilList.Clear();
				QilList qilList2 = this._f.FormalParameterList();
				for (int i = 0; i < actualArgs.Count; i++)
				{
					VarPar varPar = (VarPar)actualArgs[i];
					qilList.Add(varPar.Value);
					QilParameter qilParameter = this._f.Parameter((i == 0) ? XmlQueryTypeFactory.NodeNotRtf : varPar.Value.XmlType);
					qilParameter.Name = this.CloneName(varPar.Name);
					qilList2.Add(qilParameter);
					varPar.Value = qilParameter;
				}
				qilFunction = this._f.Function(qilList2, this._f.Boolean((xslFlags & XslFlags.SideEffects) > XslFlags.None), XmlQueryTypeFactory.NodeNotRtfS);
				string str = (mode.LocalName.Length == 0) ? string.Empty : (" mode=\"" + mode.QualifiedName + "\"");
				qilFunction.DebugName = ((sheet is RootLevel) ? "<xsl:apply-templates" : "<xsl:apply-imports") + str + ">";
				list.Add(qilFunction);
				this._functions.Add(qilFunction);
				QilIterator qilIterator = (QilIterator)qilList2[0];
				QilIterator qilIterator2 = this._f.For(this._f.Content(qilIterator));
				QilNode qilNode = this._f.Filter(qilIterator2, this._f.IsType(qilIterator2, XmlQueryTypeFactory.Content));
				qilNode.XmlType = XmlQueryTypeFactory.ContentS;
				LoopFocus curLoop = this._curLoop;
				this._curLoop.SetFocus(this._f.For(qilNode));
				QilNode qilNode2 = this.InvokeApplyFunction(this._compiler.Root, mode, null);
				if (this.IsDebug)
				{
					qilNode2 = this._f.Sequence(this.InvokeOnCurrentNodeChanged(), qilNode2);
				}
				QilLoop center = this._curLoop.ConstructLoop(qilNode2);
				this._curLoop = curLoop;
				QilTernary otherwise = this._f.BaseFactory.Conditional(this._f.IsType(qilIterator, this._elementOrDocumentType), center, this._f.Conditional(this._f.IsType(qilIterator, this._textOrAttributeType), this._f.TextCtor(this._f.XPathNodeValue(qilIterator)), this._f.Sequence()));
				this._matcherBuilder.CollectPatterns(sheet, mode);
				qilFunction.Definition = this._matcherBuilder.BuildMatcher(qilIterator, actualArgs, otherwise);
			}
			return this._f.Invoke(qilFunction, qilList);
		}

		// Token: 0x06002B60 RID: 11104 RVA: 0x0014EB28 File Offset: 0x0014D728
		public void ReportError(string res, params string[] args)
		{
			this._compiler.ReportError(this._lastScope.SourceLine, res, args);
		}

		// Token: 0x06002B61 RID: 11105 RVA: 0x0014EB42 File Offset: 0x0014D742
		public void ReportWarning(string res, params string[] args)
		{
			this._compiler.ReportWarning(this._lastScope.SourceLine, res, args);
		}

		// Token: 0x06002B62 RID: 11106 RVA: 0x0014EB5C File Offset: 0x0014D75C
		private string ResolvePrefix(bool ignoreDefaultNs, string prefix)
		{
			if (ignoreDefaultNs && prefix.Length == 0)
			{
				return string.Empty;
			}
			string text = this._scope.LookupNamespace(prefix);
			if (text == null)
			{
				if (prefix.Length == 0)
				{
					text = string.Empty;
				}
				else
				{
					this.ReportError(SR.Xslt_InvalidPrefix, new string[]
					{
						prefix
					});
					text = this._compiler.CreatePhantomNamespace();
				}
			}
			return text;
		}

		// Token: 0x06002B63 RID: 11107 RVA: 0x0014EBBC File Offset: 0x0014D7BC
		private void SetLineInfoCheck(QilNode n, ISourceLineInfo lineInfo)
		{
			if (n.SourceLine == null)
			{
				QilGenerator.SetLineInfo(n, lineInfo);
			}
		}

		// Token: 0x06002B64 RID: 11108 RVA: 0x0014EBD0 File Offset: 0x0014D7D0
		private static QilNode SetLineInfo(QilNode n, ISourceLineInfo lineInfo)
		{
			if (lineInfo != null && 0 < lineInfo.Start.Line && lineInfo.Start.LessOrEqual(lineInfo.End))
			{
				n.SourceLine = lineInfo;
			}
			return n;
		}

		// Token: 0x06002B65 RID: 11109 RVA: 0x0014EC10 File Offset: 0x0014D810
		private QilNode AddDebugVariable(QilName name, QilNode value, QilNode content)
		{
			QilIterator qilIterator = this._f.Let(value);
			qilIterator.DebugName = name.ToString();
			return this._f.Loop(qilIterator, content);
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x0014EC44 File Offset: 0x0014D844
		private QilNode SetDebugNs(QilNode n, QilList nsList)
		{
			if (n != null && nsList != null)
			{
				QilNode qilNode = this.GetNsVar(nsList);
				if (qilNode.XmlType.Cardinality == XmlQueryCardinality.One)
				{
					qilNode = this._f.TypeAssert(qilNode, XmlQueryTypeFactory.NamespaceS);
				}
				n = this.AddDebugVariable(this.CloneName(this._nameNamespaces), qilNode, n);
			}
			return n;
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x0014ECA0 File Offset: 0x0014D8A0
		private QilNode AddCurrentPositionLast(QilNode content)
		{
			if (this.IsDebug)
			{
				content = this.AddDebugVariable(this.CloneName(this._nameLast), this.GetLastPosition(), content);
				content = this.AddDebugVariable(this.CloneName(this._namePosition), this.GetCurrentPosition(), content);
				content = this.AddDebugVariable(this.CloneName(this._nameCurrent), this.GetCurrentNode(), content);
			}
			return content;
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x0014ED07 File Offset: 0x0014D907
		private QilName CloneName(QilName name)
		{
			return (QilName)name.ShallowClone(this._f.BaseFactory);
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x0014ED1F File Offset: 0x0014D91F
		private void SetEnvironmentFlags(bool allowVariables, bool allowCurrent, bool allowKey)
		{
			this._allowVariables = allowVariables;
			this._allowCurrent = allowCurrent;
			this._allowKey = allowKey;
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06002B6A RID: 11114 RVA: 0x0014ED36 File Offset: 0x0014D936
		XPathQilFactory IXPathEnvironment.Factory
		{
			get
			{
				return this._f;
			}
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x0014ED3E File Offset: 0x0014D93E
		QilNode IFocus.GetCurrent()
		{
			return this.GetCurrentNode();
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x0014ED46 File Offset: 0x0014D946
		QilNode IFocus.GetPosition()
		{
			return this.GetCurrentPosition();
		}

		// Token: 0x06002B6D RID: 11117 RVA: 0x0014ED4E File Offset: 0x0014D94E
		QilNode IFocus.GetLast()
		{
			return this.GetLastPosition();
		}

		// Token: 0x06002B6E RID: 11118 RVA: 0x0014ED56 File Offset: 0x0014D956
		string IXPathEnvironment.ResolvePrefix(string prefix)
		{
			return this.ResolvePrefixThrow(true, prefix);
		}

		// Token: 0x06002B6F RID: 11119 RVA: 0x0014ED60 File Offset: 0x0014D960
		QilNode IXPathEnvironment.ResolveVariable(string prefix, string name)
		{
			if (!this._allowVariables)
			{
				throw new XslLoadException(SR.Xslt_VariablesNotAllowed, Array.Empty<string>());
			}
			string uri = this.ResolvePrefixThrow(true, prefix);
			QilNode qilNode = this._scope.LookupVariable(name, uri);
			if (qilNode == null)
			{
				throw new XslLoadException(SR.Xslt_InvalidVariable, new string[]
				{
					Compiler.ConstructQName(prefix, name)
				});
			}
			XmlQueryType xmlType = qilNode.XmlType;
			if (qilNode.NodeType == QilNodeType.Parameter && xmlType.IsNode && xmlType.IsNotRtf && xmlType.MaybeMany && !xmlType.IsDod)
			{
				qilNode = this._f.TypeAssert(qilNode, XmlQueryTypeFactory.NodeSDod);
			}
			return qilNode;
		}

		// Token: 0x06002B70 RID: 11120 RVA: 0x0014EE00 File Offset: 0x0014DA00
		QilNode IXPathEnvironment.ResolveFunction(string prefix, string name, IList<QilNode> args, IFocus env)
		{
			if (prefix.Length != 0)
			{
				string text = this.ResolvePrefixThrow(true, prefix);
				if (text == "urn:schemas-microsoft-com:xslt")
				{
					if (name == "node-set")
					{
						XPathBuilder.FunctionInfo<QilGenerator.FuncId>.CheckArity(1, 1, name, args.Count);
						return this.CompileMsNodeSet(args[0]);
					}
					if (name == "string-compare")
					{
						XPathBuilder.FunctionInfo<QilGenerator.FuncId>.CheckArity(2, 4, name, args.Count);
						return this._f.InvokeMsStringCompare(this._f.ConvertToString(args[0]), this._f.ConvertToString(args[1]), (2 < args.Count) ? this._f.ConvertToString(args[2]) : this._f.String(string.Empty), (3 < args.Count) ? this._f.ConvertToString(args[3]) : this._f.String(string.Empty));
					}
					if (name == "utc")
					{
						XPathBuilder.FunctionInfo<QilGenerator.FuncId>.CheckArity(1, 1, name, args.Count);
						return this._f.InvokeMsUtc(this._f.ConvertToString(args[0]));
					}
					if (name == "format-date" || name == "format-time")
					{
						XPathBuilder.FunctionInfo<QilGenerator.FuncId>.CheckArity(1, 3, name, args.Count);
						return this._f.InvokeMsFormatDateTime(this._f.ConvertToString(args[0]), (1 < args.Count) ? this._f.ConvertToString(args[1]) : this._f.String(string.Empty), (2 < args.Count) ? this._f.ConvertToString(args[2]) : this._f.String(string.Empty), this._f.Boolean(name == "format-date"));
					}
					if (name == "local-name")
					{
						XPathBuilder.FunctionInfo<QilGenerator.FuncId>.CheckArity(1, 1, name, args.Count);
						return this._f.InvokeMsLocalName(this._f.ConvertToString(args[0]));
					}
					if (name == "namespace-uri")
					{
						XPathBuilder.FunctionInfo<QilGenerator.FuncId>.CheckArity(1, 1, name, args.Count);
						return this._f.InvokeMsNamespaceUri(this._f.ConvertToString(args[0]), env.GetCurrent());
					}
					if (name == "number")
					{
						XPathBuilder.FunctionInfo<QilGenerator.FuncId>.CheckArity(1, 1, name, args.Count);
						return this._f.InvokeMsNumber(args[0]);
					}
				}
				if (text == "http://exslt.org/common")
				{
					if (name == "node-set")
					{
						XPathBuilder.FunctionInfo<QilGenerator.FuncId>.CheckArity(1, 1, name, args.Count);
						return this.CompileMsNodeSet(args[0]);
					}
					if (name == "object-type")
					{
						XPathBuilder.FunctionInfo<QilGenerator.FuncId>.CheckArity(1, 1, name, args.Count);
						return this.EXslObjectType(args[0]);
					}
				}
				for (int i = 0; i < args.Count; i++)
				{
					args[i] = this._f.SafeDocOrderDistinct(args[i]);
				}
				if (this._compiler.Settings.EnableScript)
				{
					XmlExtensionFunction xmlExtensionFunction = this._compiler.Scripts.ResolveFunction(name, text, args.Count, this);
					if (xmlExtensionFunction != null)
					{
						return this.GenerateScriptCall(this._f.QName(name, text, prefix), xmlExtensionFunction, args);
					}
				}
				else if (this._compiler.Scripts.ScriptClasses.ContainsKey(text))
				{
					this.ReportWarning(SR.Xslt_ScriptsProhibited, Array.Empty<string>());
					return this._f.Error(this._lastScope.SourceLine, SR.Xslt_ScriptsProhibited, Array.Empty<string>());
				}
				return this._f.XsltInvokeLateBound(this._f.QName(name, text, prefix), args);
			}
			XPathBuilder.FunctionInfo<QilGenerator.FuncId> functionInfo;
			if (!QilGenerator.FunctionTable.TryGetValue(name, out functionInfo))
			{
				throw new XslLoadException(SR.Xslt_UnknownXsltFunction, new string[]
				{
					Compiler.ConstructQName(prefix, name)
				});
			}
			functionInfo.CastArguments(args, name, this._f);
			switch (functionInfo.id)
			{
			case QilGenerator.FuncId.Current:
				if (!this._allowCurrent)
				{
					throw new XslLoadException(SR.Xslt_CurrentNotAllowed, Array.Empty<string>());
				}
				return ((IFocus)this).GetCurrent();
			case QilGenerator.FuncId.Document:
				return this.CompileFnDocument(args[0], (args.Count > 1) ? args[1] : null);
			case QilGenerator.FuncId.Key:
				if (!this._allowKey)
				{
					throw new XslLoadException(SR.Xslt_KeyNotAllowed, Array.Empty<string>());
				}
				return this.CompileFnKey(args[0], args[1], env);
			case QilGenerator.FuncId.FormatNumber:
				return this.CompileFormatNumber(args[0], args[1], (args.Count > 2) ? args[2] : null);
			case QilGenerator.FuncId.UnparsedEntityUri:
				return this.CompileUnparsedEntityUri(args[0]);
			case QilGenerator.FuncId.GenerateId:
				return this.CompileGenerateId((args.Count > 0) ? args[0] : env.GetCurrent());
			case QilGenerator.FuncId.SystemProperty:
				return this.CompileSystemProperty(args[0]);
			case QilGenerator.FuncId.ElementAvailable:
				return this.CompileElementAvailable(args[0]);
			case QilGenerator.FuncId.FunctionAvailable:
				return this.CompileFunctionAvailable(args[0]);
			default:
				return null;
			}
		}

		// Token: 0x06002B71 RID: 11121 RVA: 0x0014F334 File Offset: 0x0014DF34
		private QilNode GenerateScriptCall(QilName name, XmlExtensionFunction scrFunc, IList<QilNode> args)
		{
			for (int i = 0; i < args.Count; i++)
			{
				XmlQueryType xmlArgumentType = scrFunc.GetXmlArgumentType(i);
				XmlTypeCode typeCode = xmlArgumentType.TypeCode;
				if (typeCode != XmlTypeCode.Item)
				{
					if (typeCode != XmlTypeCode.Node)
					{
						switch (typeCode)
						{
						case XmlTypeCode.String:
							args[i] = this._f.ConvertToString(args[i]);
							break;
						case XmlTypeCode.Boolean:
							args[i] = this._f.ConvertToBoolean(args[i]);
							break;
						case XmlTypeCode.Double:
							args[i] = this._f.ConvertToNumber(args[i]);
							break;
						}
					}
					else
					{
						args[i] = (xmlArgumentType.IsSingleton ? this._f.ConvertToNode(args[i]) : this._f.ConvertToNodeSet(args[i]));
					}
				}
			}
			return this._f.XsltInvokeEarlyBound(name, scrFunc.Method, scrFunc.XmlReturnType, args);
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x0014F434 File Offset: 0x0014E034
		private string ResolvePrefixThrow(bool ignoreDefaultNs, string prefix)
		{
			if (ignoreDefaultNs && prefix.Length == 0)
			{
				return string.Empty;
			}
			string text = this._scope.LookupNamespace(prefix);
			if (text == null)
			{
				if (prefix.Length != 0)
				{
					throw new XslLoadException(SR.Xslt_InvalidPrefix, new string[]
					{
						prefix
					});
				}
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x0014F488 File Offset: 0x0014E088
		private static Dictionary<string, XPathBuilder.FunctionInfo<QilGenerator.FuncId>> CreateFunctionTable()
		{
			return new Dictionary<string, XPathBuilder.FunctionInfo<QilGenerator.FuncId>>(16)
			{
				{
					"current",
					new XPathBuilder.FunctionInfo<QilGenerator.FuncId>(QilGenerator.FuncId.Current, 0, 0, null)
				},
				{
					"document",
					new XPathBuilder.FunctionInfo<QilGenerator.FuncId>(QilGenerator.FuncId.Document, 1, 2, QilGenerator.s_argFnDocument)
				},
				{
					"key",
					new XPathBuilder.FunctionInfo<QilGenerator.FuncId>(QilGenerator.FuncId.Key, 2, 2, QilGenerator.s_argFnKey)
				},
				{
					"format-number",
					new XPathBuilder.FunctionInfo<QilGenerator.FuncId>(QilGenerator.FuncId.FormatNumber, 2, 3, QilGenerator.s_argFnFormatNumber)
				},
				{
					"unparsed-entity-uri",
					new XPathBuilder.FunctionInfo<QilGenerator.FuncId>(QilGenerator.FuncId.UnparsedEntityUri, 1, 1, XPathBuilder.argString)
				},
				{
					"generate-id",
					new XPathBuilder.FunctionInfo<QilGenerator.FuncId>(QilGenerator.FuncId.GenerateId, 0, 1, XPathBuilder.argNodeSet)
				},
				{
					"system-property",
					new XPathBuilder.FunctionInfo<QilGenerator.FuncId>(QilGenerator.FuncId.SystemProperty, 1, 1, XPathBuilder.argString)
				},
				{
					"element-available",
					new XPathBuilder.FunctionInfo<QilGenerator.FuncId>(QilGenerator.FuncId.ElementAvailable, 1, 1, XPathBuilder.argString)
				},
				{
					"function-available",
					new XPathBuilder.FunctionInfo<QilGenerator.FuncId>(QilGenerator.FuncId.FunctionAvailable, 1, 1, XPathBuilder.argString)
				}
			};
		}

		// Token: 0x06002B74 RID: 11124 RVA: 0x0014F574 File Offset: 0x0014E174
		public static bool IsFunctionAvailable(string localName, string nsUri)
		{
			if (XPathBuilder.IsFunctionAvailable(localName, nsUri))
			{
				return true;
			}
			if (nsUri.Length == 0)
			{
				return QilGenerator.FunctionTable.ContainsKey(localName) && localName != "unparsed-entity-uri";
			}
			if (nsUri == "urn:schemas-microsoft-com:xslt")
			{
				return localName == "node-set" || localName == "format-date" || localName == "format-time" || localName == "local-name" || localName == "namespace-uri" || localName == "number" || localName == "string-compare" || localName == "utc";
			}
			return nsUri == "http://exslt.org/common" && (localName == "node-set" || localName == "object-type");
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x0014F650 File Offset: 0x0014E250
		public static bool IsElementAvailable(XmlQualifiedName name)
		{
			if (name.Namespace == "http://www.w3.org/1999/XSL/Transform")
			{
				string name2 = name.Name;
				return name2 == "apply-imports" || name2 == "apply-templates" || name2 == "attribute" || name2 == "call-template" || name2 == "choose" || name2 == "comment" || name2 == "copy" || name2 == "copy-of" || name2 == "element" || name2 == "fallback" || name2 == "for-each" || name2 == "if" || name2 == "message" || name2 == "number" || name2 == "processing-instruction" || name2 == "text" || name2 == "value-of" || name2 == "variable";
			}
			return false;
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x0014F780 File Offset: 0x0014E380
		private QilNode CompileFnKey(QilNode name, QilNode keys, IFocus env)
		{
			QilNode collection;
			if (keys.XmlType.IsNode)
			{
				if (keys.XmlType.IsSingleton)
				{
					collection = this.CompileSingleKey(name, this._f.ConvertToString(keys), env);
				}
				else
				{
					QilIterator n;
					collection = this._f.Loop(n = this._f.For(keys), this.CompileSingleKey(name, this._f.ConvertToString(n), env));
				}
			}
			else if (keys.XmlType.IsAtomicValue)
			{
				collection = this.CompileSingleKey(name, this._f.ConvertToString(keys), env);
			}
			else
			{
				QilIterator n;
				QilIterator name2;
				QilIterator expr;
				collection = this._f.Loop(name2 = this._f.Let(name), this._f.Loop(expr = this._f.Let(keys), this._f.Conditional(this._f.Not(this._f.IsType(expr, XmlQueryTypeFactory.AnyAtomicType)), this._f.Loop(n = this._f.For(this._f.TypeAssert(expr, XmlQueryTypeFactory.NodeS)), this.CompileSingleKey(name2, this._f.ConvertToString(n), env)), this.CompileSingleKey(name2, this._f.XsltConvert(expr, XmlQueryTypeFactory.StringX), env))));
			}
			return this._f.DocOrderDistinct(collection);
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x0014F8D8 File Offset: 0x0014E4D8
		private QilNode CompileSingleKey(QilNode name, QilNode key, IFocus env)
		{
			QilNode qilNode;
			if (name.NodeType == QilNodeType.LiteralString)
			{
				string text = (QilLiteral)name;
				string prefix;
				string local;
				this._compiler.ParseQName(text, out prefix, out local, default(QilGenerator.ThrowErrorHelper));
				string uri = this.ResolvePrefixThrow(true, prefix);
				QilName key2 = this._f.QName(local, uri, prefix);
				if (!this._compiler.Keys.Contains(key2))
				{
					throw new XslLoadException(SR.Xslt_UndefinedKey, new string[]
					{
						text
					});
				}
				qilNode = this.CompileSingleKey(this._compiler.Keys[key2], key, env);
			}
			else
			{
				if (this._generalKey == null)
				{
					this._generalKey = this.CreateGeneralKeyFunction();
				}
				QilIterator qilIterator = this._f.Let(name);
				QilNode qilNode2 = this.ResolveQNameDynamic(true, qilIterator);
				qilNode = this._f.Invoke(this._generalKey, this._f.ActualParameterList(new QilNode[]
				{
					qilIterator,
					qilNode2,
					key,
					env.GetCurrent()
				}));
				qilNode = this._f.Loop(qilIterator, qilNode);
			}
			return qilNode;
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x0014F9F8 File Offset: 0x0014E5F8
		private QilNode CompileSingleKey(List<Key> defList, QilNode key, IFocus env)
		{
			if (defList.Count == 1)
			{
				return this._f.Invoke(defList[0].Function, this._f.ActualParameterList(env.GetCurrent(), key));
			}
			QilIterator qilIterator = this._f.Let(key);
			QilNode qilNode = this._f.Sequence();
			foreach (Key key2 in defList)
			{
				qilNode.Add(this._f.Invoke(key2.Function, this._f.ActualParameterList(env.GetCurrent(), qilIterator)));
			}
			return this._f.Loop(qilIterator, qilNode);
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x0014FAC4 File Offset: 0x0014E6C4
		private QilNode CompileSingleKey(List<Key> defList, QilIterator key, QilIterator context)
		{
			QilList qilList = this._f.BaseFactory.Sequence();
			QilNode qilNode = null;
			foreach (Key key2 in defList)
			{
				qilNode = this._f.Invoke(key2.Function, this._f.ActualParameterList(context, key));
				qilList.Add(qilNode);
			}
			if (defList.Count != 1)
			{
				return qilList;
			}
			return qilNode;
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x0014FB50 File Offset: 0x0014E750
		private QilFunction CreateGeneralKeyFunction()
		{
			QilIterator qilIterator = this._f.Parameter(XmlQueryTypeFactory.StringX);
			QilIterator qilIterator2 = this._f.Parameter(XmlQueryTypeFactory.QNameX);
			QilIterator qilIterator3 = this._f.Parameter(XmlQueryTypeFactory.StringX);
			QilIterator qilIterator4 = this._f.Parameter(XmlQueryTypeFactory.NodeNotRtf);
			QilNode qilNode = this._f.Error(SR.Xslt_UndefinedKey, qilIterator);
			for (int i = 0; i < this._compiler.Keys.Count; i++)
			{
				qilNode = this._f.Conditional(this._f.Eq(qilIterator2, this._compiler.Keys[i][0].Name.DeepClone(this._f.BaseFactory)), this.CompileSingleKey(this._compiler.Keys[i], qilIterator3, qilIterator4), qilNode);
			}
			QilFunction qilFunction = this._f.Function(this._f.FormalParameterList(new QilNode[]
			{
				qilIterator,
				qilIterator2,
				qilIterator3,
				qilIterator4
			}), qilNode, this._f.False());
			qilFunction.DebugName = "key";
			this._functions.Add(qilFunction);
			return qilFunction;
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x0014FC8C File Offset: 0x0014E88C
		private QilNode CompileFnDocument(QilNode uris, QilNode baseNode)
		{
			if (!this._compiler.Settings.EnableDocumentFunction)
			{
				this.ReportWarning(SR.Xslt_DocumentFuncProhibited, Array.Empty<string>());
				return this._f.Error(this._lastScope.SourceLine, SR.Xslt_DocumentFuncProhibited, Array.Empty<string>());
			}
			QilNode qilNode;
			if (uris.XmlType.IsNode)
			{
				QilIterator qilIterator;
				qilNode = this._f.DocOrderDistinct(this._f.Loop(qilIterator = this._f.For(uris), this.CompileSingleDocument(this._f.ConvertToString(qilIterator), baseNode ?? qilIterator)));
			}
			else if (uris.XmlType.IsAtomicValue)
			{
				qilNode = this.CompileSingleDocument(this._f.ConvertToString(uris), baseNode);
			}
			else
			{
				QilIterator qilIterator2 = this._f.Let(uris);
				QilIterator qilIterator3 = (baseNode != null) ? this._f.Let(baseNode) : null;
				QilIterator qilIterator;
				qilNode = this._f.Conditional(this._f.Not(this._f.IsType(qilIterator2, XmlQueryTypeFactory.AnyAtomicType)), this._f.DocOrderDistinct(this._f.Loop(qilIterator = this._f.For(this._f.TypeAssert(qilIterator2, XmlQueryTypeFactory.NodeS)), this.CompileSingleDocument(this._f.ConvertToString(qilIterator), qilIterator3 ?? qilIterator))), this.CompileSingleDocument(this._f.XsltConvert(qilIterator2, XmlQueryTypeFactory.StringX), qilIterator3));
				qilNode = ((baseNode != null) ? this._f.Loop(qilIterator3, qilNode) : qilNode);
				qilNode = this._f.Loop(qilIterator2, qilNode);
			}
			return qilNode;
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x0014FE20 File Offset: 0x0014EA20
		private QilNode CompileSingleDocument(QilNode uri, QilNode baseNode)
		{
			QilNode baseUri;
			if (baseNode == null)
			{
				baseUri = this._f.String(this._lastScope.SourceLine.Uri);
			}
			else if (baseNode.XmlType.IsSingleton)
			{
				baseUri = this._f.InvokeBaseUri(baseNode);
			}
			else
			{
				QilIterator n;
				baseUri = this._f.StrConcat(this._f.Loop(n = this._f.FirstNode(baseNode), this._f.InvokeBaseUri(n)));
			}
			return this._f.DataSource(uri, baseUri);
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x0014FEA8 File Offset: 0x0014EAA8
		private QilNode CompileFormatNumber(QilNode value, QilNode formatPicture, QilNode formatName)
		{
			XmlQualifiedName xmlQualifiedName;
			if (formatName == null)
			{
				xmlQualifiedName = new XmlQualifiedName();
				formatName = this._f.String(string.Empty);
			}
			else if (formatName.NodeType == QilNodeType.LiteralString)
			{
				xmlQualifiedName = this.ResolveQNameThrow(true, formatName);
			}
			else
			{
				xmlQualifiedName = null;
			}
			if (!(xmlQualifiedName != null))
			{
				this._formatNumberDynamicUsed = true;
				QilIterator qilIterator = this._f.Let(formatName);
				QilNode decimalFormatName = this.ResolveQNameDynamic(true, qilIterator);
				return this._f.Loop(qilIterator, this._f.InvokeFormatNumberDynamic(value, formatPicture, decimalFormatName, qilIterator));
			}
			DecimalFormatDecl format;
			if (this._compiler.DecimalFormats.Contains(xmlQualifiedName))
			{
				format = this._compiler.DecimalFormats[xmlQualifiedName];
			}
			else
			{
				if (xmlQualifiedName != DecimalFormatDecl.Default.Name)
				{
					throw new XslLoadException(SR.Xslt_NoDecimalFormat, new string[]
					{
						(QilLiteral)formatName
					});
				}
				format = DecimalFormatDecl.Default;
			}
			if (formatPicture.NodeType == QilNodeType.LiteralString)
			{
				QilIterator qilIterator2 = this._f.Let(this._f.InvokeRegisterDecimalFormatter(formatPicture, format));
				QilReference qilReference = qilIterator2;
				QilPatternFactory f = this._f;
				string str = "formatter";
				int formatterCnt = this._formatterCnt;
				this._formatterCnt = formatterCnt + 1;
				qilReference.DebugName = f.QName(str + formatterCnt.ToString(), "urn:schemas-microsoft-com:xslt-debug").ToString();
				this._gloVars.Add(qilIterator2);
				return this._f.InvokeFormatNumberStatic(value, qilIterator2);
			}
			this._formatNumberDynamicUsed = true;
			QilNode decimalFormatName2 = this._f.QName(xmlQualifiedName.Name, xmlQualifiedName.Namespace);
			return this._f.InvokeFormatNumberDynamic(value, formatPicture, decimalFormatName2, formatName);
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x0015003B File Offset: 0x0014EC3B
		private QilNode CompileUnparsedEntityUri(QilNode n)
		{
			return this._f.Error(this._lastScope.SourceLine, SR.Xslt_UnsupportedXsltFunction, new string[]
			{
				"unparsed-entity-uri"
			});
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x00150068 File Offset: 0x0014EC68
		private QilNode CompileGenerateId(QilNode n)
		{
			if (n.XmlType.IsSingleton)
			{
				return this._f.XsltGenerateId(n);
			}
			QilIterator expr;
			return this._f.StrConcat(this._f.Loop(expr = this._f.FirstNode(n), this._f.XsltGenerateId(expr)));
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x001500C0 File Offset: 0x0014ECC0
		private XmlQualifiedName ResolveQNameThrow(bool ignoreDefaultNs, QilNode qilName)
		{
			string qname = (QilLiteral)qilName;
			string prefix;
			string name;
			this._compiler.ParseQName(qname, out prefix, out name, default(QilGenerator.ThrowErrorHelper));
			string ns = this.ResolvePrefixThrow(ignoreDefaultNs, prefix);
			return new XmlQualifiedName(name, ns);
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x0015010C File Offset: 0x0014ED0C
		private QilNode CompileSystemProperty(QilNode name)
		{
			if (name.NodeType == QilNodeType.LiteralString)
			{
				XmlQualifiedName xmlQualifiedName = this.ResolveQNameThrow(true, name);
				if (this.EvaluateFuncCalls)
				{
					XPathItem xpathItem = XsltFunctions.SystemProperty(xmlQualifiedName);
					if (xpathItem.ValueType == XsltConvert.StringType)
					{
						return this._f.String(xpathItem.Value);
					}
					return this._f.Double(xpathItem.ValueAsDouble);
				}
				else
				{
					name = this._f.QName(xmlQualifiedName.Name, xmlQualifiedName.Namespace);
				}
			}
			else
			{
				name = this.ResolveQNameDynamic(true, name);
			}
			return this._f.InvokeSystemProperty(name);
		}

		// Token: 0x06002B82 RID: 11138 RVA: 0x001501A4 File Offset: 0x0014EDA4
		private QilNode CompileElementAvailable(QilNode name)
		{
			if (name.NodeType == QilNodeType.LiteralString)
			{
				XmlQualifiedName xmlQualifiedName = this.ResolveQNameThrow(false, name);
				if (this.EvaluateFuncCalls)
				{
					return this._f.Boolean(QilGenerator.IsElementAvailable(xmlQualifiedName));
				}
				name = this._f.QName(xmlQualifiedName.Name, xmlQualifiedName.Namespace);
			}
			else
			{
				name = this.ResolveQNameDynamic(false, name);
			}
			return this._f.InvokeElementAvailable(name);
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x00150210 File Offset: 0x0014EE10
		private QilNode CompileFunctionAvailable(QilNode name)
		{
			if (name.NodeType == QilNodeType.LiteralString)
			{
				XmlQualifiedName xmlQualifiedName = this.ResolveQNameThrow(true, name);
				if (this.EvaluateFuncCalls && (xmlQualifiedName.Namespace.Length == 0 || xmlQualifiedName.Namespace == "http://www.w3.org/1999/XSL/Transform"))
				{
					return this._f.Boolean(QilGenerator.IsFunctionAvailable(xmlQualifiedName.Name, xmlQualifiedName.Namespace));
				}
				name = this._f.QName(xmlQualifiedName.Name, xmlQualifiedName.Namespace);
			}
			else
			{
				name = this.ResolveQNameDynamic(true, name);
			}
			return this._f.InvokeFunctionAvailable(name);
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x001502A5 File Offset: 0x0014EEA5
		private QilNode CompileMsNodeSet(QilNode n)
		{
			if (n.XmlType.IsNode && n.XmlType.IsNotRtf)
			{
				return n;
			}
			return this._f.XsltConvert(n, XmlQueryTypeFactory.NodeSDod);
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x001502D4 File Offset: 0x0014EED4
		private QilNode EXslObjectType(QilNode n)
		{
			if (this.EvaluateFuncCalls)
			{
				switch (n.XmlType.TypeCode)
				{
				case XmlTypeCode.String:
					return this._f.String("string");
				case XmlTypeCode.Boolean:
					return this._f.String("boolean");
				case XmlTypeCode.Double:
					return this._f.String("number");
				}
				if (n.XmlType.IsNode && n.XmlType.IsNotRtf)
				{
					return this._f.String("node-set");
				}
			}
			return this._f.InvokeEXslObjectType(n);
		}

		// Token: 0x04001845 RID: 6213
		private readonly CompilerScopeManager<QilIterator> _scope;

		// Token: 0x04001846 RID: 6214
		private readonly OutputScopeManager _outputScope;

		// Token: 0x04001847 RID: 6215
		private readonly HybridDictionary _prefixesInUse;

		// Token: 0x04001848 RID: 6216
		private readonly XsltQilFactory _f;

		// Token: 0x04001849 RID: 6217
		private readonly XPathBuilder _xpathBuilder;

		// Token: 0x0400184A RID: 6218
		private readonly XPathParser<QilNode> _xpathParser;

		// Token: 0x0400184B RID: 6219
		private readonly XPathPatternBuilder _ptrnBuilder;

		// Token: 0x0400184C RID: 6220
		private readonly XPathPatternParser _ptrnParser;

		// Token: 0x0400184D RID: 6221
		private readonly ReferenceReplacer _refReplacer;

		// Token: 0x0400184E RID: 6222
		private KeyMatchBuilder _keyMatchBuilder;

		// Token: 0x0400184F RID: 6223
		private readonly InvokeGenerator _invkGen;

		// Token: 0x04001850 RID: 6224
		private readonly MatcherBuilder _matcherBuilder;

		// Token: 0x04001851 RID: 6225
		private readonly QilStrConcatenator _strConcat;

		// Token: 0x04001852 RID: 6226
		private readonly QilGenerator.VariableHelper _varHelper;

		// Token: 0x04001853 RID: 6227
		private Compiler _compiler;

		// Token: 0x04001854 RID: 6228
		private QilList _functions;

		// Token: 0x04001855 RID: 6229
		private QilFunction _generalKey;

		// Token: 0x04001856 RID: 6230
		private bool _formatNumberDynamicUsed;

		// Token: 0x04001857 RID: 6231
		private QilList _extPars;

		// Token: 0x04001858 RID: 6232
		private QilList _gloVars;

		// Token: 0x04001859 RID: 6233
		private QilList _nsVars;

		// Token: 0x0400185A RID: 6234
		private readonly XmlQueryType _elementOrDocumentType;

		// Token: 0x0400185B RID: 6235
		private readonly XmlQueryType _textOrAttributeType;

		// Token: 0x0400185C RID: 6236
		private XslNode _lastScope;

		// Token: 0x0400185D RID: 6237
		private XslVersion _xslVersion;

		// Token: 0x0400185E RID: 6238
		private readonly QilName _nameCurrent;

		// Token: 0x0400185F RID: 6239
		private readonly QilName _namePosition;

		// Token: 0x04001860 RID: 6240
		private readonly QilName _nameLast;

		// Token: 0x04001861 RID: 6241
		private readonly QilName _nameNamespaces;

		// Token: 0x04001862 RID: 6242
		private readonly QilName _nameInit;

		// Token: 0x04001863 RID: 6243
		private SingletonFocus _singlFocus;

		// Token: 0x04001864 RID: 6244
		private FunctionFocus _funcFocus;

		// Token: 0x04001865 RID: 6245
		private LoopFocus _curLoop;

		// Token: 0x04001866 RID: 6246
		private int _formatterCnt;

		// Token: 0x04001867 RID: 6247
		private readonly StringBuilder _unescapedText = new StringBuilder();

		// Token: 0x04001868 RID: 6248
		private static readonly char[] s_curlyBraces = new char[]
		{
			'{',
			'}'
		};

		// Token: 0x04001869 RID: 6249
		private bool _allowVariables = true;

		// Token: 0x0400186A RID: 6250
		private bool _allowCurrent = true;

		// Token: 0x0400186B RID: 6251
		private bool _allowKey = true;

		// Token: 0x0400186C RID: 6252
		private static readonly XmlTypeCode[] s_argFnDocument = new XmlTypeCode[]
		{
			XmlTypeCode.Item,
			XmlTypeCode.Node
		};

		// Token: 0x0400186D RID: 6253
		private static readonly XmlTypeCode[] s_argFnKey = new XmlTypeCode[]
		{
			XmlTypeCode.String,
			XmlTypeCode.Item
		};

		// Token: 0x0400186E RID: 6254
		private static readonly XmlTypeCode[] s_argFnFormatNumber = new XmlTypeCode[]
		{
			XmlTypeCode.Double,
			XmlTypeCode.String,
			XmlTypeCode.String
		};

		// Token: 0x0400186F RID: 6255
		public static Dictionary<string, XPathBuilder.FunctionInfo<QilGenerator.FuncId>> FunctionTable = QilGenerator.CreateFunctionTable();

		// Token: 0x02000422 RID: 1058
		private class VariableHelper
		{
			// Token: 0x06002B87 RID: 11143 RVA: 0x001503ED File Offset: 0x0014EFED
			public VariableHelper(XPathQilFactory f)
			{
				this._f = f;
			}

			// Token: 0x06002B88 RID: 11144 RVA: 0x00150407 File Offset: 0x0014F007
			public int StartVariables()
			{
				return this._vars.Count;
			}

			// Token: 0x06002B89 RID: 11145 RVA: 0x00150414 File Offset: 0x0014F014
			public void AddVariable(QilIterator let)
			{
				this._vars.Push(let);
			}

			// Token: 0x06002B8A RID: 11146 RVA: 0x00150424 File Offset: 0x0014F024
			public QilNode FinishVariables(QilNode node, int varScope)
			{
				int num = this._vars.Count - varScope;
				while (num-- != 0)
				{
					node = this._f.Loop(this._vars.Pop(), node);
				}
				return node;
			}

			// Token: 0x04001870 RID: 6256
			private readonly Stack<QilIterator> _vars = new Stack<QilIterator>();

			// Token: 0x04001871 RID: 6257
			private readonly XPathQilFactory _f;
		}

		// Token: 0x02000423 RID: 1059
		private readonly struct ThrowErrorHelper : IErrorHelper
		{
			// Token: 0x06002B8B RID: 11147 RVA: 0x00150462 File Offset: 0x0014F062
			public void ReportError(string res, params string[] args)
			{
				throw new XslLoadException(SR.Xml_UserException, new string[]
				{
					res
				});
			}
		}

		// Token: 0x02000424 RID: 1060
		public enum FuncId
		{
			// Token: 0x04001873 RID: 6259
			Current,
			// Token: 0x04001874 RID: 6260
			Document,
			// Token: 0x04001875 RID: 6261
			Key,
			// Token: 0x04001876 RID: 6262
			FormatNumber,
			// Token: 0x04001877 RID: 6263
			UnparsedEntityUri,
			// Token: 0x04001878 RID: 6264
			GenerateId,
			// Token: 0x04001879 RID: 6265
			SystemProperty,
			// Token: 0x0400187A RID: 6266
			ElementAvailable,
			// Token: 0x0400187B RID: 6267
			FunctionAvailable
		}
	}
}

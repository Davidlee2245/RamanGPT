using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Xml.XPath;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000464 RID: 1124
	internal class ContainerAction : CompiledAction
	{
		// Token: 0x06002E08 RID: 11784 RVA: 0x00077CEF File Offset: 0x000768EF
		internal override void Compile(Compiler compiler)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002E09 RID: 11785 RVA: 0x0015D56C File Offset: 0x0015C16C
		internal void CompileStylesheetAttributes(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			string localName = input.LocalName;
			string text = null;
			string text2 = null;
			if (input.MoveToFirstAttribute())
			{
				for (;;)
				{
					string namespaceURI = input.NamespaceURI;
					string localName2 = input.LocalName;
					if (namespaceURI.Length == 0)
					{
						if (Ref.Equal(localName2, input.Atoms.Version))
						{
							text2 = input.Value;
							if (1.0 <= XmlConvert.ToXPathDouble(text2))
							{
								compiler.ForwardCompatibility = (text2 != "1.0");
							}
							else if (!compiler.ForwardCompatibility)
							{
								break;
							}
						}
						else if (Ref.Equal(localName2, input.Atoms.ExtensionElementPrefixes))
						{
							compiler.InsertExtensionNamespace(input.Value);
						}
						else if (Ref.Equal(localName2, input.Atoms.ExcludeResultPrefixes))
						{
							compiler.InsertExcludedNamespace(input.Value);
						}
						else if (!Ref.Equal(localName2, input.Atoms.Id))
						{
							text = localName2;
						}
					}
					if (!input.MoveToNextAttribute())
					{
						goto Block_8;
					}
				}
				throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
				{
					"version",
					text2
				});
				Block_8:
				input.ToParent();
			}
			if (text2 == null)
			{
				throw XsltException.Create(SR.Xslt_MissingAttribute, new string[]
				{
					"version"
				});
			}
			if (text != null && !compiler.ForwardCompatibility)
			{
				throw XsltException.Create(SR.Xslt_InvalidAttribute, new string[]
				{
					text,
					localName
				});
			}
		}

		// Token: 0x06002E0A RID: 11786 RVA: 0x0015D6C8 File Offset: 0x0015C2C8
		internal void CompileSingleTemplate(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			string text = null;
			if (input.MoveToFirstAttribute())
			{
				do
				{
					string namespaceURI = input.NamespaceURI;
					string localName = input.LocalName;
					if (Ref.Equal(namespaceURI, input.Atoms.UriXsl) && Ref.Equal(localName, input.Atoms.Version))
					{
						text = input.Value;
					}
				}
				while (input.MoveToNextAttribute());
				input.ToParent();
			}
			if (text != null)
			{
				compiler.AddTemplate(compiler.CreateSingleTemplateAction());
				return;
			}
			if (Ref.Equal(input.LocalName, input.Atoms.Stylesheet) && input.NamespaceURI == "http://www.w3.org/TR/WD-xsl")
			{
				throw XsltException.Create(SR.Xslt_WdXslNamespace, Array.Empty<string>());
			}
			throw XsltException.Create(SR.Xslt_WrongStylesheetElement, Array.Empty<string>());
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x0015D78C File Offset: 0x0015C38C
		protected void CompileDocument(Compiler compiler, bool inInclude)
		{
			NavigatorInput input = compiler.Input;
			while (input.NodeType != XPathNodeType.Element)
			{
				if (!compiler.Advance())
				{
					throw XsltException.Create(SR.Xslt_WrongStylesheetElement, Array.Empty<string>());
				}
			}
			if (Ref.Equal(input.NamespaceURI, input.Atoms.UriXsl))
			{
				if (!Ref.Equal(input.LocalName, input.Atoms.Stylesheet) && !Ref.Equal(input.LocalName, input.Atoms.Transform))
				{
					throw XsltException.Create(SR.Xslt_WrongStylesheetElement, Array.Empty<string>());
				}
				compiler.PushNamespaceScope();
				this.CompileStylesheetAttributes(compiler);
				this.CompileTopLevelElements(compiler);
				if (!inInclude)
				{
					this.CompileImports(compiler);
				}
			}
			else
			{
				compiler.PushLiteralScope();
				this.CompileSingleTemplate(compiler);
			}
			compiler.PopScope();
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x0015D850 File Offset: 0x0015C450
		internal Stylesheet CompileImport(Compiler compiler, Uri uri, int id)
		{
			NavigatorInput navigatorInput = compiler.ResolveDocument(uri);
			compiler.PushInputDocument(navigatorInput);
			try
			{
				compiler.PushStylesheet(new Stylesheet());
				compiler.Stylesheetid = id;
				this.CompileDocument(compiler, false);
			}
			catch (XsltCompileException)
			{
				throw;
			}
			catch (Exception inner)
			{
				throw new XsltCompileException(inner, navigatorInput.BaseURI, navigatorInput.LineNumber, navigatorInput.LinePosition);
			}
			finally
			{
				compiler.PopInputDocument();
			}
			return compiler.PopStylesheet();
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x0015D8DC File Offset: 0x0015C4DC
		private void CompileImports(Compiler compiler)
		{
			ArrayList imports = compiler.CompiledStylesheet.Imports;
			int stylesheetid = compiler.Stylesheetid;
			int num = imports.Count - 1;
			while (0 <= num)
			{
				Uri uri = imports[num] as Uri;
				ArrayList arrayList = imports;
				int index = num;
				Uri uri2 = uri;
				int num2 = this._maxid + 1;
				this._maxid = num2;
				arrayList[index] = this.CompileImport(compiler, uri2, num2);
				num--;
			}
			compiler.Stylesheetid = stylesheetid;
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x0015D948 File Offset: 0x0015C548
		private void CompileInclude(Compiler compiler)
		{
			Uri uri = compiler.ResolveUri(compiler.GetSingleAttribute(compiler.Input.Atoms.Href));
			string text = uri.ToString();
			if (compiler.IsCircularReference(text))
			{
				throw XsltException.Create(SR.Xslt_CircularInclude, new string[]
				{
					text
				});
			}
			NavigatorInput navigatorInput = compiler.ResolveDocument(uri);
			compiler.PushInputDocument(navigatorInput);
			try
			{
				this.CompileDocument(compiler, true);
			}
			catch (XsltCompileException)
			{
				throw;
			}
			catch (Exception inner)
			{
				throw new XsltCompileException(inner, navigatorInput.BaseURI, navigatorInput.LineNumber, navigatorInput.LinePosition);
			}
			finally
			{
				compiler.PopInputDocument();
			}
			base.CheckEmpty(compiler);
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x0015DA04 File Offset: 0x0015C604
		internal void CompileNamespaceAlias(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			string localName = input.LocalName;
			string text = null;
			string text2 = null;
			string text3 = null;
			string prefix = null;
			if (input.MoveToFirstAttribute())
			{
				string localName2;
				for (;;)
				{
					string namespaceURI = input.NamespaceURI;
					localName2 = input.LocalName;
					if (namespaceURI.Length == 0)
					{
						if (Ref.Equal(localName2, input.Atoms.StylesheetPrefix))
						{
							text3 = input.Value;
							text = compiler.GetNsAlias(ref text3);
						}
						else if (Ref.Equal(localName2, input.Atoms.ResultPrefix))
						{
							prefix = input.Value;
							text2 = compiler.GetNsAlias(ref prefix);
						}
						else if (!compiler.ForwardCompatibility)
						{
							break;
						}
					}
					if (!input.MoveToNextAttribute())
					{
						goto Block_5;
					}
				}
				throw XsltException.Create(SR.Xslt_InvalidAttribute, new string[]
				{
					localName2,
					localName
				});
				Block_5:
				input.ToParent();
			}
			base.CheckRequiredAttribute(compiler, text, "stylesheet-prefix");
			base.CheckRequiredAttribute(compiler, text2, "result-prefix");
			base.CheckEmpty(compiler);
			compiler.AddNamespaceAlias(text, new NamespaceInfo(prefix, text2, compiler.Stylesheetid));
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x0015DB08 File Offset: 0x0015C708
		internal void CompileKey(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			string localName = input.LocalName;
			int num = -1;
			int num2 = -1;
			XmlQualifiedName xmlQualifiedName = null;
			if (input.MoveToFirstAttribute())
			{
				string localName2;
				for (;;)
				{
					string namespaceURI = input.NamespaceURI;
					localName2 = input.LocalName;
					string value = input.Value;
					if (namespaceURI.Length == 0)
					{
						if (Ref.Equal(localName2, input.Atoms.Name))
						{
							xmlQualifiedName = compiler.CreateXPathQName(value);
						}
						else if (Ref.Equal(localName2, input.Atoms.Match))
						{
							num = compiler.AddQuery(value, false, false, true);
						}
						else if (Ref.Equal(localName2, input.Atoms.Use))
						{
							num2 = compiler.AddQuery(value, false, false, false);
						}
						else if (!compiler.ForwardCompatibility)
						{
							break;
						}
					}
					if (!input.MoveToNextAttribute())
					{
						goto Block_6;
					}
				}
				throw XsltException.Create(SR.Xslt_InvalidAttribute, new string[]
				{
					localName2,
					localName
				});
				Block_6:
				input.ToParent();
			}
			base.CheckRequiredAttribute(compiler, num != -1, "match");
			base.CheckRequiredAttribute(compiler, num2 != -1, "use");
			base.CheckRequiredAttribute(compiler, xmlQualifiedName != null, "name");
			compiler.InsertKey(xmlQualifiedName, num, num2);
		}

		// Token: 0x06002E11 RID: 11793 RVA: 0x0015DC38 File Offset: 0x0015C838
		protected void CompileDecimalFormat(Compiler compiler)
		{
			NumberFormatInfo numberFormatInfo = new NumberFormatInfo();
			DecimalFormat decimalFormat = new DecimalFormat(numberFormatInfo, '#', '0', ';');
			XmlQualifiedName xmlQualifiedName = null;
			NavigatorInput input = compiler.Input;
			if (input.MoveToFirstAttribute())
			{
				do
				{
					if (input.Prefix.Length == 0)
					{
						string localName = input.LocalName;
						string value = input.Value;
						if (Ref.Equal(localName, input.Atoms.Name))
						{
							xmlQualifiedName = compiler.CreateXPathQName(value);
						}
						else if (Ref.Equal(localName, input.Atoms.DecimalSeparator))
						{
							numberFormatInfo.NumberDecimalSeparator = value;
						}
						else if (Ref.Equal(localName, input.Atoms.GroupingSeparator))
						{
							numberFormatInfo.NumberGroupSeparator = value;
						}
						else if (Ref.Equal(localName, input.Atoms.Infinity))
						{
							numberFormatInfo.PositiveInfinitySymbol = value;
						}
						else if (Ref.Equal(localName, input.Atoms.MinusSign))
						{
							numberFormatInfo.NegativeSign = value;
						}
						else if (Ref.Equal(localName, input.Atoms.NaN))
						{
							numberFormatInfo.NaNSymbol = value;
						}
						else if (Ref.Equal(localName, input.Atoms.Percent))
						{
							numberFormatInfo.PercentSymbol = value;
						}
						else if (Ref.Equal(localName, input.Atoms.PerMille))
						{
							numberFormatInfo.PerMilleSymbol = value;
						}
						else if (Ref.Equal(localName, input.Atoms.Digit))
						{
							if (this.CheckAttribute(value.Length == 1, compiler))
							{
								decimalFormat.digit = value[0];
							}
						}
						else if (Ref.Equal(localName, input.Atoms.ZeroDigit))
						{
							if (this.CheckAttribute(value.Length == 1, compiler))
							{
								decimalFormat.zeroDigit = value[0];
							}
						}
						else if (Ref.Equal(localName, input.Atoms.PatternSeparator) && this.CheckAttribute(value.Length == 1, compiler))
						{
							decimalFormat.patternSeparator = value[0];
						}
					}
				}
				while (input.MoveToNextAttribute());
				input.ToParent();
			}
			numberFormatInfo.NegativeInfinitySymbol = numberFormatInfo.NegativeSign + numberFormatInfo.PositiveInfinitySymbol;
			if (xmlQualifiedName == null)
			{
				xmlQualifiedName = new XmlQualifiedName();
			}
			compiler.AddDecimalFormat(xmlQualifiedName, decimalFormat);
			base.CheckEmpty(compiler);
		}

		// Token: 0x06002E12 RID: 11794 RVA: 0x0015DE7F File Offset: 0x0015CA7F
		internal bool CheckAttribute(bool valid, Compiler compiler)
		{
			if (valid)
			{
				return true;
			}
			if (!compiler.ForwardCompatibility)
			{
				throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
				{
					compiler.Input.LocalName,
					compiler.Input.Value
				});
			}
			return false;
		}

		// Token: 0x06002E13 RID: 11795 RVA: 0x0015DEBC File Offset: 0x0015CABC
		protected void CompileSpace(Compiler compiler, bool preserve)
		{
			string singleAttribute = compiler.GetSingleAttribute(compiler.Input.Atoms.Elements);
			string[] array = XmlConvert.SplitString(singleAttribute);
			for (int i = 0; i < array.Length; i++)
			{
				double priority = this.NameTest(array[i]);
				compiler.CompiledStylesheet.AddSpace(compiler, array[i], priority, preserve);
			}
			base.CheckEmpty(compiler);
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x0015DF18 File Offset: 0x0015CB18
		private double NameTest(string name)
		{
			if (name == "*")
			{
				return -0.5;
			}
			int num = name.Length - 2;
			if (0 > num || name[num] != ':' || name[num + 1] != '*')
			{
				string text;
				string text2;
				PrefixQName.ParseQualifiedName(name, out text, out text2);
				return 0.0;
			}
			if (!PrefixQName.ValidatePrefix(name.Substring(0, num)))
			{
				throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
				{
					"elements",
					name
				});
			}
			return -0.25;
		}

		// Token: 0x06002E15 RID: 11797 RVA: 0x0015DFAC File Offset: 0x0015CBAC
		protected void CompileTopLevelElements(Compiler compiler)
		{
			if (!compiler.Recurse())
			{
				return;
			}
			NavigatorInput input = compiler.Input;
			bool flag = false;
			string text;
			for (;;)
			{
				XPathNodeType nodeType = input.NodeType;
				if (nodeType != XPathNodeType.Element)
				{
					if (nodeType - XPathNodeType.SignificantWhitespace > 3)
					{
						break;
					}
				}
				else
				{
					string localName = input.LocalName;
					string namespaceURI = input.NamespaceURI;
					if (Ref.Equal(namespaceURI, input.Atoms.UriXsl))
					{
						if (Ref.Equal(localName, input.Atoms.Import))
						{
							if (flag)
							{
								goto Block_6;
							}
							Uri uri = compiler.ResolveUri(compiler.GetSingleAttribute(compiler.Input.Atoms.Href));
							text = uri.ToString();
							if (compiler.IsCircularReference(text))
							{
								goto Block_7;
							}
							compiler.CompiledStylesheet.Imports.Add(uri);
							base.CheckEmpty(compiler);
						}
						else if (Ref.Equal(localName, input.Atoms.Include))
						{
							flag = true;
							this.CompileInclude(compiler);
						}
						else
						{
							flag = true;
							compiler.PushNamespaceScope();
							if (Ref.Equal(localName, input.Atoms.StripSpace))
							{
								this.CompileSpace(compiler, false);
							}
							else if (Ref.Equal(localName, input.Atoms.PreserveSpace))
							{
								this.CompileSpace(compiler, true);
							}
							else if (Ref.Equal(localName, input.Atoms.Output))
							{
								this.CompileOutput(compiler);
							}
							else if (Ref.Equal(localName, input.Atoms.Key))
							{
								this.CompileKey(compiler);
							}
							else if (Ref.Equal(localName, input.Atoms.DecimalFormat))
							{
								this.CompileDecimalFormat(compiler);
							}
							else if (Ref.Equal(localName, input.Atoms.NamespaceAlias))
							{
								this.CompileNamespaceAlias(compiler);
							}
							else if (Ref.Equal(localName, input.Atoms.AttributeSet))
							{
								compiler.AddAttributeSet(compiler.CreateAttributeSetAction());
							}
							else if (Ref.Equal(localName, input.Atoms.Variable))
							{
								VariableAction variableAction = compiler.CreateVariableAction(VariableType.GlobalVariable);
								if (variableAction != null)
								{
									this.AddAction(variableAction);
								}
							}
							else if (Ref.Equal(localName, input.Atoms.Param))
							{
								VariableAction variableAction2 = compiler.CreateVariableAction(VariableType.GlobalParameter);
								if (variableAction2 != null)
								{
									this.AddAction(variableAction2);
								}
							}
							else if (Ref.Equal(localName, input.Atoms.Template))
							{
								compiler.AddTemplate(compiler.CreateTemplateAction());
							}
							else if (!compiler.ForwardCompatibility)
							{
								goto Block_21;
							}
							compiler.PopScope();
						}
					}
					else if (namespaceURI == input.Atoms.UrnMsxsl && localName == input.Atoms.Script)
					{
						this.AddScript(compiler);
					}
					else if (namespaceURI.Length == 0)
					{
						goto Block_24;
					}
				}
				if (!compiler.Advance())
				{
					goto Block_25;
				}
			}
			throw XsltException.Create(SR.Xslt_InvalidContents, new string[]
			{
				"stylesheet"
			});
			Block_6:
			throw XsltException.Create(SR.Xslt_NotFirstImport, Array.Empty<string>());
			Block_7:
			throw XsltException.Create(SR.Xslt_CircularInclude, new string[]
			{
				text
			});
			Block_21:
			throw compiler.UnexpectedKeyword();
			Block_24:
			throw XsltException.Create(SR.Xslt_NullNsAtTopLevel, new string[]
			{
				input.Name
			});
			Block_25:
			compiler.ToParent();
		}

		// Token: 0x06002E16 RID: 11798 RVA: 0x0015E2A8 File Offset: 0x0015CEA8
		protected void CompileTemplate(Compiler compiler)
		{
			do
			{
				this.CompileOnceTemplate(compiler);
			}
			while (compiler.Advance());
		}

		// Token: 0x06002E17 RID: 11799 RVA: 0x0015E2BC File Offset: 0x0015CEBC
		protected void CompileOnceTemplate(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			if (input.NodeType != XPathNodeType.Element)
			{
				this.CompileLiteral(compiler);
				return;
			}
			string namespaceURI = input.NamespaceURI;
			if (Ref.Equal(namespaceURI, input.Atoms.UriXsl))
			{
				compiler.PushNamespaceScope();
				this.CompileInstruction(compiler);
				compiler.PopScope();
				return;
			}
			compiler.PushLiteralScope();
			compiler.InsertExtensionNamespace();
			if (compiler.IsExtensionNamespace(namespaceURI))
			{
				this.AddAction(compiler.CreateNewInstructionAction());
			}
			else
			{
				this.CompileLiteral(compiler);
			}
			compiler.PopScope();
		}

		// Token: 0x06002E18 RID: 11800 RVA: 0x0015E340 File Offset: 0x0015CF40
		private void CompileInstruction(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			string localName = input.LocalName;
			CompiledAction action;
			if (Ref.Equal(localName, input.Atoms.ApplyImports))
			{
				action = compiler.CreateApplyImportsAction();
			}
			else if (Ref.Equal(localName, input.Atoms.ApplyTemplates))
			{
				action = compiler.CreateApplyTemplatesAction();
			}
			else if (Ref.Equal(localName, input.Atoms.Attribute))
			{
				action = compiler.CreateAttributeAction();
			}
			else if (Ref.Equal(localName, input.Atoms.CallTemplate))
			{
				action = compiler.CreateCallTemplateAction();
			}
			else if (Ref.Equal(localName, input.Atoms.Choose))
			{
				action = compiler.CreateChooseAction();
			}
			else if (Ref.Equal(localName, input.Atoms.Comment))
			{
				action = compiler.CreateCommentAction();
			}
			else if (Ref.Equal(localName, input.Atoms.Copy))
			{
				action = compiler.CreateCopyAction();
			}
			else if (Ref.Equal(localName, input.Atoms.CopyOf))
			{
				action = compiler.CreateCopyOfAction();
			}
			else if (Ref.Equal(localName, input.Atoms.Element))
			{
				action = compiler.CreateElementAction();
			}
			else
			{
				if (Ref.Equal(localName, input.Atoms.Fallback))
				{
					return;
				}
				if (Ref.Equal(localName, input.Atoms.ForEach))
				{
					action = compiler.CreateForEachAction();
				}
				else if (Ref.Equal(localName, input.Atoms.If))
				{
					action = compiler.CreateIfAction(IfAction.ConditionType.ConditionIf);
				}
				else if (Ref.Equal(localName, input.Atoms.Message))
				{
					action = compiler.CreateMessageAction();
				}
				else if (Ref.Equal(localName, input.Atoms.Number))
				{
					action = compiler.CreateNumberAction();
				}
				else if (Ref.Equal(localName, input.Atoms.ProcessingInstruction))
				{
					action = compiler.CreateProcessingInstructionAction();
				}
				else if (Ref.Equal(localName, input.Atoms.Text))
				{
					action = compiler.CreateTextAction();
				}
				else if (Ref.Equal(localName, input.Atoms.ValueOf))
				{
					action = compiler.CreateValueOfAction();
				}
				else if (Ref.Equal(localName, input.Atoms.Variable))
				{
					action = compiler.CreateVariableAction(VariableType.LocalVariable);
				}
				else
				{
					if (!compiler.ForwardCompatibility)
					{
						throw compiler.UnexpectedKeyword();
					}
					action = compiler.CreateNewInstructionAction();
				}
			}
			this.AddAction(action);
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x0015E598 File Offset: 0x0015D198
		private void CompileLiteral(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			switch (input.NodeType)
			{
			case XPathNodeType.Element:
				this.AddEvent(compiler.CreateBeginEvent());
				this.CompileLiteralAttributesAndNamespaces(compiler);
				if (compiler.Recurse())
				{
					this.CompileTemplate(compiler);
					compiler.ToParent();
				}
				this.AddEvent(new EndEvent(XPathNodeType.Element));
				return;
			case XPathNodeType.Attribute:
			case XPathNodeType.Namespace:
			case XPathNodeType.Whitespace:
			case XPathNodeType.ProcessingInstruction:
			case XPathNodeType.Comment:
				break;
			case XPathNodeType.Text:
			case XPathNodeType.SignificantWhitespace:
				this.AddEvent(compiler.CreateTextEvent());
				break;
			default:
				return;
			}
		}

		// Token: 0x06002E1A RID: 11802 RVA: 0x0015E620 File Offset: 0x0015D220
		private void CompileLiteralAttributesAndNamespaces(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			if (input.Navigator.MoveToAttribute("use-attribute-sets", input.Atoms.UriXsl))
			{
				this.AddAction(compiler.CreateUseAttributeSetsAction());
				input.Navigator.MoveToParent();
			}
			compiler.InsertExcludedNamespace();
			if (input.MoveToFirstNamespace())
			{
				do
				{
					string value = input.Value;
					if (!(value == "http://www.w3.org/1999/XSL/Transform") && !compiler.IsExcludedNamespace(value) && !compiler.IsExtensionNamespace(value) && !compiler.IsNamespaceAlias(value))
					{
						this.AddEvent(new NamespaceEvent(input));
					}
				}
				while (input.MoveToNextNamespace());
				input.ToParent();
			}
			if (input.MoveToFirstAttribute())
			{
				do
				{
					if (!Ref.Equal(input.NamespaceURI, input.Atoms.UriXsl))
					{
						this.AddEvent(compiler.CreateBeginEvent());
						this.AddEvents(compiler.CompileAvt(input.Value));
						this.AddEvent(new EndEvent(XPathNodeType.Attribute));
					}
				}
				while (input.MoveToNextAttribute());
				input.ToParent();
			}
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x0015E71A File Offset: 0x0015D31A
		private void CompileOutput(Compiler compiler)
		{
			compiler.RootAction.Output.Compile(compiler);
		}

		// Token: 0x06002E1C RID: 11804 RVA: 0x0015E72D File Offset: 0x0015D32D
		internal void AddAction(Action action)
		{
			if (this.containedActions == null)
			{
				this.containedActions = new ArrayList();
			}
			this.containedActions.Add(action);
			this.lastCopyCodeAction = null;
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x0015E758 File Offset: 0x0015D358
		[MemberNotNull("lastCopyCodeAction")]
		private void EnsureCopyCodeAction()
		{
			if (this.lastCopyCodeAction == null)
			{
				CopyCodeAction action = new CopyCodeAction();
				this.AddAction(action);
				this.lastCopyCodeAction = action;
			}
		}

		// Token: 0x06002E1E RID: 11806 RVA: 0x0015E781 File Offset: 0x0015D381
		protected void AddEvent(Event copyEvent)
		{
			this.EnsureCopyCodeAction();
			this.lastCopyCodeAction.AddEvent(copyEvent);
		}

		// Token: 0x06002E1F RID: 11807 RVA: 0x0015E795 File Offset: 0x0015D395
		protected void AddEvents(ArrayList copyEvents)
		{
			this.EnsureCopyCodeAction();
			this.lastCopyCodeAction.AddEvents(copyEvents);
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x0015E7AC File Offset: 0x0015D3AC
		private void AddScript(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			ScriptingLanguage lang = ScriptingLanguage.JScript;
			string text = null;
			if (input.MoveToFirstAttribute())
			{
				string value;
				for (;;)
				{
					if (input.LocalName == input.Atoms.Language)
					{
						value = input.Value;
						if (string.Equals(value, "jscript", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "javascript", StringComparison.OrdinalIgnoreCase))
						{
							lang = ScriptingLanguage.JScript;
						}
						else if (string.Equals(value, "c#", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "csharp", StringComparison.OrdinalIgnoreCase))
						{
							lang = ScriptingLanguage.CSharp;
						}
						else
						{
							if (!string.Equals(value, "vb", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "visualbasic", StringComparison.OrdinalIgnoreCase))
							{
								break;
							}
							lang = ScriptingLanguage.VisualBasic;
						}
					}
					else if (input.LocalName == input.Atoms.ImplementsPrefix)
					{
						if (!PrefixQName.ValidatePrefix(input.Value))
						{
							goto Block_6;
						}
						text = compiler.ResolveXmlNamespace(input.Value);
					}
					if (!input.MoveToNextAttribute())
					{
						goto Block_7;
					}
				}
				throw XsltException.Create(SR.Xslt_ScriptInvalidLanguage, new string[]
				{
					value
				});
				Block_6:
				throw XsltException.Create(SR.Xslt_InvalidAttrValue, new string[]
				{
					input.LocalName,
					input.Value
				});
				Block_7:
				input.ToParent();
			}
			if (text == null)
			{
				throw XsltException.Create(SR.Xslt_MissingAttribute, new string[]
				{
					input.Atoms.ImplementsPrefix
				});
			}
			if (!input.Recurse() || input.NodeType != XPathNodeType.Text)
			{
				throw XsltException.Create(SR.Xslt_ScriptEmpty, Array.Empty<string>());
			}
			compiler.AddScript(input.Value, lang, text, input.BaseURI, input.LineNumber);
			input.ToParent();
		}

		// Token: 0x06002E21 RID: 11809 RVA: 0x0015E938 File Offset: 0x0015D538
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			int state = frame.State;
			if (state != 0)
			{
				if (state != 1)
				{
					return;
				}
				frame.Finished();
				return;
			}
			else
			{
				if (this.containedActions != null && this.containedActions.Count > 0)
				{
					processor.PushActionFrame(frame);
					frame.State = 1;
					return;
				}
				frame.Finished();
				return;
			}
		}

		// Token: 0x06002E22 RID: 11810 RVA: 0x0015E986 File Offset: 0x0015D586
		internal Action GetAction(int actionIndex)
		{
			if (this.containedActions != null && actionIndex < this.containedActions.Count)
			{
				return (Action)this.containedActions[actionIndex];
			}
			return null;
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x0015E9B4 File Offset: 0x0015D5B4
		internal void CheckDuplicateParams(XmlQualifiedName name)
		{
			if (this.containedActions != null)
			{
				foreach (object obj in this.containedActions)
				{
					CompiledAction compiledAction = (CompiledAction)obj;
					WithParamAction withParamAction = compiledAction as WithParamAction;
					if (withParamAction != null && withParamAction.Name == name)
					{
						throw XsltException.Create(SR.Xslt_DuplicateWithParam, new string[]
						{
							name.ToString()
						});
					}
				}
			}
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x0015EA40 File Offset: 0x0015D640
		internal override void ReplaceNamespaceAlias(Compiler compiler)
		{
			if (this.containedActions == null)
			{
				return;
			}
			for (int i = 0; i < this.containedActions.Count; i++)
			{
				((Action)this.containedActions[i]).ReplaceNamespaceAlias(compiler);
			}
		}

		// Token: 0x040019B9 RID: 6585
		internal ArrayList containedActions;

		// Token: 0x040019BA RID: 6586
		internal CopyCodeAction lastCopyCodeAction;

		// Token: 0x040019BB RID: 6587
		private int _maxid;
	}
}

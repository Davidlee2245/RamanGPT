using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000404 RID: 1028
	internal class Compiler
	{
		// Token: 0x06002A5F RID: 10847 RVA: 0x001475BC File Offset: 0x001461BC
		public Compiler(XsltSettings settings, bool debug, string scriptAssemblyPath)
		{
			this.Settings = settings;
			this.IsDebug = (settings.IncludeDebugInformation || debug);
			this.ScriptAssemblyPath = scriptAssemblyPath;
			this.CompilerErrorColl = new CompilerErrorCollection();
			this.Scripts = new Scripts(this);
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x00147698 File Offset: 0x00146298
		public CompilerErrorCollection Compile(object stylesheet, XmlResolver xmlResolver, out QilExpression qil)
		{
			new XsltLoader().Load(this, stylesheet, xmlResolver);
			qil = QilGenerator.CompileStylesheet(this);
			this.SortErrors();
			return this.CompilerErrorColl;
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x001476BC File Offset: 0x001462BC
		public Stylesheet CreateStylesheet()
		{
			Stylesheet stylesheet = new Stylesheet(this, this.CurrentPrecedence);
			int currentPrecedence = this.CurrentPrecedence;
			this.CurrentPrecedence = currentPrecedence - 1;
			if (currentPrecedence == 0)
			{
				this.Root = new RootLevel(stylesheet);
			}
			return stylesheet;
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x001476F6 File Offset: 0x001462F6
		public void AddModule(string baseUri)
		{
			if (!this._moduleOrder.ContainsKey(baseUri))
			{
				this._moduleOrder[baseUri] = this._moduleOrder.Count;
			}
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x00147720 File Offset: 0x00146320
		public void ApplyNsAliases(ref string prefix, ref string nsUri)
		{
			NsAlias nsAlias;
			if (this.NsAliases.TryGetValue(nsUri, out nsAlias))
			{
				nsUri = nsAlias.ResultNsUri;
				prefix = nsAlias.ResultPrefix;
			}
		}

		// Token: 0x06002A64 RID: 10852 RVA: 0x00147750 File Offset: 0x00146350
		public bool SetNsAlias(string ssheetNsUri, string resultNsUri, string resultPrefix, int importPrecedence)
		{
			NsAlias nsAlias;
			if (this.NsAliases.TryGetValue(ssheetNsUri, out nsAlias) && (importPrecedence < nsAlias.ImportPrecedence || resultNsUri == nsAlias.ResultNsUri))
			{
				return false;
			}
			this.NsAliases[ssheetNsUri] = new NsAlias(resultNsUri, resultPrefix, importPrecedence);
			return nsAlias != null;
		}

		// Token: 0x06002A65 RID: 10853 RVA: 0x001477A0 File Offset: 0x001463A0
		private void MergeWhitespaceRules(Stylesheet sheet)
		{
			for (int i = 0; i <= 2; i++)
			{
				sheet.WhitespaceRules[i].Reverse();
				this.WhitespaceRules.AddRange(sheet.WhitespaceRules[i]);
			}
			sheet.WhitespaceRules = null;
		}

		// Token: 0x06002A66 RID: 10854 RVA: 0x001477E0 File Offset: 0x001463E0
		private void MergeAttributeSets(Stylesheet sheet)
		{
			foreach (QilName key in sheet.AttributeSets.Keys)
			{
				AttributeSet attributeSet;
				if (!this.AttributeSets.TryGetValue(key, out attributeSet))
				{
					this.AttributeSets[key] = sheet.AttributeSets[key];
				}
				else
				{
					attributeSet.MergeContent(sheet.AttributeSets[key]);
				}
			}
			sheet.AttributeSets = null;
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x00147874 File Offset: 0x00146474
		private void MergeGlobalVarPars(Stylesheet sheet)
		{
			foreach (XslNode xslNode in sheet.GlobalVarPars)
			{
				VarPar varPar = (VarPar)xslNode;
				if (!this.AllGlobalVarPars.ContainsKey(varPar.Name))
				{
					if (varPar.NodeType == XslNodeType.Variable)
					{
						this.GlobalVars.Add(varPar);
					}
					else
					{
						this.ExternalPars.Add(varPar);
					}
					this.AllGlobalVarPars[varPar.Name] = varPar;
				}
			}
			sheet.GlobalVarPars = null;
		}

		// Token: 0x06002A68 RID: 10856 RVA: 0x00147918 File Offset: 0x00146518
		public void MergeWithStylesheet(Stylesheet sheet)
		{
			this.MergeWhitespaceRules(sheet);
			this.MergeAttributeSets(sheet);
			this.MergeGlobalVarPars(sheet);
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x0009B609 File Offset: 0x0009A209
		public static string ConstructQName(string prefix, string localName)
		{
			if (prefix.Length == 0)
			{
				return localName;
			}
			return prefix + ":" + localName;
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x00147930 File Offset: 0x00146530
		public bool ParseQName(string qname, out string prefix, out string localName, IErrorHelper errorHelper)
		{
			bool result;
			try
			{
				ValidateNames.ParseQNameThrow(qname, out prefix, out localName);
				result = true;
			}
			catch (XmlException ex)
			{
				errorHelper.ReportError(ex.Message, null);
				prefix = this.PhantomNCName;
				localName = this.PhantomNCName;
				result = false;
			}
			return result;
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x00147980 File Offset: 0x00146580
		public bool ParseNameTest(string nameTest, out string prefix, out string localName, IErrorHelper errorHelper)
		{
			bool result;
			try
			{
				ValidateNames.ParseNameTestThrow(nameTest, out prefix, out localName);
				result = true;
			}
			catch (XmlException ex)
			{
				errorHelper.ReportError(ex.Message, null);
				prefix = this.PhantomNCName;
				localName = this.PhantomNCName;
				result = false;
			}
			return result;
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x001479D0 File Offset: 0x001465D0
		public void ValidatePiName(string name, IErrorHelper errorHelper)
		{
			try
			{
				ValidateNames.ValidateNameThrow(string.Empty, name, string.Empty, XPathNodeType.ProcessingInstruction, ValidateNames.Flags.AllExceptPrefixMapping);
			}
			catch (XmlException ex)
			{
				errorHelper.ReportError(ex.Message, null);
			}
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x00147A14 File Offset: 0x00146614
		public string CreatePhantomNamespace()
		{
			string str = "\0namespace";
			int phantomNsCounter = this._phantomNsCounter;
			this._phantomNsCounter = phantomNsCounter + 1;
			return str + phantomNsCounter.ToString();
		}

		// Token: 0x06002A6E RID: 10862 RVA: 0x00147A42 File Offset: 0x00146642
		public bool IsPhantomNamespace(string namespaceName)
		{
			return namespaceName.Length > 0 && namespaceName[0] == '\0';
		}

		// Token: 0x06002A6F RID: 10863 RVA: 0x00147A5C File Offset: 0x0014665C
		public bool IsPhantomName(QilName qname)
		{
			string namespaceUri = qname.NamespaceUri;
			return namespaceUri.Length > 0 && namespaceUri[0] == '\0';
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06002A70 RID: 10864 RVA: 0x00147A85 File Offset: 0x00146685
		// (set) Token: 0x06002A71 RID: 10865 RVA: 0x00147A94 File Offset: 0x00146694
		private int ErrorCount
		{
			get
			{
				return this.CompilerErrorColl.Count;
			}
			set
			{
				for (int i = this.ErrorCount - 1; i >= value; i--)
				{
					this.CompilerErrorColl.RemoveAt(i);
				}
			}
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x00147AC0 File Offset: 0x001466C0
		public void EnterForwardsCompatible()
		{
			this._savedErrorCount = this.ErrorCount;
		}

		// Token: 0x06002A73 RID: 10867 RVA: 0x00147ACE File Offset: 0x001466CE
		public bool ExitForwardsCompatible(bool fwdCompat)
		{
			if (fwdCompat && this.ErrorCount > this._savedErrorCount)
			{
				this.ErrorCount = this._savedErrorCount;
				return false;
			}
			return true;
		}

		// Token: 0x06002A74 RID: 10868 RVA: 0x00147AF0 File Offset: 0x001466F0
		public CompilerError CreateError(ISourceLineInfo lineInfo, string res, params string[] args)
		{
			this.AddModule(lineInfo.Uri);
			return new CompilerError(lineInfo.Uri, lineInfo.Start.Line, lineInfo.Start.Pos, string.Empty, XslTransformException.CreateMessage(res, args));
		}

		// Token: 0x06002A75 RID: 10869 RVA: 0x00147B3C File Offset: 0x0014673C
		public void ReportError(ISourceLineInfo lineInfo, string res, params string[] args)
		{
			CompilerError value = this.CreateError(lineInfo, res, args);
			this.CompilerErrorColl.Add(value);
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x00147B60 File Offset: 0x00146760
		public void ReportWarning(ISourceLineInfo lineInfo, string res, params string[] args)
		{
			int num = 1;
			if (0 <= this.Settings.WarningLevel && this.Settings.WarningLevel < num)
			{
				return;
			}
			CompilerError compilerError = this.CreateError(lineInfo, res, args);
			if (this.Settings.TreatWarningsAsErrors)
			{
				compilerError.ErrorText = XslTransformException.CreateMessage(SR.Xslt_WarningAsError, new string[]
				{
					compilerError.ErrorText
				});
				this.CompilerErrorColl.Add(compilerError);
				return;
			}
			compilerError.IsWarning = true;
			this.CompilerErrorColl.Add(compilerError);
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x00147BE4 File Offset: 0x001467E4
		private void SortErrors()
		{
			CompilerErrorCollection compilerErrorColl = this.CompilerErrorColl;
			if (compilerErrorColl.Count > 1)
			{
				CompilerError[] array = new CompilerError[compilerErrorColl.Count];
				compilerErrorColl.CopyTo(array, 0);
				Array.Sort<CompilerError>(array, new Compiler.CompilerErrorComparer(this._moduleOrder));
				compilerErrorColl.Clear();
				compilerErrorColl.AddRange(array);
			}
		}

		// Token: 0x04001746 RID: 5958
		public XsltSettings Settings;

		// Token: 0x04001747 RID: 5959
		public bool IsDebug;

		// Token: 0x04001748 RID: 5960
		public string ScriptAssemblyPath;

		// Token: 0x04001749 RID: 5961
		public int Version;

		// Token: 0x0400174A RID: 5962
		public string inputTypeAnnotations;

		// Token: 0x0400174B RID: 5963
		public CompilerErrorCollection CompilerErrorColl;

		// Token: 0x0400174C RID: 5964
		public int CurrentPrecedence;

		// Token: 0x0400174D RID: 5965
		public XslNode StartApplyTemplates;

		// Token: 0x0400174E RID: 5966
		public RootLevel Root;

		// Token: 0x0400174F RID: 5967
		public Scripts Scripts;

		// Token: 0x04001750 RID: 5968
		public Output Output = new Output();

		// Token: 0x04001751 RID: 5969
		public List<VarPar> ExternalPars = new List<VarPar>();

		// Token: 0x04001752 RID: 5970
		public List<VarPar> GlobalVars = new List<VarPar>();

		// Token: 0x04001753 RID: 5971
		public List<WhitespaceRule> WhitespaceRules = new List<WhitespaceRule>();

		// Token: 0x04001754 RID: 5972
		public DecimalFormats DecimalFormats = new DecimalFormats();

		// Token: 0x04001755 RID: 5973
		public Keys Keys = new Keys();

		// Token: 0x04001756 RID: 5974
		public List<ProtoTemplate> AllTemplates = new List<ProtoTemplate>();

		// Token: 0x04001757 RID: 5975
		public Dictionary<QilName, VarPar> AllGlobalVarPars = new Dictionary<QilName, VarPar>();

		// Token: 0x04001758 RID: 5976
		public Dictionary<QilName, Template> NamedTemplates = new Dictionary<QilName, Template>();

		// Token: 0x04001759 RID: 5977
		public Dictionary<QilName, AttributeSet> AttributeSets = new Dictionary<QilName, AttributeSet>();

		// Token: 0x0400175A RID: 5978
		public Dictionary<string, NsAlias> NsAliases = new Dictionary<string, NsAlias>();

		// Token: 0x0400175B RID: 5979
		private readonly Dictionary<string, int> _moduleOrder = new Dictionary<string, int>();

		// Token: 0x0400175C RID: 5980
		public readonly string PhantomNCName = "error";

		// Token: 0x0400175D RID: 5981
		private int _phantomNsCounter;

		// Token: 0x0400175E RID: 5982
		private int _savedErrorCount = -1;

		// Token: 0x02000405 RID: 1029
		private class CompilerErrorComparer : IComparer<CompilerError>
		{
			// Token: 0x06002A78 RID: 10872 RVA: 0x00147C33 File Offset: 0x00146833
			public CompilerErrorComparer(Dictionary<string, int> moduleOrder)
			{
				this._moduleOrder = moduleOrder;
			}

			// Token: 0x06002A79 RID: 10873 RVA: 0x00147C44 File Offset: 0x00146844
			public int Compare(CompilerError x, CompilerError y)
			{
				if (x == y)
				{
					return 0;
				}
				if (x == null)
				{
					return -1;
				}
				if (y == null)
				{
					return 1;
				}
				int num = this._moduleOrder[x.FileName].CompareTo(this._moduleOrder[y.FileName]);
				if (num != 0)
				{
					return num;
				}
				num = x.Line.CompareTo(y.Line);
				if (num != 0)
				{
					return num;
				}
				num = x.Column.CompareTo(y.Column);
				if (num != 0)
				{
					return num;
				}
				num = x.IsWarning.CompareTo(y.IsWarning);
				if (num != 0)
				{
					return num;
				}
				num = string.CompareOrdinal(x.ErrorNumber, y.ErrorNumber);
				if (num != 0)
				{
					return num;
				}
				return string.CompareOrdinal(x.ErrorText, y.ErrorText);
			}

			// Token: 0x0400175F RID: 5983
			private readonly Dictionary<string, int> _moduleOrder;
		}
	}
}

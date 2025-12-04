using System;
using System.Collections.Generic;
using System.Xml.XPath;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000567 RID: 1383
	internal class XmlILNamespaceAnalyzer
	{
		// Token: 0x06003844 RID: 14404 RVA: 0x00180614 File Offset: 0x0017F214
		public void Analyze(QilNode nd, bool defaultNmspInScope)
		{
			this._addInScopeNmsp = false;
			this._cntNmsp = 0;
			if (defaultNmspInScope)
			{
				this._nsmgr.PushScope();
				this._nsmgr.AddNamespace(string.Empty, string.Empty);
				this._cntNmsp++;
			}
			this.AnalyzeContent(nd);
			if (defaultNmspInScope)
			{
				this._nsmgr.PopScope();
			}
		}

		// Token: 0x06003845 RID: 14405 RVA: 0x00180678 File Offset: 0x0017F278
		private void AnalyzeContent(QilNode nd)
		{
			QilNodeType nodeType = nd.NodeType;
			if (nodeType <= QilNodeType.Loop)
			{
				if (nodeType != QilNodeType.Nop)
				{
					switch (nodeType)
					{
					case QilNodeType.Conditional:
						break;
					case QilNodeType.Choice:
					{
						this._addInScopeNmsp = false;
						QilList branches = (nd as QilChoice).Branches;
						for (int i = 0; i < branches.Count; i++)
						{
							this.AnalyzeContent(branches[i]);
						}
						return;
					}
					case QilNodeType.Length:
						goto IL_186;
					case QilNodeType.Sequence:
						using (IEnumerator<QilNode> enumerator = nd.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								QilNode nd2 = enumerator.Current;
								this.AnalyzeContent(nd2);
							}
							return;
						}
						break;
					default:
						if (nodeType != QilNodeType.Loop)
						{
							goto IL_186;
						}
						this._addInScopeNmsp = false;
						this.AnalyzeContent((nd as QilLoop).Body);
						return;
					}
					this._addInScopeNmsp = false;
					this.AnalyzeContent((nd as QilTernary).Center);
					this.AnalyzeContent((nd as QilTernary).Right);
					return;
				}
				this.AnalyzeContent((nd as QilUnary).Child);
				return;
			}
			else
			{
				if (nodeType == QilNodeType.ElementCtor)
				{
					this._addInScopeNmsp = true;
					this._nsmgr.PushScope();
					int cntNmsp = this._cntNmsp;
					if (this.CheckNamespaceInScope(nd as QilBinary))
					{
						this.AnalyzeContent((nd as QilBinary).Right);
					}
					this._nsmgr.PopScope();
					this._addInScopeNmsp = false;
					this._cntNmsp = cntNmsp;
					return;
				}
				if (nodeType == QilNodeType.AttributeCtor)
				{
					this._addInScopeNmsp = false;
					this.CheckNamespaceInScope(nd as QilBinary);
					return;
				}
				if (nodeType == QilNodeType.NamespaceDecl)
				{
					this.CheckNamespaceInScope(nd as QilBinary);
					return;
				}
			}
			IL_186:
			this._addInScopeNmsp = false;
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x00180824 File Offset: 0x0017F424
		private bool CheckNamespaceInScope(QilBinary nd)
		{
			QilNodeType nodeType = nd.NodeType;
			string text;
			string text2;
			XPathNodeType nodeKind;
			if (nodeType - QilNodeType.ElementCtor <= 1)
			{
				QilName qilName = nd.Left as QilName;
				if (!(qilName != null))
				{
					return false;
				}
				text = qilName.Prefix;
				text2 = qilName.NamespaceUri;
				nodeKind = ((nd.NodeType == QilNodeType.ElementCtor) ? XPathNodeType.Element : XPathNodeType.Attribute);
			}
			else
			{
				text = (QilLiteral)nd.Left;
				text2 = (QilLiteral)nd.Right;
				nodeKind = XPathNodeType.Namespace;
			}
			if ((nd.NodeType == QilNodeType.AttributeCtor && text2.Length == 0) || (text == "xml" && text2 == "http://www.w3.org/XML/1998/namespace"))
			{
				XmlILConstructInfo.Write(nd).IsNamespaceInScope = true;
				return true;
			}
			if (!ValidateNames.ValidateName(text, string.Empty, text2, nodeKind, ValidateNames.Flags.CheckPrefixMapping))
			{
				return false;
			}
			text = this._nsmgr.NameTable.Add(text);
			text2 = this._nsmgr.NameTable.Add(text2);
			int i = 0;
			while (i < this._cntNmsp)
			{
				string text3;
				string text4;
				this._nsmgr.GetNamespaceDeclaration(i, out text3, out text4);
				if (text == text3)
				{
					if (text2 == text4)
					{
						XmlILConstructInfo.Write(nd).IsNamespaceInScope = true;
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			if (this._addInScopeNmsp)
			{
				this._nsmgr.AddNamespace(text, text2);
				this._cntNmsp++;
			}
			return true;
		}

		// Token: 0x04001F80 RID: 8064
		private readonly XmlNamespaceManager _nsmgr = new XmlNamespaceManager(new NameTable());

		// Token: 0x04001F81 RID: 8065
		private bool _addInScopeNmsp;

		// Token: 0x04001F82 RID: 8066
		private int _cntNmsp;
	}
}

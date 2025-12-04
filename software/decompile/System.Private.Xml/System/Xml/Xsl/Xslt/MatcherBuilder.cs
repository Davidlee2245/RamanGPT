using System;
using System.Collections.Generic;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.XPath;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x0200041D RID: 1053
	internal class MatcherBuilder
	{
		// Token: 0x06002AEA RID: 10986 RVA: 0x00149958 File Offset: 0x00148558
		public MatcherBuilder(XPathQilFactory f, ReferenceReplacer refReplacer, InvokeGenerator invkGen)
		{
			this._f = f;
			this._refReplacer = refReplacer;
			this._invkGen = invkGen;
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x001499E0 File Offset: 0x001485E0
		private void Clear()
		{
			this._priority = -1;
			this._elementPatterns.Clear();
			this._attributePatterns.Clear();
			this._textPatterns.Clear();
			this._documentPatterns.Clear();
			this._commentPatterns.Clear();
			this._piPatterns.Clear();
			this._heterogenousPatterns.Clear();
			this._allMatches.Clear();
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x00149A4C File Offset: 0x0014864C
		private void AddPatterns(List<TemplateMatch> matches)
		{
			foreach (TemplateMatch templateMatch in matches)
			{
				TemplateMatch match = templateMatch;
				int priority = this._priority + 1;
				this._priority = priority;
				Pattern pattern = new Pattern(match, priority);
				XmlNodeKindFlags nodeKind = templateMatch.NodeKind;
				if (nodeKind <= XmlNodeKindFlags.Text)
				{
					switch (nodeKind)
					{
					case XmlNodeKindFlags.Document:
						this._documentPatterns.Add(pattern);
						continue;
					case XmlNodeKindFlags.Element:
						this._elementPatterns.Add(pattern);
						continue;
					case XmlNodeKindFlags.Document | XmlNodeKindFlags.Element:
						break;
					case XmlNodeKindFlags.Attribute:
						this._attributePatterns.Add(pattern);
						continue;
					default:
						if (nodeKind == XmlNodeKindFlags.Text)
						{
							this._textPatterns.Add(pattern);
							continue;
						}
						break;
					}
				}
				else
				{
					if (nodeKind == XmlNodeKindFlags.Comment)
					{
						this._commentPatterns.Add(pattern);
						continue;
					}
					if (nodeKind == XmlNodeKindFlags.PI)
					{
						this._piPatterns.Add(pattern);
						continue;
					}
				}
				this._heterogenousPatterns.Add(pattern);
			}
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x00149B50 File Offset: 0x00148750
		private void CollectPatternsInternal(Stylesheet sheet, QilName mode)
		{
			foreach (Stylesheet sheet2 in sheet.Imports)
			{
				this.CollectPatternsInternal(sheet2, mode);
			}
			List<TemplateMatch> list;
			if (sheet.TemplateMatches.TryGetValue(mode, out list))
			{
				this.AddPatterns(list);
				this._allMatches.Add(list);
			}
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x00149BA4 File Offset: 0x001487A4
		public void CollectPatterns(StylesheetLevel sheet, QilName mode)
		{
			this.Clear();
			foreach (Stylesheet sheet2 in sheet.Imports)
			{
				this.CollectPatternsInternal(sheet2, mode);
			}
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x00149BD8 File Offset: 0x001487D8
		private QilNode MatchPattern(QilIterator it, TemplateMatch match)
		{
			QilNode qilNode = match.Condition;
			if (qilNode == null)
			{
				return this._f.True();
			}
			qilNode = qilNode.DeepClone(this._f.BaseFactory);
			return this._refReplacer.Replace(qilNode, match.Iterator, it);
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x00149C20 File Offset: 0x00148820
		private QilNode MatchPatterns(QilIterator it, List<Pattern> patternList)
		{
			QilNode qilNode = this._f.Int32(-1);
			foreach (Pattern pattern in patternList)
			{
				qilNode = this._f.Conditional(this.MatchPattern(it, pattern.Match), this._f.Int32(pattern.Priority), qilNode);
			}
			return qilNode;
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x00149CA0 File Offset: 0x001488A0
		private QilNode MatchPatterns(QilIterator it, XmlQueryType xt, List<Pattern> patternList, QilNode otherwise)
		{
			if (patternList.Count == 0)
			{
				return otherwise;
			}
			return this._f.Conditional(this._f.IsType(it, xt), this.MatchPatterns(it, patternList), otherwise);
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x00149CCF File Offset: 0x001488CF
		private bool IsNoMatch(QilNode matcher)
		{
			return matcher.NodeType == QilNodeType.LiteralInt32;
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x00149CE0 File Offset: 0x001488E0
		private QilNode MatchPatternsWhosePriorityGreater(QilIterator it, List<Pattern> patternList, QilNode matcher)
		{
			if (patternList.Count == 0)
			{
				return matcher;
			}
			if (this.IsNoMatch(matcher))
			{
				return this.MatchPatterns(it, patternList);
			}
			QilIterator qilIterator = this._f.Let(matcher);
			QilNode qilNode = this._f.Int32(-1);
			int num = -1;
			foreach (Pattern pattern in patternList)
			{
				if (pattern.Priority > num + 1)
				{
					qilNode = this._f.Conditional(this._f.Gt(qilIterator, this._f.Int32(num)), qilIterator, qilNode);
				}
				qilNode = this._f.Conditional(this.MatchPattern(it, pattern.Match), this._f.Int32(pattern.Priority), qilNode);
				num = pattern.Priority;
			}
			if (num != this._priority)
			{
				qilNode = this._f.Conditional(this._f.Gt(qilIterator, this._f.Int32(num)), qilIterator, qilNode);
			}
			return this._f.Loop(qilIterator, qilNode);
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x00149E04 File Offset: 0x00148A04
		private QilNode MatchPatterns(QilIterator it, XmlQueryType xt, PatternBag patternBag, QilNode otherwise)
		{
			if (patternBag.FixedNamePatternsNames.Count == 0)
			{
				return this.MatchPatterns(it, xt, patternBag.NonFixedNamePatterns, otherwise);
			}
			QilNode qilNode = this._f.Int32(-1);
			foreach (QilName qilName in patternBag.FixedNamePatternsNames)
			{
				qilNode = this._f.Conditional(this._f.Eq(this._f.NameOf(it), qilName.ShallowClone(this._f.BaseFactory)), this.MatchPatterns(it, patternBag.FixedNamePatterns[qilName]), qilNode);
			}
			qilNode = this.MatchPatternsWhosePriorityGreater(it, patternBag.NonFixedNamePatterns, qilNode);
			return this._f.Conditional(this._f.IsType(it, xt), qilNode, otherwise);
		}

		// Token: 0x06002AF5 RID: 10997 RVA: 0x00149EF0 File Offset: 0x00148AF0
		public QilNode BuildMatcher(QilIterator it, IList<XslNode> actualArgs, QilNode otherwise)
		{
			QilNode qilNode = this._f.Int32(-1);
			qilNode = this.MatchPatterns(it, XmlQueryTypeFactory.PI, this._piPatterns, qilNode);
			qilNode = this.MatchPatterns(it, XmlQueryTypeFactory.Comment, this._commentPatterns, qilNode);
			qilNode = this.MatchPatterns(it, XmlQueryTypeFactory.Document, this._documentPatterns, qilNode);
			qilNode = this.MatchPatterns(it, XmlQueryTypeFactory.Text, this._textPatterns, qilNode);
			qilNode = this.MatchPatterns(it, XmlQueryTypeFactory.Attribute, this._attributePatterns, qilNode);
			qilNode = this.MatchPatterns(it, XmlQueryTypeFactory.Element, this._elementPatterns, qilNode);
			qilNode = this.MatchPatternsWhosePriorityGreater(it, this._heterogenousPatterns, qilNode);
			if (this.IsNoMatch(qilNode))
			{
				return otherwise;
			}
			QilNode[] array = new QilNode[this._priority + 2];
			int num = -1;
			foreach (List<TemplateMatch> list in this._allMatches)
			{
				foreach (TemplateMatch templateMatch in list)
				{
					array[++num] = this._invkGen.GenerateInvoke(templateMatch.TemplateFunction, actualArgs);
				}
			}
			array[++num] = otherwise;
			return this._f.Choice(qilNode, this._f.BranchList(array));
		}

		// Token: 0x04001831 RID: 6193
		private readonly XPathQilFactory _f;

		// Token: 0x04001832 RID: 6194
		private readonly ReferenceReplacer _refReplacer;

		// Token: 0x04001833 RID: 6195
		private readonly InvokeGenerator _invkGen;

		// Token: 0x04001834 RID: 6196
		private int _priority = -1;

		// Token: 0x04001835 RID: 6197
		private readonly PatternBag _elementPatterns = new PatternBag();

		// Token: 0x04001836 RID: 6198
		private readonly PatternBag _attributePatterns = new PatternBag();

		// Token: 0x04001837 RID: 6199
		private readonly List<Pattern> _textPatterns = new List<Pattern>();

		// Token: 0x04001838 RID: 6200
		private readonly List<Pattern> _documentPatterns = new List<Pattern>();

		// Token: 0x04001839 RID: 6201
		private readonly List<Pattern> _commentPatterns = new List<Pattern>();

		// Token: 0x0400183A RID: 6202
		private readonly PatternBag _piPatterns = new PatternBag();

		// Token: 0x0400183B RID: 6203
		private readonly List<Pattern> _heterogenousPatterns = new List<Pattern>();

		// Token: 0x0400183C RID: 6204
		private readonly List<List<TemplateMatch>> _allMatches = new List<List<TemplateMatch>>();
	}
}

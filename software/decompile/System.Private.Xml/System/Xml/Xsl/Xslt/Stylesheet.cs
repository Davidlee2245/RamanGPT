using System;
using System.Collections.Generic;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000428 RID: 1064
	internal class Stylesheet : StylesheetLevel
	{
		// Token: 0x06002B97 RID: 11159 RVA: 0x00150654 File Offset: 0x0014F254
		public void AddTemplateMatch(Template template, QilLoop filter)
		{
			List<TemplateMatch> list;
			if (!this.TemplateMatches.TryGetValue(template.Mode, out list))
			{
				list = (this.TemplateMatches[template.Mode] = new List<TemplateMatch>());
			}
			list.Add(new TemplateMatch(template, filter));
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x001506A0 File Offset: 0x0014F2A0
		public void SortTemplateMatches()
		{
			foreach (QilName key in this.TemplateMatches.Keys)
			{
				this.TemplateMatches[key].Sort(TemplateMatch.Comparer);
			}
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x00150708 File Offset: 0x0014F308
		public Stylesheet(Compiler compiler, int importPrecedence)
		{
			this._compiler = compiler;
			this._importPrecedence = importPrecedence;
			this.WhitespaceRules[0] = new List<WhitespaceRule>();
			this.WhitespaceRules[1] = new List<WhitespaceRule>();
			this.WhitespaceRules[2] = new List<WhitespaceRule>();
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06002B9A RID: 11162 RVA: 0x00150793 File Offset: 0x0014F393
		public int ImportPrecedence
		{
			get
			{
				return this._importPrecedence;
			}
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x0015079B File Offset: 0x0014F39B
		public void AddWhitespaceRule(int index, WhitespaceRule rule)
		{
			this.WhitespaceRules[index].Add(rule);
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x001507AC File Offset: 0x0014F3AC
		public bool AddVarPar(VarPar var)
		{
			foreach (XslNode xslNode in this.GlobalVarPars)
			{
				if (xslNode.Name.Equals(var.Name))
				{
					return this._compiler.AllGlobalVarPars.ContainsKey(var.Name);
				}
			}
			this.GlobalVarPars.Add(var);
			return true;
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x00150834 File Offset: 0x0014F434
		public bool AddTemplate(Template template)
		{
			template.ImportPrecedence = this._importPrecedence;
			int orderNumber = this._orderNumber;
			this._orderNumber = orderNumber + 1;
			template.OrderNumber = orderNumber;
			this._compiler.AllTemplates.Add(template);
			if (template.Name != null)
			{
				Template template2;
				if (!this._compiler.NamedTemplates.TryGetValue(template.Name, out template2))
				{
					this._compiler.NamedTemplates[template.Name] = template;
				}
				else if (template2.ImportPrecedence == template.ImportPrecedence)
				{
					return false;
				}
			}
			if (template.Match != null)
			{
				this.Templates.Add(template);
			}
			return true;
		}

		// Token: 0x04001886 RID: 6278
		private readonly Compiler _compiler;

		// Token: 0x04001887 RID: 6279
		public List<Uri> ImportHrefs = new List<Uri>();

		// Token: 0x04001888 RID: 6280
		public List<XslNode> GlobalVarPars = new List<XslNode>();

		// Token: 0x04001889 RID: 6281
		public Dictionary<QilName, AttributeSet> AttributeSets = new Dictionary<QilName, AttributeSet>();

		// Token: 0x0400188A RID: 6282
		private readonly int _importPrecedence;

		// Token: 0x0400188B RID: 6283
		private int _orderNumber;

		// Token: 0x0400188C RID: 6284
		public List<WhitespaceRule>[] WhitespaceRules = new List<WhitespaceRule>[3];

		// Token: 0x0400188D RID: 6285
		public List<Template> Templates = new List<Template>();

		// Token: 0x0400188E RID: 6286
		public Dictionary<QilName, List<TemplateMatch>> TemplateMatches = new Dictionary<QilName, List<TemplateMatch>>();
	}
}

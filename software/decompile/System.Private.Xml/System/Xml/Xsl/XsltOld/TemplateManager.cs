using System;
using System.Collections;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000499 RID: 1177
	internal class TemplateManager
	{
		// Token: 0x06003026 RID: 12326 RVA: 0x00167361 File Offset: 0x00165F61
		internal TemplateManager(Stylesheet stylesheet, XmlQualifiedName mode)
		{
			this._mode = mode;
			this._stylesheet = stylesheet;
		}

		// Token: 0x06003027 RID: 12327 RVA: 0x00167377 File Offset: 0x00165F77
		internal void AddTemplate(TemplateAction template)
		{
			if (this.templates == null)
			{
				this.templates = new ArrayList();
			}
			this.templates.Add(template);
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x00167399 File Offset: 0x00165F99
		internal void ProcessTemplates()
		{
			if (this.templates != null)
			{
				this.templates.Sort(TemplateManager.s_TemplateComparer);
			}
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x001673B4 File Offset: 0x00165FB4
		internal TemplateAction FindTemplate(Processor processor, XPathNavigator navigator)
		{
			if (this.templates == null)
			{
				return null;
			}
			for (int i = this.templates.Count - 1; i >= 0; i--)
			{
				TemplateAction templateAction = (TemplateAction)this.templates[i];
				int matchKey = templateAction.MatchKey;
				if (matchKey != -1 && processor.Matches(navigator, matchKey))
				{
					return templateAction;
				}
			}
			return null;
		}

		// Token: 0x04001ABC RID: 6844
		private readonly XmlQualifiedName _mode;

		// Token: 0x04001ABD RID: 6845
		internal ArrayList templates;

		// Token: 0x04001ABE RID: 6846
		private readonly Stylesheet _stylesheet;

		// Token: 0x04001ABF RID: 6847
		private static readonly TemplateManager.TemplateComparer s_TemplateComparer = new TemplateManager.TemplateComparer();

		// Token: 0x0200049A RID: 1178
		private class TemplateComparer : IComparer
		{
			// Token: 0x0600302B RID: 12331 RVA: 0x0016741C File Offset: 0x0016601C
			public int Compare(object x, object y)
			{
				TemplateAction templateAction = (TemplateAction)x;
				TemplateAction templateAction2 = (TemplateAction)y;
				if (templateAction.Priority == templateAction2.Priority)
				{
					return templateAction.TemplateId - templateAction2.TemplateId;
				}
				if (templateAction.Priority <= templateAction2.Priority)
				{
					return -1;
				}
				return 1;
			}
		}
	}
}

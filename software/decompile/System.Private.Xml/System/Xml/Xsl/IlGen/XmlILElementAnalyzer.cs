using System;
using System.Collections;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000566 RID: 1382
	internal class XmlILElementAnalyzer : XmlILStateAnalyzer
	{
		// Token: 0x0600383E RID: 14398 RVA: 0x001803C4 File Offset: 0x0017EFC4
		public XmlILElementAnalyzer(QilFactory fac) : base(fac)
		{
		}

		// Token: 0x0600383F RID: 14399 RVA: 0x001803E4 File Offset: 0x0017EFE4
		public override QilNode Analyze(QilNode ndElem, QilNode ndContent)
		{
			this.parentInfo = XmlILConstructInfo.Write(ndElem);
			this.parentInfo.MightHaveNamespacesAfterAttributes = false;
			this.parentInfo.MightHaveAttributes = false;
			this.parentInfo.MightHaveDuplicateAttributes = false;
			this.parentInfo.MightHaveNamespaces = !this.parentInfo.IsNamespaceInScope;
			this._dupAttrs.Clear();
			return base.Analyze(ndElem, ndContent);
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x0018044D File Offset: 0x0017F04D
		protected override void AnalyzeLoop(QilLoop ndLoop, XmlILConstructInfo info)
		{
			if (ndLoop.XmlType.MaybeMany)
			{
				this.CheckAttributeNamespaceConstruct(ndLoop.XmlType);
			}
			base.AnalyzeLoop(ndLoop, info);
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x00180470 File Offset: 0x0017F070
		protected override void AnalyzeCopy(QilNode ndCopy, XmlILConstructInfo info)
		{
			if (ndCopy.NodeType == QilNodeType.AttributeCtor)
			{
				QilBinary ndAttr = ndCopy as QilBinary;
				this.AnalyzeAttributeCtor(ndAttr, info);
			}
			else
			{
				this.CheckAttributeNamespaceConstruct(ndCopy.XmlType);
			}
			base.AnalyzeCopy(ndCopy, info);
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x001804AC File Offset: 0x0017F0AC
		private void AnalyzeAttributeCtor(QilBinary ndAttr, XmlILConstructInfo info)
		{
			if (ndAttr.Left.NodeType == QilNodeType.LiteralQName)
			{
				QilName qilName = ndAttr.Left as QilName;
				this.parentInfo.MightHaveAttributes = true;
				if (!this.parentInfo.MightHaveDuplicateAttributes)
				{
					XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(this._attrNames.Add(qilName.LocalName), this._attrNames.Add(qilName.NamespaceUri));
					int i;
					for (i = 0; i < this._dupAttrs.Count; i++)
					{
						XmlQualifiedName xmlQualifiedName2 = (XmlQualifiedName)this._dupAttrs[i];
						if (xmlQualifiedName2.Name == xmlQualifiedName.Name && xmlQualifiedName2.Namespace == xmlQualifiedName.Namespace)
						{
							this.parentInfo.MightHaveDuplicateAttributes = true;
						}
					}
					if (i >= this._dupAttrs.Count)
					{
						this._dupAttrs.Add(xmlQualifiedName);
					}
				}
				if (!info.IsNamespaceInScope)
				{
					this.parentInfo.MightHaveNamespaces = true;
					return;
				}
			}
			else
			{
				this.CheckAttributeNamespaceConstruct(ndAttr.XmlType);
			}
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x001805A8 File Offset: 0x0017F1A8
		private void CheckAttributeNamespaceConstruct(XmlQueryType typ)
		{
			if ((typ.NodeKinds & XmlNodeKindFlags.Attribute) != XmlNodeKindFlags.None)
			{
				this.parentInfo.MightHaveAttributes = true;
				this.parentInfo.MightHaveDuplicateAttributes = true;
				this.parentInfo.MightHaveNamespaces = true;
			}
			if ((typ.NodeKinds & XmlNodeKindFlags.Namespace) != XmlNodeKindFlags.None)
			{
				this.parentInfo.MightHaveNamespaces = true;
				if (this.parentInfo.MightHaveAttributes)
				{
					this.parentInfo.MightHaveNamespacesAfterAttributes = true;
				}
			}
		}

		// Token: 0x04001F7E RID: 8062
		private readonly NameTable _attrNames = new NameTable();

		// Token: 0x04001F7F RID: 8063
		private readonly ArrayList _dupAttrs = new ArrayList();
	}
}

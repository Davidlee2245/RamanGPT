using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000497 RID: 1175
	internal class TemplateLookupAction : Action
	{
		// Token: 0x06003020 RID: 12320 RVA: 0x0016713D File Offset: 0x00165D3D
		internal void Initialize(XmlQualifiedName mode, Stylesheet importsOf)
		{
			this.mode = mode;
			this.importsOf = importsOf;
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x00167150 File Offset: 0x00165D50
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			Action action;
			if (this.mode != null)
			{
				action = ((this.importsOf == null) ? processor.Stylesheet.FindTemplate(processor, frame.Node, this.mode) : this.importsOf.FindTemplateImports(processor, frame.Node, this.mode));
			}
			else
			{
				action = ((this.importsOf == null) ? processor.Stylesheet.FindTemplate(processor, frame.Node) : this.importsOf.FindTemplateImports(processor, frame.Node));
			}
			if (action == null)
			{
				action = this.BuiltInTemplate(frame.Node);
			}
			if (action != null)
			{
				frame.SetAction(action);
				return;
			}
			frame.Finished();
		}

		// Token: 0x06003022 RID: 12322 RVA: 0x001671FC File Offset: 0x00165DFC
		internal Action BuiltInTemplate(XPathNavigator node)
		{
			Action result = null;
			switch (node.NodeType)
			{
			case XPathNodeType.Root:
			case XPathNodeType.Element:
				result = ApplyTemplatesAction.BuiltInRule(this.mode);
				break;
			case XPathNodeType.Attribute:
			case XPathNodeType.Text:
			case XPathNodeType.SignificantWhitespace:
			case XPathNodeType.Whitespace:
				result = ValueOfAction.BuiltInRule();
				break;
			}
			return result;
		}

		// Token: 0x04001ABA RID: 6842
		protected XmlQualifiedName mode;

		// Token: 0x04001ABB RID: 6843
		protected Stylesheet importsOf;
	}
}

using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200047C RID: 1148
	internal class NewInstructionAction : ContainerAction
	{
		// Token: 0x06002EBD RID: 11965 RVA: 0x00160B30 File Offset: 0x0015F730
		internal override void Compile(Compiler compiler)
		{
			XPathNavigator xpathNavigator = compiler.Input.Navigator.Clone();
			this._name = xpathNavigator.Name;
			xpathNavigator.MoveToParent();
			this._parent = xpathNavigator.Name;
			if (compiler.Recurse())
			{
				this.CompileSelectiveTemplate(compiler);
				compiler.ToParent();
			}
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x00160B84 File Offset: 0x0015F784
		internal void CompileSelectiveTemplate(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			do
			{
				if (Ref.Equal(input.NamespaceURI, input.Atoms.UriXsl) && Ref.Equal(input.LocalName, input.Atoms.Fallback))
				{
					this._fallback = true;
					if (compiler.Recurse())
					{
						base.CompileTemplate(compiler);
						compiler.ToParent();
					}
				}
			}
			while (compiler.Advance());
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x00160BF0 File Offset: 0x0015F7F0
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			int state = frame.State;
			if (state != 0)
			{
				if (state != 1)
				{
					return;
				}
			}
			else
			{
				if (!this._fallback)
				{
					throw XsltException.Create(SR.Xslt_UnknownExtensionElement, new string[]
					{
						this._name
					});
				}
				if (this.containedActions != null && this.containedActions.Count > 0)
				{
					processor.PushActionFrame(frame);
					frame.State = 1;
					return;
				}
			}
			frame.Finished();
		}

		// Token: 0x040019F8 RID: 6648
		private string _name;

		// Token: 0x040019F9 RID: 6649
		private string _parent;

		// Token: 0x040019FA RID: 6650
		private bool _fallback;
	}
}

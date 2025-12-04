using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200049B RID: 1179
	internal class TextAction : CompiledAction
	{
		// Token: 0x0600302D RID: 12333 RVA: 0x00167464 File Offset: 0x00166064
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			this.CompileContent(compiler);
		}

		// Token: 0x0600302E RID: 12334 RVA: 0x00167474 File Offset: 0x00166074
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.DisableOutputEscaping))
			{
				this._disableOutputEscaping = compiler.GetYesNo(value);
				return true;
			}
			return false;
		}

		// Token: 0x0600302F RID: 12335 RVA: 0x001674C0 File Offset: 0x001660C0
		private void CompileContent(Compiler compiler)
		{
			if (compiler.Recurse())
			{
				NavigatorInput input = compiler.Input;
				this._text = string.Empty;
				for (;;)
				{
					XPathNodeType nodeType = input.NodeType;
					if (nodeType - XPathNodeType.Text > 2)
					{
						if (nodeType - XPathNodeType.ProcessingInstruction > 1)
						{
							break;
						}
					}
					else
					{
						this._text += input.Value;
					}
					if (!compiler.Advance())
					{
						goto Block_4;
					}
				}
				throw compiler.UnexpectedKeyword();
				Block_4:
				compiler.ToParent();
			}
		}

		// Token: 0x06003030 RID: 12336 RVA: 0x0016752C File Offset: 0x0016612C
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			if (frame.State == 0 && processor.TextEvent(this._text, this._disableOutputEscaping))
			{
				frame.Finished();
			}
		}

		// Token: 0x04001AC0 RID: 6848
		private bool _disableOutputEscaping;

		// Token: 0x04001AC1 RID: 6849
		private string _text;
	}
}

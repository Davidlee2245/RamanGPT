using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000453 RID: 1107
	internal class ApplyImportsAction : CompiledAction
	{
		// Token: 0x06002D56 RID: 11606 RVA: 0x0015B14D File Offset: 0x00159D4D
		internal override void Compile(Compiler compiler)
		{
			base.CheckEmpty(compiler);
			if (!compiler.CanHaveApplyImports)
			{
				throw XsltException.Create(SR.Xslt_ApplyImports, Array.Empty<string>());
			}
			this._mode = compiler.CurrentMode;
			this._stylesheet = compiler.CompiledStylesheet;
		}

		// Token: 0x06002D57 RID: 11607 RVA: 0x0015B188 File Offset: 0x00159D88
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			int state = frame.State;
			if (state == 0)
			{
				processor.PushTemplateLookup(frame.NodeSet, this._mode, this._stylesheet);
				frame.State = 2;
				return;
			}
			if (state != 2)
			{
				return;
			}
			frame.Finished();
		}

		// Token: 0x04001973 RID: 6515
		private XmlQualifiedName _mode;

		// Token: 0x04001974 RID: 6516
		private Stylesheet _stylesheet;
	}
}

using System;
using System.Globalization;
using System.IO;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000477 RID: 1143
	internal class MessageAction : ContainerAction
	{
		// Token: 0x06002E92 RID: 11922 RVA: 0x0015C1B6 File Offset: 0x0015ADB6
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			if (compiler.Recurse())
			{
				base.CompileTemplate(compiler);
				compiler.ToParent();
			}
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x00160598 File Offset: 0x0015F198
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Terminate))
			{
				this._Terminate = compiler.GetYesNo(value);
				return true;
			}
			return false;
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x001605E4 File Offset: 0x0015F1E4
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			int state = frame.State;
			if (state == 0)
			{
				TextOnlyOutput output = new TextOnlyOutput(processor, new StringWriter(CultureInfo.InvariantCulture));
				processor.PushOutput(output);
				processor.PushActionFrame(frame);
				frame.State = 1;
				return;
			}
			if (state != 1)
			{
				return;
			}
			TextOnlyOutput textOnlyOutput = processor.PopOutput() as TextOnlyOutput;
			if (this._Terminate)
			{
				throw XsltException.Create(SR.Xslt_Terminate, new string[]
				{
					textOnlyOutput.Writer.ToString()
				});
			}
			frame.Finished();
		}

		// Token: 0x040019E8 RID: 6632
		private bool _Terminate;
	}
}

using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x020004A1 RID: 1185
	internal class ValueOfAction : CompiledAction
	{
		// Token: 0x06003048 RID: 12360 RVA: 0x00167836 File Offset: 0x00166436
		internal static Action BuiltInRule()
		{
			return ValueOfAction.s_BuiltInRule;
		}

		// Token: 0x06003049 RID: 12361 RVA: 0x0016783D File Offset: 0x0016643D
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			base.CheckRequiredAttribute(compiler, this._selectKey != -1, "select");
			base.CheckEmpty(compiler);
		}

		// Token: 0x0600304A RID: 12362 RVA: 0x00167868 File Offset: 0x00166468
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Select))
			{
				this._selectKey = compiler.AddQuery(value);
			}
			else
			{
				if (!Ref.Equal(localName, compiler.Atoms.DisableOutputEscaping))
				{
					return false;
				}
				this._disableOutputEscaping = compiler.GetYesNo(value);
			}
			return true;
		}

		// Token: 0x0600304B RID: 12363 RVA: 0x001678D4 File Offset: 0x001664D4
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			int state = frame.State;
			if (state != 0)
			{
				if (state != 2)
				{
					return;
				}
				processor.TextEvent(frame.StoredOutput);
				frame.Finished();
				return;
			}
			else
			{
				string text = processor.ValueOf(frame, this._selectKey);
				if (processor.TextEvent(text, this._disableOutputEscaping))
				{
					frame.Finished();
					return;
				}
				frame.StoredOutput = text;
				frame.State = 2;
				return;
			}
		}

		// Token: 0x04001ACA RID: 6858
		private int _selectKey = -1;

		// Token: 0x04001ACB RID: 6859
		private bool _disableOutputEscaping;

		// Token: 0x04001ACC RID: 6860
		private static readonly Action s_BuiltInRule = new BuiltInRuleTextAction();
	}
}

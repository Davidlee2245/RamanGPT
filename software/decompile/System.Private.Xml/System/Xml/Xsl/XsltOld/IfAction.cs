using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000472 RID: 1138
	internal class IfAction : ContainerAction
	{
		// Token: 0x06002E6C RID: 11884 RVA: 0x00160099 File Offset: 0x0015EC99
		internal IfAction(IfAction.ConditionType type)
		{
			this._type = type;
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x001600AF File Offset: 0x0015ECAF
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			if (this._type != IfAction.ConditionType.ConditionOtherwise)
			{
				base.CheckRequiredAttribute(compiler, this._testKey != -1, "test");
			}
			if (compiler.Recurse())
			{
				base.CompileTemplate(compiler);
				compiler.ToParent();
			}
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x001600F0 File Offset: 0x0015ECF0
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (!Ref.Equal(localName, compiler.Atoms.Test))
			{
				return false;
			}
			if (this._type == IfAction.ConditionType.ConditionOtherwise)
			{
				return false;
			}
			this._testKey = compiler.AddBooleanQuery(value);
			return true;
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x00160148 File Offset: 0x0015ED48
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			int state = frame.State;
			if (state != 0)
			{
				if (state != 1)
				{
					return;
				}
				if (this._type == IfAction.ConditionType.ConditionWhen || this._type == IfAction.ConditionType.ConditionOtherwise)
				{
					frame.Exit();
				}
				frame.Finished();
				return;
			}
			else
			{
				if ((this._type == IfAction.ConditionType.ConditionIf || this._type == IfAction.ConditionType.ConditionWhen) && !processor.EvaluateBoolean(frame, this._testKey))
				{
					frame.Finished();
					return;
				}
				processor.PushActionFrame(frame);
				frame.State = 1;
				return;
			}
		}

		// Token: 0x040019D9 RID: 6617
		private readonly IfAction.ConditionType _type;

		// Token: 0x040019DA RID: 6618
		private int _testKey = -1;

		// Token: 0x02000473 RID: 1139
		internal enum ConditionType
		{
			// Token: 0x040019DC RID: 6620
			ConditionIf,
			// Token: 0x040019DD RID: 6621
			ConditionWhen,
			// Token: 0x040019DE RID: 6622
			ConditionOtherwise
		}
	}
}

using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000484 RID: 1156
	internal class ProcessingInstructionAction : ContainerAction
	{
		// Token: 0x06002F04 RID: 12036 RVA: 0x0015B7D8 File Offset: 0x0015A3D8
		internal ProcessingInstructionAction()
		{
		}

		// Token: 0x06002F05 RID: 12037 RVA: 0x001620F4 File Offset: 0x00160CF4
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			base.CheckRequiredAttribute(compiler, this._nameAvt, "name");
			if (this._nameAvt.IsConstant)
			{
				this._name = this._nameAvt.Evaluate(null, null);
				this._nameAvt = null;
				if (!ProcessingInstructionAction.IsProcessingInstructionName(this._name))
				{
					this._name = null;
				}
			}
			if (compiler.Recurse())
			{
				base.CompileTemplate(compiler);
				compiler.ToParent();
			}
		}

		// Token: 0x06002F06 RID: 12038 RVA: 0x0016216C File Offset: 0x00160D6C
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Name))
			{
				this._nameAvt = Avt.CompileAvt(compiler, value);
				return true;
			}
			return false;
		}

		// Token: 0x06002F07 RID: 12039 RVA: 0x001621B8 File Offset: 0x00160DB8
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			switch (frame.State)
			{
			case 0:
				if (this._nameAvt == null)
				{
					frame.StoredOutput = this._name;
					if (this._name == null)
					{
						frame.Finished();
						return;
					}
				}
				else
				{
					frame.StoredOutput = this._nameAvt.Evaluate(processor, frame);
					if (!ProcessingInstructionAction.IsProcessingInstructionName(frame.StoredOutput))
					{
						frame.Finished();
						return;
					}
				}
				break;
			case 1:
				if (!processor.EndEvent(XPathNodeType.ProcessingInstruction))
				{
					frame.State = 1;
					return;
				}
				frame.Finished();
				return;
			case 2:
				goto IL_B5;
			case 3:
				break;
			default:
				goto IL_B5;
			}
			if (!processor.BeginEvent(XPathNodeType.ProcessingInstruction, string.Empty, frame.StoredOutput, string.Empty, false))
			{
				frame.State = 3;
				return;
			}
			processor.PushActionFrame(frame);
			frame.State = 1;
			return;
			IL_B5:
			frame.Finished();
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x00162280 File Offset: 0x00160E80
		internal static bool IsProcessingInstructionName(string name)
		{
			if (name == null)
			{
				return false;
			}
			int length = name.Length;
			int num = 0;
			XmlCharType instance = XmlCharType.Instance;
			while (num < length && instance.IsWhiteSpace(name[num]))
			{
				num++;
			}
			if (num >= length)
			{
				return false;
			}
			int num2 = ValidateNames.ParseNCName(name, num);
			if (num2 == 0)
			{
				return false;
			}
			num += num2;
			while (num < length && instance.IsWhiteSpace(name[num]))
			{
				num++;
			}
			return num >= length && (length != 3 || (name[0] != 'X' && name[0] != 'x') || (name[1] != 'M' && name[1] != 'm') || (name[2] != 'L' && name[2] != 'l'));
		}

		// Token: 0x04001A2E RID: 6702
		private Avt _nameAvt;

		// Token: 0x04001A2F RID: 6703
		private string _name;
	}
}

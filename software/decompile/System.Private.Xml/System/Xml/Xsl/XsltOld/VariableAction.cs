using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x020004A4 RID: 1188
	internal class VariableAction : ContainerAction, IXsltContextVariable
	{
		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06003050 RID: 12368 RVA: 0x001679B5 File Offset: 0x001665B5
		internal int Stylesheetid
		{
			get
			{
				return this.stylesheetid;
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06003051 RID: 12369 RVA: 0x001679BD File Offset: 0x001665BD
		internal XmlQualifiedName Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06003052 RID: 12370 RVA: 0x001679C5 File Offset: 0x001665C5
		internal string NameStr
		{
			get
			{
				return this.nameStr;
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06003053 RID: 12371 RVA: 0x001679CD File Offset: 0x001665CD
		internal int VarKey
		{
			get
			{
				return this._varKey;
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06003054 RID: 12372 RVA: 0x001679D5 File Offset: 0x001665D5
		internal bool IsGlobal
		{
			get
			{
				return this.varType == VariableType.GlobalVariable || this.varType == VariableType.GlobalParameter;
			}
		}

		// Token: 0x06003055 RID: 12373 RVA: 0x001679EA File Offset: 0x001665EA
		internal VariableAction(VariableType type)
		{
			this.varType = type;
		}

		// Token: 0x06003056 RID: 12374 RVA: 0x00167A00 File Offset: 0x00166600
		internal override void Compile(Compiler compiler)
		{
			this.stylesheetid = compiler.Stylesheetid;
			this.baseUri = compiler.Input.BaseURI;
			base.CompileAttributes(compiler);
			base.CheckRequiredAttribute(compiler, this.name, "name");
			if (compiler.Recurse())
			{
				base.CompileTemplate(compiler);
				compiler.ToParent();
				if (this.selectKey != -1 && this.containedActions != null)
				{
					throw XsltException.Create(SR.Xslt_VariableCntSel2, new string[]
					{
						this.nameStr
					});
				}
			}
			if (this.containedActions != null)
			{
				this.baseUri = this.baseUri + "#" + compiler.GetUnicRtfId();
			}
			else
			{
				this.baseUri = null;
			}
			this._varKey = compiler.InsertVariable(this);
		}

		// Token: 0x06003057 RID: 12375 RVA: 0x00167AC0 File Offset: 0x001666C0
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Name))
			{
				this.nameStr = value;
				this.name = compiler.CreateXPathQName(this.nameStr);
			}
			else
			{
				if (!Ref.Equal(localName, compiler.Atoms.Select))
				{
					return false;
				}
				this.selectKey = compiler.AddQuery(value);
			}
			return true;
		}

		// Token: 0x06003058 RID: 12376 RVA: 0x00167B38 File Offset: 0x00166738
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			object obj = null;
			switch (frame.State)
			{
			case 0:
				if (this.IsGlobal)
				{
					if (frame.GetVariable(this._varKey) != null)
					{
						frame.Finished();
						return;
					}
					frame.SetVariable(this._varKey, VariableAction.BeingComputedMark);
				}
				if (this.varType == VariableType.GlobalParameter)
				{
					obj = processor.GetGlobalParameter(this.name);
				}
				else if (this.varType == VariableType.LocalParameter)
				{
					obj = processor.GetParameter(this.name);
				}
				if (obj == null)
				{
					if (this.selectKey != -1)
					{
						obj = processor.RunQuery(frame, this.selectKey);
					}
					else
					{
						if (this.containedActions != null)
						{
							NavigatorOutput output = new NavigatorOutput(this.baseUri);
							processor.PushOutput(output);
							processor.PushActionFrame(frame);
							frame.State = 1;
							return;
						}
						obj = string.Empty;
					}
				}
				break;
			case 1:
			{
				IRecordOutput recordOutput = processor.PopOutput();
				obj = ((NavigatorOutput)recordOutput).Navigator;
				break;
			}
			case 2:
				break;
			default:
				return;
			}
			frame.SetVariable(this._varKey, obj);
			frame.Finished();
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06003059 RID: 12377 RVA: 0x00071693 File Offset: 0x00070293
		XPathResultType IXsltContextVariable.VariableType
		{
			get
			{
				return XPathResultType.Any;
			}
		}

		// Token: 0x0600305A RID: 12378 RVA: 0x00167C31 File Offset: 0x00166831
		object IXsltContextVariable.Evaluate(XsltContext xsltContext)
		{
			return ((XsltCompileContext)xsltContext).EvaluateVariable(this);
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x00167C3F File Offset: 0x0016683F
		bool IXsltContextVariable.IsLocal
		{
			get
			{
				return this.varType == VariableType.LocalVariable || this.varType == VariableType.LocalParameter;
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x0600305C RID: 12380 RVA: 0x00167C55 File Offset: 0x00166855
		bool IXsltContextVariable.IsParam
		{
			get
			{
				return this.varType == VariableType.LocalParameter || this.varType == VariableType.GlobalParameter;
			}
		}

		// Token: 0x04001AD3 RID: 6867
		public static object BeingComputedMark = new object();

		// Token: 0x04001AD4 RID: 6868
		protected XmlQualifiedName name;

		// Token: 0x04001AD5 RID: 6869
		protected string nameStr;

		// Token: 0x04001AD6 RID: 6870
		protected string baseUri;

		// Token: 0x04001AD7 RID: 6871
		protected int selectKey = -1;

		// Token: 0x04001AD8 RID: 6872
		protected int stylesheetid;

		// Token: 0x04001AD9 RID: 6873
		protected VariableType varType;

		// Token: 0x04001ADA RID: 6874
		private int _varKey;
	}
}

using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200045E RID: 1118
	internal abstract class CompiledAction : Action
	{
		// Token: 0x06002D98 RID: 11672
		internal abstract void Compile(Compiler compiler);

		// Token: 0x06002D99 RID: 11673 RVA: 0x00070238 File Offset: 0x0006EE38
		internal virtual bool CompileAttribute(Compiler compiler)
		{
			return false;
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x0015C22C File Offset: 0x0015AE2C
		public void CompileAttributes(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			string localName = input.LocalName;
			if (input.MoveToFirstAttribute())
			{
				do
				{
					if (input.NamespaceURI.Length == 0)
					{
						try
						{
							if (!this.CompileAttribute(compiler))
							{
								throw XsltException.Create(SR.Xslt_InvalidAttribute, new string[]
								{
									input.LocalName,
									localName
								});
							}
						}
						catch
						{
							if (!compiler.ForwardCompatibility)
							{
								throw;
							}
						}
					}
				}
				while (input.MoveToNextAttribute());
				input.ToParent();
			}
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x0015C2B4 File Offset: 0x0015AEB4
		internal static string PrecalculateAvt(ref Avt avt)
		{
			string result = null;
			if (avt != null && avt.IsConstant)
			{
				result = avt.Evaluate(null, null);
				avt = null;
			}
			return result;
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x0015C2E0 File Offset: 0x0015AEE0
		public void CheckEmpty(Compiler compiler)
		{
			string name = compiler.Input.Name;
			if (compiler.Recurse())
			{
				for (;;)
				{
					XPathNodeType nodeType = compiler.Input.NodeType;
					if (nodeType != XPathNodeType.Whitespace && nodeType != XPathNodeType.Comment && nodeType != XPathNodeType.ProcessingInstruction)
					{
						break;
					}
					if (!compiler.Advance())
					{
						goto Block_4;
					}
				}
				throw XsltException.Create(SR.Xslt_NotEmptyContents, new string[]
				{
					name
				});
				Block_4:
				compiler.ToParent();
			}
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x0015C33D File Offset: 0x0015AF3D
		public void CheckRequiredAttribute(Compiler compiler, object attrValue, string attrName)
		{
			this.CheckRequiredAttribute(compiler, attrValue != null, attrName);
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x0015C34B File Offset: 0x0015AF4B
		public void CheckRequiredAttribute(Compiler compiler, bool attr, string attrName)
		{
			if (!attr)
			{
				throw XsltException.Create(SR.Xslt_MissingAttribute, new string[]
				{
					attrName
				});
			}
		}
	}
}

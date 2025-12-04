using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000455 RID: 1109
	internal class AttributeAction : ContainerAction
	{
		// Token: 0x06002D62 RID: 11618 RVA: 0x0015B4CC File Offset: 0x0015A0CC
		private static PrefixQName CreateAttributeQName(string name, string nsUri, InputScopeManager manager)
		{
			if (name == "xmlns")
			{
				return null;
			}
			if (nsUri == "http://www.w3.org/2000/xmlns/")
			{
				throw XsltException.Create(SR.Xslt_ReservedNS, new string[]
				{
					nsUri
				});
			}
			PrefixQName prefixQName = new PrefixQName();
			prefixQName.SetQName(name);
			prefixQName.Namespace = ((nsUri != null) ? nsUri : manager.ResolveXPathNamespace(prefixQName.Prefix));
			if (prefixQName.Prefix.StartsWith("xml", StringComparison.Ordinal))
			{
				if (prefixQName.Prefix.Length == 3)
				{
					if (!(prefixQName.Namespace == "http://www.w3.org/XML/1998/namespace") || (!(prefixQName.Name == "lang") && !(prefixQName.Name == "space")))
					{
						prefixQName.ClearPrefix();
					}
				}
				else if (prefixQName.Prefix == "xmlns")
				{
					if (prefixQName.Namespace == "http://www.w3.org/2000/xmlns/")
					{
						throw XsltException.Create(SR.Xslt_InvalidPrefix, new string[]
						{
							prefixQName.Prefix
						});
					}
					prefixQName.ClearPrefix();
				}
			}
			return prefixQName;
		}

		// Token: 0x06002D63 RID: 11619 RVA: 0x0015B5D8 File Offset: 0x0015A1D8
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			base.CheckRequiredAttribute(compiler, this._nameAvt, "name");
			this._name = CompiledAction.PrecalculateAvt(ref this._nameAvt);
			this._nsUri = CompiledAction.PrecalculateAvt(ref this._nsAvt);
			if (this._nameAvt == null && this._nsAvt == null)
			{
				if (this._name != "xmlns")
				{
					this._qname = AttributeAction.CreateAttributeQName(this._name, this._nsUri, compiler.CloneScopeManager());
				}
			}
			else
			{
				this._manager = compiler.CloneScopeManager();
			}
			if (compiler.Recurse())
			{
				base.CompileTemplate(compiler);
				compiler.ToParent();
			}
		}

		// Token: 0x06002D64 RID: 11620 RVA: 0x0015B684 File Offset: 0x0015A284
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Name))
			{
				this._nameAvt = Avt.CompileAvt(compiler, value);
			}
			else
			{
				if (!Ref.Equal(localName, compiler.Atoms.Namespace))
				{
					return false;
				}
				this._nsAvt = Avt.CompileAvt(compiler, value);
			}
			return true;
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x0015B6F0 File Offset: 0x0015A2F0
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			switch (frame.State)
			{
			case 0:
				if (this._qname != null)
				{
					frame.CalulatedName = this._qname;
				}
				else
				{
					frame.CalulatedName = AttributeAction.CreateAttributeQName((this._nameAvt == null) ? this._name : this._nameAvt.Evaluate(processor, frame), (this._nsAvt == null) ? this._nsUri : this._nsAvt.Evaluate(processor, frame), this._manager);
					if (frame.CalulatedName == null)
					{
						frame.Finished();
						return;
					}
				}
				break;
			case 1:
				if (!processor.EndEvent(XPathNodeType.Attribute))
				{
					frame.State = 1;
					return;
				}
				frame.Finished();
				return;
			case 2:
				break;
			default:
				return;
			}
			PrefixQName calulatedName = frame.CalulatedName;
			if (!processor.BeginEvent(XPathNodeType.Attribute, calulatedName.Prefix, calulatedName.Name, calulatedName.Namespace, false))
			{
				frame.State = 2;
				return;
			}
			processor.PushActionFrame(frame);
			frame.State = 1;
		}

		// Token: 0x04001978 RID: 6520
		private Avt _nameAvt;

		// Token: 0x04001979 RID: 6521
		private Avt _nsAvt;

		// Token: 0x0400197A RID: 6522
		private InputScopeManager _manager;

		// Token: 0x0400197B RID: 6523
		private string _name;

		// Token: 0x0400197C RID: 6524
		private string _nsUri;

		// Token: 0x0400197D RID: 6525
		private PrefixQName _qname;
	}
}

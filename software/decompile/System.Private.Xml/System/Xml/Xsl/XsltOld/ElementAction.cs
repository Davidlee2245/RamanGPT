using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200046C RID: 1132
	internal class ElementAction : ContainerAction
	{
		// Token: 0x06002E4A RID: 11850 RVA: 0x0015B7D8 File Offset: 0x0015A3D8
		internal ElementAction()
		{
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x0015F230 File Offset: 0x0015DE30
		private static PrefixQName CreateElementQName(string name, string nsUri, InputScopeManager manager)
		{
			if (nsUri == "http://www.w3.org/2000/xmlns/")
			{
				throw XsltException.Create(SR.Xslt_ReservedNS, new string[]
				{
					nsUri
				});
			}
			PrefixQName prefixQName = new PrefixQName();
			prefixQName.SetQName(name);
			if (nsUri == null)
			{
				prefixQName.Namespace = manager.ResolveXmlNamespace(prefixQName.Prefix);
			}
			else
			{
				prefixQName.Namespace = nsUri;
			}
			return prefixQName;
		}

		// Token: 0x06002E4C RID: 11852 RVA: 0x0015F28C File Offset: 0x0015DE8C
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
					this._qname = ElementAction.CreateElementQName(this._name, this._nsUri, compiler.CloneScopeManager());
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
			this._empty = (this.containedActions == null);
		}

		// Token: 0x06002E4D RID: 11853 RVA: 0x0015F348 File Offset: 0x0015DF48
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Name))
			{
				this._nameAvt = Avt.CompileAvt(compiler, value);
			}
			else if (Ref.Equal(localName, compiler.Atoms.Namespace))
			{
				this._nsAvt = Avt.CompileAvt(compiler, value);
			}
			else
			{
				if (!Ref.Equal(localName, compiler.Atoms.UseAttributeSets))
				{
					return false;
				}
				base.AddAction(compiler.CreateUseAttributeSetsAction());
			}
			return true;
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x0015F3D8 File Offset: 0x0015DFD8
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
					frame.CalulatedName = ElementAction.CreateElementQName((this._nameAvt == null) ? this._name : this._nameAvt.Evaluate(processor, frame), (this._nsAvt == null) ? this._nsUri : this._nsAvt.Evaluate(processor, frame), this._manager);
				}
				break;
			case 1:
				goto IL_C2;
			case 2:
				break;
			default:
				return;
			}
			PrefixQName calulatedName = frame.CalulatedName;
			if (!processor.BeginEvent(XPathNodeType.Element, calulatedName.Prefix, calulatedName.Name, calulatedName.Namespace, this._empty))
			{
				frame.State = 2;
				return;
			}
			if (!this._empty)
			{
				processor.PushActionFrame(frame);
				frame.State = 1;
				return;
			}
			IL_C2:
			if (!processor.EndEvent(XPathNodeType.Element))
			{
				frame.State = 1;
				return;
			}
			frame.Finished();
		}

		// Token: 0x040019C3 RID: 6595
		private Avt _nameAvt;

		// Token: 0x040019C4 RID: 6596
		private Avt _nsAvt;

		// Token: 0x040019C5 RID: 6597
		private bool _empty;

		// Token: 0x040019C6 RID: 6598
		private InputScopeManager _manager;

		// Token: 0x040019C7 RID: 6599
		private string _name;

		// Token: 0x040019C8 RID: 6600
		private string _nsUri;

		// Token: 0x040019C9 RID: 6601
		private PrefixQName _qname;
	}
}

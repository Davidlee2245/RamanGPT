using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200046F RID: 1135
	internal class ForEachAction : ContainerAction
	{
		// Token: 0x06002E54 RID: 11860 RVA: 0x0015F4DC File Offset: 0x0015E0DC
		internal override void Compile(Compiler compiler)
		{
			base.CompileAttributes(compiler);
			base.CheckRequiredAttribute(compiler, this._selectKey != -1, "select");
			compiler.CanHaveApplyImports = false;
			if (compiler.Recurse())
			{
				this.CompileSortElements(compiler);
				base.CompileTemplate(compiler);
				compiler.ToParent();
			}
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x0015F52C File Offset: 0x0015E12C
		internal override bool CompileAttribute(Compiler compiler)
		{
			string localName = compiler.Input.LocalName;
			string value = compiler.Input.Value;
			if (Ref.Equal(localName, compiler.Atoms.Select))
			{
				this._selectKey = compiler.AddQuery(value);
				return true;
			}
			return false;
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x0015F578 File Offset: 0x0015E178
		internal override void Execute(Processor processor, ActionFrame frame)
		{
			switch (frame.State)
			{
			case 0:
				if (this._sortContainer != null)
				{
					processor.InitSortArray();
					processor.PushActionFrame(this._sortContainer, frame.NodeSet);
					frame.State = 2;
					return;
				}
				break;
			case 1:
				return;
			case 2:
				break;
			case 3:
				goto IL_82;
			case 4:
				goto IL_9B;
			case 5:
				frame.State = 3;
				goto IL_82;
			default:
				return;
			}
			frame.InitNewNodeSet(processor.StartQuery(frame.NodeSet, this._selectKey));
			if (this._sortContainer != null)
			{
				frame.SortNewNodeSet(processor, processor.SortArray);
			}
			frame.State = 3;
			IL_82:
			if (!frame.NewNextNode(processor))
			{
				frame.Finished();
				return;
			}
			frame.State = 4;
			IL_9B:
			processor.PushActionFrame(frame, frame.NewNodeSet);
			frame.State = 5;
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x0015F640 File Offset: 0x0015E240
		protected void CompileSortElements(Compiler compiler)
		{
			NavigatorInput input = compiler.Input;
			for (;;)
			{
				switch (input.NodeType)
				{
				case XPathNodeType.Element:
					if (!Ref.Equal(input.NamespaceURI, input.Atoms.UriXsl) || !Ref.Equal(input.LocalName, input.Atoms.Sort))
					{
						return;
					}
					if (this._sortContainer == null)
					{
						this._sortContainer = new ContainerAction();
					}
					this._sortContainer.AddAction(compiler.CreateSortAction());
					break;
				case XPathNodeType.Text:
					return;
				case XPathNodeType.SignificantWhitespace:
					base.AddEvent(compiler.CreateTextEvent());
					break;
				}
				if (!input.Advance())
				{
					return;
				}
			}
		}

		// Token: 0x040019CB RID: 6603
		private int _selectKey = -1;

		// Token: 0x040019CC RID: 6604
		private ContainerAction _sortContainer;
	}
}

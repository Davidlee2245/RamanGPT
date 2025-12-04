using System;
using System.ComponentModel;
using System.Windows.Automation.Peers;
using System.Windows.Markup;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000701 RID: 1793
	[ContentProperty("Children")]
	public sealed class ContainerUIElement3D : UIElement3D
	{
		// Token: 0x06004534 RID: 17716 RVA: 0x0016F5B4 File Offset: 0x0016DBB4
		public ContainerUIElement3D()
		{
			this._children = new Visual3DCollection(this);
		}

		// Token: 0x06004535 RID: 17717 RVA: 0x0016F5C8 File Offset: 0x0016DBC8
		protected override Visual3D GetVisual3DChild(int index)
		{
			return this._children[index];
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06004536 RID: 17718 RVA: 0x0016F5D6 File Offset: 0x0016DBD6
		protected override int Visual3DChildrenCount
		{
			get
			{
				return this._children.Count;
			}
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06004537 RID: 17719 RVA: 0x0016F5E3 File Offset: 0x0016DBE3
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public Visual3DCollection Children
		{
			get
			{
				base.VerifyAPIReadOnly();
				return this._children;
			}
		}

		// Token: 0x06004538 RID: 17720 RVA: 0x0016F5F1 File Offset: 0x0016DBF1
		protected override AutomationPeer OnCreateAutomationPeer()
		{
			return new UIElement3DAutomationPeer(this);
		}

		// Token: 0x04002BD6 RID: 11222
		private readonly Visual3DCollection _children;
	}
}

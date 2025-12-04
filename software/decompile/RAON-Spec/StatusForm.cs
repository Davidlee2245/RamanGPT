using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MetroFramework;
using MetroFramework.Controls;

namespace RAON_Spec
{
	// Token: 0x02000015 RID: 21
	public partial class StatusForm : Form
	{
		// Token: 0x06000465 RID: 1125 RVA: 0x00086C17 File Offset: 0x00084E17
		public StatusForm(string strStatus)
		{
			this.InitializeComponent();
			base.Activate();
			this.lb_status.Text = strStatus;
			this.pspinner_progress.Spinning = true;
			this.lb_status.Select();
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00086C50 File Offset: 0x00084E50
		public void SetStatus(string strStatus)
		{
			base.Invoke(new Action(delegate()
			{
				this.lb_status.Text = strStatus;
			}));
		}
	}
}

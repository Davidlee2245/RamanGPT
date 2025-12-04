using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using RAON_Spec.Properties;

namespace RAON_Spec
{
	// Token: 0x0200000B RID: 11
	public partial class LoadingForm : Form
	{
		// Token: 0x0600026E RID: 622 RVA: 0x0001560D File Offset: 0x0001380D
		public LoadingForm()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0001561B File Offset: 0x0001381B
		public void SetStatus(string strMsg, int iValue, int iMax)
		{
			this.UpdateStatus(strMsg, iValue, iMax);
			Constants.Delay(200);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00015634 File Offset: 0x00013834
		private void UpdateStatus(string strMsg, int iValue, int iMax)
		{
			if (this.lb_status.InvokeRequired)
			{
				LoadingForm.delUpdateStatus del = new LoadingForm.delUpdateStatus(this.UpdateStatus);
				this.lb_status.Invoke(del, new object[]
				{
					strMsg,
					iValue,
					iMax
				});
			}
			else
			{
				this.lb_status.Text = strMsg;
			}
			if (this.pbar_progress.InvokeRequired)
			{
				LoadingForm.delUpdateStatus del2 = new LoadingForm.delUpdateStatus(this.UpdateStatus);
				this.pbar_progress.Invoke(del2, new object[]
				{
					strMsg,
					iValue,
					iMax
				});
				return;
			}
			this.pbar_progress.Maximum = iMax;
			this.pbar_progress.Value = iValue;
		}

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x060005D3 RID: 1491
		private delegate void delUpdateStatus(string strMsg, int iValue, int iMax);
	}
}

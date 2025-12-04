namespace RAON_Spec
{
	// Token: 0x02000015 RID: 21
	public partial class StatusForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x00086C84 File Offset: 0x00084E84
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00086CA4 File Offset: 0x00084EA4
		private void InitializeComponent()
		{
			this.pn_background = new global::System.Windows.Forms.Panel();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.lb_status = new global::System.Windows.Forms.Label();
			this.pspinner_progress = new global::MetroFramework.Controls.MetroProgressSpinner();
			this.pn_background.SuspendLayout();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.pn_background.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.pn_background.Controls.Add(this.panel2);
			this.pn_background.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pn_background.Location = new global::System.Drawing.Point(3, 3);
			this.pn_background.Name = "pn_background";
			this.pn_background.Padding = new global::System.Windows.Forms.Padding(10, 24, 10, 24);
			this.pn_background.Size = new global::System.Drawing.Size(294, 74);
			this.pn_background.TabIndex = 263;
			this.panel2.Controls.Add(this.lb_status);
			this.panel2.Controls.Add(this.pspinner_progress);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(10, 24);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(274, 26);
			this.panel2.TabIndex = 261;
			this.lb_status.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lb_status.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.lb_status.Location = new global::System.Drawing.Point(0, 0);
			this.lb_status.Name = "lb_status";
			this.lb_status.Size = new global::System.Drawing.Size(249, 26);
			this.lb_status.TabIndex = 260;
			this.lb_status.Text = "label1";
			this.lb_status.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.pspinner_progress.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.pspinner_progress.Location = new global::System.Drawing.Point(249, 0);
			this.pspinner_progress.Maximum = 100;
			this.pspinner_progress.Name = "pspinner_progress";
			this.pspinner_progress.Size = new global::System.Drawing.Size(25, 26);
			this.pspinner_progress.Spinning = false;
			this.pspinner_progress.TabIndex = 259;
			this.pspinner_progress.Theme = global::MetroFramework.MetroThemeStyle.Dark;
			this.pspinner_progress.UseSelectable = true;
			this.pspinner_progress.Value = 100;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 17f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.Teal;
			base.ClientSize = new global::System.Drawing.Size(300, 80);
			base.Controls.Add(this.pn_background);
			this.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			this.ForeColor = global::System.Drawing.Color.White;
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "StatusForm";
			base.Padding = new global::System.Windows.Forms.Padding(3);
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "StatusForm";
			this.pn_background.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040005C2 RID: 1474
		private global::System.ComponentModel.IContainer components;

		// Token: 0x040005C3 RID: 1475
		private global::System.Windows.Forms.Panel pn_background;

		// Token: 0x040005C4 RID: 1476
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040005C5 RID: 1477
		private global::System.Windows.Forms.Label lb_status;

		// Token: 0x040005C6 RID: 1478
		private global::MetroFramework.Controls.MetroProgressSpinner pspinner_progress;
	}
}

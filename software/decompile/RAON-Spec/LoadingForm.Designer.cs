namespace RAON_Spec
{
	// Token: 0x0200000B RID: 11
	public partial class LoadingForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000271 RID: 625 RVA: 0x000156EE File Offset: 0x000138EE
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00015710 File Offset: 0x00013910
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::RAON_Spec.LoadingForm));
			this.pbar_progress = new global::System.Windows.Forms.ProgressBar();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.lb_status = new global::System.Windows.Forms.Label();
			this.pictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			this.pbar_progress.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.pbar_progress.Location = new global::System.Drawing.Point(0, 346);
			this.pbar_progress.Name = "pbar_progress";
			this.pbar_progress.Size = new global::System.Drawing.Size(640, 5);
			this.pbar_progress.Style = global::System.Windows.Forms.ProgressBarStyle.Continuous;
			this.pbar_progress.TabIndex = 2;
			this.panel1.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.panel1.Controls.Add(this.lb_status);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 311);
			this.panel1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(640, 35);
			this.panel1.TabIndex = 5;
			this.lb_status.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			this.lb_status.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lb_status.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 129);
			this.lb_status.ForeColor = global::System.Drawing.Color.White;
			this.lb_status.Location = new global::System.Drawing.Point(0, 0);
			this.lb_status.Name = "lb_status";
			this.lb_status.Size = new global::System.Drawing.Size(640, 35);
			this.lb_status.TabIndex = 0;
			this.lb_status.Text = "Now Initializing...";
			this.lb_status.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.pictureBox1.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.pictureBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pictureBox1.Image = global::RAON_Spec.Properties.Resources.Raonspec_splashscreen_new_2;
			this.pictureBox1.Location = new global::System.Drawing.Point(0, 0);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new global::System.Drawing.Size(640, 311);
			this.pictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 6;
			this.pictureBox1.TabStop = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(7f, 17f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.FromArgb(17, 17, 17);
			base.ClientSize = new global::System.Drawing.Size(640, 351);
			base.Controls.Add(this.pictureBox1);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.pbar_progress);
			this.Font = new global::System.Drawing.Font("맑은 고딕", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 129);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "LoadingForm";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "RAON-Spec";
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0400023E RID: 574
		private global::System.ComponentModel.IContainer components;

		// Token: 0x0400023F RID: 575
		private global::System.Windows.Forms.ProgressBar pbar_progress;

		// Token: 0x04000240 RID: 576
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000241 RID: 577
		private global::System.Windows.Forms.Label lb_status;

		// Token: 0x04000242 RID: 578
		private global::System.Windows.Forms.PictureBox pictureBox1;
	}
}

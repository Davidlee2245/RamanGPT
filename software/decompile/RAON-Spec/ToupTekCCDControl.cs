using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using MetroFramework;
using MetroFramework.Controls;

namespace RAON_Spec
{
	// Token: 0x02000017 RID: 23
	public class ToupTekCCDControl : UserControl
	{
		// Token: 0x0600046F RID: 1135 RVA: 0x0008ABE5 File Offset: 0x00088DE5
		public ToupTekCCDControl(MainForm mainForm, SysParam sysParam)
		{
			this.InitializeComponent();
			this.m_mainForm = mainForm;
			this.m_sysParam = sysParam;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0008AC04 File Offset: 0x00088E04
		public bool InitDevice()
		{
			string strErrorMsg;
			if (this.m_mainForm._toupCam != null && !this.m_mainForm._toupCam.Handle.IsClosed)
			{
				strErrorMsg = "Already Connected";
				this.m_mainForm.UpdateLog(strErrorMsg);
				this.m_mainForm._toupCam = null;
				return false;
			}
			Toupcam.DeviceV2[] arr = Toupcam.EnumV2();
			if (arr.Length == 0)
			{
				strErrorMsg = "Error trying to initialize camera resources. No cameras found on USB 3.0 bus.";
				this.m_mainForm.UpdateLog(strErrorMsg);
				return false;
			}
			this.m_mainForm._toupCam = Toupcam.Open(arr[0].id);
			if (this.m_mainForm._toupCam == null)
			{
				strErrorMsg = "Open Fail";
				this.m_mainForm.UpdateLog(strErrorMsg);
				return false;
			}
			this.m_mainForm._toupCam.put_eSize((uint)this.m_sysParam.m_toupTek.m_imgControl._size);
			if (this.m_mainForm._toupCam.get_Size(out this.m_sysParam.m_toupTek.m_imgControl._maxWidth, out this.m_sysParam.m_toupTek.m_imgControl._maxHeight))
			{
				this.m_mainForm._toupCam.put_Speed((ushort)this.m_sysParam.m_toupTek.m_imgControl._speed);
				this._ev = new ToupTekCCDControl.DelegateEvent(this.DelegateOnEvent);
				this.m_mainForm._bmp = new Bitmap(this.m_sysParam.m_toupTek.m_imgControl._maxWidth, this.m_sysParam.m_toupTek.m_imgControl._maxHeight, PixelFormat.Format24bppRgb);
			}
			strErrorMsg = "Image CCD initialized.";
			this.m_mainForm.UpdateLog(strErrorMsg);
			return true;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0008ADA0 File Offset: 0x00088FA0
		public void SetParameter()
		{
			if (this.m_mainForm._toupCam == null)
			{
				return;
			}
			this.PutExposureTime(this.m_sysParam.m_toupTek.m_imgControl._exposureTime);
			this.PutTempTint(this.m_sysParam.m_toupTek.m_imgControl._temp, this.m_sysParam.m_toupTek.m_imgControl._tint);
			this.PutGamma(this.m_sysParam.m_toupTek.m_imgControl._gamma);
			this.PutContrast(this.m_sysParam.m_toupTek.m_imgControl._contrast);
			this.PutBrightness(this.m_sysParam.m_toupTek.m_imgControl._bright);
			this.PutMirror(this.m_sysParam.m_toupTek.m_imgControl._horzMirror);
			this.PutFlip(this.m_sysParam.m_toupTek.m_imgControl._vertFlip);
			this.numUpDown_cameraExposureTime.ValueChanged -= this.numUpDown_cameraExposureTime_ValueChanged;
			this.numUpDown_cameraExposureTime.Value = this.m_sysParam.m_toupTek.m_imgControl._exposureTime;
			this.numUpDown_cameraExposureTime.ValueChanged += this.numUpDown_cameraExposureTime_ValueChanged;
			this.numUpDown_cameraStartX.Minimum = 0m;
			this.numUpDown_cameraStartX.Maximum = this.m_sysParam.m_toupTek.m_imgControl._maxWidth - this.m_sysParam.m_toupTek.m_imgControl._width;
			this.numUpDown_cameraStartY.Minimum = 0m;
			this.numUpDown_cameraStartY.Maximum = this.m_sysParam.m_toupTek.m_imgControl._maxHeight - this.m_sysParam.m_toupTek.m_imgControl._height;
			this.numUpDown_cameraStartX.ValueChanged -= this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged -= this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraStartX.Value = this.m_sysParam.m_toupTek.m_imgControl._xStart;
			this.numUpDown_cameraStartY.Value = this.m_sysParam.m_toupTek.m_imgControl._yStart;
			this.numUpDown_cameraStartX.ValueChanged += this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged += this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraGamma.ValueChanged -= this.numUpDown_cameraGamma_ValueChanged;
			this.numUpDown_cameraContrast.ValueChanged -= this.numUpDown_cameraContrast_ValueChanged;
			this.numUpDown_cameraBrightness.ValueChanged -= this.numUpDown_cameraBrightness_ValueChanged;
			this.numUpDown_cameraGamma.Value = this.m_sysParam.m_toupTek.m_imgControl._gamma;
			this.numUpDown_cameraContrast.Value = this.m_sysParam.m_toupTek.m_imgControl._contrast;
			this.numUpDown_cameraBrightness.Value = this.m_sysParam.m_toupTek.m_imgControl._bright;
			this.numUpDown_cameraGamma.ValueChanged += this.numUpDown_cameraGamma_ValueChanged;
			this.numUpDown_cameraContrast.ValueChanged += this.numUpDown_cameraContrast_ValueChanged;
			this.numUpDown_cameraBrightness.ValueChanged += this.numUpDown_cameraBrightness_ValueChanged;
			this.numericUpDownTemp.ValueChanged -= this.numericUpDownTemp_ValueChanged;
			this.numericUpDownTemp.Value = this.m_sysParam.m_toupTek.m_imgControl._temp;
			this.numericUpDownTemp.ValueChanged += this.numericUpDownTemp_ValueChanged;
			this.numericUpDownTint.ValueChanged -= this.numericUpDownTint_ValueChanged;
			this.numericUpDownTint.Value = this.m_sysParam.m_toupTek.m_imgControl._tint;
			this.numericUpDownTint.ValueChanged += this.numericUpDownTint_ValueChanged;
			this.ckb_cameraFlip.CheckedChanged -= this.ckb_cameraFlip_CheckedChanged;
			this.ckb_cameraFlip.Checked = this.m_sysParam.m_toupTek.m_imgControl._vertFlip;
			this.ckb_cameraFlip.CheckedChanged += this.ckb_cameraFlip_CheckedChanged;
			this.ckb_cameraMirror.CheckedChanged -= this.ckb_cameraMirror_CheckedChanged;
			this.ckb_cameraMirror.Checked = this.m_sysParam.m_toupTek.m_imgControl._horzMirror;
			this.ckb_cameraMirror.CheckedChanged += this.ckb_cameraMirror_CheckedChanged;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0008B258 File Offset: 0x00089458
		public void StartFrameGrab()
		{
			if (this.m_mainForm._toupCam.StartPullModeWithCallback(new Toupcam.DelegateEventCallback(this.DelegateOnEventCallback)))
			{
				this.m_mainForm._toupCam.put_AutoExpoEnable(false);
				return;
			}
			if (this.m_mainForm._toupCam != null)
			{
				this.m_mainForm._toupCam.Close();
			}
			if (this.InitDevice())
			{
				if (this.m_mainForm._toupCam != null && !this.m_mainForm._toupCam.StartPullModeWithCallback(new Toupcam.DelegateEventCallback(this.DelegateOnEventCallback)))
				{
					MessageBox.Show("failed to start device");
				}
				this.SetParameter();
				this.m_mainForm._toupCam.put_AutoExpoEnable(false);
				return;
			}
			MessageBox.Show("failed to start device");
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0008B318 File Offset: 0x00089518
		public void StopFrameGrab()
		{
			if (this.m_mainForm._toupCam == null)
			{
				return;
			}
			this.m_mainForm._toupCam.Pause(true);
			Constants.Delay(100);
			this.m_mainForm._toupCam.Stop();
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0008B354 File Offset: 0x00089554
		public void SetStartPosition(int Xstart, int Ystart)
		{
			this.m_sysParam.m_toupTek.m_imgControl._xStart = Xstart;
			this.m_sysParam.m_toupTek.m_imgControl._yStart = Ystart;
			this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartX = Xstart;
			this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartY = Ystart;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0008B3BC File Offset: 0x000895BC
		public void SetLensInfo(SysParam.Lens.LensInfo lensInfo)
		{
			this.m_sysParam.m_lens.m_selectedLensInfo = lensInfo;
			this.SetStartPosition(this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartX, this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartY);
			this.numUpDown_cameraStartX.ValueChanged -= this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged -= this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraStartX.Value = this.m_sysParam.m_toupTek.m_imgControl._xStart;
			this.numUpDown_cameraStartY.Value = this.m_sysParam.m_toupTek.m_imgControl._yStart;
			this.numUpDown_cameraStartX.ValueChanged += this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged += this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraStartX_ValueChanged(this, null);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0008B4B8 File Offset: 0x000896B8
		public void CameraDispose()
		{
			if (this.m_mainForm._toupCam != null)
			{
				this.m_mainForm._toupCam.Dispose();
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0008B4D7 File Offset: 0x000896D7
		private void DelegateOnEventCallback(Toupcam.eEVENT ev)
		{
			this._ev(new Toupcam.eEVENT[]
			{
				ev
			});
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0008B4F0 File Offset: 0x000896F0
		private void DelegateOnEvent(Toupcam.eEVENT[] ev)
		{
			Toupcam.eEVENT eEVENT = ev[0];
			switch (eEVENT)
			{
			case Toupcam.eEVENT.EVENT_EXPOSURE:
				this.OnEventExposure();
				return;
			case Toupcam.eEVENT.EVENT_TEMPTINT:
				this.OnEventTempTint();
				break;
			case Toupcam.eEVENT.EVENT_CHROME:
				break;
			case Toupcam.eEVENT.EVENT_IMAGE:
				this.m_mainForm.OnEventImage();
				return;
			case Toupcam.eEVENT.EVENT_STILLIMAGE:
				this.OnEventStillImage();
				return;
			default:
				if (eEVENT == Toupcam.eEVENT.EVENT_ERROR)
				{
					this.OnEventError();
					return;
				}
				if (eEVENT != Toupcam.eEVENT.EVENT_DISCONNECTED)
				{
					return;
				}
				this.OnEventDisconnected();
				return;
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00008A84 File Offset: 0x00006C84
		private void OnEventStillImage()
		{
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0008B55C File Offset: 0x0008975C
		private void OnEventExposure()
		{
			if (this.m_mainForm._toupCam != null)
			{
				uint nTime = 0U;
				if (this.m_mainForm._toupCam.get_ExpoTime(out nTime) && !base.IsHandleCreated)
				{
					base.CreateControl();
				}
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0008B59A File Offset: 0x0008979A
		private void OnEventError()
		{
			if (this.m_mainForm._toupCam != null)
			{
				this.m_mainForm._toupCam.Close();
				this.m_mainForm._toupCam = null;
			}
			MessageBox.Show("Error");
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0008B5D0 File Offset: 0x000897D0
		private void OnEventDisconnected()
		{
			if (this.m_mainForm._toupCam != null)
			{
				this.m_mainForm._toupCam.Close();
				this.m_mainForm._toupCam = null;
			}
			MessageBox.Show("The camera is disconnected, maybe has been pulled out.");
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0008B608 File Offset: 0x00089808
		public void OnEventTempTint()
		{
			if (this.m_mainForm._toupCam != null)
			{
				int nTemp = 0;
				int nTint = 0;
				if (this.m_mainForm._toupCam.get_TempTint(out nTemp, out nTint))
				{
					this.numericUpDownTemp.Value = nTemp;
					this.numericUpDownTint.Value = nTint;
				}
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0008B660 File Offset: 0x00089860
		public void OnEventImageColor()
		{
			if (this.m_mainForm._toupCam != null)
			{
				int nBrightness = 0;
				int nContrast = 0;
				int nGamma = 0;
				if (this.m_mainForm._toupCam.get_Brightness(out nBrightness))
				{
					this.numUpDown_cameraBrightness.Value = nBrightness;
				}
				if (this.m_mainForm._toupCam.get_Contrast(out nContrast))
				{
					this.numUpDown_cameraContrast.Value = nContrast;
				}
				if (this.m_mainForm._toupCam.get_Gamma(out nGamma))
				{
					this.numUpDown_cameraGamma.Value = nGamma;
				}
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0008B6EF File Offset: 0x000898EF
		private void PutExposureTime(int millisecond)
		{
			this.m_sysParam.m_toupTek.m_imgControl._exposureTime = millisecond;
			this.m_mainForm._toupCam.put_ExpoTime((uint)(millisecond * 1000));
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0008B71F File Offset: 0x0008991F
		private void PutMirror(bool mirror)
		{
			this.m_mainForm._toupCam.put_HFlip(mirror);
			this.m_sysParam.m_toupTek.m_imgControl._horzMirror = mirror;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0008B749 File Offset: 0x00089949
		private void PutFlip(bool flip)
		{
			this.m_mainForm._toupCam.put_VFlip(flip);
			this.m_sysParam.m_toupTek.m_imgControl._vertFlip = flip;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0008B774 File Offset: 0x00089974
		private void PutTempTint(int temp, int tint)
		{
			this.m_mainForm._toupCam.put_TempTint(temp, tint);
			this.m_sysParam.m_toupTek.m_imgControl._temp = temp;
			this.m_sysParam.m_toupTek.m_imgControl._tint = tint;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0008B7C0 File Offset: 0x000899C0
		private void PutGamma(int gamma)
		{
			this.m_mainForm._toupCam.put_Gamma(gamma);
			this.m_sysParam.m_toupTek.m_imgControl._gamma = gamma;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0008B7EA File Offset: 0x000899EA
		private void PutContrast(int contrast)
		{
			this.m_mainForm._toupCam.put_Contrast(contrast);
			this.m_sysParam.m_toupTek.m_imgControl._contrast = contrast;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0008B814 File Offset: 0x00089A14
		private void PutBrightness(int brightness)
		{
			this.m_mainForm._toupCam.put_Brightness(brightness);
			this.m_sysParam.m_toupTek.m_imgControl._bright = brightness;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0008B83E File Offset: 0x00089A3E
		private void numUpDown_cameraExposureTime_ValueChanged(object sender, EventArgs e)
		{
			this.PutExposureTime((int)this.numUpDown_cameraExposureTime.Value);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0008B856 File Offset: 0x00089A56
		private void ckb_cameraFlip_CheckedChanged(object sender, EventArgs e)
		{
			this.PutFlip(this.ckb_cameraFlip.Checked);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0008B869 File Offset: 0x00089A69
		private void ckb_cameraMirror_CheckedChanged(object sender, EventArgs e)
		{
			this.PutMirror(this.ckb_cameraMirror.Checked);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0008B87C File Offset: 0x00089A7C
		private void numUpDown_cameraStartX_ValueChanged(object sender, EventArgs e)
		{
			this.numUpDown_cameraStartX.ValueChanged -= this.numUpDown_cameraStartX_ValueChanged;
			int iStartX = Convert.ToInt32(this.numUpDown_cameraStartX.Value);
			int iStartY = Convert.ToInt32(this.numUpDown_cameraStartY.Value);
			this.SetStartPosition(iStartX, iStartY);
			this.numUpDown_cameraStartX.ValueChanged += this.numUpDown_cameraStartX_ValueChanged;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0008B8E4 File Offset: 0x00089AE4
		private void numUpDown_cameraStartY_ValueChanged(object sender, EventArgs e)
		{
			this.numUpDown_cameraStartY.ValueChanged -= this.numUpDown_cameraStartY_ValueChanged;
			int iStartX = Convert.ToInt32(this.numUpDown_cameraStartX.Value);
			int iStartY = Convert.ToInt32(this.numUpDown_cameraStartY.Value);
			this.SetStartPosition(iStartX, iStartY);
			this.numUpDown_cameraStartY.ValueChanged += this.numUpDown_cameraStartY_ValueChanged;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0008B94C File Offset: 0x00089B4C
		private void numericUpDownTemp_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownTemp.ValueChanged -= this.numericUpDownTemp_ValueChanged;
			this.PutTempTint((int)this.numericUpDownTemp.Value, (int)this.numericUpDownTint.Value);
			this.numericUpDownTemp.ValueChanged += this.numericUpDownTemp_ValueChanged;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0008B9B0 File Offset: 0x00089BB0
		private void numericUpDownTint_ValueChanged(object sender, EventArgs e)
		{
			this.numericUpDownTint.ValueChanged -= this.numericUpDownTint_ValueChanged;
			this.PutTempTint((int)this.numericUpDownTemp.Value, (int)this.numericUpDownTint.Value);
			this.numericUpDownTint.ValueChanged += this.numericUpDownTint_ValueChanged;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0008BA14 File Offset: 0x00089C14
		private void numUpDown_cameraGamma_ValueChanged(object sender, EventArgs e)
		{
			this.numUpDown_cameraGamma.ValueChanged -= this.numUpDown_cameraGamma_ValueChanged;
			this.PutGamma((int)this.numUpDown_cameraGamma.Value);
			this.numUpDown_cameraGamma.ValueChanged += this.numUpDown_cameraGamma_ValueChanged;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0008BA68 File Offset: 0x00089C68
		private void numUpDown_cameraContrast_ValueChanged(object sender, EventArgs e)
		{
			this.numUpDown_cameraContrast.ValueChanged -= this.numUpDown_cameraContrast_ValueChanged;
			this.PutContrast((int)this.numUpDown_cameraContrast.Value);
			this.numUpDown_cameraContrast.ValueChanged += this.numUpDown_cameraContrast_ValueChanged;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0008BABC File Offset: 0x00089CBC
		private void numUpDown_cameraBrightness_ValueChanged(object sender, EventArgs e)
		{
			this.numUpDown_cameraBrightness.ValueChanged -= this.numUpDown_cameraBrightness_ValueChanged;
			this.PutBrightness((int)this.numUpDown_cameraBrightness.Value);
			this.numUpDown_cameraBrightness.ValueChanged += this.numUpDown_cameraBrightness_ValueChanged;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0008BB10 File Offset: 0x00089D10
		private void btn_WhiteBalance_Click(object sender, EventArgs e)
		{
			this.btn_WhiteBalance.Click -= this.btn_WhiteBalance_Click;
			if (this.m_mainForm._toupCam != null)
			{
				this.m_mainForm._toupCam.AwbOnce();
			}
			this.btn_WhiteBalance.Click += this.btn_WhiteBalance_Click;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0008BB69 File Offset: 0x00089D69
		private void tile_imageCcdParamSave_Click(object sender, EventArgs e)
		{
			this.m_sysParam.SaveParam();
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0008BB78 File Offset: 0x00089D78
		private void tile_imageCcdParamDefault_Click(object sender, EventArgs e)
		{
			this.ckb_cameraFlip.Checked = false;
			Constants.Delay(100);
			this.ckb_cameraMirror.Checked = false;
			Constants.Delay(100);
			this.numericUpDownTemp.Value = 6503m;
			Constants.Delay(100);
			this.numericUpDownTint.Value = 1000m;
			Constants.Delay(100);
			this.numUpDown_cameraBrightness.Value = 0m;
			Constants.Delay(100);
			this.numUpDown_cameraGamma.Value = 100m;
			Constants.Delay(100);
			this.numUpDown_cameraContrast.Value = 0m;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0008BC29 File Offset: 0x00089E29
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0008BC48 File Offset: 0x00089E48
		private void InitializeComponent()
		{
			this.panel78 = new Panel();
			this.panel79 = new Panel();
			this.panel80 = new Panel();
			this.panel81 = new Panel();
			this.panel53 = new Panel();
			this.btn_WhiteBalance = new Button();
			this.label2 = new Label();
			this.numericUpDownTint = new NumericUpDown();
			this.label1 = new Label();
			this.numericUpDownTemp = new NumericUpDown();
			this.label72 = new Label();
			this.label71 = new Label();
			this.panel54 = new Panel();
			this.panel55 = new Panel();
			this.label70 = new Label();
			this.numUpDown_cameraGamma = new NumericUpDown();
			this.numUpDown_cameraContrast = new NumericUpDown();
			this.numUpDown_cameraBrightness = new NumericUpDown();
			this.label22 = new Label();
			this.panel52 = new Panel();
			this.panel50 = new Panel();
			this.panel51 = new Panel();
			this.panel49 = new Panel();
			this.panel46 = new Panel();
			this.numUpDown_cameraStartX = new NumericUpDown();
			this.panel47 = new Panel();
			this.panel48 = new Panel();
			this.label41 = new Label();
			this.label40 = new Label();
			this.label20 = new Label();
			this.numUpDown_cameraStartY = new NumericUpDown();
			this.panel45 = new Panel();
			this.panel43 = new Panel();
			this.panel44 = new Panel();
			this.panel42 = new Panel();
			this.panel39 = new Panel();
			this.ckb_cameraMirror = new MetroCheckBox();
			this.panel40 = new Panel();
			this.panel41 = new Panel();
			this.ckb_cameraFlip = new MetroCheckBox();
			this.label19 = new Label();
			this.numUpDown_cameraExposureTime = new NumericUpDown();
			this.label39 = new Label();
			this.panel38 = new Panel();
			this.panel36 = new Panel();
			this.panel37 = new Panel();
			this.panel35 = new Panel();
			this.panel34 = new Panel();
			this.tile_imageCcdParamDefault = new MetroTile();
			this.tile_imageCcdParamSave = new MetroTile();
			this.panel79.SuspendLayout();
			this.panel53.SuspendLayout();
			((ISupportInitialize)this.numericUpDownTint).BeginInit();
			((ISupportInitialize)this.numericUpDownTemp).BeginInit();
			this.panel54.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraGamma).BeginInit();
			((ISupportInitialize)this.numUpDown_cameraContrast).BeginInit();
			((ISupportInitialize)this.numUpDown_cameraBrightness).BeginInit();
			this.panel50.SuspendLayout();
			this.panel46.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraStartX).BeginInit();
			this.panel47.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraStartY).BeginInit();
			this.panel43.SuspendLayout();
			this.panel39.SuspendLayout();
			this.panel40.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraExposureTime).BeginInit();
			this.panel36.SuspendLayout();
			this.panel34.SuspendLayout();
			base.SuspendLayout();
			this.panel78.BackColor = Color.Transparent;
			this.panel78.Dock = DockStyle.Left;
			this.panel78.Location = new Point(917, 0);
			this.panel78.Margin = new Padding(3, 4, 3, 4);
			this.panel78.Name = "panel78";
			this.panel78.Padding = new Padding(0, 7, 0, 7);
			this.panel78.Size = new Size(10, 142);
			this.panel78.TabIndex = 70;
			this.panel79.BackColor = Color.Transparent;
			this.panel79.Controls.Add(this.panel80);
			this.panel79.Dock = DockStyle.Left;
			this.panel79.Location = new Point(916, 0);
			this.panel79.Margin = new Padding(3, 4, 3, 4);
			this.panel79.Name = "panel79";
			this.panel79.Padding = new Padding(0, 7, 0, 7);
			this.panel79.Size = new Size(1, 142);
			this.panel79.TabIndex = 69;
			this.panel80.BackColor = Color.DimGray;
			this.panel80.Dock = DockStyle.Fill;
			this.panel80.Location = new Point(0, 7);
			this.panel80.Margin = new Padding(3, 4, 3, 4);
			this.panel80.Name = "panel80";
			this.panel80.Padding = new Padding(0, 7, 0, 7);
			this.panel80.Size = new Size(1, 128);
			this.panel80.TabIndex = 3;
			this.panel81.BackColor = Color.Transparent;
			this.panel81.Dock = DockStyle.Left;
			this.panel81.Location = new Point(906, 0);
			this.panel81.Margin = new Padding(3, 4, 3, 4);
			this.panel81.Name = "panel81";
			this.panel81.Padding = new Padding(0, 7, 0, 7);
			this.panel81.Size = new Size(10, 142);
			this.panel81.TabIndex = 68;
			this.panel53.BackColor = Color.Transparent;
			this.panel53.Controls.Add(this.btn_WhiteBalance);
			this.panel53.Controls.Add(this.label2);
			this.panel53.Controls.Add(this.numericUpDownTint);
			this.panel53.Controls.Add(this.label1);
			this.panel53.Controls.Add(this.numericUpDownTemp);
			this.panel53.Controls.Add(this.label72);
			this.panel53.Controls.Add(this.label71);
			this.panel53.Controls.Add(this.panel54);
			this.panel53.Controls.Add(this.label70);
			this.panel53.Controls.Add(this.numUpDown_cameraGamma);
			this.panel53.Controls.Add(this.numUpDown_cameraContrast);
			this.panel53.Controls.Add(this.numUpDown_cameraBrightness);
			this.panel53.Controls.Add(this.label22);
			this.panel53.Dock = DockStyle.Left;
			this.panel53.Location = new Point(513, 0);
			this.panel53.Margin = new Padding(3, 4, 3, 4);
			this.panel53.Name = "panel53";
			this.panel53.Padding = new Padding(0, 7, 0, 7);
			this.panel53.Size = new Size(393, 142);
			this.panel53.TabIndex = 59;
			this.btn_WhiteBalance.BackColor = Color.Transparent;
			this.btn_WhiteBalance.FlatAppearance.BorderColor = Color.DimGray;
			this.btn_WhiteBalance.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 40);
			this.btn_WhiteBalance.FlatStyle = FlatStyle.Flat;
			this.btn_WhiteBalance.ForeColor = SystemColors.Control;
			this.btn_WhiteBalance.Location = new Point(12, 79);
			this.btn_WhiteBalance.Margin = new Padding(3, 4, 3, 4);
			this.btn_WhiteBalance.Name = "btn_WhiteBalance";
			this.btn_WhiteBalance.Size = new Size(110, 37);
			this.btn_WhiteBalance.TabIndex = 74;
			this.btn_WhiteBalance.Text = "White Balance";
			this.btn_WhiteBalance.UseVisualStyleBackColor = false;
			this.btn_WhiteBalance.Click += this.btn_WhiteBalance_Click;
			this.label2.AutoSize = true;
			this.label2.BackColor = Color.Transparent;
			this.label2.ForeColor = Color.White;
			this.label2.Location = new Point(141, 46);
			this.label2.Name = "label2";
			this.label2.Size = new Size(30, 17);
			this.label2.TabIndex = 47;
			this.label2.Text = "Tint";
			this.numericUpDownTint.BackColor = Color.FromArgb(17, 17, 17);
			this.numericUpDownTint.ForeColor = Color.White;
			this.numericUpDownTint.Location = new Point(177, 40);
			this.numericUpDownTint.Margin = new Padding(3, 6, 3, 6);
			NumericUpDown numericUpDown = this.numericUpDownTint;
			int[] array = new int[4];
			array[0] = 2500;
			numericUpDown.Maximum = new decimal(array);
			NumericUpDown numericUpDown2 = this.numericUpDownTint;
			int[] array2 = new int[4];
			array2[0] = 200;
			numericUpDown2.Minimum = new decimal(array2);
			this.numericUpDownTint.Name = "numericUpDownTint";
			this.numericUpDownTint.Size = new Size(73, 25);
			this.numericUpDownTint.TabIndex = 46;
			NumericUpDown numericUpDown3 = this.numericUpDownTint;
			int[] array3 = new int[4];
			array3[0] = 200;
			numericUpDown3.Value = new decimal(array3);
			this.numericUpDownTint.ValueChanged += this.numericUpDownTint_ValueChanged;
			this.label1.AutoSize = true;
			this.label1.BackColor = Color.Transparent;
			this.label1.ForeColor = Color.White;
			this.label1.Location = new Point(9, 46);
			this.label1.Name = "label1";
			this.label1.Size = new Size(41, 17);
			this.label1.TabIndex = 45;
			this.label1.Text = "Temp";
			this.numericUpDownTemp.BackColor = Color.FromArgb(17, 17, 17);
			this.numericUpDownTemp.ForeColor = Color.White;
			this.numericUpDownTemp.Location = new Point(56, 40);
			this.numericUpDownTemp.Margin = new Padding(3, 6, 3, 6);
			NumericUpDown numericUpDown4 = this.numericUpDownTemp;
			int[] array4 = new int[4];
			array4[0] = 15000;
			numericUpDown4.Maximum = new decimal(array4);
			NumericUpDown numericUpDown5 = this.numericUpDownTemp;
			int[] array5 = new int[4];
			array5[0] = 2000;
			numericUpDown5.Minimum = new decimal(array5);
			this.numericUpDownTemp.Name = "numericUpDownTemp";
			this.numericUpDownTemp.Size = new Size(79, 25);
			this.numericUpDownTemp.TabIndex = 44;
			NumericUpDown numericUpDown6 = this.numericUpDownTemp;
			int[] array6 = new int[4];
			array6[0] = 2000;
			numericUpDown6.Value = new decimal(array6);
			this.numericUpDownTemp.ValueChanged += this.numericUpDownTemp_ValueChanged;
			this.label72.AutoSize = true;
			this.label72.BackColor = Color.Transparent;
			this.label72.ForeColor = Color.White;
			this.label72.Location = new Point(256, 112);
			this.label72.Name = "label72";
			this.label72.Size = new Size(71, 17);
			this.label72.TabIndex = 31;
			this.label72.Text = "Brightness";
			this.label71.AutoSize = true;
			this.label71.BackColor = Color.Transparent;
			this.label71.ForeColor = Color.White;
			this.label71.Location = new Point(256, 77);
			this.label71.Name = "label71";
			this.label71.Size = new Size(58, 17);
			this.label71.TabIndex = 30;
			this.label71.Text = "Contrast";
			this.panel54.BackColor = Color.Transparent;
			this.panel54.Controls.Add(this.panel55);
			this.panel54.Dock = DockStyle.Top;
			this.panel54.Location = new Point(0, 32);
			this.panel54.Margin = new Padding(3, 4, 3, 4);
			this.panel54.Name = "panel54";
			this.panel54.Padding = new Padding(5, 0, 5, 0);
			this.panel54.Size = new Size(393, 1);
			this.panel54.TabIndex = 31;
			this.panel55.BackColor = Color.DimGray;
			this.panel55.Dock = DockStyle.Fill;
			this.panel55.Location = new Point(5, 0);
			this.panel55.Margin = new Padding(3, 4, 3, 4);
			this.panel55.Name = "panel55";
			this.panel55.Size = new Size(383, 1);
			this.panel55.TabIndex = 3;
			this.label70.AutoSize = true;
			this.label70.BackColor = Color.Transparent;
			this.label70.ForeColor = Color.White;
			this.label70.Location = new Point(256, 43);
			this.label70.Name = "label70";
			this.label70.Size = new Size(53, 17);
			this.label70.TabIndex = 29;
			this.label70.Text = "Gamma";
			this.numUpDown_cameraGamma.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraGamma.ForeColor = Color.White;
			this.numUpDown_cameraGamma.Location = new Point(333, 37);
			this.numUpDown_cameraGamma.Margin = new Padding(3, 6, 3, 6);
			NumericUpDown numericUpDown7 = this.numUpDown_cameraGamma;
			int[] array7 = new int[4];
			array7[0] = 180;
			numericUpDown7.Maximum = new decimal(array7);
			NumericUpDown numericUpDown8 = this.numUpDown_cameraGamma;
			int[] array8 = new int[4];
			array8[0] = 20;
			numericUpDown8.Minimum = new decimal(array8);
			this.numUpDown_cameraGamma.Name = "numUpDown_cameraGamma";
			this.numUpDown_cameraGamma.Size = new Size(50, 25);
			this.numUpDown_cameraGamma.TabIndex = 26;
			NumericUpDown numericUpDown9 = this.numUpDown_cameraGamma;
			int[] array9 = new int[4];
			array9[0] = 20;
			numericUpDown9.Value = new decimal(array9);
			this.numUpDown_cameraGamma.ValueChanged += this.numUpDown_cameraGamma_ValueChanged;
			this.numUpDown_cameraContrast.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraContrast.ForeColor = Color.White;
			this.numUpDown_cameraContrast.Location = new Point(333, 72);
			this.numUpDown_cameraContrast.Margin = new Padding(3, 6, 3, 6);
			this.numUpDown_cameraContrast.Minimum = new decimal(new int[]
			{
				100,
				0,
				0,
				int.MinValue
			});
			this.numUpDown_cameraContrast.Name = "numUpDown_cameraContrast";
			this.numUpDown_cameraContrast.Size = new Size(50, 25);
			this.numUpDown_cameraContrast.TabIndex = 27;
			this.numUpDown_cameraContrast.ValueChanged += this.numUpDown_cameraContrast_ValueChanged;
			this.numUpDown_cameraBrightness.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraBrightness.ForeColor = Color.White;
			this.numUpDown_cameraBrightness.Location = new Point(333, 108);
			this.numUpDown_cameraBrightness.Margin = new Padding(3, 6, 3, 6);
			NumericUpDown numericUpDown10 = this.numUpDown_cameraBrightness;
			int[] array10 = new int[4];
			array10[0] = 64;
			numericUpDown10.Maximum = new decimal(array10);
			this.numUpDown_cameraBrightness.Minimum = new decimal(new int[]
			{
				64,
				0,
				0,
				int.MinValue
			});
			this.numUpDown_cameraBrightness.Name = "numUpDown_cameraBrightness";
			this.numUpDown_cameraBrightness.Size = new Size(50, 25);
			this.numUpDown_cameraBrightness.TabIndex = 28;
			this.numUpDown_cameraBrightness.ValueChanged += this.numUpDown_cameraBrightness_ValueChanged;
			this.label22.BackColor = Color.Transparent;
			this.label22.Dock = DockStyle.Top;
			this.label22.ForeColor = Color.White;
			this.label22.Location = new Point(0, 7);
			this.label22.Name = "label22";
			this.label22.Size = new Size(393, 25);
			this.label22.TabIndex = 30;
			this.label22.Text = " Image Setting";
			this.label22.TextAlign = ContentAlignment.MiddleLeft;
			this.panel52.BackColor = Color.Transparent;
			this.panel52.Dock = DockStyle.Left;
			this.panel52.Location = new Point(503, 0);
			this.panel52.Margin = new Padding(3, 4, 3, 4);
			this.panel52.Name = "panel52";
			this.panel52.Padding = new Padding(0, 7, 0, 7);
			this.panel52.Size = new Size(10, 142);
			this.panel52.TabIndex = 67;
			this.panel50.BackColor = Color.Transparent;
			this.panel50.Controls.Add(this.panel51);
			this.panel50.Dock = DockStyle.Left;
			this.panel50.Location = new Point(502, 0);
			this.panel50.Margin = new Padding(3, 4, 3, 4);
			this.panel50.Name = "panel50";
			this.panel50.Padding = new Padding(0, 7, 0, 7);
			this.panel50.Size = new Size(1, 142);
			this.panel50.TabIndex = 66;
			this.panel51.BackColor = Color.DimGray;
			this.panel51.Dock = DockStyle.Fill;
			this.panel51.Location = new Point(0, 7);
			this.panel51.Margin = new Padding(3, 4, 3, 4);
			this.panel51.Name = "panel51";
			this.panel51.Padding = new Padding(0, 7, 0, 7);
			this.panel51.Size = new Size(1, 128);
			this.panel51.TabIndex = 3;
			this.panel49.BackColor = Color.Transparent;
			this.panel49.Dock = DockStyle.Left;
			this.panel49.Location = new Point(492, 0);
			this.panel49.Margin = new Padding(3, 4, 3, 4);
			this.panel49.Name = "panel49";
			this.panel49.Padding = new Padding(0, 7, 0, 7);
			this.panel49.Size = new Size(10, 142);
			this.panel49.TabIndex = 65;
			this.panel46.BackColor = Color.Transparent;
			this.panel46.Controls.Add(this.numUpDown_cameraStartX);
			this.panel46.Controls.Add(this.panel47);
			this.panel46.Controls.Add(this.label41);
			this.panel46.Controls.Add(this.label40);
			this.panel46.Controls.Add(this.label20);
			this.panel46.Controls.Add(this.numUpDown_cameraStartY);
			this.panel46.Dock = DockStyle.Left;
			this.panel46.Location = new Point(357, 0);
			this.panel46.Margin = new Padding(3, 4, 3, 4);
			this.panel46.Name = "panel46";
			this.panel46.Padding = new Padding(0, 7, 0, 7);
			this.panel46.Size = new Size(135, 142);
			this.panel46.TabIndex = 60;
			this.numUpDown_cameraStartX.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraStartX.ForeColor = Color.White;
			this.numUpDown_cameraStartX.Location = new Point(60, 46);
			this.numUpDown_cameraStartX.Margin = new Padding(3, 6, 3, 6);
			this.numUpDown_cameraStartX.Name = "numUpDown_cameraStartX";
			this.numUpDown_cameraStartX.Size = new Size(68, 25);
			this.numUpDown_cameraStartX.TabIndex = 15;
			this.numUpDown_cameraStartX.ValueChanged += this.numUpDown_cameraStartX_ValueChanged;
			this.panel47.BackColor = Color.Transparent;
			this.panel47.Controls.Add(this.panel48);
			this.panel47.Dock = DockStyle.Top;
			this.panel47.Location = new Point(0, 32);
			this.panel47.Margin = new Padding(3, 4, 3, 4);
			this.panel47.Name = "panel47";
			this.panel47.Padding = new Padding(5, 0, 5, 0);
			this.panel47.Size = new Size(135, 1);
			this.panel47.TabIndex = 31;
			this.panel48.BackColor = Color.DimGray;
			this.panel48.Dock = DockStyle.Fill;
			this.panel48.Location = new Point(5, 0);
			this.panel48.Margin = new Padding(3, 4, 3, 4);
			this.panel48.Name = "panel48";
			this.panel48.Size = new Size(125, 1);
			this.panel48.TabIndex = 3;
			this.label41.AutoSize = true;
			this.label41.BackColor = Color.Transparent;
			this.label41.ForeColor = Color.White;
			this.label41.Location = new Point(6, 49);
			this.label41.Name = "label41";
			this.label41.Size = new Size(48, 17);
			this.label41.TabIndex = 16;
			this.label41.Text = "Start X";
			this.label40.AutoSize = true;
			this.label40.BackColor = Color.Transparent;
			this.label40.ForeColor = Color.White;
			this.label40.Location = new Point(6, 83);
			this.label40.Name = "label40";
			this.label40.Size = new Size(47, 17);
			this.label40.TabIndex = 17;
			this.label40.Text = "Start Y";
			this.label20.BackColor = Color.Transparent;
			this.label20.Dock = DockStyle.Top;
			this.label20.ForeColor = Color.White;
			this.label20.Location = new Point(0, 7);
			this.label20.Name = "label20";
			this.label20.Size = new Size(135, 25);
			this.label20.TabIndex = 30;
			this.label20.Text = " ROI Setting";
			this.label20.TextAlign = ContentAlignment.MiddleLeft;
			this.numUpDown_cameraStartY.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraStartY.ForeColor = Color.White;
			this.numUpDown_cameraStartY.Location = new Point(60, 80);
			this.numUpDown_cameraStartY.Margin = new Padding(3, 6, 3, 6);
			this.numUpDown_cameraStartY.Name = "numUpDown_cameraStartY";
			this.numUpDown_cameraStartY.Size = new Size(68, 25);
			this.numUpDown_cameraStartY.TabIndex = 18;
			this.numUpDown_cameraStartY.ValueChanged += this.numUpDown_cameraStartY_ValueChanged;
			this.panel45.BackColor = Color.Transparent;
			this.panel45.Dock = DockStyle.Left;
			this.panel45.Location = new Point(347, 0);
			this.panel45.Margin = new Padding(3, 4, 3, 4);
			this.panel45.Name = "panel45";
			this.panel45.Padding = new Padding(0, 7, 0, 7);
			this.panel45.Size = new Size(10, 142);
			this.panel45.TabIndex = 64;
			this.panel43.BackColor = Color.Transparent;
			this.panel43.Controls.Add(this.panel44);
			this.panel43.Dock = DockStyle.Left;
			this.panel43.Location = new Point(346, 0);
			this.panel43.Margin = new Padding(3, 4, 3, 4);
			this.panel43.Name = "panel43";
			this.panel43.Padding = new Padding(0, 7, 0, 7);
			this.panel43.Size = new Size(1, 142);
			this.panel43.TabIndex = 63;
			this.panel44.BackColor = Color.DimGray;
			this.panel44.Dock = DockStyle.Fill;
			this.panel44.Location = new Point(0, 7);
			this.panel44.Margin = new Padding(3, 4, 3, 4);
			this.panel44.Name = "panel44";
			this.panel44.Padding = new Padding(0, 7, 0, 7);
			this.panel44.Size = new Size(1, 128);
			this.panel44.TabIndex = 3;
			this.panel42.BackColor = Color.Transparent;
			this.panel42.Dock = DockStyle.Left;
			this.panel42.Location = new Point(336, 0);
			this.panel42.Margin = new Padding(3, 4, 3, 4);
			this.panel42.Name = "panel42";
			this.panel42.Padding = new Padding(0, 7, 0, 7);
			this.panel42.Size = new Size(10, 142);
			this.panel42.TabIndex = 62;
			this.panel39.BackColor = Color.Transparent;
			this.panel39.Controls.Add(this.ckb_cameraMirror);
			this.panel39.Controls.Add(this.panel40);
			this.panel39.Controls.Add(this.ckb_cameraFlip);
			this.panel39.Controls.Add(this.label19);
			this.panel39.Controls.Add(this.numUpDown_cameraExposureTime);
			this.panel39.Controls.Add(this.label39);
			this.panel39.Dock = DockStyle.Left;
			this.panel39.Location = new Point(121, 0);
			this.panel39.Margin = new Padding(3, 4, 3, 4);
			this.panel39.Name = "panel39";
			this.panel39.Padding = new Padding(0, 7, 0, 7);
			this.panel39.Size = new Size(215, 142);
			this.panel39.TabIndex = 61;
			this.ckb_cameraMirror.AutoSize = true;
			this.ckb_cameraMirror.BackColor = Color.Transparent;
			this.ckb_cameraMirror.ForeColor = Color.White;
			this.ckb_cameraMirror.Location = new Point(105, 91);
			this.ckb_cameraMirror.Margin = new Padding(3, 4, 3, 4);
			this.ckb_cameraMirror.Name = "ckb_cameraMirror";
			this.ckb_cameraMirror.Size = new Size(56, 15);
			this.ckb_cameraMirror.TabIndex = 41;
			this.ckb_cameraMirror.Text = "Mirror";
			this.ckb_cameraMirror.Theme = MetroThemeStyle.Dark;
			this.ckb_cameraMirror.UseCustomForeColor = true;
			this.ckb_cameraMirror.UseSelectable = true;
			this.ckb_cameraMirror.CheckedChanged += this.ckb_cameraMirror_CheckedChanged;
			this.panel40.BackColor = Color.Transparent;
			this.panel40.Controls.Add(this.panel41);
			this.panel40.Dock = DockStyle.Top;
			this.panel40.Location = new Point(0, 32);
			this.panel40.Margin = new Padding(3, 4, 3, 4);
			this.panel40.Name = "panel40";
			this.panel40.Padding = new Padding(5, 0, 5, 0);
			this.panel40.Size = new Size(215, 1);
			this.panel40.TabIndex = 31;
			this.panel41.BackColor = Color.DimGray;
			this.panel41.Dock = DockStyle.Fill;
			this.panel41.Location = new Point(5, 0);
			this.panel41.Margin = new Padding(3, 4, 3, 4);
			this.panel41.Name = "panel41";
			this.panel41.Size = new Size(205, 1);
			this.panel41.TabIndex = 3;
			this.ckb_cameraFlip.AutoSize = true;
			this.ckb_cameraFlip.BackColor = Color.Transparent;
			this.ckb_cameraFlip.ForeColor = Color.White;
			this.ckb_cameraFlip.Location = new Point(8, 91);
			this.ckb_cameraFlip.Margin = new Padding(3, 4, 3, 4);
			this.ckb_cameraFlip.Name = "ckb_cameraFlip";
			this.ckb_cameraFlip.Size = new Size(42, 15);
			this.ckb_cameraFlip.TabIndex = 40;
			this.ckb_cameraFlip.Text = "Flip";
			this.ckb_cameraFlip.Theme = MetroThemeStyle.Dark;
			this.ckb_cameraFlip.UseCustomForeColor = true;
			this.ckb_cameraFlip.UseSelectable = true;
			this.ckb_cameraFlip.CheckedChanged += this.ckb_cameraFlip_CheckedChanged;
			this.label19.BackColor = Color.Transparent;
			this.label19.Dock = DockStyle.Top;
			this.label19.ForeColor = Color.White;
			this.label19.Location = new Point(0, 7);
			this.label19.Name = "label19";
			this.label19.Size = new Size(215, 25);
			this.label19.TabIndex = 30;
			this.label19.Text = " Camera Setting";
			this.label19.TextAlign = ContentAlignment.MiddleLeft;
			this.numUpDown_cameraExposureTime.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraExposureTime.ForeColor = Color.White;
			this.numUpDown_cameraExposureTime.Location = new Point(138, 47);
			this.numUpDown_cameraExposureTime.Margin = new Padding(3, 6, 3, 6);
			NumericUpDown numericUpDown11 = this.numUpDown_cameraExposureTime;
			int[] array11 = new int[4];
			array11[0] = 750;
			numericUpDown11.Maximum = new decimal(array11);
			NumericUpDown numericUpDown12 = this.numUpDown_cameraExposureTime;
			int[] array12 = new int[4];
			array12[0] = 1;
			numericUpDown12.Minimum = new decimal(array12);
			this.numUpDown_cameraExposureTime.Name = "numUpDown_cameraExposureTime";
			this.numUpDown_cameraExposureTime.Size = new Size(68, 25);
			this.numUpDown_cameraExposureTime.TabIndex = 36;
			NumericUpDown numericUpDown13 = this.numUpDown_cameraExposureTime;
			int[] array13 = new int[4];
			array13[0] = 1;
			numericUpDown13.Value = new decimal(array13);
			this.numUpDown_cameraExposureTime.ValueChanged += this.numUpDown_cameraExposureTime_ValueChanged;
			this.label39.AutoSize = true;
			this.label39.BackColor = Color.Transparent;
			this.label39.ForeColor = Color.White;
			this.label39.Location = new Point(6, 50);
			this.label39.Name = "label39";
			this.label39.Size = new Size(122, 17);
			this.label39.TabIndex = 37;
			this.label39.Text = "Exposure Time (㎳)";
			this.panel38.BackColor = Color.Transparent;
			this.panel38.Dock = DockStyle.Left;
			this.panel38.Location = new Point(111, 0);
			this.panel38.Margin = new Padding(3, 4, 3, 4);
			this.panel38.Name = "panel38";
			this.panel38.Padding = new Padding(0, 7, 0, 7);
			this.panel38.Size = new Size(10, 142);
			this.panel38.TabIndex = 58;
			this.panel36.BackColor = Color.Transparent;
			this.panel36.Controls.Add(this.panel37);
			this.panel36.Dock = DockStyle.Left;
			this.panel36.Location = new Point(110, 0);
			this.panel36.Margin = new Padding(3, 4, 3, 4);
			this.panel36.Name = "panel36";
			this.panel36.Padding = new Padding(0, 7, 0, 7);
			this.panel36.Size = new Size(1, 142);
			this.panel36.TabIndex = 57;
			this.panel37.BackColor = Color.DimGray;
			this.panel37.Dock = DockStyle.Fill;
			this.panel37.Location = new Point(0, 7);
			this.panel37.Margin = new Padding(3, 4, 3, 4);
			this.panel37.Name = "panel37";
			this.panel37.Padding = new Padding(0, 7, 0, 7);
			this.panel37.Size = new Size(1, 128);
			this.panel37.TabIndex = 3;
			this.panel35.BackColor = Color.Transparent;
			this.panel35.Dock = DockStyle.Left;
			this.panel35.Location = new Point(100, 0);
			this.panel35.Margin = new Padding(3, 4, 3, 4);
			this.panel35.Name = "panel35";
			this.panel35.Padding = new Padding(0, 7, 0, 7);
			this.panel35.Size = new Size(10, 142);
			this.panel35.TabIndex = 56;
			this.panel34.BackColor = Color.Transparent;
			this.panel34.Controls.Add(this.tile_imageCcdParamDefault);
			this.panel34.Controls.Add(this.tile_imageCcdParamSave);
			this.panel34.Dock = DockStyle.Left;
			this.panel34.Location = new Point(0, 0);
			this.panel34.Margin = new Padding(3, 4, 3, 4);
			this.panel34.Name = "panel34";
			this.panel34.Padding = new Padding(0, 7, 0, 7);
			this.panel34.Size = new Size(100, 142);
			this.panel34.TabIndex = 55;
			this.tile_imageCcdParamDefault.ActiveControl = null;
			this.tile_imageCcdParamDefault.BackColor = Color.FromArgb(0, 122, 204);
			this.tile_imageCcdParamDefault.Dock = DockStyle.Bottom;
			this.tile_imageCcdParamDefault.ForeColor = Color.White;
			this.tile_imageCcdParamDefault.Location = new Point(0, 75);
			this.tile_imageCcdParamDefault.Margin = new Padding(3, 4, 3, 4);
			this.tile_imageCcdParamDefault.Name = "tile_imageCcdParamDefault";
			this.tile_imageCcdParamDefault.Size = new Size(100, 60);
			this.tile_imageCcdParamDefault.TabIndex = 39;
			this.tile_imageCcdParamDefault.Text = "Default";
			this.tile_imageCcdParamDefault.TileTextFontWeight = MetroTileTextWeight.Regular;
			this.tile_imageCcdParamDefault.UseCustomBackColor = true;
			this.tile_imageCcdParamDefault.UseCustomForeColor = true;
			this.tile_imageCcdParamDefault.UseSelectable = true;
			this.tile_imageCcdParamDefault.Click += this.tile_imageCcdParamDefault_Click;
			this.tile_imageCcdParamSave.ActiveControl = null;
			this.tile_imageCcdParamSave.BackColor = Color.FromArgb(0, 122, 204);
			this.tile_imageCcdParamSave.Dock = DockStyle.Top;
			this.tile_imageCcdParamSave.ForeColor = Color.White;
			this.tile_imageCcdParamSave.Location = new Point(0, 7);
			this.tile_imageCcdParamSave.Margin = new Padding(3, 4, 3, 4);
			this.tile_imageCcdParamSave.Name = "tile_imageCcdParamSave";
			this.tile_imageCcdParamSave.Size = new Size(100, 60);
			this.tile_imageCcdParamSave.TabIndex = 38;
			this.tile_imageCcdParamSave.Text = "Save";
			this.tile_imageCcdParamSave.TileTextFontWeight = MetroTileTextWeight.Regular;
			this.tile_imageCcdParamSave.UseCustomBackColor = true;
			this.tile_imageCcdParamSave.UseCustomForeColor = true;
			this.tile_imageCcdParamSave.UseSelectable = true;
			this.tile_imageCcdParamSave.Click += this.tile_imageCcdParamSave_Click;
			base.AutoScaleDimensions = new SizeF(7f, 17f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.FromArgb(17, 17, 17);
			base.Controls.Add(this.panel78);
			base.Controls.Add(this.panel79);
			base.Controls.Add(this.panel81);
			base.Controls.Add(this.panel53);
			base.Controls.Add(this.panel52);
			base.Controls.Add(this.panel50);
			base.Controls.Add(this.panel49);
			base.Controls.Add(this.panel46);
			base.Controls.Add(this.panel45);
			base.Controls.Add(this.panel43);
			base.Controls.Add(this.panel42);
			base.Controls.Add(this.panel39);
			base.Controls.Add(this.panel38);
			base.Controls.Add(this.panel36);
			base.Controls.Add(this.panel35);
			base.Controls.Add(this.panel34);
			this.Font = new Font("맑은 고딕", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 129);
			base.Margin = new Padding(3, 4, 3, 4);
			base.Name = "ToupTekCCDControl";
			base.Size = new Size(1908, 142);
			this.panel79.ResumeLayout(false);
			this.panel53.ResumeLayout(false);
			this.panel53.PerformLayout();
			((ISupportInitialize)this.numericUpDownTint).EndInit();
			((ISupportInitialize)this.numericUpDownTemp).EndInit();
			this.panel54.ResumeLayout(false);
			((ISupportInitialize)this.numUpDown_cameraGamma).EndInit();
			((ISupportInitialize)this.numUpDown_cameraContrast).EndInit();
			((ISupportInitialize)this.numUpDown_cameraBrightness).EndInit();
			this.panel50.ResumeLayout(false);
			this.panel46.ResumeLayout(false);
			this.panel46.PerformLayout();
			((ISupportInitialize)this.numUpDown_cameraStartX).EndInit();
			this.panel47.ResumeLayout(false);
			((ISupportInitialize)this.numUpDown_cameraStartY).EndInit();
			this.panel43.ResumeLayout(false);
			this.panel39.ResumeLayout(false);
			this.panel39.PerformLayout();
			this.panel40.ResumeLayout(false);
			((ISupportInitialize)this.numUpDown_cameraExposureTime).EndInit();
			this.panel36.ResumeLayout(false);
			this.panel34.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040005D6 RID: 1494
		public MainForm m_mainForm;

		// Token: 0x040005D7 RID: 1495
		public SysParam m_sysParam;

		// Token: 0x040005D8 RID: 1496
		private ToupTekCCDControl.DelegateEvent _ev;

		// Token: 0x040005D9 RID: 1497
		private IContainer components;

		// Token: 0x040005DA RID: 1498
		private Panel panel78;

		// Token: 0x040005DB RID: 1499
		private Panel panel79;

		// Token: 0x040005DC RID: 1500
		private Panel panel80;

		// Token: 0x040005DD RID: 1501
		private Panel panel81;

		// Token: 0x040005DE RID: 1502
		private Panel panel53;

		// Token: 0x040005DF RID: 1503
		private Button btn_WhiteBalance;

		// Token: 0x040005E0 RID: 1504
		private Label label2;

		// Token: 0x040005E1 RID: 1505
		private NumericUpDown numericUpDownTint;

		// Token: 0x040005E2 RID: 1506
		private Label label1;

		// Token: 0x040005E3 RID: 1507
		private NumericUpDown numericUpDownTemp;

		// Token: 0x040005E4 RID: 1508
		private Label label72;

		// Token: 0x040005E5 RID: 1509
		private Label label71;

		// Token: 0x040005E6 RID: 1510
		private Panel panel54;

		// Token: 0x040005E7 RID: 1511
		private Panel panel55;

		// Token: 0x040005E8 RID: 1512
		private Label label70;

		// Token: 0x040005E9 RID: 1513
		private NumericUpDown numUpDown_cameraGamma;

		// Token: 0x040005EA RID: 1514
		private NumericUpDown numUpDown_cameraContrast;

		// Token: 0x040005EB RID: 1515
		private NumericUpDown numUpDown_cameraBrightness;

		// Token: 0x040005EC RID: 1516
		private Label label22;

		// Token: 0x040005ED RID: 1517
		private Panel panel52;

		// Token: 0x040005EE RID: 1518
		private Panel panel50;

		// Token: 0x040005EF RID: 1519
		private Panel panel51;

		// Token: 0x040005F0 RID: 1520
		private Panel panel49;

		// Token: 0x040005F1 RID: 1521
		private Panel panel46;

		// Token: 0x040005F2 RID: 1522
		private NumericUpDown numUpDown_cameraStartX;

		// Token: 0x040005F3 RID: 1523
		private Panel panel47;

		// Token: 0x040005F4 RID: 1524
		private Panel panel48;

		// Token: 0x040005F5 RID: 1525
		private Label label41;

		// Token: 0x040005F6 RID: 1526
		private Label label40;

		// Token: 0x040005F7 RID: 1527
		private Label label20;

		// Token: 0x040005F8 RID: 1528
		private NumericUpDown numUpDown_cameraStartY;

		// Token: 0x040005F9 RID: 1529
		private Panel panel45;

		// Token: 0x040005FA RID: 1530
		private Panel panel43;

		// Token: 0x040005FB RID: 1531
		private Panel panel44;

		// Token: 0x040005FC RID: 1532
		private Panel panel42;

		// Token: 0x040005FD RID: 1533
		private Panel panel39;

		// Token: 0x040005FE RID: 1534
		private MetroCheckBox ckb_cameraMirror;

		// Token: 0x040005FF RID: 1535
		private Panel panel40;

		// Token: 0x04000600 RID: 1536
		private Panel panel41;

		// Token: 0x04000601 RID: 1537
		private MetroCheckBox ckb_cameraFlip;

		// Token: 0x04000602 RID: 1538
		private Label label19;

		// Token: 0x04000603 RID: 1539
		private NumericUpDown numUpDown_cameraExposureTime;

		// Token: 0x04000604 RID: 1540
		private Label label39;

		// Token: 0x04000605 RID: 1541
		private Panel panel38;

		// Token: 0x04000606 RID: 1542
		private Panel panel36;

		// Token: 0x04000607 RID: 1543
		private Panel panel37;

		// Token: 0x04000608 RID: 1544
		private Panel panel35;

		// Token: 0x04000609 RID: 1545
		private Panel panel34;

		// Token: 0x0400060A RID: 1546
		private MetroTile tile_imageCcdParamDefault;

		// Token: 0x0400060B RID: 1547
		private MetroTile tile_imageCcdParamSave;

		// Token: 0x0200008B RID: 139
		// (Invoke) Token: 0x0600065A RID: 1626
		private delegate void DelegateEvent(Toupcam.eEVENT[] ev);
	}
}

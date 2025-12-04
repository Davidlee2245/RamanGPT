using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using FlyCapture2Managed;
using MetroFramework;
using MetroFramework.Controls;

namespace RAON_Spec
{
	// Token: 0x02000011 RID: 17
	public class PointGreyCCDControl : UserControl
	{
		// Token: 0x060003F7 RID: 1015 RVA: 0x0007BF13 File Offset: 0x0007A113
		public PointGreyCCDControl(MainForm mainForm, SysParam sysParam)
		{
			this.InitializeComponent();
			this.m_mainForm = mainForm;
			this.m_sysParam = sysParam;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0007BF30 File Offset: 0x0007A130
		public bool Initialize()
		{
			this.m_busManager = new ManagedBusManager();
			if (this.m_busManager.GetNumOfCameras() == 0U)
			{
				return false;
			}
			this.m_pgrGuid = this.m_busManager.GetCameraFromIndex(0U);
			this.m_camera = new ManagedCamera();
			this.m_camera.Connect(this.m_pgrGuid);
			this.m_cameraInfo = this.m_camera.GetCameraInfo();
			this.m_embeddedImageInfo = this.m_camera.GetEmbeddedImageInfo();
			this.m_camera.SetEmbeddedImageInfo(this.m_embeddedImageInfo);
			this.GetParameterInfo();
			this.m_sysParam.m_pointGrey.m_parameter._Format.mode = Mode.Mode0;
			this.m_sysParam.m_pointGrey.m_parameter._Format.pixelFormat = PixelFormat.PixelFormatRaw8;
			Format7ImageSettings setting = new Format7ImageSettings();
			uint uiPacketSize = 0U;
			float fPercentSpeed = 0f;
			this.m_camera.GetFormat7Configuration(setting, ref uiPacketSize, ref fPercentSpeed);
			bool bIsSupported = this.m_sysParam.m_pointGrey.m_parameter.m_bIsSupported;
			this.m_sysParam.m_pointGrey.m_parameter._FormatInfo = this.m_camera.GetFormat7Info(Mode.Mode0, ref bIsSupported);
			this.m_sysParam.m_pointGrey.m_parameter.m_bIsSupported = bIsSupported;
			this.m_camera.SetFormat7Configuration(this.m_sysParam.m_pointGrey.m_parameter._Format, this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.percentage);
			this.m_sysParam.m_pointGrey.m_parameter._AutoExposure.autoManualMode = true;
			this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._AutoExposure);
			this.SetParameter(false);
			return true;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0007C0E2 File Offset: 0x0007A2E2
		public new void Finalize()
		{
			if (this.m_bIsAcquire)
			{
				this.StopGrab();
			}
			this.m_camera.Disconnect();
			this.m_camera.Dispose();
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x00008A84 File Offset: 0x00006C84
		public void EnableControl(bool bEnable)
		{
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0007C109 File Offset: 0x0007A309
		public SysParam.PointGrey GetSysParam()
		{
			return (SysParam.PointGrey)this.m_sysParam.m_pointGrey.Clone();
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0007C120 File Offset: 0x0007A320
		public void GetParameterInfo()
		{
			this.numUpDown_cameraExposureTime.ValueChanged -= this.numUpDown_cameraExposureTime_ValueChanged;
			this.numUpDown_cameraFrameRate.ValueChanged -= this.numUpDown_cameraFrameRate_ValueChanged;
			this.ckb_cameraFlip.CheckedChanged -= this.ckb_cameraFlip_CheckedChanged;
			this.ckb_cameraMirror.CheckedChanged -= this.ckb_cameraMirror_CheckedChanged;
			this.numUpDown_cameraStartX.ValueChanged -= this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged -= this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraWBRed.ValueChanged -= this.numUpDown_cameraWBRed_ValueChanged;
			this.numUpDown_cameraWBBlue.ValueChanged -= this.numUpDown_cameraWBBlue_ValueChanged;
			this.numUpDown_cameraGamma.ValueChanged -= this.numUpDown_cameraGamma_ValueChanged;
			this.numUpDown_cameraGain.ValueChanged -= this.numUpDown_cameraGain_ValueChanged;
			this.numUpDown_cameraBrightness.ValueChanged -= this.numUpDown_cameraBrightness_ValueChanged;
			try
			{
				this.m_sysParam.m_pointGrey.m_parameter._BrightnessInfo = this.m_camera.GetPropertyInfo(PropertyType.Brightness);
				this.m_sysParam.m_pointGrey.m_parameter._AutoExposureInfo = this.m_camera.GetPropertyInfo(PropertyType.AutoExposure);
				this.m_sysParam.m_pointGrey.m_parameter._SharpnessInfo = this.m_camera.GetPropertyInfo(PropertyType.Sharpness);
				this.m_sysParam.m_pointGrey.m_parameter._WhiteBalanceInfo = this.m_camera.GetPropertyInfo(PropertyType.WhiteBalance);
				this.m_sysParam.m_pointGrey.m_parameter._HueInfo = this.m_camera.GetPropertyInfo(PropertyType.Hue);
				this.m_sysParam.m_pointGrey.m_parameter._SaturationInfo = this.m_camera.GetPropertyInfo(PropertyType.Saturation);
				this.m_sysParam.m_pointGrey.m_parameter._GammaInfo = this.m_camera.GetPropertyInfo(PropertyType.Gamma);
				this.m_sysParam.m_pointGrey.m_parameter._IrisInfo = this.m_camera.GetPropertyInfo(PropertyType.Iris);
				this.m_sysParam.m_pointGrey.m_parameter._FocusInfo = this.m_camera.GetPropertyInfo(PropertyType.Focus);
				this.m_sysParam.m_pointGrey.m_parameter._ZoomInfo = this.m_camera.GetPropertyInfo(PropertyType.Zoom);
				this.m_sysParam.m_pointGrey.m_parameter._PanInfo = this.m_camera.GetPropertyInfo(PropertyType.Pan);
				this.m_sysParam.m_pointGrey.m_parameter._TiltInfo = this.m_camera.GetPropertyInfo(PropertyType.Tilt);
				this.m_sysParam.m_pointGrey.m_parameter._ShutterInfo = this.m_camera.GetPropertyInfo(PropertyType.Shutter);
				this.m_sysParam.m_pointGrey.m_parameter._GainInfo = this.m_camera.GetPropertyInfo(PropertyType.Gain);
				this.m_sysParam.m_pointGrey.m_parameter._TriggerModeInfo = this.m_camera.GetPropertyInfo(PropertyType.TriggerMode);
				this.m_sysParam.m_pointGrey.m_parameter._TriggerDelayInfo = this.m_camera.GetPropertyInfo(PropertyType.TriggerDelay);
				this.m_sysParam.m_pointGrey.m_parameter._FrameRateInfo = this.m_camera.GetPropertyInfo(PropertyType.FrameRate);
				this.m_sysParam.m_pointGrey.m_parameter._TemperatureInfo = this.m_camera.GetPropertyInfo(PropertyType.Temperature);
				bool bIsSupported = this.m_sysParam.m_pointGrey.m_parameter.m_bIsSupported;
				this.m_sysParam.m_pointGrey.m_parameter._FormatInfo = this.m_camera.GetFormat7Info(Mode.Mode0, ref bIsSupported);
				this.m_sysParam.m_pointGrey.m_parameter.m_bIsSupported = bIsSupported;
			}
			catch (Exception)
			{
				this.numUpDown_cameraExposureTime.ValueChanged += this.numUpDown_cameraExposureTime_ValueChanged;
				this.numUpDown_cameraFrameRate.ValueChanged += this.numUpDown_cameraFrameRate_ValueChanged;
				this.ckb_cameraFlip.CheckedChanged += this.ckb_cameraFlip_CheckedChanged;
				this.ckb_cameraMirror.CheckedChanged += this.ckb_cameraMirror_CheckedChanged;
				this.numUpDown_cameraStartX.ValueChanged += this.numUpDown_cameraStartX_ValueChanged;
				this.numUpDown_cameraStartY.ValueChanged += this.numUpDown_cameraStartY_ValueChanged;
				this.numUpDown_cameraWBRed.ValueChanged += this.numUpDown_cameraWBRed_ValueChanged;
				this.numUpDown_cameraWBBlue.ValueChanged += this.numUpDown_cameraWBBlue_ValueChanged;
				this.numUpDown_cameraGamma.ValueChanged += this.numUpDown_cameraGamma_ValueChanged;
				this.numUpDown_cameraGain.ValueChanged += this.numUpDown_cameraGain_ValueChanged;
				this.numUpDown_cameraBrightness.ValueChanged += this.numUpDown_cameraBrightness_ValueChanged;
				return;
			}
			this.numUpDown_cameraExposureTime.Minimum = 0m;
			this.numUpDown_cameraExposureTime.Maximum = 1000m;
			this.numUpDown_cameraStartX.Minimum = 0m;
			this.numUpDown_cameraStartX.Maximum = this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.maxWidth - this.m_sysParam.m_pointGrey.m_parameter._Format.width;
			this.numUpDown_cameraStartX.Increment = this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.offsetHStepSize;
			this.numUpDown_cameraStartY.Minimum = 0m;
			this.numUpDown_cameraStartY.Maximum = this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.maxHeight - this.m_sysParam.m_pointGrey.m_parameter._Format.height;
			this.numUpDown_cameraStartY.Increment = this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.offsetVStepSize;
			this.numUpDown_cameraWBRed.Minimum = (int)this.m_sysParam.m_pointGrey.m_parameter._WhiteBalanceInfo.min;
			this.numUpDown_cameraWBRed.Maximum = (int)this.m_sysParam.m_pointGrey.m_parameter._WhiteBalanceInfo.max;
			this.numUpDown_cameraWBBlue.Minimum = (int)this.m_sysParam.m_pointGrey.m_parameter._WhiteBalanceInfo.min;
			this.numUpDown_cameraWBBlue.Maximum = (int)this.m_sysParam.m_pointGrey.m_parameter._WhiteBalanceInfo.max;
			this.ckb_cameraAutoWB.Checked = this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.autoManualMode;
			this.numUpDown_cameraWBRed.Enabled = !this.ckb_cameraAutoWB.Checked;
			this.numUpDown_cameraWBBlue.Enabled = !this.ckb_cameraAutoWB.Checked;
			this.numUpDown_cameraGamma.Minimum = (int)this.m_sysParam.m_pointGrey.m_parameter._GammaInfo.absMin;
			this.numUpDown_cameraGamma.Maximum = (int)this.m_sysParam.m_pointGrey.m_parameter._GammaInfo.absMax;
			this.numUpDown_cameraGain.Minimum = (int)this.m_sysParam.m_pointGrey.m_parameter._GainInfo.absMin;
			this.numUpDown_cameraGain.Maximum = (int)this.m_sysParam.m_pointGrey.m_parameter._GainInfo.absMax;
			this.numUpDown_cameraBrightness.Minimum = (int)this.m_sysParam.m_pointGrey.m_parameter._BrightnessInfo.absMin;
			this.numUpDown_cameraBrightness.Maximum = (int)this.m_sysParam.m_pointGrey.m_parameter._BrightnessInfo.absMax;
			this.numUpDown_cameraExposureTime.ValueChanged += this.numUpDown_cameraExposureTime_ValueChanged;
			this.numUpDown_cameraFrameRate.ValueChanged += this.numUpDown_cameraFrameRate_ValueChanged;
			this.ckb_cameraFlip.CheckedChanged += this.ckb_cameraFlip_CheckedChanged;
			this.ckb_cameraMirror.CheckedChanged += this.ckb_cameraMirror_CheckedChanged;
			this.numUpDown_cameraStartX.ValueChanged += this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged += this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraWBRed.ValueChanged += this.numUpDown_cameraWBRed_ValueChanged;
			this.numUpDown_cameraWBBlue.ValueChanged += this.numUpDown_cameraWBBlue_ValueChanged;
			this.numUpDown_cameraGamma.ValueChanged += this.numUpDown_cameraGamma_ValueChanged;
			this.numUpDown_cameraGain.ValueChanged += this.numUpDown_cameraGain_ValueChanged;
			this.numUpDown_cameraBrightness.ValueChanged += this.numUpDown_cameraBrightness_ValueChanged;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0007CA1C File Offset: 0x0007AC1C
		public void SetParameter(bool bIsDefault = false)
		{
			this.m_bIsSetParam = true;
			if (bIsDefault)
			{
				this.m_sysParam.m_pointGrey.m_parameter._Shutter.autoManualMode = false;
				this.m_sysParam.m_pointGrey.m_parameter._Gain.autoManualMode = false;
				this.m_sysParam.m_pointGrey.m_parameter._FrameRate.autoManualMode = false;
				this.m_sysParam.m_pointGrey.m_parameter._Shutter.absControl = true;
				this.m_sysParam.m_pointGrey.m_parameter._Gain.absControl = true;
				this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absControl = true;
				this.m_sysParam.m_pointGrey.m_parameter._Shutter.absValue = 30f;
				this.m_sysParam.m_pointGrey.m_parameter._Gain.absValue = 1f;
				this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absValue = 75f;
				this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._FrameRate);
				this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Shutter);
				this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Gain);
			}
			else
			{
				this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absControl = true;
				this.m_sysParam.m_pointGrey.m_parameter._FrameRate.autoManualMode = false;
				this.m_sysParam.m_pointGrey.m_parameter._FrameRate.onOff = true;
				this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._FrameRate);
				this.m_sysParam.m_pointGrey.m_parameter._Shutter.absControl = true;
				this.m_sysParam.m_pointGrey.m_parameter._Shutter.autoManualMode = false;
				this.m_sysParam.m_pointGrey.m_parameter._Shutter.onOff = true;
				this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Shutter);
				this.m_sysParam.m_pointGrey.m_parameter._Gain.absControl = true;
				this.m_sysParam.m_pointGrey.m_parameter._Gain.autoManualMode = false;
				this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Gain);
				this.m_sysParam.m_pointGrey.m_parameter._Brightness.absControl = true;
				this.m_sysParam.m_pointGrey.m_parameter._Brightness.autoManualMode = false;
				this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Brightness);
				this.m_sysParam.m_pointGrey.m_parameter._Gamma.onOff = true;
				this.m_sysParam.m_pointGrey.m_parameter._Gamma.absControl = true;
				this.m_sysParam.m_pointGrey.m_parameter._Gamma.autoManualMode = false;
				this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Gamma);
				this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.onOff = true;
				this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.absControl = false;
				this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance);
			}
			this.m_bIsSetParam = false;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0007CDF8 File Offset: 0x0007AFF8
		private void UpdateParameter()
		{
			this.numUpDown_cameraExposureTime.ValueChanged -= this.numUpDown_cameraExposureTime_ValueChanged;
			this.numUpDown_cameraFrameRate.ValueChanged -= this.numUpDown_cameraFrameRate_ValueChanged;
			this.ckb_cameraFlip.CheckedChanged -= this.ckb_cameraFlip_CheckedChanged;
			this.ckb_cameraMirror.CheckedChanged -= this.ckb_cameraMirror_CheckedChanged;
			this.numUpDown_cameraStartX.ValueChanged -= this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged -= this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraWBRed.ValueChanged -= this.numUpDown_cameraWBRed_ValueChanged;
			this.numUpDown_cameraWBBlue.ValueChanged -= this.numUpDown_cameraWBBlue_ValueChanged;
			this.numUpDown_cameraGamma.ValueChanged -= this.numUpDown_cameraGamma_ValueChanged;
			this.numUpDown_cameraGain.ValueChanged -= this.numUpDown_cameraGain_ValueChanged;
			this.numUpDown_cameraBrightness.ValueChanged -= this.numUpDown_cameraBrightness_ValueChanged;
			this.numUpDown_cameraExposureTime.Value = (decimal)Math.Round((double)this.m_sysParam.m_pointGrey.m_parameter._Shutter.absValue, 1);
			this.numUpDown_cameraFrameRate.Value = (decimal)Math.Round((double)this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absValue, 1);
			this.ckb_cameraFlip.Checked = this.m_sysParam.m_pointGrey.m_parameter.m_bIsFlip;
			this.ckb_cameraMirror.Checked = this.m_sysParam.m_pointGrey.m_parameter.m_bIsMirror;
			this.numUpDown_cameraStartX.Value = this.m_sysParam.m_pointGrey.m_parameter._Format.offsetX;
			this.numUpDown_cameraStartY.Value = this.m_sysParam.m_pointGrey.m_parameter._Format.offsetY;
			this.numUpDown_cameraWBRed.Value = this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.valueA;
			this.numUpDown_cameraWBBlue.Value = this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.valueB;
			this.numUpDown_cameraGamma.Value = (decimal)Math.Round((double)this.m_sysParam.m_pointGrey.m_parameter._Gamma.absValue, 1);
			this.numUpDown_cameraGain.Value = (decimal)Math.Round((double)this.m_sysParam.m_pointGrey.m_parameter._Gain.absValue);
			this.numUpDown_cameraBrightness.Value = (int)this.m_sysParam.m_pointGrey.m_parameter._Brightness.absValue;
			this.numUpDown_cameraExposureTime.ValueChanged += this.numUpDown_cameraExposureTime_ValueChanged;
			this.numUpDown_cameraFrameRate.ValueChanged += this.numUpDown_cameraFrameRate_ValueChanged;
			this.ckb_cameraFlip.CheckedChanged += this.ckb_cameraFlip_CheckedChanged;
			this.ckb_cameraMirror.CheckedChanged += this.ckb_cameraMirror_CheckedChanged;
			this.numUpDown_cameraStartX.ValueChanged += this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged += this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraWBRed.ValueChanged += this.numUpDown_cameraWBRed_ValueChanged;
			this.numUpDown_cameraWBBlue.ValueChanged += this.numUpDown_cameraWBBlue_ValueChanged;
			this.numUpDown_cameraGamma.ValueChanged += this.numUpDown_cameraGamma_ValueChanged;
			this.numUpDown_cameraGain.ValueChanged += this.numUpDown_cameraGain_ValueChanged;
			this.numUpDown_cameraBrightness.ValueChanged += this.numUpDown_cameraBrightness_ValueChanged;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0007D1D8 File Offset: 0x0007B3D8
		public void SetDefaultParameter()
		{
			this.m_sysParam.m_pointGrey.m_parameter._Shutter.autoManualMode = false;
			this.m_sysParam.m_pointGrey.m_parameter._Gain.autoManualMode = false;
			this.m_sysParam.m_pointGrey.m_parameter._FrameRate.autoManualMode = false;
			this.m_sysParam.m_pointGrey.m_parameter._Shutter.absControl = true;
			this.m_sysParam.m_pointGrey.m_parameter._Gain.absControl = true;
			this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absControl = true;
			this.m_sysParam.m_pointGrey.m_parameter._Shutter.absValue = 30f;
			this.m_sysParam.m_pointGrey.m_parameter._Gain.absValue = 1f;
			this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absValue = 75f;
			this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._FrameRate);
			this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Shutter);
			this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Gain);
			this.m_sysParam.m_pointGrey.m_parameter._Format.mode = Mode.Mode0;
			this.m_sysParam.m_pointGrey.m_parameter._Format.pixelFormat = PixelFormat.PixelFormatRaw8;
			this.m_sysParam.m_pointGrey.m_parameter._Format.offsetX = 0U;
			this.m_sysParam.m_pointGrey.m_parameter._Format.offsetY = 0U;
			this.m_sysParam.m_pointGrey.m_parameter._Format.width = 2448U;
			this.m_sysParam.m_pointGrey.m_parameter._Format.height = 2048U;
			this.m_sysParam.m_pointGrey.m_parameter._FormatInfo = this.m_camera.GetFormat7Info(Mode.Mode0, ref this.m_sysParam.m_pointGrey.m_parameter.m_bIsSupported);
			this.m_camera.SetFormat7Configuration(this.m_sysParam.m_pointGrey.m_parameter._Format, this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.maxPacketSize);
			this.m_sysParam.m_pointGrey.m_parameter._FormatInfo = this.m_camera.GetFormat7Info(Mode.Mode0, ref this.m_sysParam.m_pointGrey.m_parameter.m_bIsSupported);
			this.m_camera.SetFormat7Configuration(this.m_sysParam.m_pointGrey.m_parameter._Format, this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.maxPacketSize);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0007D4D4 File Offset: 0x0007B6D4
		public void SetLensInfo(SysParam.Lens.LensInfo lensInfo)
		{
			try
			{
				this.m_bIsSetParam = true;
				this.m_sysParam.m_lens.m_selectedLensInfo = lensInfo;
				this.m_sysParam.m_pointGrey.m_parameter._Format.offsetX = (uint)lensInfo.m_iStartX;
				this.m_sysParam.m_pointGrey.m_parameter._Format.offsetY = (uint)lensInfo.m_iStartY;
				if (this.m_bIsAcquire)
				{
					this.StopGrab();
					bool bIsValidated = false;
					this.m_camera.ValidateFormat7Settings(this.m_sysParam.m_pointGrey.m_parameter._Format, ref bIsValidated);
					if (bIsValidated)
					{
						this.m_camera.SetFormat7Configuration(this.m_sysParam.m_pointGrey.m_parameter._Format, 100f);
					}
					this.StartGrab();
				}
				else
				{
					bool bIsValidated2 = false;
					this.m_camera.ValidateFormat7Settings(this.m_sysParam.m_pointGrey.m_parameter._Format, ref bIsValidated2);
					if (bIsValidated2)
					{
						this.m_camera.SetFormat7Configuration(this.m_sysParam.m_pointGrey.m_parameter._Format, 100f);
					}
				}
				this.m_bIsSetParam = false;
			}
			catch (Exception)
			{
				this.m_bIsSetParam = false;
				if (this.m_bIsAcquire)
				{
					this.m_camera.StartCapture();
				}
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0007D630 File Offset: 0x0007B830
		public bool SetBrightness(float fBrightness)
		{
			this.m_sysParam.m_pointGrey.m_parameter._Brightness.absValue = fBrightness;
			this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Brightness);
			return true;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0007B608 File Offset: 0x00079808
		public bool SetAutoExposure(bool bEnable)
		{
			return true;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0007D66E File Offset: 0x0007B86E
		public bool SetGamma(float fGamma)
		{
			this.m_sysParam.m_pointGrey.m_parameter._Gamma.absValue = fGamma;
			this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Gamma);
			return true;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0007D6AC File Offset: 0x0007B8AC
		public bool setShutterTime(float fShutterTime)
		{
			this.m_sysParam.m_pointGrey.m_parameter._Shutter.absValue = fShutterTime;
			this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absControl = true;
			this.m_sysParam.m_pointGrey.m_parameter._FrameRate.autoManualMode = false;
			this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absValue = 75f;
			this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._FrameRate);
			this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Shutter);
			return true;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0007D76A File Offset: 0x0007B96A
		public bool SetGain(float fGain)
		{
			this.m_sysParam.m_pointGrey.m_parameter._Gain.absValue = fGain;
			this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._Gain);
			return true;
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0007D7A8 File Offset: 0x0007B9A8
		public bool SetFrameRate(float fFrameRate)
		{
			this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absValue = fFrameRate;
			this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._FrameRate);
			return true;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0007D7E8 File Offset: 0x0007B9E8
		public bool SetWhiteBalance(uint uiRed, uint uiBlue)
		{
			this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.valueA = uiRed;
			this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.valueB = uiBlue;
			this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.autoManualMode = false;
			this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.absControl = false;
			this.m_camera.SetProperty(this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance);
			return true;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0007B608 File Offset: 0x00079808
		public bool SetFlipMirror(bool isFlip, bool isMirror)
		{
			return true;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0007D884 File Offset: 0x0007BA84
		public bool SetROI(int iWidth, int iHeight, int iStartX, int iStartY)
		{
			this.m_sysParam.m_pointGrey.m_parameter._Format.offsetX = (uint)iStartX;
			this.m_sysParam.m_pointGrey.m_parameter._Format.offsetY = (uint)iStartY;
			this.m_sysParam.m_pointGrey.m_parameter._Format.width = (uint)iWidth;
			this.m_sysParam.m_pointGrey.m_parameter._Format.height = (uint)iHeight;
			return true;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0007D900 File Offset: 0x0007BB00
		public bool StartGrab()
		{
			this.m_rawImage = new ManagedImage();
			this.m_cvtImage = new ManagedImage();
			this.m_threadAcquire = new Thread(new ThreadStart(this.AcquireImage));
			this.m_threadAcquire.IsBackground = true;
			this.m_bIsAcquire = true;
			this.m_camera.StartCapture();
			this.m_threadAcquire.Start();
			this.timer_updateParam.Enabled = true;
			this.timer_updateParam.Start();
			return false;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0007D97C File Offset: 0x0007BB7C
		private void ImageEventCallback(ManagedImage image)
		{
			this.m_cvtImage = new ManagedImage();
			image.Convert(PixelFormat.PixelFormatBgr, this.m_cvtImage);
			this.m_mainForm.SetImageCCDCallBack(this.m_cvtImage.bitmap, this.m_sysParam.m_pointGrey.m_parameter.m_bIsMirror, this.m_sysParam.m_pointGrey.m_parameter.m_bIsFlip);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0007D9E8 File Offset: 0x0007BBE8
		private void AcquireImage()
		{
			this.m_bIsAcqDone = false;
			while (this.m_bIsAcquire)
			{
				try
				{
					this.m_camera.RetrieveBuffer(this.m_rawImage);
					if (this.m_rawImage != null)
					{
						this.m_rawImage.Convert(PixelFormat.PixelFormatBgr, this.m_cvtImage);
						this.m_mainForm.SetImageCCDCallBack(this.m_cvtImage.bitmap, this.m_sysParam.m_pointGrey.m_parameter.m_bIsMirror, this.m_sysParam.m_pointGrey.m_parameter.m_bIsFlip);
					}
					continue;
				}
				catch (FC2Exception ex)
				{
					this.m_strErrorMsg = ex.Message;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					continue;
				}
				break;
			}
			this.m_bIsAcqDone = true;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0007DAB4 File Offset: 0x0007BCB4
		public bool StopGrab()
		{
			this.m_bIsAcquire = false;
			while (!this.m_bIsAcqDone)
			{
				Constants.Delay(1);
			}
			this.m_camera.StopCapture();
			this.timer_updateParam.Stop();
			this.timer_updateParam.Enabled = false;
			return true;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0007DAF1 File Offset: 0x0007BCF1
		private void tile_imageCcdParamSave_Click(object sender, EventArgs e)
		{
			this.m_sysParam.SaveParam();
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0007DAFE File Offset: 0x0007BCFE
		private void tile_imageCcdParamDefault_Click(object sender, EventArgs e)
		{
			this.SetParameter(true);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0007DB08 File Offset: 0x0007BD08
		private void numUpDown_cameraExposureTime_ValueChanged(object sender, EventArgs e)
		{
			float fValue = Convert.ToSingle(this.numUpDown_cameraExposureTime.Value);
			this.m_sysParam.m_pointGrey.m_parameter._Shutter.absValue = fValue;
			this.SetParameter(false);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0007DB48 File Offset: 0x0007BD48
		private void numUpDown_cameraFrameRate_ValueChanged(object sender, EventArgs e)
		{
			float fValue = Convert.ToSingle(this.numUpDown_cameraFrameRate.Value);
			this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absValue = fValue;
			if (1000f / this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absValue < this.m_sysParam.m_pointGrey.m_parameter._Shutter.absValue)
			{
				this.m_sysParam.m_pointGrey.m_parameter._Shutter.absValue = 1000f / this.m_sysParam.m_pointGrey.m_parameter._FrameRate.absValue;
				this.m_sysParam.m_pointGrey.m_parameter._Shutter.absControl = true;
				this.m_sysParam.m_pointGrey.m_parameter._Shutter.autoManualMode = false;
				this.m_sysParam.m_pointGrey.m_parameter._Shutter.onOff = true;
			}
			this.SetParameter(false);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0007DC52 File Offset: 0x0007BE52
		private void ckb_cameraFlip_CheckedChanged(object sender, EventArgs e)
		{
			this.m_sysParam.m_pointGrey.m_parameter.m_bIsFlip = this.ckb_cameraFlip.Checked;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0007DC74 File Offset: 0x0007BE74
		private void ckb_cameraMirror_CheckedChanged(object sender, EventArgs e)
		{
			this.m_sysParam.m_pointGrey.m_parameter.m_bIsMirror = this.ckb_cameraMirror.Checked;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0007DC98 File Offset: 0x0007BE98
		private void numUpDown_cameraStartX_ValueChanged(object sender, EventArgs e)
		{
			try
			{
				this.m_bIsSetParam = true;
				uint uiValue = Convert.ToUInt32(this.numUpDown_cameraStartX.Value);
				if (uiValue <= this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.maxWidth - this.m_sysParam.m_pointGrey.m_parameter._Format.width)
				{
					this.m_sysParam.m_pointGrey.m_parameter._Format.offsetX = uiValue;
					if (this.m_bIsAcquire)
					{
						this.StopGrab();
						bool bIsValidated = false;
						this.m_camera.ValidateFormat7Settings(this.m_sysParam.m_pointGrey.m_parameter._Format, ref bIsValidated);
						if (bIsValidated)
						{
							this.m_camera.SetFormat7Configuration(this.m_sysParam.m_pointGrey.m_parameter._Format, 100f);
						}
						this.StartGrab();
					}
					else
					{
						bool bIsValidated2 = false;
						this.m_camera.ValidateFormat7Settings(this.m_sysParam.m_pointGrey.m_parameter._Format, ref bIsValidated2);
						if (bIsValidated2)
						{
							this.m_camera.SetFormat7Configuration(this.m_sysParam.m_pointGrey.m_parameter._Format, 100f);
						}
					}
					this.m_bIsSetParam = false;
				}
			}
			catch (Exception)
			{
				this.m_bIsSetParam = true;
				if (this.m_bIsAcquire)
				{
					this.m_camera.StartCapture();
				}
			}
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0007DE0C File Offset: 0x0007C00C
		private void numUpDown_cameraStartY_ValueChanged(object sender, EventArgs e)
		{
			try
			{
				this.m_bIsSetParam = true;
				uint uiValue = Convert.ToUInt32(this.numUpDown_cameraStartY.Value);
				if (uiValue <= this.m_sysParam.m_pointGrey.m_parameter._FormatInfo.maxHeight - this.m_sysParam.m_pointGrey.m_parameter._Format.height)
				{
					this.m_sysParam.m_pointGrey.m_parameter._Format.offsetY = uiValue;
					if (this.m_bIsAcquire)
					{
						this.StopGrab();
						bool bIsValidated = false;
						this.m_camera.ValidateFormat7Settings(this.m_sysParam.m_pointGrey.m_parameter._Format, ref bIsValidated);
						if (bIsValidated)
						{
							this.m_camera.SetFormat7Configuration(this.m_sysParam.m_pointGrey.m_parameter._Format, 100f);
						}
						this.StartGrab();
					}
					else
					{
						bool bIsValidated2 = false;
						this.m_camera.ValidateFormat7Settings(this.m_sysParam.m_pointGrey.m_parameter._Format, ref bIsValidated2);
						if (bIsValidated2)
						{
							this.m_camera.SetFormat7Configuration(this.m_sysParam.m_pointGrey.m_parameter._Format, 100f);
						}
					}
					this.m_bIsSetParam = false;
				}
			}
			catch (Exception)
			{
				this.m_bIsSetParam = true;
				if (this.m_bIsAcquire)
				{
					this.m_camera.StartCapture();
				}
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0007DF80 File Offset: 0x0007C180
		private void numUpDown_cameraWBRed_ValueChanged(object sender, EventArgs e)
		{
			uint uiValue = Convert.ToUInt32(this.numUpDown_cameraWBRed.Value);
			this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.valueA = uiValue;
			this.SetParameter(false);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0007DFC0 File Offset: 0x0007C1C0
		private void numUpDown_cameraWBBlue_ValueChanged(object sender, EventArgs e)
		{
			uint uiValue = Convert.ToUInt32(this.numUpDown_cameraWBBlue.Value);
			this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.valueB = uiValue;
			this.SetParameter(false);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0007E000 File Offset: 0x0007C200
		private void numUpDown_cameraGamma_ValueChanged(object sender, EventArgs e)
		{
			float fValue = Convert.ToSingle(this.numUpDown_cameraGamma.Value);
			this.m_sysParam.m_pointGrey.m_parameter._Gamma.absValue = fValue;
			this.SetParameter(false);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0007E040 File Offset: 0x0007C240
		private void numUpDown_cameraGain_ValueChanged(object sender, EventArgs e)
		{
			float fValue = Convert.ToSingle(this.numUpDown_cameraGain.Value);
			this.m_sysParam.m_pointGrey.m_parameter._Gain.absValue = fValue;
			this.SetParameter(false);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0007E080 File Offset: 0x0007C280
		private void numUpDown_cameraBrightness_ValueChanged(object sender, EventArgs e)
		{
			int iValue = Convert.ToInt32(this.numUpDown_cameraBrightness.Value);
			this.m_sysParam.m_pointGrey.m_parameter._Brightness.absValue = (float)iValue;
			this.SetParameter(false);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0007E0C4 File Offset: 0x0007C2C4
		private void ckb_cameraAutoWB_CheckedChanged(object sender, EventArgs e)
		{
			this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance.autoManualMode = this.ckb_cameraAutoWB.Checked;
			this.numUpDown_cameraWBRed.Enabled = !this.ckb_cameraAutoWB.Checked;
			this.numUpDown_cameraWBBlue.Enabled = !this.ckb_cameraAutoWB.Checked;
			this.SetParameter(false);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0007E130 File Offset: 0x0007C330
		private void timer_updateParam_Tick(object sender, EventArgs e)
		{
			if (this.m_bIsAcquire)
			{
				if (this.m_bIsSetParam)
				{
					return;
				}
				this.GetParameterInfo();
				this.m_sysParam.m_pointGrey.m_parameter._Brightness = this.m_camera.GetProperty(PropertyType.Brightness);
				this.m_sysParam.m_pointGrey.m_parameter._AutoExposure = this.m_camera.GetProperty(PropertyType.AutoExposure);
				this.m_sysParam.m_pointGrey.m_parameter._Sharpness = this.m_camera.GetProperty(PropertyType.Sharpness);
				this.m_sysParam.m_pointGrey.m_parameter._WhiteBalance = this.m_camera.GetProperty(PropertyType.WhiteBalance);
				this.m_sysParam.m_pointGrey.m_parameter._Hue = this.m_camera.GetProperty(PropertyType.Hue);
				this.m_sysParam.m_pointGrey.m_parameter._Saturation = this.m_camera.GetProperty(PropertyType.Saturation);
				this.m_sysParam.m_pointGrey.m_parameter._Gamma = this.m_camera.GetProperty(PropertyType.Gamma);
				this.m_sysParam.m_pointGrey.m_parameter._Iris = this.m_camera.GetProperty(PropertyType.Iris);
				this.m_sysParam.m_pointGrey.m_parameter._Focus = this.m_camera.GetProperty(PropertyType.Focus);
				this.m_sysParam.m_pointGrey.m_parameter._Zoom = this.m_camera.GetProperty(PropertyType.Zoom);
				this.m_sysParam.m_pointGrey.m_parameter._Pan = this.m_camera.GetProperty(PropertyType.Pan);
				this.m_sysParam.m_pointGrey.m_parameter._Tilt = this.m_camera.GetProperty(PropertyType.Tilt);
				this.m_sysParam.m_pointGrey.m_parameter._Shutter = this.m_camera.GetProperty(PropertyType.Shutter);
				this.m_sysParam.m_pointGrey.m_parameter._Gain = this.m_camera.GetProperty(PropertyType.Gain);
				this.m_sysParam.m_pointGrey.m_parameter._TriggerMode = this.m_camera.GetProperty(PropertyType.TriggerMode);
				this.m_sysParam.m_pointGrey.m_parameter._TriggerDelay = this.m_camera.GetProperty(PropertyType.TriggerDelay);
				this.m_sysParam.m_pointGrey.m_parameter._FrameRate = this.m_camera.GetProperty(PropertyType.FrameRate);
				this.m_sysParam.m_pointGrey.m_parameter._Temperature = this.m_camera.GetProperty(PropertyType.Temperature);
				this.UpdateParameter();
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0007E3B8 File Offset: 0x0007C5B8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0007E3D8 File Offset: 0x0007C5D8
		private void InitializeComponent()
		{
			this.components = new Container();
			this.panel34 = new Panel();
			this.tile_imageCcdParamDefault = new MetroTile();
			this.tile_imageCcdParamSave = new MetroTile();
			this.panel78 = new Panel();
			this.panel79 = new Panel();
			this.panel80 = new Panel();
			this.panel81 = new Panel();
			this.panel39 = new Panel();
			this.numUpDown_cameraFrameRate = new NumericUpDown();
			this.label1 = new Label();
			this.ckb_cameraMirror = new MetroCheckBox();
			this.panel40 = new Panel();
			this.panel41 = new Panel();
			this.ckb_cameraFlip = new MetroCheckBox();
			this.label19 = new Label();
			this.numUpDown_cameraExposureTime = new NumericUpDown();
			this.label39 = new Label();
			this.panel1 = new Panel();
			this.panel2 = new Panel();
			this.panel3 = new Panel();
			this.panel4 = new Panel();
			this.panel46 = new Panel();
			this.numUpDown_cameraStartX = new NumericUpDown();
			this.panel47 = new Panel();
			this.panel48 = new Panel();
			this.label41 = new Label();
			this.label40 = new Label();
			this.label20 = new Label();
			this.numUpDown_cameraStartY = new NumericUpDown();
			this.panel5 = new Panel();
			this.panel6 = new Panel();
			this.panel7 = new Panel();
			this.panel8 = new Panel();
			this.panel53 = new Panel();
			this.ckb_cameraAutoWB = new MetroCheckBox();
			this.numUpDown_cameraWBBlue = new NumericUpDown();
			this.numUpDown_cameraWBRed = new NumericUpDown();
			this.label72 = new Label();
			this.label71 = new Label();
			this.panel54 = new Panel();
			this.panel55 = new Panel();
			this.label70 = new Label();
			this.numUpDown_cameraGamma = new NumericUpDown();
			this.label44 = new Label();
			this.numUpDown_cameraGain = new NumericUpDown();
			this.label43 = new Label();
			this.numUpDown_cameraBrightness = new NumericUpDown();
			this.label22 = new Label();
			this.panel9 = new Panel();
			this.panel10 = new Panel();
			this.panel11 = new Panel();
			this.panel12 = new Panel();
			this.timer_updateParam = new System.Windows.Forms.Timer(this.components);
			this.panel34.SuspendLayout();
			this.panel79.SuspendLayout();
			this.panel39.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraFrameRate).BeginInit();
			this.panel40.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraExposureTime).BeginInit();
			this.panel2.SuspendLayout();
			this.panel46.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraStartX).BeginInit();
			this.panel47.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraStartY).BeginInit();
			this.panel6.SuspendLayout();
			this.panel53.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraWBBlue).BeginInit();
			((ISupportInitialize)this.numUpDown_cameraWBRed).BeginInit();
			this.panel54.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraGamma).BeginInit();
			((ISupportInitialize)this.numUpDown_cameraGain).BeginInit();
			((ISupportInitialize)this.numUpDown_cameraBrightness).BeginInit();
			this.panel10.SuspendLayout();
			base.SuspendLayout();
			this.panel34.BackColor = Color.Transparent;
			this.panel34.Controls.Add(this.tile_imageCcdParamDefault);
			this.panel34.Controls.Add(this.tile_imageCcdParamSave);
			this.panel34.Dock = DockStyle.Left;
			this.panel34.Location = new Point(0, 0);
			this.panel34.Name = "panel34";
			this.panel34.Padding = new Padding(0, 5, 0, 5);
			this.panel34.Size = new Size(100, 142);
			this.panel34.TabIndex = 40;
			this.tile_imageCcdParamDefault.ActiveControl = null;
			this.tile_imageCcdParamDefault.BackColor = Color.FromArgb(0, 122, 204);
			this.tile_imageCcdParamDefault.Dock = DockStyle.Bottom;
			this.tile_imageCcdParamDefault.ForeColor = Color.White;
			this.tile_imageCcdParamDefault.Location = new Point(0, 77);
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
			this.tile_imageCcdParamSave.Location = new Point(0, 5);
			this.tile_imageCcdParamSave.Name = "tile_imageCcdParamSave";
			this.tile_imageCcdParamSave.Size = new Size(100, 60);
			this.tile_imageCcdParamSave.TabIndex = 38;
			this.tile_imageCcdParamSave.Text = "Save";
			this.tile_imageCcdParamSave.TileTextFontWeight = MetroTileTextWeight.Regular;
			this.tile_imageCcdParamSave.UseCustomBackColor = true;
			this.tile_imageCcdParamSave.UseCustomForeColor = true;
			this.tile_imageCcdParamSave.UseSelectable = true;
			this.tile_imageCcdParamSave.Click += this.tile_imageCcdParamSave_Click;
			this.panel78.BackColor = Color.Transparent;
			this.panel78.Dock = DockStyle.Left;
			this.panel78.Location = new Point(111, 0);
			this.panel78.Name = "panel78";
			this.panel78.Padding = new Padding(0, 5, 0, 5);
			this.panel78.Size = new Size(10, 142);
			this.panel78.TabIndex = 57;
			this.panel79.BackColor = Color.Transparent;
			this.panel79.Controls.Add(this.panel80);
			this.panel79.Dock = DockStyle.Left;
			this.panel79.Location = new Point(110, 0);
			this.panel79.Name = "panel79";
			this.panel79.Padding = new Padding(0, 5, 0, 5);
			this.panel79.Size = new Size(1, 142);
			this.panel79.TabIndex = 56;
			this.panel80.BackColor = Color.DimGray;
			this.panel80.Dock = DockStyle.Fill;
			this.panel80.Location = new Point(0, 5);
			this.panel80.Name = "panel80";
			this.panel80.Padding = new Padding(0, 5, 0, 5);
			this.panel80.Size = new Size(1, 132);
			this.panel80.TabIndex = 3;
			this.panel81.BackColor = Color.Transparent;
			this.panel81.Dock = DockStyle.Left;
			this.panel81.Location = new Point(100, 0);
			this.panel81.Name = "panel81";
			this.panel81.Padding = new Padding(0, 5, 0, 5);
			this.panel81.Size = new Size(10, 142);
			this.panel81.TabIndex = 55;
			this.panel39.BackColor = Color.Transparent;
			this.panel39.Controls.Add(this.numUpDown_cameraFrameRate);
			this.panel39.Controls.Add(this.label1);
			this.panel39.Controls.Add(this.ckb_cameraMirror);
			this.panel39.Controls.Add(this.panel40);
			this.panel39.Controls.Add(this.ckb_cameraFlip);
			this.panel39.Controls.Add(this.label19);
			this.panel39.Controls.Add(this.numUpDown_cameraExposureTime);
			this.panel39.Controls.Add(this.label39);
			this.panel39.Dock = DockStyle.Left;
			this.panel39.Location = new Point(121, 0);
			this.panel39.Name = "panel39";
			this.panel39.Padding = new Padding(0, 5, 0, 5);
			this.panel39.Size = new Size(215, 142);
			this.panel39.TabIndex = 58;
			this.numUpDown_cameraFrameRate.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraFrameRate.DecimalPlaces = 1;
			this.numUpDown_cameraFrameRate.ForeColor = Color.White;
			this.numUpDown_cameraFrameRate.Location = new Point(138, 74);
			this.numUpDown_cameraFrameRate.Margin = new Padding(3, 4, 3, 4);
			NumericUpDown numericUpDown = this.numUpDown_cameraFrameRate;
			int[] array = new int[4];
			array[0] = 750;
			numericUpDown.Maximum = new decimal(array);
			NumericUpDown numericUpDown2 = this.numUpDown_cameraFrameRate;
			int[] array2 = new int[4];
			array2[0] = 1;
			numericUpDown2.Minimum = new decimal(array2);
			this.numUpDown_cameraFrameRate.Name = "numUpDown_cameraFrameRate";
			this.numUpDown_cameraFrameRate.Size = new Size(68, 25);
			this.numUpDown_cameraFrameRate.TabIndex = 44;
			this.numUpDown_cameraFrameRate.TextAlign = HorizontalAlignment.Right;
			NumericUpDown numericUpDown3 = this.numUpDown_cameraFrameRate;
			int[] array3 = new int[4];
			array3[0] = 1;
			numericUpDown3.Value = new decimal(array3);
			this.numUpDown_cameraFrameRate.ValueChanged += this.numUpDown_cameraFrameRate_ValueChanged;
			this.label1.AutoSize = true;
			this.label1.BackColor = Color.Transparent;
			this.label1.ForeColor = Color.White;
			this.label1.Location = new Point(6, 76);
			this.label1.Name = "label1";
			this.label1.Size = new Size(75, 17);
			this.label1.TabIndex = 45;
			this.label1.Text = "Frame Rate";
			this.ckb_cameraMirror.AutoSize = true;
			this.ckb_cameraMirror.BackColor = Color.Transparent;
			this.ckb_cameraMirror.ForeColor = Color.White;
			this.ckb_cameraMirror.Location = new Point(106, 111);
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
			this.panel40.Location = new Point(0, 30);
			this.panel40.Name = "panel40";
			this.panel40.Padding = new Padding(5, 0, 5, 0);
			this.panel40.Size = new Size(215, 1);
			this.panel40.TabIndex = 31;
			this.panel41.BackColor = Color.DimGray;
			this.panel41.Dock = DockStyle.Fill;
			this.panel41.Location = new Point(5, 0);
			this.panel41.Name = "panel41";
			this.panel41.Size = new Size(205, 1);
			this.panel41.TabIndex = 3;
			this.ckb_cameraFlip.AutoSize = true;
			this.ckb_cameraFlip.BackColor = Color.Transparent;
			this.ckb_cameraFlip.ForeColor = Color.White;
			this.ckb_cameraFlip.Location = new Point(9, 111);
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
			this.label19.Location = new Point(0, 5);
			this.label19.Name = "label19";
			this.label19.Size = new Size(215, 25);
			this.label19.TabIndex = 30;
			this.label19.Text = " Camera Setting";
			this.label19.TextAlign = ContentAlignment.MiddleLeft;
			this.numUpDown_cameraExposureTime.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraExposureTime.DecimalPlaces = 1;
			this.numUpDown_cameraExposureTime.ForeColor = Color.White;
			this.numUpDown_cameraExposureTime.Location = new Point(138, 41);
			this.numUpDown_cameraExposureTime.Margin = new Padding(3, 4, 3, 4);
			NumericUpDown numericUpDown4 = this.numUpDown_cameraExposureTime;
			int[] array4 = new int[4];
			array4[0] = 750;
			numericUpDown4.Maximum = new decimal(array4);
			NumericUpDown numericUpDown5 = this.numUpDown_cameraExposureTime;
			int[] array5 = new int[4];
			array5[0] = 1;
			numericUpDown5.Minimum = new decimal(array5);
			this.numUpDown_cameraExposureTime.Name = "numUpDown_cameraExposureTime";
			this.numUpDown_cameraExposureTime.Size = new Size(68, 25);
			this.numUpDown_cameraExposureTime.TabIndex = 36;
			this.numUpDown_cameraExposureTime.TextAlign = HorizontalAlignment.Right;
			NumericUpDown numericUpDown6 = this.numUpDown_cameraExposureTime;
			int[] array6 = new int[4];
			array6[0] = 1;
			numericUpDown6.Value = new decimal(array6);
			this.numUpDown_cameraExposureTime.ValueChanged += this.numUpDown_cameraExposureTime_ValueChanged;
			this.label39.AutoSize = true;
			this.label39.BackColor = Color.Transparent;
			this.label39.ForeColor = Color.White;
			this.label39.Location = new Point(6, 43);
			this.label39.Name = "label39";
			this.label39.Size = new Size(110, 17);
			this.label39.TabIndex = 37;
			this.label39.Text = "Shutter Time (㎳)";
			this.panel1.BackColor = Color.Transparent;
			this.panel1.Dock = DockStyle.Left;
			this.panel1.Location = new Point(347, 0);
			this.panel1.Name = "panel1";
			this.panel1.Padding = new Padding(0, 5, 0, 5);
			this.panel1.Size = new Size(10, 142);
			this.panel1.TabIndex = 61;
			this.panel2.BackColor = Color.Transparent;
			this.panel2.Controls.Add(this.panel3);
			this.panel2.Dock = DockStyle.Left;
			this.panel2.Location = new Point(346, 0);
			this.panel2.Name = "panel2";
			this.panel2.Padding = new Padding(0, 5, 0, 5);
			this.panel2.Size = new Size(1, 142);
			this.panel2.TabIndex = 60;
			this.panel3.BackColor = Color.DimGray;
			this.panel3.Dock = DockStyle.Fill;
			this.panel3.Location = new Point(0, 5);
			this.panel3.Name = "panel3";
			this.panel3.Padding = new Padding(0, 5, 0, 5);
			this.panel3.Size = new Size(1, 132);
			this.panel3.TabIndex = 3;
			this.panel4.BackColor = Color.Transparent;
			this.panel4.Dock = DockStyle.Left;
			this.panel4.Location = new Point(336, 0);
			this.panel4.Name = "panel4";
			this.panel4.Padding = new Padding(0, 5, 0, 5);
			this.panel4.Size = new Size(10, 142);
			this.panel4.TabIndex = 59;
			this.panel46.BackColor = Color.Transparent;
			this.panel46.Controls.Add(this.numUpDown_cameraStartX);
			this.panel46.Controls.Add(this.panel47);
			this.panel46.Controls.Add(this.label41);
			this.panel46.Controls.Add(this.label40);
			this.panel46.Controls.Add(this.label20);
			this.panel46.Controls.Add(this.numUpDown_cameraStartY);
			this.panel46.Dock = DockStyle.Left;
			this.panel46.Location = new Point(357, 0);
			this.panel46.Name = "panel46";
			this.panel46.Padding = new Padding(0, 5, 0, 5);
			this.panel46.Size = new Size(135, 142);
			this.panel46.TabIndex = 62;
			this.numUpDown_cameraStartX.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraStartX.ForeColor = Color.White;
			this.numUpDown_cameraStartX.Location = new Point(60, 41);
			this.numUpDown_cameraStartX.Margin = new Padding(3, 4, 3, 4);
			this.numUpDown_cameraStartX.Name = "numUpDown_cameraStartX";
			this.numUpDown_cameraStartX.Size = new Size(68, 25);
			this.numUpDown_cameraStartX.TabIndex = 15;
			this.numUpDown_cameraStartX.TextAlign = HorizontalAlignment.Right;
			this.numUpDown_cameraStartX.ValueChanged += this.numUpDown_cameraStartX_ValueChanged;
			this.panel47.BackColor = Color.Transparent;
			this.panel47.Controls.Add(this.panel48);
			this.panel47.Dock = DockStyle.Top;
			this.panel47.Location = new Point(0, 30);
			this.panel47.Name = "panel47";
			this.panel47.Padding = new Padding(5, 0, 5, 0);
			this.panel47.Size = new Size(135, 1);
			this.panel47.TabIndex = 31;
			this.panel48.BackColor = Color.DimGray;
			this.panel48.Dock = DockStyle.Fill;
			this.panel48.Location = new Point(5, 0);
			this.panel48.Name = "panel48";
			this.panel48.Size = new Size(125, 1);
			this.panel48.TabIndex = 3;
			this.label41.AutoSize = true;
			this.label41.BackColor = Color.Transparent;
			this.label41.ForeColor = Color.White;
			this.label41.Location = new Point(6, 43);
			this.label41.Name = "label41";
			this.label41.Size = new Size(48, 17);
			this.label41.TabIndex = 16;
			this.label41.Text = "Start X";
			this.label40.AutoSize = true;
			this.label40.BackColor = Color.Transparent;
			this.label40.ForeColor = Color.White;
			this.label40.Location = new Point(6, 76);
			this.label40.Name = "label40";
			this.label40.Size = new Size(47, 17);
			this.label40.TabIndex = 17;
			this.label40.Text = "Start Y";
			this.label20.BackColor = Color.Transparent;
			this.label20.Dock = DockStyle.Top;
			this.label20.ForeColor = Color.White;
			this.label20.Location = new Point(0, 5);
			this.label20.Name = "label20";
			this.label20.Size = new Size(135, 25);
			this.label20.TabIndex = 30;
			this.label20.Text = " ROI Setting";
			this.label20.TextAlign = ContentAlignment.MiddleLeft;
			this.numUpDown_cameraStartY.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraStartY.ForeColor = Color.White;
			this.numUpDown_cameraStartY.Location = new Point(60, 74);
			this.numUpDown_cameraStartY.Margin = new Padding(3, 4, 3, 4);
			this.numUpDown_cameraStartY.Name = "numUpDown_cameraStartY";
			this.numUpDown_cameraStartY.Size = new Size(68, 25);
			this.numUpDown_cameraStartY.TabIndex = 18;
			this.numUpDown_cameraStartY.TextAlign = HorizontalAlignment.Right;
			this.numUpDown_cameraStartY.ValueChanged += this.numUpDown_cameraStartY_ValueChanged;
			this.panel5.BackColor = Color.Transparent;
			this.panel5.Dock = DockStyle.Left;
			this.panel5.Location = new Point(503, 0);
			this.panel5.Name = "panel5";
			this.panel5.Padding = new Padding(0, 5, 0, 5);
			this.panel5.Size = new Size(10, 142);
			this.panel5.TabIndex = 65;
			this.panel6.BackColor = Color.Transparent;
			this.panel6.Controls.Add(this.panel7);
			this.panel6.Dock = DockStyle.Left;
			this.panel6.Location = new Point(502, 0);
			this.panel6.Name = "panel6";
			this.panel6.Padding = new Padding(0, 5, 0, 5);
			this.panel6.Size = new Size(1, 142);
			this.panel6.TabIndex = 64;
			this.panel7.BackColor = Color.DimGray;
			this.panel7.Dock = DockStyle.Fill;
			this.panel7.Location = new Point(0, 5);
			this.panel7.Name = "panel7";
			this.panel7.Padding = new Padding(0, 5, 0, 5);
			this.panel7.Size = new Size(1, 132);
			this.panel7.TabIndex = 3;
			this.panel8.BackColor = Color.Transparent;
			this.panel8.Dock = DockStyle.Left;
			this.panel8.Location = new Point(492, 0);
			this.panel8.Name = "panel8";
			this.panel8.Padding = new Padding(0, 5, 0, 5);
			this.panel8.Size = new Size(10, 142);
			this.panel8.TabIndex = 63;
			this.panel53.BackColor = Color.Transparent;
			this.panel53.Controls.Add(this.ckb_cameraAutoWB);
			this.panel53.Controls.Add(this.numUpDown_cameraWBBlue);
			this.panel53.Controls.Add(this.numUpDown_cameraWBRed);
			this.panel53.Controls.Add(this.label72);
			this.panel53.Controls.Add(this.label71);
			this.panel53.Controls.Add(this.panel54);
			this.panel53.Controls.Add(this.label70);
			this.panel53.Controls.Add(this.numUpDown_cameraGamma);
			this.panel53.Controls.Add(this.label44);
			this.panel53.Controls.Add(this.numUpDown_cameraGain);
			this.panel53.Controls.Add(this.label43);
			this.panel53.Controls.Add(this.numUpDown_cameraBrightness);
			this.panel53.Controls.Add(this.label22);
			this.panel53.Dock = DockStyle.Left;
			this.panel53.Location = new Point(513, 0);
			this.panel53.Name = "panel53";
			this.panel53.Padding = new Padding(0, 5, 0, 5);
			this.panel53.Size = new Size(342, 142);
			this.panel53.TabIndex = 66;
			this.ckb_cameraAutoWB.AutoSize = true;
			this.ckb_cameraAutoWB.BackColor = Color.Transparent;
			this.ckb_cameraAutoWB.Checked = true;
			this.ckb_cameraAutoWB.CheckState = CheckState.Checked;
			this.ckb_cameraAutoWB.ForeColor = Color.White;
			this.ckb_cameraAutoWB.Location = new Point(9, 111);
			this.ckb_cameraAutoWB.Name = "ckb_cameraAutoWB";
			this.ckb_cameraAutoWB.Size = new Size(127, 15);
			this.ckb_cameraAutoWB.TabIndex = 42;
			this.ckb_cameraAutoWB.Text = "Auto White Balance";
			this.ckb_cameraAutoWB.Theme = MetroThemeStyle.Dark;
			this.ckb_cameraAutoWB.UseCustomForeColor = true;
			this.ckb_cameraAutoWB.UseSelectable = true;
			this.ckb_cameraAutoWB.CheckedChanged += this.ckb_cameraAutoWB_CheckedChanged;
			this.numUpDown_cameraWBBlue.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraWBBlue.ForeColor = Color.White;
			this.numUpDown_cameraWBBlue.Location = new Point(139, 73);
			this.numUpDown_cameraWBBlue.Margin = new Padding(3, 4, 3, 4);
			this.numUpDown_cameraWBBlue.Name = "numUpDown_cameraWBBlue";
			this.numUpDown_cameraWBBlue.Size = new Size(50, 25);
			this.numUpDown_cameraWBBlue.TabIndex = 33;
			this.numUpDown_cameraWBBlue.TextAlign = HorizontalAlignment.Right;
			this.numUpDown_cameraWBBlue.ValueChanged += this.numUpDown_cameraWBBlue_ValueChanged;
			this.numUpDown_cameraWBRed.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraWBRed.ForeColor = Color.White;
			this.numUpDown_cameraWBRed.Location = new Point(139, 40);
			this.numUpDown_cameraWBRed.Margin = new Padding(3, 4, 3, 4);
			this.numUpDown_cameraWBRed.Name = "numUpDown_cameraWBRed";
			this.numUpDown_cameraWBRed.Size = new Size(50, 25);
			this.numUpDown_cameraWBRed.TabIndex = 32;
			this.numUpDown_cameraWBRed.TextAlign = HorizontalAlignment.Right;
			this.numUpDown_cameraWBRed.ValueChanged += this.numUpDown_cameraWBRed_ValueChanged;
			this.label72.AutoSize = true;
			this.label72.BackColor = Color.Transparent;
			this.label72.ForeColor = Color.White;
			this.label72.Location = new Point(204, 108);
			this.label72.Name = "label72";
			this.label72.Size = new Size(71, 17);
			this.label72.TabIndex = 31;
			this.label72.Text = "Brightness";
			this.label71.AutoSize = true;
			this.label71.BackColor = Color.Transparent;
			this.label71.ForeColor = Color.White;
			this.label71.Location = new Point(204, 75);
			this.label71.Name = "label71";
			this.label71.Size = new Size(35, 17);
			this.label71.TabIndex = 30;
			this.label71.Text = "Gain";
			this.panel54.BackColor = Color.Transparent;
			this.panel54.Controls.Add(this.panel55);
			this.panel54.Dock = DockStyle.Top;
			this.panel54.Location = new Point(0, 30);
			this.panel54.Name = "panel54";
			this.panel54.Padding = new Padding(5, 0, 5, 0);
			this.panel54.Size = new Size(342, 1);
			this.panel54.TabIndex = 31;
			this.panel55.BackColor = Color.DimGray;
			this.panel55.Dock = DockStyle.Fill;
			this.panel55.Location = new Point(5, 0);
			this.panel55.Name = "panel55";
			this.panel55.Size = new Size(332, 1);
			this.panel55.TabIndex = 3;
			this.label70.AutoSize = true;
			this.label70.BackColor = Color.Transparent;
			this.label70.ForeColor = Color.White;
			this.label70.Location = new Point(204, 42);
			this.label70.Name = "label70";
			this.label70.Size = new Size(53, 17);
			this.label70.TabIndex = 29;
			this.label70.Text = "Gamma";
			this.numUpDown_cameraGamma.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraGamma.DecimalPlaces = 1;
			this.numUpDown_cameraGamma.ForeColor = Color.White;
			this.numUpDown_cameraGamma.Increment = new decimal(new int[]
			{
				1,
				0,
				0,
				65536
			});
			this.numUpDown_cameraGamma.Location = new Point(281, 40);
			this.numUpDown_cameraGamma.Margin = new Padding(3, 4, 3, 4);
			this.numUpDown_cameraGamma.Maximum = new decimal(new int[]
			{
				25,
				0,
				0,
				65536
			});
			this.numUpDown_cameraGamma.Name = "numUpDown_cameraGamma";
			this.numUpDown_cameraGamma.Size = new Size(50, 25);
			this.numUpDown_cameraGamma.TabIndex = 26;
			this.numUpDown_cameraGamma.TextAlign = HorizontalAlignment.Right;
			this.numUpDown_cameraGamma.ValueChanged += this.numUpDown_cameraGamma_ValueChanged;
			this.label44.AutoSize = true;
			this.label44.BackColor = Color.Transparent;
			this.label44.ForeColor = Color.Crimson;
			this.label44.Location = new Point(6, 43);
			this.label44.Name = "label44";
			this.label44.Size = new Size(124, 17);
			this.label44.TabIndex = 23;
			this.label44.Text = "White Balance(Red)";
			this.numUpDown_cameraGain.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraGain.DecimalPlaces = 1;
			this.numUpDown_cameraGain.ForeColor = Color.White;
			this.numUpDown_cameraGain.Location = new Point(281, 73);
			this.numUpDown_cameraGain.Margin = new Padding(3, 4, 3, 4);
			this.numUpDown_cameraGain.Name = "numUpDown_cameraGain";
			this.numUpDown_cameraGain.Size = new Size(50, 25);
			this.numUpDown_cameraGain.TabIndex = 27;
			this.numUpDown_cameraGain.TextAlign = HorizontalAlignment.Right;
			this.numUpDown_cameraGain.ValueChanged += this.numUpDown_cameraGain_ValueChanged;
			this.label43.AutoSize = true;
			this.label43.BackColor = Color.Transparent;
			this.label43.ForeColor = Color.DodgerBlue;
			this.label43.Location = new Point(6, 76);
			this.label43.Name = "label43";
			this.label43.Size = new Size(127, 17);
			this.label43.TabIndex = 25;
			this.label43.Text = "White Balance(Blue)";
			this.numUpDown_cameraBrightness.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraBrightness.ForeColor = Color.White;
			this.numUpDown_cameraBrightness.Location = new Point(281, 106);
			this.numUpDown_cameraBrightness.Margin = new Padding(3, 4, 3, 4);
			this.numUpDown_cameraBrightness.Name = "numUpDown_cameraBrightness";
			this.numUpDown_cameraBrightness.Size = new Size(50, 25);
			this.numUpDown_cameraBrightness.TabIndex = 28;
			this.numUpDown_cameraBrightness.TextAlign = HorizontalAlignment.Right;
			this.numUpDown_cameraBrightness.ValueChanged += this.numUpDown_cameraBrightness_ValueChanged;
			this.label22.BackColor = Color.Transparent;
			this.label22.Dock = DockStyle.Top;
			this.label22.ForeColor = Color.White;
			this.label22.Location = new Point(0, 5);
			this.label22.Name = "label22";
			this.label22.Size = new Size(342, 25);
			this.label22.TabIndex = 30;
			this.label22.Text = " Image Setting";
			this.label22.TextAlign = ContentAlignment.MiddleLeft;
			this.panel9.BackColor = Color.Transparent;
			this.panel9.Dock = DockStyle.Left;
			this.panel9.Location = new Point(866, 0);
			this.panel9.Name = "panel9";
			this.panel9.Padding = new Padding(0, 5, 0, 5);
			this.panel9.Size = new Size(10, 142);
			this.panel9.TabIndex = 69;
			this.panel10.BackColor = Color.Transparent;
			this.panel10.Controls.Add(this.panel11);
			this.panel10.Dock = DockStyle.Left;
			this.panel10.Location = new Point(865, 0);
			this.panel10.Name = "panel10";
			this.panel10.Padding = new Padding(0, 5, 0, 5);
			this.panel10.Size = new Size(1, 142);
			this.panel10.TabIndex = 68;
			this.panel11.BackColor = Color.DimGray;
			this.panel11.Dock = DockStyle.Fill;
			this.panel11.Location = new Point(0, 5);
			this.panel11.Name = "panel11";
			this.panel11.Padding = new Padding(0, 5, 0, 5);
			this.panel11.Size = new Size(1, 132);
			this.panel11.TabIndex = 3;
			this.panel12.BackColor = Color.Transparent;
			this.panel12.Dock = DockStyle.Left;
			this.panel12.Location = new Point(855, 0);
			this.panel12.Name = "panel12";
			this.panel12.Padding = new Padding(0, 5, 0, 5);
			this.panel12.Size = new Size(10, 142);
			this.panel12.TabIndex = 67;
			this.timer_updateParam.Interval = 500;
			this.timer_updateParam.Tick += this.timer_updateParam_Tick;
			base.AutoScaleDimensions = new SizeF(7f, 17f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.FromArgb(17, 17, 17);
			base.Controls.Add(this.panel9);
			base.Controls.Add(this.panel10);
			base.Controls.Add(this.panel12);
			base.Controls.Add(this.panel53);
			base.Controls.Add(this.panel5);
			base.Controls.Add(this.panel6);
			base.Controls.Add(this.panel8);
			base.Controls.Add(this.panel46);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel4);
			base.Controls.Add(this.panel39);
			base.Controls.Add(this.panel78);
			base.Controls.Add(this.panel79);
			base.Controls.Add(this.panel81);
			base.Controls.Add(this.panel34);
			this.Font = new Font("맑은 고딕", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 129);
			base.Margin = new Padding(3, 4, 3, 4);
			base.Name = "PointGreyCCDControl";
			base.Size = new Size(1908, 142);
			this.panel34.ResumeLayout(false);
			this.panel79.ResumeLayout(false);
			this.panel39.ResumeLayout(false);
			this.panel39.PerformLayout();
			((ISupportInitialize)this.numUpDown_cameraFrameRate).EndInit();
			this.panel40.ResumeLayout(false);
			((ISupportInitialize)this.numUpDown_cameraExposureTime).EndInit();
			this.panel2.ResumeLayout(false);
			this.panel46.ResumeLayout(false);
			this.panel46.PerformLayout();
			((ISupportInitialize)this.numUpDown_cameraStartX).EndInit();
			this.panel47.ResumeLayout(false);
			((ISupportInitialize)this.numUpDown_cameraStartY).EndInit();
			this.panel6.ResumeLayout(false);
			this.panel53.ResumeLayout(false);
			this.panel53.PerformLayout();
			((ISupportInitialize)this.numUpDown_cameraWBBlue).EndInit();
			((ISupportInitialize)this.numUpDown_cameraWBRed).EndInit();
			this.panel54.ResumeLayout(false);
			((ISupportInitialize)this.numUpDown_cameraGamma).EndInit();
			((ISupportInitialize)this.numUpDown_cameraGain).EndInit();
			((ISupportInitialize)this.numUpDown_cameraBrightness).EndInit();
			this.panel10.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0400054B RID: 1355
		private MainForm m_mainForm;

		// Token: 0x0400054C RID: 1356
		private ManagedBusManager m_busManager;

		// Token: 0x0400054D RID: 1357
		private ManagedPGRGuid m_pgrGuid;

		// Token: 0x0400054E RID: 1358
		private ManagedCamera m_camera;

		// Token: 0x0400054F RID: 1359
		private CameraInfo m_cameraInfo;

		// Token: 0x04000550 RID: 1360
		private EmbeddedImageInfo m_embeddedImageInfo;

		// Token: 0x04000551 RID: 1361
		private ManagedImage m_rawImage;

		// Token: 0x04000552 RID: 1362
		private ManagedImage m_cvtImage;

		// Token: 0x04000553 RID: 1363
		private ImageEventCallback m_imageEventCallback;

		// Token: 0x04000554 RID: 1364
		private SysParam m_sysParam;

		// Token: 0x04000555 RID: 1365
		private Thread m_threadAcquire;

		// Token: 0x04000556 RID: 1366
		private bool m_bIsAcquire;

		// Token: 0x04000557 RID: 1367
		private bool m_bIsAcqDone;

		// Token: 0x04000558 RID: 1368
		private bool m_bIsSetParam;

		// Token: 0x04000559 RID: 1369
		private string m_strErrorMsg;

		// Token: 0x0400055A RID: 1370
		private IContainer components;

		// Token: 0x0400055B RID: 1371
		private Panel panel34;

		// Token: 0x0400055C RID: 1372
		private MetroTile tile_imageCcdParamDefault;

		// Token: 0x0400055D RID: 1373
		private MetroTile tile_imageCcdParamSave;

		// Token: 0x0400055E RID: 1374
		private Panel panel78;

		// Token: 0x0400055F RID: 1375
		private Panel panel79;

		// Token: 0x04000560 RID: 1376
		private Panel panel80;

		// Token: 0x04000561 RID: 1377
		private Panel panel81;

		// Token: 0x04000562 RID: 1378
		private Panel panel39;

		// Token: 0x04000563 RID: 1379
		private MetroCheckBox ckb_cameraMirror;

		// Token: 0x04000564 RID: 1380
		private Panel panel40;

		// Token: 0x04000565 RID: 1381
		private Panel panel41;

		// Token: 0x04000566 RID: 1382
		private MetroCheckBox ckb_cameraFlip;

		// Token: 0x04000567 RID: 1383
		private Label label19;

		// Token: 0x04000568 RID: 1384
		private NumericUpDown numUpDown_cameraExposureTime;

		// Token: 0x04000569 RID: 1385
		private Label label39;

		// Token: 0x0400056A RID: 1386
		private Panel panel1;

		// Token: 0x0400056B RID: 1387
		private Panel panel2;

		// Token: 0x0400056C RID: 1388
		private Panel panel3;

		// Token: 0x0400056D RID: 1389
		private Panel panel4;

		// Token: 0x0400056E RID: 1390
		private Panel panel46;

		// Token: 0x0400056F RID: 1391
		private NumericUpDown numUpDown_cameraStartX;

		// Token: 0x04000570 RID: 1392
		private Panel panel47;

		// Token: 0x04000571 RID: 1393
		private Panel panel48;

		// Token: 0x04000572 RID: 1394
		private Label label41;

		// Token: 0x04000573 RID: 1395
		private Label label40;

		// Token: 0x04000574 RID: 1396
		private Label label20;

		// Token: 0x04000575 RID: 1397
		private NumericUpDown numUpDown_cameraStartY;

		// Token: 0x04000576 RID: 1398
		private Panel panel5;

		// Token: 0x04000577 RID: 1399
		private Panel panel6;

		// Token: 0x04000578 RID: 1400
		private Panel panel7;

		// Token: 0x04000579 RID: 1401
		private Panel panel8;

		// Token: 0x0400057A RID: 1402
		private Panel panel53;

		// Token: 0x0400057B RID: 1403
		private Label label72;

		// Token: 0x0400057C RID: 1404
		private Label label71;

		// Token: 0x0400057D RID: 1405
		private Panel panel54;

		// Token: 0x0400057E RID: 1406
		private Panel panel55;

		// Token: 0x0400057F RID: 1407
		private Label label70;

		// Token: 0x04000580 RID: 1408
		private NumericUpDown numUpDown_cameraGamma;

		// Token: 0x04000581 RID: 1409
		private Label label44;

		// Token: 0x04000582 RID: 1410
		private NumericUpDown numUpDown_cameraGain;

		// Token: 0x04000583 RID: 1411
		private Label label43;

		// Token: 0x04000584 RID: 1412
		private NumericUpDown numUpDown_cameraBrightness;

		// Token: 0x04000585 RID: 1413
		private Label label22;

		// Token: 0x04000586 RID: 1414
		private Panel panel9;

		// Token: 0x04000587 RID: 1415
		private Panel panel10;

		// Token: 0x04000588 RID: 1416
		private Panel panel11;

		// Token: 0x04000589 RID: 1417
		private Panel panel12;

		// Token: 0x0400058A RID: 1418
		private NumericUpDown numUpDown_cameraWBBlue;

		// Token: 0x0400058B RID: 1419
		private NumericUpDown numUpDown_cameraWBRed;

		// Token: 0x0400058C RID: 1420
		private MetroCheckBox ckb_cameraAutoWB;

		// Token: 0x0400058D RID: 1421
		private System.Windows.Forms.Timer timer_updateParam;

		// Token: 0x0400058E RID: 1422
		private NumericUpDown numUpDown_cameraFrameRate;

		// Token: 0x0400058F RID: 1423
		private Label label1;
	}
}

using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using MetroFramework;
using MetroFramework.Controls;

namespace RAON_Spec
{
	// Token: 0x0200000F RID: 15
	public class MightexCCDControl : UserControl
	{
		// Token: 0x06000386 RID: 902
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_InitDevice")]
		private static extern int BufInitDevice();

		// Token: 0x06000387 RID: 903
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_UnInitDevice")]
		private static extern int BufUnInitDevice();

		// Token: 0x06000388 RID: 904
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_GetModuleNoSerialNo")]
		private static extern int BufGetModuleNoSerialNo(int deviceID, StringBuilder moduleNo, StringBuilder serialNo);

		// Token: 0x06000389 RID: 905
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_AddDeviceToWorkingSet")]
		private static extern uint BufAddDeviceToWorkingSet(int deviceID);

		// Token: 0x0600038A RID: 906
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_RemoveDeviceFromWorkingSet")]
		private static extern uint BufRemoveDeviceFromWorkingSet(int deviceID);

		// Token: 0x0600038B RID: 907
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_StartCameraEngine")]
		private static extern int BufStartCameraEngine(IntPtr parentHandle, uint cameraBitOption);

		// Token: 0x0600038C RID: 908
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_StopCameraEngine")]
		private static extern int BufStopCameraEngine();

		// Token: 0x0600038D RID: 909
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_SetCameraWorkMode")]
		private static extern int BufSetCameraWorkMode(int deviceID, int WorkMode);

		// Token: 0x0600038E RID: 910
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_ShowFactoryControlPanel")]
		private static extern int BufShowFactoryControlPanel(int deviceID, string password);

		// Token: 0x0600038F RID: 911
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_HideFactoryControlPanel")]
		private static extern int BufHideFrameControlPanel();

		// Token: 0x06000390 RID: 912
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_StartFrameGrab")]
		private static extern int BufStartFrameGrab(int totalFrames);

		// Token: 0x06000391 RID: 913
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_StopFrameGrab")]
		private static extern int BufStopFrameGrab();

		// Token: 0x06000392 RID: 914
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_SetResolution")]
		private static extern int BufSetResolution(int deviceID, int resolution, int bin, int bufferCnt);

		// Token: 0x06000393 RID: 915
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_SetCustomizedResolution")]
		private static extern int BufSetCustomizedResolution(int deviceID, int rowSize, int columnSize, int bin, int bufferCnt);

		// Token: 0x06000394 RID: 916
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_SetXYStart")]
		private static extern int BufSetStartPosition(int deviceID, int xStart, int yStart);

		// Token: 0x06000395 RID: 917
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_SetGains")]
		private static extern int BufSetGains(int deviceID, int redGain, int greenGain, int blueGain);

		// Token: 0x06000396 RID: 918
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_SetExposureTime")]
		private static extern int BufSetExposureTime(int deviceID, int exposureTime);

		// Token: 0x06000397 RID: 919
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_SetGamma")]
		private static extern int BufSetGamma(int gamma, int contrast, int brightness, int sharpLevel);

		// Token: 0x06000398 RID: 920
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_SetBWMode")]
		private static extern int BufSetBWMode(int bWMode, int hMirror, int vFlip);

		// Token: 0x06000399 RID: 921
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_InstallFrameHooker")]
		private static extern int BufInstallFrameHooker(int FrameType, Delegate FrameCallBack);

		// Token: 0x0600039A RID: 922
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_InstallUSBDeviceHooker")]
		private static extern int BufInstallUSBDeviceHooker(Delegate USBDeviceCallBack);

		// Token: 0x0600039B RID: 923
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_SetGPIOConfig")]
		private static extern int BufSetGPIOConfig(int deviceID, byte configByte);

		// Token: 0x0600039C RID: 924
		[DllImport("BUF_USBCamera_SDK_Stdcall.dll", CallingConvention = CallingConvention.StdCall, EntryPoint = "BUFUSB_SetGPIOInOut")]
		private static extern int BufSetGPIOInOut(int deviceID, byte outputByte, out byte InByte);

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00075E5E File Offset: 0x0007405E
		public int MaxX
		{
			get
			{
				return this.m_iMaxX;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00075E66 File Offset: 0x00074066
		public int MaxY
		{
			get
			{
				return this.m_iMaxY;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00075E6E File Offset: 0x0007406E
		public int PixelDepth
		{
			get
			{
				return this.m_iPixelDepthBits;
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00075E78 File Offset: 0x00074078
		public MightexCCDControl(MainForm mainForm, SysParam sysParam)
		{
			this.InitializeComponent();
			this.m_mainForm = mainForm;
			this.m_sysParam = sysParam;
			this.frameDelegate = new MightexCCDControl.FrameCallbackDelegate(this.GrabbingFrameCallback);
			this.DeviceDelegate = new MightexCCDControl.DeviceCallbackDelegate(this.DeviceCallback);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00075ED4 File Offset: 0x000740D4
		public void SetParameter()
		{
			this.SetResolution(this.m_sysParam.m_mightex.m_resolution, 1);
			this.SetGain(this.m_sysParam.m_mightex.m_imgControl._redGain, this.m_sysParam.m_mightex.m_imgControl._greenGain, this.m_sysParam.m_mightex.m_imgControl._blueGain);
			this.SetStartPosition(this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartX, this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartY);
			this.SetExposureTime(this.m_sysParam.m_mightex.m_imgControl._exposureTime);
			this.SetShowMode(false, Convert.ToBoolean(this.m_sysParam.m_mightex.m_imgControl._horzMirror), Convert.ToBoolean(this.m_sysParam.m_mightex.m_imgControl._vertFlip));
			this.SetGammaValue(this.m_sysParam.m_mightex.m_imgControl._gamma, this.m_sysParam.m_mightex.m_imgControl._contrast, this.m_sysParam.m_mightex.m_imgControl._bright, SysParam.Mightex.SHARPNESS_LEV.NORMAL);
			this.numUpDown_cameraExposureTime.Value = this.GetExpTime() / 1000;
			this.numUpDown_cameraStartX.Minimum = 0m;
			this.numUpDown_cameraStartX.Maximum = 2048 - this.MaxX;
			this.numUpDown_cameraStartY.Minimum = 0m;
			this.numUpDown_cameraStartY.Maximum = 1536 - this.MaxY;
			this.numUpDown_cameraStartX.ValueChanged -= this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged -= this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraStartX.Value = this.GetXstart();
			this.numUpDown_cameraStartY.Value = this.GetYstart();
			this.numUpDown_cameraStartX.ValueChanged += this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged += this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraGainR.Value = this.GetRedGain();
			this.numUpDown_cameraGainG.Value = this.GetGreenGain();
			this.numUpDown_cameraGainB.Value = this.GetBlueGain();
			this.numUpDown_cameraGamma.ValueChanged -= this.numUpDown_cameraGamma_ValueChanged;
			this.numUpDown_cameraContrast.ValueChanged -= this.numUpDown_cameraContrast_ValueChanged;
			this.numUpDown_cameraBrightness.ValueChanged -= this.numUpDown_cameraBrightness_ValueChanged;
			this.numUpDown_cameraGamma.Value = (decimal)((double)this.GetGamma() / 10.0);
			this.numUpDown_cameraContrast.Value = this.GetContrast();
			this.numUpDown_cameraBrightness.Value = this.GetBrightness();
			this.numUpDown_cameraGamma.ValueChanged += this.numUpDown_cameraGamma_ValueChanged;
			this.numUpDown_cameraContrast.ValueChanged += this.numUpDown_cameraContrast_ValueChanged;
			this.numUpDown_cameraBrightness.ValueChanged += this.numUpDown_cameraBrightness_ValueChanged;
			this.ckb_cameraFlip.CheckedChanged -= this.ckb_cameraFlip_CheckedChanged;
			this.ckb_cameraFlip.Checked = this.GetFlipVert();
			this.ckb_cameraFlip.CheckedChanged += this.ckb_cameraFlip_CheckedChanged;
			this.ckb_cameraMirror.CheckedChanged -= this.ckb_cameraMirror_CheckedChanged;
			this.ckb_cameraMirror.Checked = this.GetHorzMirr();
			this.ckb_cameraMirror.CheckedChanged += this.ckb_cameraMirror_CheckedChanged;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0007629C File Offset: 0x0007449C
		public void SetLensInfo(SysParam.Lens.LensInfo lensInfo)
		{
			this.m_sysParam.m_lens.m_selectedLensInfo = lensInfo;
			this.SetStartPosition(this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartX, this.m_sysParam.m_lens.m_selectedLensInfo.m_iStartY);
			this.numUpDown_cameraStartX.ValueChanged -= this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged -= this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraStartX.Value = this.GetXstart();
			this.numUpDown_cameraStartY.Value = this.GetYstart();
			this.numUpDown_cameraStartX.ValueChanged += this.numUpDown_cameraStartX_ValueChanged;
			this.numUpDown_cameraStartY.ValueChanged += this.numUpDown_cameraStartY_ValueChanged;
			this.numUpDown_cameraStartX_ValueChanged(this, null);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0007637C File Offset: 0x0007457C
		public void LoadParameter()
		{
			this.m_iniFile = new IniFile(Environment.CurrentDirectory + "\\Config_ImgCCD.ini");
			string section = "PARAMETER";
			string key = "Resolution";
			string value = this.m_iniFile.ReadValue(section, key);
			if (!(value == "MOBILE"))
			{
				if (!(value == "VGA"))
				{
					if (!(value == "SVGA"))
					{
						if (!(value == "UVGA"))
						{
							if (!(value == "VGALARGE"))
							{
								if (value == "CUSTOM")
								{
									this.m_sysParam.m_mightex.m_resolution = SysParam.Mightex.RESOLUTION.CUSTOM;
								}
							}
							else
							{
								this.m_sysParam.m_mightex.m_resolution = SysParam.Mightex.RESOLUTION.VGALARGE;
							}
						}
						else
						{
							this.m_sysParam.m_mightex.m_resolution = SysParam.Mightex.RESOLUTION.UVGA;
						}
					}
					else
					{
						this.m_sysParam.m_mightex.m_resolution = SysParam.Mightex.RESOLUTION.SVGA;
					}
				}
				else
				{
					this.m_sysParam.m_mightex.m_resolution = SysParam.Mightex.RESOLUTION.VGA;
				}
			}
			else
			{
				this.m_sysParam.m_mightex.m_resolution = SysParam.Mightex.RESOLUTION.MOBILE;
			}
			this.SetResolution(this.m_sysParam.m_mightex.m_resolution, 1);
			key = "GainR";
			value = this.m_iniFile.ReadValue(section, key);
			this.m_sysParam.m_mightex.m_imgControl._redGain = int.Parse(value);
			key = "GainG";
			value = this.m_iniFile.ReadValue(section, key);
			this.m_sysParam.m_mightex.m_imgControl._greenGain = int.Parse(value);
			key = "GainB";
			value = this.m_iniFile.ReadValue(section, key);
			this.m_sysParam.m_mightex.m_imgControl._blueGain = int.Parse(value);
			this.SetGain(this.m_sysParam.m_mightex.m_imgControl._redGain, this.m_sysParam.m_mightex.m_imgControl._greenGain, this.m_sysParam.m_mightex.m_imgControl._blueGain);
			key = "StartPosX";
			value = this.m_iniFile.ReadValue(section, key);
			this.m_sysParam.m_mightex.m_imgControl._xStart = int.Parse(value);
			key = "StartPosY";
			value = this.m_iniFile.ReadValue(section, key);
			this.m_sysParam.m_mightex.m_imgControl._yStart = int.Parse(value);
			this.SetStartPosition(this.m_sysParam.m_mightex.m_imgControl._xStart, this.m_sysParam.m_mightex.m_imgControl._yStart);
			key = "ExposureTime";
			value = this.m_iniFile.ReadValue(section, key);
			this.m_sysParam.m_mightex.m_imgControl._exposureTime = int.Parse(value);
			SysParam.Mightex mightex = this.m_sysParam.m_mightex;
			mightex.m_imgControl._exposureTime = mightex.m_imgControl._exposureTime / 1000;
			this.SetExposureTime(this.m_sysParam.m_mightex.m_imgControl._exposureTime);
			key = "Mirror";
			value = this.m_iniFile.ReadValue(section, key);
			bool bIsMirror = bool.Parse(value);
			if (bIsMirror)
			{
				this.m_sysParam.m_mightex.m_imgControl._horzMirror = 1;
			}
			else
			{
				this.m_sysParam.m_mightex.m_imgControl._horzMirror = 0;
			}
			key = "Flip";
			value = this.m_iniFile.ReadValue(section, key);
			bool bIsFlip = bool.Parse(value);
			if (bIsFlip)
			{
				this.m_sysParam.m_mightex.m_imgControl._vertFlip = 1;
			}
			else
			{
				this.m_sysParam.m_mightex.m_imgControl._vertFlip = 0;
			}
			this.SetShowMode(false, bIsMirror, bIsFlip);
			key = "Gamma";
			value = this.m_iniFile.ReadValue(section, key);
			this.m_sysParam.m_mightex.m_imgControl._gamma = (int)(float.Parse(value) * 10f);
			key = "Contrast";
			value = this.m_iniFile.ReadValue(section, key);
			this.m_sysParam.m_mightex.m_imgControl._contrast = int.Parse(value);
			key = "Brightness";
			value = this.m_iniFile.ReadValue(section, key);
			this.m_sysParam.m_mightex.m_imgControl._bright = int.Parse(value);
			this.SetGammaValue(this.m_sysParam.m_mightex.m_imgControl._gamma, this.m_sysParam.m_mightex.m_imgControl._contrast, this.m_sysParam.m_mightex.m_imgControl._bright, SysParam.Mightex.SHARPNESS_LEV.NORMAL);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000767DC File Offset: 0x000749DC
		public void SaveParameter()
		{
			this.m_iniFile = new IniFile(Environment.CurrentDirectory + "\\Config_ImgCCD.ini");
			string section = "PARAMETER";
			string key = "Resolution";
			this.m_iniFile.WriteValue(section, key, this.m_sysParam.m_mightex.m_resolution.ToString());
			key = "GainR";
			this.m_iniFile.WriteValue(section, key, this.m_sysParam.m_mightex.m_imgControl._redGain.ToString());
			key = "GainG";
			this.m_iniFile.WriteValue(section, key, this.m_sysParam.m_mightex.m_imgControl._greenGain.ToString());
			key = "GainB";
			this.m_iniFile.WriteValue(section, key, this.m_sysParam.m_mightex.m_imgControl._blueGain.ToString());
			key = "StartPosX";
			this.m_iniFile.WriteValue(section, key, this.m_sysParam.m_mightex.m_imgControl._xStart.ToString());
			key = "StartPosY";
			this.m_iniFile.WriteValue(section, key, this.m_sysParam.m_mightex.m_imgControl._yStart.ToString());
			key = "ExposureTime";
			this.m_iniFile.WriteValue(section, key, this.m_sysParam.m_mightex.m_imgControl._exposureTime.ToString());
			key = "Mirror";
			if (this.m_sysParam.m_mightex.m_imgControl._horzMirror == 0)
			{
				this.m_iniFile.WriteValue(section, key, "false");
			}
			else if (this.m_sysParam.m_mightex.m_imgControl._horzMirror == 1)
			{
				this.m_iniFile.WriteValue(section, key, "true");
			}
			key = "Flip";
			if (this.m_sysParam.m_mightex.m_imgControl._vertFlip == 0)
			{
				this.m_iniFile.WriteValue(section, key, "false");
			}
			else if (this.m_sysParam.m_mightex.m_imgControl._vertFlip == 1)
			{
				this.m_iniFile.WriteValue(section, key, "true");
			}
			key = "Gamma";
			this.m_iniFile.WriteValue(section, key, ((double)this.m_sysParam.m_mightex.m_imgControl._gamma / 10.0).ToString());
			key = "Contrast";
			this.m_iniFile.WriteValue(section, key, this.m_sysParam.m_mightex.m_imgControl._contrast.ToString());
			key = "Brightness";
			this.m_iniFile.WriteValue(section, key, this.m_sysParam.m_mightex.m_imgControl._bright.ToString());
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00076A90 File Offset: 0x00074C90
		public void DeviceCallback(int ErrorNo)
		{
			string strErrorMsg = "Camera error.";
			this.m_mainForm.UpdateLog(strErrorMsg);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00076AB0 File Offset: 0x00074CB0
		public void GrabbingFrameCallback(ref MightexCCDControl.ImageProperty frameProperty, IntPtr BufferPtr)
		{
			uint pixelAvg = 0U;
			uint frameSize = (uint)(frameProperty.Row * frameProperty.Column / ((frameProperty.Bin + 1) * (frameProperty.Bin + 1)) * 3);
			byte[] frameData = new byte[frameSize];
			Marshal.Copy(BufferPtr, frameData, 0, (int)frameSize);
			pixelAvg /= frameSize;
			this.m_mainForm.SetImageCCDCallBack(frameProperty, pixelAvg, frameData);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00076B08 File Offset: 0x00074D08
		public int GetExpTime()
		{
			return this.m_sysParam.m_mightex.m_imgControl._exposureTime;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00076B1F File Offset: 0x00074D1F
		public int GetXstart()
		{
			return this.m_sysParam.m_mightex.m_imgControl._xStart;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00076B36 File Offset: 0x00074D36
		public int GetYstart()
		{
			return this.m_sysParam.m_mightex.m_imgControl._yStart;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00076B4D File Offset: 0x00074D4D
		public int GetRedGain()
		{
			return this.m_sysParam.m_mightex.m_imgControl._redGain;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00076B64 File Offset: 0x00074D64
		public int GetGreenGain()
		{
			return this.m_sysParam.m_mightex.m_imgControl._greenGain;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00076B7B File Offset: 0x00074D7B
		public int GetBlueGain()
		{
			return this.m_sysParam.m_mightex.m_imgControl._blueGain;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00076B92 File Offset: 0x00074D92
		public int GetResolution()
		{
			return (int)this.m_sysParam.m_mightex.m_resolution;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00076BA4 File Offset: 0x00074DA4
		public int GetGamma()
		{
			return this.m_sysParam.m_mightex.m_imgControl._gamma;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00076BBB File Offset: 0x00074DBB
		public int GetContrast()
		{
			return this.m_sysParam.m_mightex.m_imgControl._contrast;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00076BD2 File Offset: 0x00074DD2
		public int GetBrightness()
		{
			return this.m_sysParam.m_mightex.m_imgControl._bright;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00076BE9 File Offset: 0x00074DE9
		public bool GetBlkWht()
		{
			return this.m_sysParam.m_mightex.m_imgControl._blkWhtMode == 1;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00076C06 File Offset: 0x00074E06
		public bool GetHorzMirr()
		{
			return this.m_sysParam.m_mightex.m_imgControl._horzMirror == 1;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00076C23 File Offset: 0x00074E23
		public bool GetFlipVert()
		{
			return this.m_sysParam.m_mightex.m_imgControl._vertFlip == 1;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00076C40 File Offset: 0x00074E40
		public int InitDevice()
		{
			int num = MightexCCDControl.BufInitDevice();
			string strErrorMsg;
			if (num < 0)
			{
				strErrorMsg = "Error trying to initialize camera resources. No cameras found on USB 2.0 bus.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
			strErrorMsg = "Image CCD initialized.";
			this.m_mainForm.UpdateLog(strErrorMsg);
			return num;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00076C7C File Offset: 0x00074E7C
		public void UnInitDevice()
		{
			string strErrorMsg;
			if (MightexCCDControl.BufUnInitDevice() < 0)
			{
				strErrorMsg = "Error trying to uninitialize camera.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
			strErrorMsg = "Image CCD disposed.";
			this.m_mainForm.UpdateLog(strErrorMsg);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00076CB8 File Offset: 0x00074EB8
		public string GetModuleNo()
		{
			string moduleNumber = "Unknown";
			StringBuilder rtnModuleNo = new StringBuilder();
			StringBuilder rtnSerialNo = new StringBuilder();
			if (MightexCCDControl.BufGetModuleNoSerialNo(this.m_iDeviceID, rtnModuleNo, rtnSerialNo) < 0)
			{
				string strErrorMsg = "Error trying to retrieve camera module number.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
			else
			{
				moduleNumber = rtnModuleNo.ToString();
			}
			return moduleNumber;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00076D04 File Offset: 0x00074F04
		public string GetSerialNo()
		{
			string serialNumber = "Unknown2";
			StringBuilder rtnModuleNo = new StringBuilder();
			StringBuilder rtnSerialNo = new StringBuilder();
			if (MightexCCDControl.BufGetModuleNoSerialNo(this.m_iDeviceID, rtnModuleNo, rtnSerialNo) < 0)
			{
				string strErrorMsg = "Error trying to retrieve camera serial number.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
			else
			{
				serialNumber = rtnSerialNo.ToString();
			}
			return serialNumber;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00076D50 File Offset: 0x00074F50
		public void AddCameraToWorkingSet(int cameraID)
		{
			this.m_iDeviceID = cameraID;
			if (MightexCCDControl.BufAddDeviceToWorkingSet(cameraID) < 0U)
			{
				string strErrorMsg = "Error adding camera to working set.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00076D80 File Offset: 0x00074F80
		public void RemoveCameraFromWorkingSet(int cameraID)
		{
			if (MightexCCDControl.BufRemoveDeviceFromWorkingSet(cameraID) < 0U)
			{
				string strErrorMsg = "Error removing camera from working set.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00076DA8 File Offset: 0x00074FA8
		public void StartCameraEngine(IntPtr parentHandle)
		{
			if (MightexCCDControl.BufStartCameraEngine(parentHandle, 8U) < 0)
			{
				string strErrorMsg = "Error trying to start camera engine.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00076DD4 File Offset: 0x00074FD4
		public void StopCameraEngine()
		{
			if (MightexCCDControl.BufStopCameraEngine() < 0)
			{
				string strErrorMsg = "Error trying to stop camera engine.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00076DFC File Offset: 0x00074FFC
		public void SetCameraWorkMode(SysParam.Mightex.CAM_WORKMODE mode)
		{
			MightexCCDControl.BufSetCameraWorkMode(this.m_iDeviceID, (int)mode);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00076E1C File Offset: 0x0007501C
		public void ShowFactoryControlPanel(uint Left, uint Top)
		{
			string passWord = "123456";
			if (MightexCCDControl.BufShowFactoryControlPanel(this.m_iDeviceID, passWord) < 0)
			{
				string strErrorMsg = "Error trying to show camera control panel.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00076E50 File Offset: 0x00075050
		public void HideFactoryControlPanel()
		{
			if (MightexCCDControl.BufHideFrameControlPanel() < 0)
			{
				string strErrorMsg = "Error trying to hide camera control panel.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00076E78 File Offset: 0x00075078
		public void StartFrameGrab(int totalFrames)
		{
			MightexCCDControl.BufInstallFrameHooker(1, this.frameDelegate);
			MightexCCDControl.BufInstallUSBDeviceHooker(this.DeviceDelegate);
			if (MightexCCDControl.BufStartFrameGrab(totalFrames) < 0)
			{
				string strErrorMsg = "Error trying to start frame grabbing images.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00076EBC File Offset: 0x000750BC
		public void StopFrameGrab()
		{
			MightexCCDControl.BufInstallFrameHooker(0, null);
			if (MightexCCDControl.BufStopFrameGrab() < 0)
			{
				string strErrorMsg = "Error trying to stop frame grabbing images.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00076EEC File Offset: 0x000750EC
		public void SetResolution(SysParam.Mightex.RESOLUTION resolution, int binMode)
		{
			this.SetMaxXY(resolution);
			this.m_sysParam.m_mightex.m_imgControl._binMode = binMode;
			this.m_sysParam.m_mightex.m_resolution = resolution;
			if (MightexCCDControl.BufSetCustomizedResolution(this.m_iDeviceID, this.m_sysParam.m_mightex.m_imgControl._rowSize, this.m_sysParam.m_mightex.m_imgControl._columnSize, this.m_sysParam.m_mightex.m_imgControl._binMode, 4) < 0)
			{
				string strErrorMsg = "Error trying to set camera resolution, bin mode, and image rendor fitting.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00076F88 File Offset: 0x00075188
		private void SetMaxXY(SysParam.Mightex.RESOLUTION res)
		{
			switch (res)
			{
			case SysParam.Mightex.RESOLUTION.TINY:
				this.m_iMaxX = 32;
				this.m_iMaxY = 32;
				break;
			case SysParam.Mightex.RESOLUTION.LITTLE:
				this.m_iMaxX = 64;
				this.m_iMaxY = 64;
				break;
			case SysParam.Mightex.RESOLUTION.SMALL:
				this.m_iMaxX = 160;
				this.m_iMaxY = 120;
				break;
			case SysParam.Mightex.RESOLUTION.MOBILE:
				this.m_iMaxX = 320;
				this.m_iMaxY = 240;
				break;
			case SysParam.Mightex.RESOLUTION.VGA:
				this.m_iMaxX = 640;
				this.m_iMaxY = 480;
				break;
			case SysParam.Mightex.RESOLUTION.SVGA:
				this.m_iMaxX = 800;
				this.m_iMaxY = 600;
				break;
			case SysParam.Mightex.RESOLUTION.UVGA:
				this.m_iMaxX = 1024;
				this.m_iMaxY = 768;
				break;
			case SysParam.Mightex.RESOLUTION.VGALARGE:
				this.m_iMaxX = 1280;
				this.m_iMaxY = 1024;
				break;
			case SysParam.Mightex.RESOLUTION.CUSTOM:
				this.m_iMaxX = 1600;
				this.m_iMaxY = 1200;
				break;
			default:
			{
				string strErrorMsg = "Resolution not defined, unable to set maximum X and Y start positions.";
				this.m_mainForm.UpdateLog(strErrorMsg);
				break;
			}
			}
			this.m_sysParam.m_mightex.m_imgControl._rowSize = this.m_iMaxX;
			this.m_sysParam.m_mightex.m_imgControl._columnSize = this.m_iMaxY;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x000770E4 File Offset: 0x000752E4
		public void SetStartPosition(int Xstart, int Ystart)
		{
			this.m_sysParam.m_mightex.m_imgControl._xStart = Xstart;
			this.m_sysParam.m_mightex.m_imgControl._yStart = Ystart;
			if (MightexCCDControl.BufSetStartPosition(this.m_iDeviceID, Xstart, Ystart) < 0)
			{
				string strErrorMsg = "Error trying to set camera X and Y start positions.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00077140 File Offset: 0x00075340
		public void SetGain(int redGain, int greenGain, int blueGain)
		{
			this.m_sysParam.m_mightex.m_imgControl._redGain = redGain;
			this.m_sysParam.m_mightex.m_imgControl._greenGain = greenGain;
			this.m_sysParam.m_mightex.m_imgControl._blueGain = blueGain;
			if (MightexCCDControl.BufSetGains(this.m_iDeviceID, redGain, greenGain, blueGain) < 0)
			{
				string strErrorMsg = "Error trying to set camera RGB gains.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000771B4 File Offset: 0x000753B4
		public void SetExposureTime(int expTime)
		{
			this.m_sysParam.m_mightex.m_imgControl._exposureTime = expTime * 1000;
			if (MightexCCDControl.BufSetExposureTime(this.m_iDeviceID, this.m_sysParam.m_mightex.m_imgControl._exposureTime / 50) < 0)
			{
				string strErrorMsg = "Error trying to set camera exposure settings.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00077218 File Offset: 0x00075418
		public void SetGammaValue(int gamma, int contrast, int brightness, SysParam.Mightex.SHARPNESS_LEV sharpLev)
		{
			this.m_sysParam.m_mightex.m_imgControl._gamma = gamma;
			this.m_sysParam.m_mightex.m_imgControl._contrast = contrast;
			this.m_sysParam.m_mightex.m_imgControl._bright = brightness;
			this.m_sysParam.m_mightex.m_imgControl._sharpLevel = (int)sharpLev;
			if (MightexCCDControl.BufSetGamma(gamma, contrast, brightness, (int)sharpLev) < 0)
			{
				string strErrorMsg = "Error trying to set camera gamma, contrast, brightness, and sharpness levels.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x000772A0 File Offset: 0x000754A0
		public void SetShowMode(bool bwMode, bool horzMirror, bool vertFlip)
		{
			this.m_sysParam.m_mightex.m_imgControl._blkWhtMode = (bwMode ? 1 : 0);
			this.m_sysParam.m_mightex.m_imgControl._horzMirror = (horzMirror ? 1 : 0);
			this.m_sysParam.m_mightex.m_imgControl._vertFlip = (vertFlip ? 1 : 0);
			if (MightexCCDControl.BufSetBWMode(this.m_sysParam.m_mightex.m_imgControl._blkWhtMode, this.m_sysParam.m_mightex.m_imgControl._horzMirror, this.m_sysParam.m_mightex.m_imgControl._vertFlip) < 0)
			{
				string strErrorMsg = "Error trying to set camera B&W moode, horizontal mirror, and vertical flip settings.";
				this.m_mainForm.UpdateLog(strErrorMsg);
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0007735A File Offset: 0x0007555A
		public void AllocImageMem()
		{
			this.m_pImage = Marshal.AllocHGlobal(this.m_iPixelDepthBits * this.m_iMaxX * this.m_iMaxY);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0007737B File Offset: 0x0007557B
		public void FreeImageMem()
		{
			if (this.m_pImage != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.m_pImage);
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0007739C File Offset: 0x0007559C
		public void EnableControl(bool bEnable)
		{
			for (int i = 0; i < base.Controls.Count; i++)
			{
				base.Controls[i].Enabled = bEnable;
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000773D1 File Offset: 0x000755D1
		private void tile_imageCcdParamSave_Click(object sender, EventArgs e)
		{
			this.m_sysParam.SaveParam();
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000773E0 File Offset: 0x000755E0
		private void tile_imageCcdParamDefault_Click(object sender, EventArgs e)
		{
			this.numUpDown_cameraExposureTime.Value = 30m;
			Constants.Delay(100);
			this.numUpDown_cameraGainR.Value = 8m;
			Constants.Delay(100);
			this.numUpDown_cameraGainG.Value = 8m;
			Constants.Delay(100);
			this.numUpDown_cameraGainB.Value = 8m;
			Constants.Delay(100);
			this.numUpDown_cameraGamma.Value = 1m;
			Constants.Delay(100);
			this.numUpDown_cameraContrast.Value = 50m;
			Constants.Delay(100);
			this.numUpDown_cameraBrightness.Value = 50m;
			Constants.Delay(100);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x000774A0 File Offset: 0x000756A0
		private void numUpDown_cameraExposureTime_ValueChanged(object sender, EventArgs e)
		{
			int iExposureTime = Convert.ToInt32(this.numUpDown_cameraExposureTime.Value);
			this.SetExposureTime(iExposureTime);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000774C8 File Offset: 0x000756C8
		private void cbx_cameraResolution_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SetResolution(this.cbx_cameraResolution.SelectedIndex + SysParam.Mightex.RESOLUTION.MOBILE, 1);
			this.numUpDown_cameraStartX.Maximum = this.MaxX;
			this.numUpDown_cameraStartY.Maximum = this.MaxY;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00077515 File Offset: 0x00075715
		private void ckb_cameraFlip_CheckedChanged(object sender, EventArgs e)
		{
			this.SetShowMode(false, this.ckb_cameraMirror.Checked, this.ckb_cameraFlip.Checked);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00077515 File Offset: 0x00075715
		private void ckb_cameraMirror_CheckedChanged(object sender, EventArgs e)
		{
			this.SetShowMode(false, this.ckb_cameraMirror.Checked, this.ckb_cameraFlip.Checked);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00077534 File Offset: 0x00075734
		private void numUpDown_cameraStartX_ValueChanged(object sender, EventArgs e)
		{
			int iStartX = Convert.ToInt32(this.numUpDown_cameraStartX.Value);
			int iStartY = Convert.ToInt32(this.numUpDown_cameraStartY.Value);
			this.SetStartPosition(iStartX, iStartY);
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0007756C File Offset: 0x0007576C
		private void numUpDown_cameraStartY_ValueChanged(object sender, EventArgs e)
		{
			int iStartX = Convert.ToInt32(this.numUpDown_cameraStartX.Value);
			int iStartY = Convert.ToInt32(this.numUpDown_cameraStartY.Value);
			this.SetStartPosition(iStartX, iStartY);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x000775A4 File Offset: 0x000757A4
		private void numUpDown_cameraGainR_ValueChanged(object sender, EventArgs e)
		{
			int iGainR = Convert.ToInt32(this.numUpDown_cameraGainR.Value);
			this.SetGain(iGainR, this.GetGreenGain(), this.GetBlueGain());
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x000775D8 File Offset: 0x000757D8
		private void numUpDown_cameraGainG_ValueChanged(object sender, EventArgs e)
		{
			int iGainG = Convert.ToInt32(this.numUpDown_cameraGainG.Value);
			this.SetGain(this.GetRedGain(), iGainG, this.GetBlueGain());
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0007760C File Offset: 0x0007580C
		private void numUpDown_cameraGainB_ValueChanged(object sender, EventArgs e)
		{
			int iGainB = Convert.ToInt32(this.numUpDown_cameraGainB.Value);
			this.SetGain(this.GetRedGain(), this.GetGreenGain(), iGainB);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00077640 File Offset: 0x00075840
		private void numUpDown_cameraGamma_ValueChanged(object sender, EventArgs e)
		{
			double dGamma = Convert.ToDouble(this.numUpDown_cameraGamma.Value);
			int iContrast = Convert.ToInt32(this.numUpDown_cameraContrast.Value);
			int iBrightness = Convert.ToInt32(this.numUpDown_cameraBrightness.Value);
			this.SetGammaValue((int)(dGamma * 10.0), iContrast, iBrightness, SysParam.Mightex.SHARPNESS_LEV.NORMAL);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00077698 File Offset: 0x00075898
		private void numUpDown_cameraContrast_ValueChanged(object sender, EventArgs e)
		{
			double dGamma = Convert.ToDouble(this.numUpDown_cameraGamma.Value);
			int iContrast = Convert.ToInt32(this.numUpDown_cameraContrast.Value);
			int iBrightness = Convert.ToInt32(this.numUpDown_cameraBrightness.Value);
			this.SetGammaValue((int)(dGamma * 10.0), iContrast, iBrightness, SysParam.Mightex.SHARPNESS_LEV.NORMAL);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x000776F0 File Offset: 0x000758F0
		private void numUpDown_cameraBrightness_ValueChanged(object sender, EventArgs e)
		{
			double dGamma = Convert.ToDouble(this.numUpDown_cameraGamma.Value);
			int iContrast = Convert.ToInt32(this.numUpDown_cameraContrast.Value);
			int iBrightness = Convert.ToInt32(this.numUpDown_cameraBrightness.Value);
			this.SetGammaValue((int)(dGamma * 10.0), iContrast, iBrightness, SysParam.Mightex.SHARPNESS_LEV.NORMAL);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00077745 File Offset: 0x00075945
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00077764 File Offset: 0x00075964
		private void InitializeComponent()
		{
			this.panel53 = new Panel();
			this.ckb_cameraAutoWB = new MetroCheckBox();
			this.label72 = new Label();
			this.numUpDown_cameraGainR = new NumericUpDown();
			this.label71 = new Label();
			this.panel54 = new Panel();
			this.panel55 = new Panel();
			this.label70 = new Label();
			this.numUpDown_cameraGamma = new NumericUpDown();
			this.label44 = new Label();
			this.numUpDown_cameraContrast = new NumericUpDown();
			this.label43 = new Label();
			this.numUpDown_cameraBrightness = new NumericUpDown();
			this.label22 = new Label();
			this.numUpDown_cameraGainG = new NumericUpDown();
			this.numUpDown_cameraGainB = new NumericUpDown();
			this.label42 = new Label();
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
			this.label38 = new Label();
			this.cbx_cameraResolution = new MetroComboBox();
			this.panel38 = new Panel();
			this.panel36 = new Panel();
			this.panel37 = new Panel();
			this.panel35 = new Panel();
			this.panel34 = new Panel();
			this.tile_imageCcdParamDefault = new MetroTile();
			this.tile_imageCcdParamSave = new MetroTile();
			this.panel78 = new Panel();
			this.panel79 = new Panel();
			this.panel80 = new Panel();
			this.panel81 = new Panel();
			this.panel53.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraGainR).BeginInit();
			this.panel54.SuspendLayout();
			((ISupportInitialize)this.numUpDown_cameraGamma).BeginInit();
			((ISupportInitialize)this.numUpDown_cameraContrast).BeginInit();
			((ISupportInitialize)this.numUpDown_cameraBrightness).BeginInit();
			((ISupportInitialize)this.numUpDown_cameraGainG).BeginInit();
			((ISupportInitialize)this.numUpDown_cameraGainB).BeginInit();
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
			this.panel79.SuspendLayout();
			base.SuspendLayout();
			this.panel53.BackColor = Color.Transparent;
			this.panel53.Controls.Add(this.ckb_cameraAutoWB);
			this.panel53.Controls.Add(this.label72);
			this.panel53.Controls.Add(this.numUpDown_cameraGainR);
			this.panel53.Controls.Add(this.label71);
			this.panel53.Controls.Add(this.panel54);
			this.panel53.Controls.Add(this.label70);
			this.panel53.Controls.Add(this.numUpDown_cameraGamma);
			this.panel53.Controls.Add(this.label44);
			this.panel53.Controls.Add(this.numUpDown_cameraContrast);
			this.panel53.Controls.Add(this.label43);
			this.panel53.Controls.Add(this.numUpDown_cameraBrightness);
			this.panel53.Controls.Add(this.label22);
			this.panel53.Controls.Add(this.numUpDown_cameraGainG);
			this.panel53.Controls.Add(this.numUpDown_cameraGainB);
			this.panel53.Controls.Add(this.label42);
			this.panel53.Dock = DockStyle.Left;
			this.panel53.Location = new Point(513, 0);
			this.panel53.Name = "panel53";
			this.panel53.Padding = new Padding(0, 5, 0, 5);
			this.panel53.Size = new Size(393, 142);
			this.panel53.TabIndex = 43;
			this.ckb_cameraAutoWB.AutoSize = true;
			this.ckb_cameraAutoWB.BackColor = Color.Transparent;
			this.ckb_cameraAutoWB.Checked = true;
			this.ckb_cameraAutoWB.CheckState = CheckState.Checked;
			this.ckb_cameraAutoWB.Enabled = false;
			this.ckb_cameraAutoWB.ForeColor = Color.White;
			this.ckb_cameraAutoWB.Location = new Point(9, 79);
			this.ckb_cameraAutoWB.Name = "ckb_cameraAutoWB";
			this.ckb_cameraAutoWB.Size = new Size(127, 15);
			this.ckb_cameraAutoWB.TabIndex = 43;
			this.ckb_cameraAutoWB.Text = "Auto White Balance";
			this.ckb_cameraAutoWB.Theme = MetroThemeStyle.Dark;
			this.ckb_cameraAutoWB.UseCustomForeColor = true;
			this.ckb_cameraAutoWB.UseSelectable = true;
			this.label72.AutoSize = true;
			this.label72.BackColor = Color.Transparent;
			this.label72.ForeColor = Color.White;
			this.label72.Location = new Point(256, 111);
			this.label72.Name = "label72";
			this.label72.Size = new Size(71, 17);
			this.label72.TabIndex = 31;
			this.label72.Text = "Brightness";
			this.numUpDown_cameraGainR.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraGainR.ForeColor = Color.White;
			this.numUpDown_cameraGainR.Location = new Point(28, 41);
			this.numUpDown_cameraGainR.Margin = new Padding(3, 4, 3, 4);
			NumericUpDown numericUpDown = this.numUpDown_cameraGainR;
			int[] array = new int[4];
			array[0] = 128;
			numericUpDown.Maximum = new decimal(array);
			this.numUpDown_cameraGainR.Name = "numUpDown_cameraGainR";
			this.numUpDown_cameraGainR.Size = new Size(50, 25);
			this.numUpDown_cameraGainR.TabIndex = 24;
			this.numUpDown_cameraGainR.ValueChanged += this.numUpDown_cameraGainR_ValueChanged;
			this.label71.AutoSize = true;
			this.label71.BackColor = Color.Transparent;
			this.label71.ForeColor = Color.White;
			this.label71.Location = new Point(256, 78);
			this.label71.Name = "label71";
			this.label71.Size = new Size(58, 17);
			this.label71.TabIndex = 30;
			this.label71.Text = "Contrast";
			this.panel54.BackColor = Color.Transparent;
			this.panel54.Controls.Add(this.panel55);
			this.panel54.Dock = DockStyle.Top;
			this.panel54.Location = new Point(0, 30);
			this.panel54.Name = "panel54";
			this.panel54.Padding = new Padding(5, 0, 5, 0);
			this.panel54.Size = new Size(393, 1);
			this.panel54.TabIndex = 31;
			this.panel55.BackColor = Color.DimGray;
			this.panel55.Dock = DockStyle.Fill;
			this.panel55.Location = new Point(5, 0);
			this.panel55.Name = "panel55";
			this.panel55.Size = new Size(383, 1);
			this.panel55.TabIndex = 3;
			this.label70.AutoSize = true;
			this.label70.BackColor = Color.Transparent;
			this.label70.ForeColor = Color.White;
			this.label70.Location = new Point(256, 45);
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
			this.numUpDown_cameraGamma.Location = new Point(333, 41);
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
			this.numUpDown_cameraGamma.ValueChanged += this.numUpDown_cameraGamma_ValueChanged;
			this.label44.AutoSize = true;
			this.label44.BackColor = Color.Transparent;
			this.label44.ForeColor = Color.Red;
			this.label44.Location = new Point(6, 45);
			this.label44.Name = "label44";
			this.label44.Size = new Size(16, 17);
			this.label44.TabIndex = 23;
			this.label44.Text = "R";
			this.numUpDown_cameraContrast.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraContrast.ForeColor = Color.White;
			this.numUpDown_cameraContrast.Location = new Point(333, 74);
			this.numUpDown_cameraContrast.Margin = new Padding(3, 4, 3, 4);
			this.numUpDown_cameraContrast.Name = "numUpDown_cameraContrast";
			this.numUpDown_cameraContrast.Size = new Size(50, 25);
			this.numUpDown_cameraContrast.TabIndex = 27;
			this.numUpDown_cameraContrast.ValueChanged += this.numUpDown_cameraContrast_ValueChanged;
			this.label43.AutoSize = true;
			this.label43.BackColor = Color.Transparent;
			this.label43.ForeColor = Color.Green;
			this.label43.Location = new Point(84, 45);
			this.label43.Name = "label43";
			this.label43.Size = new Size(17, 17);
			this.label43.TabIndex = 25;
			this.label43.Text = "G";
			this.numUpDown_cameraBrightness.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraBrightness.ForeColor = Color.White;
			this.numUpDown_cameraBrightness.Location = new Point(333, 107);
			this.numUpDown_cameraBrightness.Margin = new Padding(3, 4, 3, 4);
			this.numUpDown_cameraBrightness.Name = "numUpDown_cameraBrightness";
			this.numUpDown_cameraBrightness.Size = new Size(50, 25);
			this.numUpDown_cameraBrightness.TabIndex = 28;
			this.numUpDown_cameraBrightness.ValueChanged += this.numUpDown_cameraBrightness_ValueChanged;
			this.label22.BackColor = Color.Transparent;
			this.label22.Dock = DockStyle.Top;
			this.label22.ForeColor = Color.White;
			this.label22.Location = new Point(0, 5);
			this.label22.Name = "label22";
			this.label22.Size = new Size(393, 25);
			this.label22.TabIndex = 30;
			this.label22.Text = " Image Setting";
			this.label22.TextAlign = ContentAlignment.MiddleLeft;
			this.numUpDown_cameraGainG.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraGainG.ForeColor = Color.White;
			this.numUpDown_cameraGainG.Location = new Point(107, 41);
			this.numUpDown_cameraGainG.Margin = new Padding(3, 4, 3, 4);
			NumericUpDown numericUpDown2 = this.numUpDown_cameraGainG;
			int[] array2 = new int[4];
			array2[0] = 128;
			numericUpDown2.Maximum = new decimal(array2);
			this.numUpDown_cameraGainG.Name = "numUpDown_cameraGainG";
			this.numUpDown_cameraGainG.Size = new Size(50, 25);
			this.numUpDown_cameraGainG.TabIndex = 26;
			this.numUpDown_cameraGainG.ValueChanged += this.numUpDown_cameraGainG_ValueChanged;
			this.numUpDown_cameraGainB.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraGainB.ForeColor = Color.White;
			this.numUpDown_cameraGainB.Location = new Point(185, 41);
			this.numUpDown_cameraGainB.Margin = new Padding(3, 4, 3, 4);
			NumericUpDown numericUpDown3 = this.numUpDown_cameraGainB;
			int[] array3 = new int[4];
			array3[0] = 128;
			numericUpDown3.Maximum = new decimal(array3);
			this.numUpDown_cameraGainB.Name = "numUpDown_cameraGainB";
			this.numUpDown_cameraGainB.Size = new Size(50, 25);
			this.numUpDown_cameraGainB.TabIndex = 28;
			this.numUpDown_cameraGainB.ValueChanged += this.numUpDown_cameraGainB_ValueChanged;
			this.label42.AutoSize = true;
			this.label42.BackColor = Color.Transparent;
			this.label42.ForeColor = Color.DodgerBlue;
			this.label42.Location = new Point(163, 45);
			this.label42.Name = "label42";
			this.label42.Size = new Size(16, 17);
			this.label42.TabIndex = 27;
			this.label42.Text = "B";
			this.panel52.BackColor = Color.Transparent;
			this.panel52.Dock = DockStyle.Left;
			this.panel52.Location = new Point(503, 0);
			this.panel52.Name = "panel52";
			this.panel52.Padding = new Padding(0, 5, 0, 5);
			this.panel52.Size = new Size(10, 142);
			this.panel52.TabIndex = 51;
			this.panel50.BackColor = Color.Transparent;
			this.panel50.Controls.Add(this.panel51);
			this.panel50.Dock = DockStyle.Left;
			this.panel50.Location = new Point(502, 0);
			this.panel50.Name = "panel50";
			this.panel50.Padding = new Padding(0, 5, 0, 5);
			this.panel50.Size = new Size(1, 142);
			this.panel50.TabIndex = 50;
			this.panel51.BackColor = Color.DimGray;
			this.panel51.Dock = DockStyle.Fill;
			this.panel51.Location = new Point(0, 5);
			this.panel51.Name = "panel51";
			this.panel51.Padding = new Padding(0, 5, 0, 5);
			this.panel51.Size = new Size(1, 132);
			this.panel51.TabIndex = 3;
			this.panel49.BackColor = Color.Transparent;
			this.panel49.Dock = DockStyle.Left;
			this.panel49.Location = new Point(492, 0);
			this.panel49.Name = "panel49";
			this.panel49.Padding = new Padding(0, 5, 0, 5);
			this.panel49.Size = new Size(10, 142);
			this.panel49.TabIndex = 49;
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
			this.panel46.TabIndex = 44;
			this.numUpDown_cameraStartX.BackColor = Color.FromArgb(17, 17, 17);
			this.numUpDown_cameraStartX.ForeColor = Color.White;
			this.numUpDown_cameraStartX.Location = new Point(60, 41);
			this.numUpDown_cameraStartX.Margin = new Padding(3, 4, 3, 4);
			this.numUpDown_cameraStartX.Name = "numUpDown_cameraStartX";
			this.numUpDown_cameraStartX.Size = new Size(68, 25);
			this.numUpDown_cameraStartX.TabIndex = 15;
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
			this.numUpDown_cameraStartY.ValueChanged += this.numUpDown_cameraStartY_ValueChanged;
			this.panel45.BackColor = Color.Transparent;
			this.panel45.Dock = DockStyle.Left;
			this.panel45.Location = new Point(347, 0);
			this.panel45.Name = "panel45";
			this.panel45.Padding = new Padding(0, 5, 0, 5);
			this.panel45.Size = new Size(10, 142);
			this.panel45.TabIndex = 48;
			this.panel43.BackColor = Color.Transparent;
			this.panel43.Controls.Add(this.panel44);
			this.panel43.Dock = DockStyle.Left;
			this.panel43.Location = new Point(346, 0);
			this.panel43.Name = "panel43";
			this.panel43.Padding = new Padding(0, 5, 0, 5);
			this.panel43.Size = new Size(1, 142);
			this.panel43.TabIndex = 47;
			this.panel44.BackColor = Color.DimGray;
			this.panel44.Dock = DockStyle.Fill;
			this.panel44.Location = new Point(0, 5);
			this.panel44.Name = "panel44";
			this.panel44.Padding = new Padding(0, 5, 0, 5);
			this.panel44.Size = new Size(1, 132);
			this.panel44.TabIndex = 3;
			this.panel42.BackColor = Color.Transparent;
			this.panel42.Dock = DockStyle.Left;
			this.panel42.Location = new Point(336, 0);
			this.panel42.Name = "panel42";
			this.panel42.Padding = new Padding(0, 5, 0, 5);
			this.panel42.Size = new Size(10, 142);
			this.panel42.TabIndex = 46;
			this.panel39.BackColor = Color.Transparent;
			this.panel39.Controls.Add(this.ckb_cameraMirror);
			this.panel39.Controls.Add(this.panel40);
			this.panel39.Controls.Add(this.ckb_cameraFlip);
			this.panel39.Controls.Add(this.label19);
			this.panel39.Controls.Add(this.numUpDown_cameraExposureTime);
			this.panel39.Controls.Add(this.label39);
			this.panel39.Controls.Add(this.label38);
			this.panel39.Controls.Add(this.cbx_cameraResolution);
			this.panel39.Dock = DockStyle.Left;
			this.panel39.Location = new Point(121, 0);
			this.panel39.Name = "panel39";
			this.panel39.Padding = new Padding(0, 5, 0, 5);
			this.panel39.Size = new Size(215, 142);
			this.panel39.TabIndex = 45;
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
			this.label39.Size = new Size(122, 17);
			this.label39.TabIndex = 37;
			this.label39.Text = "Exposure Time (㎳)";
			this.label38.AutoSize = true;
			this.label38.BackColor = Color.Transparent;
			this.label38.ForeColor = Color.White;
			this.label38.Location = new Point(6, 76);
			this.label38.Name = "label38";
			this.label38.Size = new Size(71, 17);
			this.label38.TabIndex = 38;
			this.label38.Text = "Resolution";
			this.cbx_cameraResolution.Enabled = false;
			this.cbx_cameraResolution.FontSize = MetroComboBoxSize.Small;
			this.cbx_cameraResolution.ForeColor = Color.White;
			this.cbx_cameraResolution.FormattingEnabled = true;
			this.cbx_cameraResolution.ItemHeight = 19;
			this.cbx_cameraResolution.Items.AddRange(new object[]
			{
				"320 x 240",
				"640 x 480",
				"800 x 600",
				"1024 x 768",
				"1280 x 1024",
				"1600 x 1200"
			});
			this.cbx_cameraResolution.Location = new Point(106, 73);
			this.cbx_cameraResolution.Name = "cbx_cameraResolution";
			this.cbx_cameraResolution.Size = new Size(100, 25);
			this.cbx_cameraResolution.TabIndex = 39;
			this.cbx_cameraResolution.Theme = MetroThemeStyle.Dark;
			this.cbx_cameraResolution.UseCustomForeColor = true;
			this.cbx_cameraResolution.UseSelectable = true;
			this.cbx_cameraResolution.SelectedIndexChanged += this.cbx_cameraResolution_SelectedIndexChanged;
			this.panel38.BackColor = Color.Transparent;
			this.panel38.Dock = DockStyle.Left;
			this.panel38.Location = new Point(111, 0);
			this.panel38.Name = "panel38";
			this.panel38.Padding = new Padding(0, 5, 0, 5);
			this.panel38.Size = new Size(10, 142);
			this.panel38.TabIndex = 42;
			this.panel36.BackColor = Color.Transparent;
			this.panel36.Controls.Add(this.panel37);
			this.panel36.Dock = DockStyle.Left;
			this.panel36.Location = new Point(110, 0);
			this.panel36.Name = "panel36";
			this.panel36.Padding = new Padding(0, 5, 0, 5);
			this.panel36.Size = new Size(1, 142);
			this.panel36.TabIndex = 41;
			this.panel37.BackColor = Color.DimGray;
			this.panel37.Dock = DockStyle.Fill;
			this.panel37.Location = new Point(0, 5);
			this.panel37.Name = "panel37";
			this.panel37.Padding = new Padding(0, 5, 0, 5);
			this.panel37.Size = new Size(1, 132);
			this.panel37.TabIndex = 3;
			this.panel35.BackColor = Color.Transparent;
			this.panel35.Dock = DockStyle.Left;
			this.panel35.Location = new Point(100, 0);
			this.panel35.Name = "panel35";
			this.panel35.Padding = new Padding(0, 5, 0, 5);
			this.panel35.Size = new Size(10, 142);
			this.panel35.TabIndex = 40;
			this.panel34.BackColor = Color.Transparent;
			this.panel34.Controls.Add(this.tile_imageCcdParamDefault);
			this.panel34.Controls.Add(this.tile_imageCcdParamSave);
			this.panel34.Dock = DockStyle.Left;
			this.panel34.Location = new Point(0, 0);
			this.panel34.Name = "panel34";
			this.panel34.Padding = new Padding(0, 5, 0, 5);
			this.panel34.Size = new Size(100, 142);
			this.panel34.TabIndex = 39;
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
			this.panel78.Location = new Point(917, 0);
			this.panel78.Name = "panel78";
			this.panel78.Padding = new Padding(0, 5, 0, 5);
			this.panel78.Size = new Size(10, 142);
			this.panel78.TabIndex = 54;
			this.panel79.BackColor = Color.Transparent;
			this.panel79.Controls.Add(this.panel80);
			this.panel79.Dock = DockStyle.Left;
			this.panel79.Location = new Point(916, 0);
			this.panel79.Name = "panel79";
			this.panel79.Padding = new Padding(0, 5, 0, 5);
			this.panel79.Size = new Size(1, 142);
			this.panel79.TabIndex = 53;
			this.panel80.BackColor = Color.DimGray;
			this.panel80.Dock = DockStyle.Fill;
			this.panel80.Location = new Point(0, 5);
			this.panel80.Name = "panel80";
			this.panel80.Padding = new Padding(0, 5, 0, 5);
			this.panel80.Size = new Size(1, 132);
			this.panel80.TabIndex = 3;
			this.panel81.BackColor = Color.Transparent;
			this.panel81.Dock = DockStyle.Left;
			this.panel81.Location = new Point(906, 0);
			this.panel81.Name = "panel81";
			this.panel81.Padding = new Padding(0, 5, 0, 5);
			this.panel81.Size = new Size(10, 142);
			this.panel81.TabIndex = 52;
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
			base.Name = "MightexCCDControl";
			base.Size = new Size(1908, 142);
			this.panel53.ResumeLayout(false);
			this.panel53.PerformLayout();
			((ISupportInitialize)this.numUpDown_cameraGainR).EndInit();
			this.panel54.ResumeLayout(false);
			((ISupportInitialize)this.numUpDown_cameraGamma).EndInit();
			((ISupportInitialize)this.numUpDown_cameraContrast).EndInit();
			((ISupportInitialize)this.numUpDown_cameraBrightness).EndInit();
			((ISupportInitialize)this.numUpDown_cameraGainG).EndInit();
			((ISupportInitialize)this.numUpDown_cameraGainB).EndInit();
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
			this.panel79.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040004E8 RID: 1256
		public const int INFINITE_FRAMES = 34952;

		// Token: 0x040004E9 RID: 1257
		private int m_iDeviceID = 1;

		// Token: 0x040004EA RID: 1258
		private IntPtr m_pImage;

		// Token: 0x040004EB RID: 1259
		private int m_iMaxX;

		// Token: 0x040004EC RID: 1260
		private int m_iMaxY;

		// Token: 0x040004ED RID: 1261
		private int m_iPixelDepthBits = 3;

		// Token: 0x040004EE RID: 1262
		private MainForm m_mainForm;

		// Token: 0x040004EF RID: 1263
		private SysParam m_sysParam;

		// Token: 0x040004F0 RID: 1264
		private IniFile m_iniFile;

		// Token: 0x040004F1 RID: 1265
		public MightexCCDControl.FrameCallbackDelegate frameDelegate;

		// Token: 0x040004F2 RID: 1266
		public MightexCCDControl.DeviceCallbackDelegate DeviceDelegate;

		// Token: 0x040004F3 RID: 1267
		private IContainer components;

		// Token: 0x040004F4 RID: 1268
		private Panel panel53;

		// Token: 0x040004F5 RID: 1269
		private Label label72;

		// Token: 0x040004F6 RID: 1270
		private NumericUpDown numUpDown_cameraGainR;

		// Token: 0x040004F7 RID: 1271
		private Label label71;

		// Token: 0x040004F8 RID: 1272
		private Panel panel54;

		// Token: 0x040004F9 RID: 1273
		private Panel panel55;

		// Token: 0x040004FA RID: 1274
		private Label label70;

		// Token: 0x040004FB RID: 1275
		private NumericUpDown numUpDown_cameraGamma;

		// Token: 0x040004FC RID: 1276
		private Label label44;

		// Token: 0x040004FD RID: 1277
		private NumericUpDown numUpDown_cameraContrast;

		// Token: 0x040004FE RID: 1278
		private Label label43;

		// Token: 0x040004FF RID: 1279
		private NumericUpDown numUpDown_cameraBrightness;

		// Token: 0x04000500 RID: 1280
		private Label label22;

		// Token: 0x04000501 RID: 1281
		private NumericUpDown numUpDown_cameraGainG;

		// Token: 0x04000502 RID: 1282
		private NumericUpDown numUpDown_cameraGainB;

		// Token: 0x04000503 RID: 1283
		private Label label42;

		// Token: 0x04000504 RID: 1284
		private Panel panel52;

		// Token: 0x04000505 RID: 1285
		private Panel panel50;

		// Token: 0x04000506 RID: 1286
		private Panel panel51;

		// Token: 0x04000507 RID: 1287
		private Panel panel49;

		// Token: 0x04000508 RID: 1288
		private Panel panel46;

		// Token: 0x04000509 RID: 1289
		private NumericUpDown numUpDown_cameraStartX;

		// Token: 0x0400050A RID: 1290
		private Panel panel47;

		// Token: 0x0400050B RID: 1291
		private Panel panel48;

		// Token: 0x0400050C RID: 1292
		private Label label41;

		// Token: 0x0400050D RID: 1293
		private Label label40;

		// Token: 0x0400050E RID: 1294
		private Label label20;

		// Token: 0x0400050F RID: 1295
		private NumericUpDown numUpDown_cameraStartY;

		// Token: 0x04000510 RID: 1296
		private Panel panel45;

		// Token: 0x04000511 RID: 1297
		private Panel panel43;

		// Token: 0x04000512 RID: 1298
		private Panel panel44;

		// Token: 0x04000513 RID: 1299
		private Panel panel42;

		// Token: 0x04000514 RID: 1300
		private Panel panel39;

		// Token: 0x04000515 RID: 1301
		private MetroCheckBox ckb_cameraMirror;

		// Token: 0x04000516 RID: 1302
		private Panel panel40;

		// Token: 0x04000517 RID: 1303
		private Panel panel41;

		// Token: 0x04000518 RID: 1304
		private MetroCheckBox ckb_cameraFlip;

		// Token: 0x04000519 RID: 1305
		private Label label19;

		// Token: 0x0400051A RID: 1306
		private NumericUpDown numUpDown_cameraExposureTime;

		// Token: 0x0400051B RID: 1307
		private Label label39;

		// Token: 0x0400051C RID: 1308
		private Label label38;

		// Token: 0x0400051D RID: 1309
		private MetroComboBox cbx_cameraResolution;

		// Token: 0x0400051E RID: 1310
		private Panel panel38;

		// Token: 0x0400051F RID: 1311
		private Panel panel36;

		// Token: 0x04000520 RID: 1312
		private Panel panel37;

		// Token: 0x04000521 RID: 1313
		private Panel panel35;

		// Token: 0x04000522 RID: 1314
		private Panel panel34;

		// Token: 0x04000523 RID: 1315
		private MetroTile tile_imageCcdParamDefault;

		// Token: 0x04000524 RID: 1316
		private MetroTile tile_imageCcdParamSave;

		// Token: 0x04000525 RID: 1317
		private Panel panel78;

		// Token: 0x04000526 RID: 1318
		private Panel panel79;

		// Token: 0x04000527 RID: 1319
		private Panel panel80;

		// Token: 0x04000528 RID: 1320
		private Panel panel81;

		// Token: 0x04000529 RID: 1321
		private MetroCheckBox ckb_cameraAutoWB;

		// Token: 0x02000074 RID: 116
		[StructLayout(LayoutKind.Explicit)]
		public struct ImageProperty
		{
			// Token: 0x040007E0 RID: 2016
			[FieldOffset(0)]
			public int CameraID;

			// Token: 0x040007E1 RID: 2017
			[FieldOffset(4)]
			public int Row;

			// Token: 0x040007E2 RID: 2018
			[FieldOffset(8)]
			public int Column;

			// Token: 0x040007E3 RID: 2019
			[FieldOffset(12)]
			public int Bin;

			// Token: 0x040007E4 RID: 2020
			[FieldOffset(16)]
			public int XStart;

			// Token: 0x040007E5 RID: 2021
			[FieldOffset(20)]
			public int YStart;

			// Token: 0x040007E6 RID: 2022
			[FieldOffset(24)]
			public int ExposureTime;

			// Token: 0x040007E7 RID: 2023
			[FieldOffset(28)]
			public int RedGain;

			// Token: 0x040007E8 RID: 2024
			[FieldOffset(32)]
			public int GreenGain;

			// Token: 0x040007E9 RID: 2025
			[FieldOffset(36)]
			public int BlueGain;

			// Token: 0x040007EA RID: 2026
			[FieldOffset(40)]
			public int TimeStamp;

			// Token: 0x040007EB RID: 2027
			[FieldOffset(44)]
			public int TriggerOccurred;

			// Token: 0x040007EC RID: 2028
			[FieldOffset(48)]
			public int TriggerEventCount;

			// Token: 0x040007ED RID: 2029
			[FieldOffset(52)]
			public int ProcessFrameType;
		}

		// Token: 0x02000075 RID: 117
		// (Invoke) Token: 0x0600062A RID: 1578
		public delegate void FrameCallbackDelegate(ref MightexCCDControl.ImageProperty frameProperty, IntPtr BufferPtr);

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x0600062E RID: 1582
		public delegate void DeviceCallbackDelegate(int ErrorType);
	}
}

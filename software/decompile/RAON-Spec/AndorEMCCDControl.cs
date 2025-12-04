using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ATMCD64CS;
using MetroFramework;
using MetroFramework.Controls;

namespace RAON_Spec
{
	// Token: 0x02000006 RID: 6
	public class AndorEMCCDControl : UserControl
	{
		// Token: 0x0600021B RID: 539 RVA: 0x0000C1FA File Offset: 0x0000A3FA
		public AndorEMCCDControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000C208 File Offset: 0x0000A408
		public AndorEMCCDControl(MainForm mainForm, SysParam.CCD_TYPE type, SysParam sysParam)
		{
			this.InitializeComponent();
			Control.CheckForIllegalCrossThreadCalls = false;
			base.Parent = mainForm;
			this.m_mainForm = mainForm;
			this.m_ccdType = type;
			this.m_sysParam = sysParam;
			this.m_andor = new AndorSDK();
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000C243 File Offset: 0x0000A443
		public void SetSysParam(SysParam sysParam)
		{
			this.m_sysParam = sysParam;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000C24C File Offset: 0x0000A44C
		public bool Initialize()
		{
			uint nErrorCode = this.m_andor.Initialize(Environment.CurrentDirectory);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "Initialize error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				return false;
			}
			nErrorCode = this.m_andor.GetCapabilities(ref this.m_sysParam.m_andorEM.m_andorCaps);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetCapabilities error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.GetHeadModel(ref this.m_sysParam.m_andorEM.m_strHeadModel);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetHeadModel error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.GetDetector(ref this.m_sysParam.m_andorEM.m_iXPixels, ref this.m_sysParam.m_andorEM.m_iYPixels);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetDetector error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			int iNumberOfVSSpeeds = 0;
			nErrorCode = this.m_andor.GetNumberVSSpeeds(ref iNumberOfVSSpeeds);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetNumberVSSpeeds error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			this.m_sysParam.m_andorEM.m_fVSSpeeds = new float[iNumberOfVSSpeeds];
			float fVSSpeed = 0f;
			for (int i = 0; i < iNumberOfVSSpeeds; i++)
			{
				nErrorCode = this.m_andor.GetVSSpeed(i, ref fVSSpeed);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "GetVSSpeed error.";
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
					break;
				}
				this.m_sysParam.m_andorEM.m_fVSSpeeds[i] = fVSSpeed;
			}
			int iNumberOfHSSpeeds = 0;
			nErrorCode = this.m_andor.GetNumberHSSpeeds(0, 0, ref iNumberOfHSSpeeds);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetNumberHSSpeeds error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			this.m_sysParam.m_andorEM.m_fHSReadoutRates = new float[iNumberOfHSSpeeds];
			float fHSSpeed = 0f;
			for (int j = 0; j < iNumberOfHSSpeeds; j++)
			{
				nErrorCode = this.m_andor.GetHSSpeed(0, 0, j, ref fHSSpeed);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "GetHSSpeed speed.";
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
					break;
				}
				this.m_sysParam.m_andorEM.m_fHSReadoutRates[j] = fHSSpeed * 1000f;
			}
			int iNumberOfPreAmpGains = 0;
			nErrorCode = this.m_andor.GetNumberPreAmpGains(ref iNumberOfPreAmpGains);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetNumberPreAmpGains error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			this.m_sysParam.m_andorEM.m_fHSPreAmpGains = new float[iNumberOfPreAmpGains];
			float fPreAmpGain = 0f;
			for (int k = 0; k < iNumberOfPreAmpGains; k++)
			{
				nErrorCode = this.m_andor.GetPreAmpGain(k, ref fPreAmpGain);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "GetPreAmpGain error.";
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
					break;
				}
				this.m_sysParam.m_andorEM.m_fHSPreAmpGains[k] = fPreAmpGain;
			}
			nErrorCode = this.m_andor.GetEMGainRange(ref this.m_sysParam.m_andorEM.m_iMinEMGain, ref this.m_sysParam.m_andorEM.m_iMaxEMGain);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetEMGainRange error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.GetTemperatureRange(ref this.m_sysParam.m_andorEM.m_iMinTemperature, ref this.m_sysParam.m_andorEM.m_iMaxTemperature);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetTemperatureRange error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetAcquisitionMode((int)this.m_sysParam.m_andorEM.m_acquisitionMode);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetAcquisitionMode error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetReadMode((int)this.m_sysParam.m_andorEM.m_readoutMode);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetReadMode error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetExposureTime(this.m_sysParam.m_andorEM.m_fExposureTime);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetExposureTime error";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetVSSpeed(this.m_sysParam.m_andorEM.m_iVSSpeedIdx);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetVSSpeed error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			float STemp = 0f;
			float speed = 0f;
			int ADnumber = 0;
			int nAD = 0;
			int index = 0;
			nErrorCode = this.m_andor.GetNumberADChannels(ref nAD);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetNumberADChannels error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			for (int iAD = 0; iAD < nAD; iAD++)
			{
				this.m_andor.GetNumberHSSpeeds(iAD, 0, ref index);
				for (int iSpeed = 0; iSpeed < index; iSpeed++)
				{
					this.m_andor.GetHSSpeed(iAD, 0, iSpeed, ref speed);
					if (speed > STemp)
					{
						STemp = speed;
						ADnumber = iAD;
					}
				}
			}
			nErrorCode = this.m_andor.SetADChannel(ADnumber);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetADChannel error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetHSSpeed(0, this.m_sysParam.m_andorEM.m_iHSReadoutRateIdx);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetHSSpeed error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetPreAmpGain(this.m_sysParam.m_andorEM.m_iHSPreAmpGainIdx);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetPreAmpGain error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetEMCCDGain(this.m_sysParam.m_andorEM.m_iEMGain);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetEMCCDGain error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetShutter(1, (int)this.m_sysParam.m_andorEM.m_shutterMode, this.m_sysParam.m_andorEM.m_iShutterCloseTime, this.m_sysParam.m_andorEM.m_iShutterOpenTime);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetShutter error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetTriggerMode(0);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetTriggerMode error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetTemperature(this.m_sysParam.m_andorEM.m_iTargetTemperature);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetTemperature error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.CoolerON();
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "CoolerON error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			this.m_sysParam.m_andorEM.m_bEnableCooler = true;
			if (this.m_sysParam.m_andorEM.m_andorCaps.ulSetFunctions == 32U)
			{
				nErrorCode = this.m_andor.SetBaselineClamp(1);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetBaselineClamp error.";
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
			}
			nErrorCode = this.m_andor.GetAcquisitionTimings(ref this.m_sysParam.m_andorEM.m_fExposureTime, ref this.m_sysParam.m_andorEM.m_fAccumCycle, ref this.m_sysParam.m_andorEM.m_fKineticCycle);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetAcquisitionTimings error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			if (this.m_sysParam.m_andorEM.m_iYPixels < this.m_sysParam.m_andorEM.m_iSingleTrackCentre || this.m_sysParam.m_andorEM.m_iYPixels < this.m_sysParam.m_andorEM.m_iSingleTrackCentre + this.m_sysParam.m_andorEM.m_iSingleTrackHeight / 2)
			{
				this.m_sysParam.m_andorEM.m_iSingleTrackCentre = 0;
				this.m_sysParam.m_andorEM.m_iSingleTrackHeight = 0;
				this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.FVB;
			}
			else if (this.m_sysParam.m_andorEM.m_iSingleTrackCentre == 0 || this.m_sysParam.m_andorEM.m_iSingleTrackHeight == 0)
			{
				this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.FVB;
			}
			return this.SetupAcquisition();
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000CC6C File Offset: 0x0000AE6C
		public bool Finalize(bool bIsWaitWarmUp)
		{
			bool bIsSuccessed = true;
			if (this.m_andor != null)
			{
				int iCoolerStatus = 0;
				uint nErrorCode = this.m_andor.IsCoolerOn(ref iCoolerStatus);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "IsCoolerOn error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
				do
				{
					nErrorCode = this.m_andor.CoolerOFF();
					if (nErrorCode != 20002U)
					{
						this.m_strErrorMsg = "CoolerOFF error.";
						bIsSuccessed = false;
						this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
					}
					else if (nErrorCode == 20075U)
					{
						break;
					}
					Constants.Delay(100);
				}
				while (nErrorCode != 20002U);
				if (bIsWaitWarmUp && nErrorCode == 20002U)
				{
					int iTemprature;
					do
					{
						Constants.Delay(100);
						iTemprature = 0;
					}
					while (!this.GetCurrentTemperature(ref iTemprature) || iTemprature <= -20);
				}
				nErrorCode = this.m_andor.ShutDown();
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "ShutDown error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
			}
			return bIsSuccessed;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000CD88 File Offset: 0x0000AF88
		public bool SetupAcquisition()
		{
			bool bIsSuccessed = true;
			uint nErrorCode = this.m_andor.SetAcquisitionMode((int)this.m_sysParam.m_andorEM.m_acquisitionMode);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetAcquisitionMode error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetReadMode((int)this.m_sysParam.m_andorEM.m_readoutMode);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetReadMode error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
			{
				if (this.m_sysParam.m_andorEM.m_bEnableCosmicRayFilter && this.m_sysParam.m_andorEM.m_iNumOfAccum > 1)
				{
					nErrorCode = this.m_andor.SetFilterMode(2);
				}
				else
				{
					nErrorCode = this.m_andor.SetFilterMode(0);
				}
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetFilterMode error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
			}
			else
			{
				nErrorCode = this.m_andor.SetFilterMode(0);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetFilterMode error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
			}
			nErrorCode = this.m_andor.SetVSSpeed(this.m_sysParam.m_andorEM.m_iVSSpeedIdx);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetVSSpeed error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetHSSpeed(0, this.m_sysParam.m_andorEM.m_iHSReadoutRateIdx);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetHSSpeed error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetPreAmpGain(this.m_sysParam.m_andorEM.m_iHSPreAmpGainIdx);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetPreAmpGain error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			if (this.m_sysParam.m_andorEM.m_bEnableEMGain)
			{
				nErrorCode = this.m_andor.SetOutputAmplifier(0);
				nErrorCode = this.m_andor.SetEMCCDGain(this.m_sysParam.m_andorEM.m_iEMGain);
			}
			else
			{
				nErrorCode = this.m_andor.SetOutputAmplifier(1);
			}
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetEMCCDGain error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetBaselineClamp(this.m_sysParam.m_andorEM.m_bEnableBaselineClamp ? 1 : 0);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetBaselineClamp error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetShutter(1, (int)this.m_sysParam.m_andorEM.m_shutterMode, this.m_sysParam.m_andorEM.m_iShutterCloseTime, this.m_sysParam.m_andorEM.m_iShutterOpenTime);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetShutter error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.SetTriggerMode(0);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetTriggerMode error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			switch (this.m_sysParam.m_andorEM.m_readoutMode)
			{
			case SysParam.AndorEM.READOUT_MODE.MULTI_TRACK:
				nErrorCode = this.m_andor.SetRandomTracks(this.m_sysParam.m_andorEM.m_iNumOfTrack, this.m_sysParam.m_andorEM.m_iTracks);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetRandomTracks error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
				break;
			case SysParam.AndorEM.READOUT_MODE.SINGLE_TRACK:
				nErrorCode = this.m_andor.SetSingleTrack(this.m_sysParam.m_andorEM.m_iSingleTrackCentre, this.m_sysParam.m_andorEM.m_iSingleTrackHeight);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetSingleTrack error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
				break;
			case SysParam.AndorEM.READOUT_MODE.IMAGE:
				nErrorCode = this.m_andor.SetImage(1, 1, 1, this.m_sysParam.m_andorEM.m_iXPixels, 1, this.m_sysParam.m_andorEM.m_iYPixels);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetImage error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
				break;
			}
			nErrorCode = this.m_andor.SetExposureTime(this.m_sysParam.m_andorEM.m_fExposureTime);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetExposureTime error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			switch (this.m_sysParam.m_andorEM.m_acquisitionMode)
			{
			case SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE:
				nErrorCode = this.m_andor.SetNumberAccumulations(this.m_sysParam.m_andorEM.m_iNumOfAccum);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetNumberAccumulations error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
				nErrorCode = this.m_andor.SetAccumulationCycleTime(this.m_sysParam.m_andorEM.m_fAccumCycle);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetAccumulationCycleTime error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
				break;
			case SysParam.AndorEM.ACQUISITION_MODE.KINETIC:
				nErrorCode = this.m_andor.SetNumberAccumulations(this.m_sysParam.m_andorEM.m_iNumOfAccum);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetNumberAccumulations error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
				nErrorCode = this.m_andor.SetAccumulationCycleTime(this.m_sysParam.m_andorEM.m_fAccumCycle);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetAccumulationCycleTime error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
				nErrorCode = this.m_andor.SetNumberKinetics(this.m_sysParam.m_andorEM.m_iNumOfKinetic);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetNumberKinetics error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
				nErrorCode = this.m_andor.SetKineticCycleTime(this.m_sysParam.m_andorEM.m_fKineticCycle);
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "SetKineticCycleTime error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
				break;
			}
			nErrorCode = this.m_andor.GetAcquisitionTimings(ref this.m_sysParam.m_andorEM.m_fExposureTime, ref this.m_sysParam.m_andorEM.m_fAccumCycle, ref this.m_sysParam.m_andorEM.m_fKineticCycle);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetAcquisitionTimings error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			return bIsSuccessed;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000D58C File Offset: 0x0000B78C
		public bool SetupTemperature()
		{
			bool bIsSuccessed = true;
			uint nErrorCode = this.m_andor.SetTemperature(this.m_sysParam.m_andorEM.m_iTargetTemperature);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetTemperature error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			if (this.m_sysParam.m_andorEM.m_bEnableCooler)
			{
				nErrorCode = this.m_andor.CoolerON();
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "CoolerON error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
			}
			else
			{
				nErrorCode = this.m_andor.CoolerOFF();
				if (nErrorCode != 20002U)
				{
					this.m_strErrorMsg = "CoolerOFF error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
			}
			return bIsSuccessed;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000D67C File Offset: 0x0000B87C
		public bool SetupShutter()
		{
			bool bIsSuccessed = true;
			uint nErrorCode = this.m_andor.SetShutter(1, (int)this.m_sysParam.m_andorEM.m_shutterMode, this.m_sysParam.m_andorEM.m_iShutterCloseTime, this.m_sysParam.m_andorEM.m_iShutterOpenTime);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "SetShutter error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			return bIsSuccessed;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000D700 File Offset: 0x0000B900
		public bool AcquireSingle(ref int[] iDataBuffer)
		{
			bool bIsSuccessed = true;
			switch (this.m_sysParam.m_andorEM.m_readoutMode)
			{
			case SysParam.AndorEM.READOUT_MODE.FVB:
			case SysParam.AndorEM.READOUT_MODE.SINGLE_TRACK:
				this.m_sysParam.m_andorEM.m_iDataLength = this.m_sysParam.m_andorEM.m_iXPixels;
				break;
			case SysParam.AndorEM.READOUT_MODE.MULTI_TRACK:
				this.m_sysParam.m_andorEM.m_iDataLength = this.m_sysParam.m_andorEM.m_iXPixels * this.m_sysParam.m_andorEM.m_iNumOfTrack;
				break;
			case SysParam.AndorEM.READOUT_MODE.IMAGE:
				this.m_sysParam.m_andorEM.m_iDataLength = this.m_sysParam.m_andorEM.m_iXPixels * this.m_sysParam.m_andorEM.m_iYPixels;
				break;
			}
			int iSingleDataLength = this.m_sysParam.m_andorEM.m_iDataLength;
			SysParam.AndorEM.ACQUISITION_MODE acquisitionMode = this.m_sysParam.m_andorEM.m_acquisitionMode;
			if (acquisitionMode - SysParam.AndorEM.ACQUISITION_MODE.SINGLE > 1 && acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
			{
				this.m_sysParam.m_andorEM.m_iDataLength = this.m_sysParam.m_andorEM.m_iDataLength * this.m_sysParam.m_andorEM.m_iNumOfKinetic;
			}
			iDataBuffer = new int[this.m_sysParam.m_andorEM.m_iDataLength];
			this.m_sysParam.m_andorEM.m_iAcqCount = 0;
			acquisitionMode = this.m_sysParam.m_andorEM.m_acquisitionMode;
			if (acquisitionMode != SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
			{
				if (acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
				{
					this.m_mainForm.UpdateProgress(this.m_sysParam.m_andorEM.m_iNumOfAccum * this.m_sysParam.m_andorEM.m_iNumOfKinetic, this.m_sysParam.m_andorEM.m_iAcqCount);
				}
			}
			else
			{
				this.m_mainForm.UpdateProgress(this.m_sysParam.m_andorEM.m_iNumOfAccum, this.m_sysParam.m_andorEM.m_iAcqCount);
			}
			uint nErrorCode = this.m_andor.StartAcquisition();
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "StartAcquisition error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			int iStatus = 0;
			nErrorCode = this.m_andor.GetStatus(ref iStatus);
			if (iStatus != 20073)
			{
				if (iStatus == 20072)
				{
					while (iStatus == 20072)
					{
						Application.DoEvents();
						this.m_andor.WaitForAcquisition();
						this.m_sysParam.m_andorEM.m_iAcqCount++;
						acquisitionMode = this.m_sysParam.m_andorEM.m_acquisitionMode;
						if (acquisitionMode != SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
						{
							if (acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
							{
								this.m_mainForm.UpdateProgress(this.m_sysParam.m_andorEM.m_iNumOfAccum * this.m_sysParam.m_andorEM.m_iNumOfKinetic, this.m_sysParam.m_andorEM.m_iAcqCount);
								int[] iSingleData = new int[iSingleDataLength];
								this.m_andor.GetMostRecentImage(iSingleData, (uint)iSingleDataLength);
								if (this.m_sysParam.m_andorEM.m_bIsReverse)
								{
									if (!this.m_sysParam.m_andorEM.m_bEnableEMGain)
									{
										Array.Reverse(iSingleData);
									}
								}
								else if (this.m_sysParam.m_andorEM.m_bEnableEMGain)
								{
									Array.Reverse(iSingleData);
								}
								this.m_mainForm.UpdateMostRecentData(iSingleData);
							}
						}
						else
						{
							this.m_mainForm.UpdateProgress(this.m_sysParam.m_andorEM.m_iNumOfAccum, this.m_sysParam.m_andorEM.m_iAcqCount);
							int[] iSingleData = new int[iSingleDataLength];
							this.m_andor.GetMostRecentImage(iSingleData, (uint)iSingleDataLength);
							if (this.m_sysParam.m_andorEM.m_bIsReverse)
							{
								if (!this.m_sysParam.m_andorEM.m_bEnableEMGain)
								{
									Array.Reverse(iSingleData);
								}
							}
							else if (this.m_sysParam.m_andorEM.m_bEnableEMGain)
							{
								Array.Reverse(iSingleData);
							}
							this.m_mainForm.UpdateMostRecentData(iSingleData);
						}
						nErrorCode = this.m_andor.GetStatus(ref iStatus);
					}
				}
				else
				{
					this.m_strErrorMsg = "GetStatus error.";
					bIsSuccessed = false;
					this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
				}
			}
			nErrorCode = this.m_andor.GetAcquiredData(iDataBuffer, (uint)this.m_sysParam.m_andorEM.m_iDataLength);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetAcquiredData error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			if (this.m_sysParam.m_andorEM.m_bIsReverse)
			{
				if (!this.m_sysParam.m_andorEM.m_bEnableEMGain)
				{
					Array.Reverse(iDataBuffer);
				}
			}
			else if (this.m_sysParam.m_andorEM.m_bEnableEMGain)
			{
				Array.Reverse(iDataBuffer);
			}
			if ((this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE || this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC) && this.m_sysParam.m_andorEM.m_accumulationType == SysParam.AndorEM.ACCUMULATION_TYPE.AVERAGE && this.m_sysParam.m_andorEM.m_iNumOfAccum > 1)
			{
				for (int i = 0; i < iDataBuffer.Length; i++)
				{
					iDataBuffer[i] /= this.m_sysParam.m_andorEM.m_iNumOfAccum;
				}
			}
			if (this.m_sysParam.m_andorEM.m_iDeadColumn != -1)
			{
				int iYCount = 0;
				int iKCount = 0;
				int[] iTempBuffer = new int[this.m_sysParam.m_andorEM.m_iXPixels];
				switch (this.m_sysParam.m_andorEM.m_readoutMode)
				{
				case SysParam.AndorEM.READOUT_MODE.FVB:
					iYCount = 1;
					break;
				case SysParam.AndorEM.READOUT_MODE.MULTI_TRACK:
					iYCount = this.m_sysParam.m_andorEM.m_iNumOfTrack;
					break;
				case SysParam.AndorEM.READOUT_MODE.IMAGE:
					iYCount = this.m_sysParam.m_andorEM.m_iYPixels;
					break;
				}
				switch (this.m_sysParam.m_andorEM.m_acquisitionMode)
				{
				case SysParam.AndorEM.ACQUISITION_MODE.SINGLE:
				case SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE:
				case SysParam.AndorEM.ACQUISITION_MODE.RUN_TIL_ABORT:
					iKCount = 1;
					break;
				case SysParam.AndorEM.ACQUISITION_MODE.KINETIC:
					iKCount = this.m_sysParam.m_andorEM.m_iNumOfKinetic;
					break;
				}
				for (int j = 0; j < iKCount; j++)
				{
					for (int y = 0; y < iYCount; y++)
					{
						int iOffset = y * this.m_sysParam.m_andorEM.m_iXPixels + this.m_sysParam.m_andorEM.m_iXPixels * this.m_sysParam.m_andorEM.m_iYPixels * j;
						Array.Copy(iDataBuffer, iOffset, iTempBuffer, 0, this.m_sysParam.m_andorEM.m_iXPixels);
						if (this.m_sysParam.m_andorEM.m_iDeadColumn == 0)
						{
							iTempBuffer[this.m_sysParam.m_andorEM.m_iDeadColumn] = iTempBuffer[this.m_sysParam.m_andorEM.m_iDeadColumn + 1];
						}
						else if (this.m_sysParam.m_andorEM.m_iDeadColumn == this.m_sysParam.m_andorEM.m_iXPixels - 1)
						{
							iTempBuffer[this.m_sysParam.m_andorEM.m_iDeadColumn] = iTempBuffer[this.m_sysParam.m_andorEM.m_iDeadColumn - 1];
						}
						else
						{
							iTempBuffer[this.m_sysParam.m_andorEM.m_iDeadColumn] = iTempBuffer[this.m_sysParam.m_andorEM.m_iDeadColumn - 1] + iTempBuffer[this.m_sysParam.m_andorEM.m_iDeadColumn + 1] / 2;
						}
						Array.Copy(iTempBuffer, 0, iDataBuffer, iOffset, this.m_sysParam.m_andorEM.m_iXPixels);
					}
				}
			}
			if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
			{
				int[] iTempBuffer2 = new int[iDataBuffer.Length];
				switch (this.m_sysParam.m_andorEM.m_readoutMode)
				{
				case SysParam.AndorEM.READOUT_MODE.FVB:
				case SysParam.AndorEM.READOUT_MODE.SINGLE_TRACK:
					for (int k = 0; k < this.m_sysParam.m_andorEM.m_iNumOfKinetic; k++)
					{
						Array.Copy(iDataBuffer, (this.m_sysParam.m_andorEM.m_iNumOfKinetic - k - 1) * this.m_sysParam.m_andorEM.m_iXPixels, iTempBuffer2, k * this.m_sysParam.m_andorEM.m_iXPixels, this.m_sysParam.m_andorEM.m_iXPixels);
					}
					break;
				case SysParam.AndorEM.READOUT_MODE.MULTI_TRACK:
					for (int l = 0; l < this.m_sysParam.m_andorEM.m_iNumOfKinetic; l++)
					{
						Array.Copy(iDataBuffer, (this.m_sysParam.m_andorEM.m_iNumOfKinetic - l - 1) * this.m_sysParam.m_andorEM.m_iXPixels * this.m_sysParam.m_andorEM.m_iNumOfTrack, iTempBuffer2, l * this.m_sysParam.m_andorEM.m_iXPixels * this.m_sysParam.m_andorEM.m_iNumOfTrack, this.m_sysParam.m_andorEM.m_iXPixels * this.m_sysParam.m_andorEM.m_iNumOfTrack);
					}
					break;
				case SysParam.AndorEM.READOUT_MODE.IMAGE:
					for (int m = 0; m < this.m_sysParam.m_andorEM.m_iNumOfKinetic; m++)
					{
						Array.Copy(iDataBuffer, (this.m_sysParam.m_andorEM.m_iNumOfKinetic - m - 1) * this.m_sysParam.m_andorEM.m_iXPixels * this.m_sysParam.m_andorEM.m_iYPixels, iTempBuffer2, m * this.m_sysParam.m_andorEM.m_iXPixels * this.m_sysParam.m_andorEM.m_iYPixels, this.m_sysParam.m_andorEM.m_iXPixels * this.m_sysParam.m_andorEM.m_iYPixels);
					}
					break;
				}
				Array.Copy(iTempBuffer2, iDataBuffer, iDataBuffer.Length);
			}
			return bIsSuccessed;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000E09C File Offset: 0x0000C29C
		public bool AcquireRealTime()
		{
			bool bIsSuccessed = true;
			uint nErrorCode = this.m_andor.StartAcquisition();
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "StartAcquisition error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			nErrorCode = this.m_andor.WaitForAcquisition();
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "WaitForAcquisition error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			return bIsSuccessed;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000E12C File Offset: 0x0000C32C
		public bool AbortAcquisition()
		{
			bool bIsSuccessed = true;
			uint nErrorCode = this.m_andor.AbortAcquisition();
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "AbortAcquisition error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			return bIsSuccessed;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000E17C File Offset: 0x0000C37C
		public bool GetAcquiredData(ref int[] iDataBuffer)
		{
			bool bIsSuccessed = true;
			this.m_sysParam.m_andorEM.m_iDataLength = this.m_sysParam.m_andorEM.m_iXPixels * this.m_sysParam.m_andorEM.m_iLast;
			iDataBuffer = new int[this.m_sysParam.m_andorEM.m_iDataLength];
			uint nErrorCode = this.m_andor.GetImages(this.m_sysParam.m_andorEM.m_iFirst, this.m_sysParam.m_andorEM.m_iLast, iDataBuffer, (uint)this.m_sysParam.m_andorEM.m_iDataLength, ref this.m_sysParam.m_andorEM.m_iValidFirst, ref this.m_sysParam.m_andorEM.m_iValidLast);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetImages error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			if (this.m_sysParam.m_andorEM.m_bIsReverse)
			{
				if (!this.m_sysParam.m_andorEM.m_bEnableEMGain)
				{
					int[] iTempBuffer = new int[this.m_sysParam.m_andorEM.m_iXPixels];
					for (int i = this.m_sysParam.m_andorEM.m_iValidFirst - 1; i < this.m_sysParam.m_andorEM.m_iValidLast; i++)
					{
						int iOffset = i * this.m_sysParam.m_andorEM.m_iXPixels;
						Array.Copy(iDataBuffer, iOffset, iTempBuffer, 0, this.m_sysParam.m_andorEM.m_iXPixels);
						Array.Reverse(iTempBuffer);
						Array.Copy(iTempBuffer, 0, iDataBuffer, iOffset, this.m_sysParam.m_andorEM.m_iXPixels);
					}
				}
			}
			else if (this.m_sysParam.m_andorEM.m_bEnableEMGain)
			{
				int[] iTempBuffer2 = new int[this.m_sysParam.m_andorEM.m_iXPixels];
				for (int j = this.m_sysParam.m_andorEM.m_iValidFirst - 1; j < this.m_sysParam.m_andorEM.m_iValidLast; j++)
				{
					int iOffset2 = j * this.m_sysParam.m_andorEM.m_iXPixels;
					Array.Copy(iDataBuffer, iOffset2, iTempBuffer2, 0, this.m_sysParam.m_andorEM.m_iXPixels);
					Array.Reverse(iTempBuffer2);
					Array.Copy(iTempBuffer2, 0, iDataBuffer, iOffset2, this.m_sysParam.m_andorEM.m_iXPixels);
				}
			}
			return bIsSuccessed;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000E3D8 File Offset: 0x0000C5D8
		public bool GetCurrentData(ref int[] iDataBuffer)
		{
			bool bIsSuccessed = true;
			iDataBuffer = new int[this.m_sysParam.m_andorEM.m_iXPixels];
			uint nErrorCode = this.m_andor.GetMostRecentImage(iDataBuffer, (uint)this.m_sysParam.m_andorEM.m_iXPixels);
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetMostRecentImage error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			return bIsSuccessed;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000E454 File Offset: 0x0000C654
		public bool GetCurrentDataIndex(out int iFirst, out int iLast)
		{
			bool bIsSuccessed = true;
			uint nErrorCode = this.m_andor.GetNumberNewImages(ref this.m_sysParam.m_andorEM.m_iFirst, ref this.m_sysParam.m_andorEM.m_iLast);
			iFirst = this.m_sysParam.m_andorEM.m_iFirst;
			iLast = this.m_sysParam.m_andorEM.m_iLast;
			if (nErrorCode != 20002U)
			{
				this.m_strErrorMsg = "GetNumberNewImages error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			return bIsSuccessed;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000E4E8 File Offset: 0x0000C6E8
		public bool GetCurrentTemperature(ref int iCurrentTemp)
		{
			bool bIsSuccessed = true;
			uint nErrorCode = this.m_andor.GetTemperature(ref iCurrentTemp);
			if (nErrorCode == 20075U || nErrorCode == 20072U || nErrorCode == 20013U)
			{
				this.m_strErrorMsg = "GetTemperature error.";
				bIsSuccessed = false;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg + nErrorCode.ToString());
			}
			return bIsSuccessed;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000E54C File Offset: 0x0000C74C
		public void EnableControl(bool bEnable)
		{
			for (int i = 0; i < base.Controls.Count; i++)
			{
				base.Controls[i].Enabled = bEnable;
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000E584 File Offset: 0x0000C784
		public void SetupSpectorscopyCCD(bool bIsSave = true)
		{
			this.m_mainForm.UpdateStatus("Setup Spectorscopy CCD...", true);
			switch (this.cbx_acquisitionMode.SelectedIndex)
			{
			case 0:
				this.m_sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.SINGLE;
				break;
			case 1:
				this.m_sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE;
				break;
			case 2:
				this.m_sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.KINETIC;
				break;
			}
			this.m_sysParam.m_andorEM.m_triggerMode = SysParam.AndorEM.TRIGGER_MODE.INTERNAL;
			switch (this.cbx_readoutMode.SelectedIndex)
			{
			case 0:
				if (this.m_sysParam.m_andorEM.m_iSingleTrackCentre == 0 && this.m_sysParam.m_andorEM.m_iSingleTrackHeight == 0)
				{
					this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.FVB;
				}
				else
				{
					this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.SINGLE_TRACK;
				}
				break;
			case 1:
				this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.IMAGE;
				break;
			case 2:
				this.m_sysParam.m_andorEM.m_readoutMode = SysParam.AndorEM.READOUT_MODE.MULTI_TRACK;
				break;
			}
			int iTrackCount = 0;
			if (this.m_sysParam.m_andorEM.m_readoutMode == SysParam.AndorEM.READOUT_MODE.MULTI_TRACK)
			{
				this.grid_multiTrack.Visible = true;
				this.btn_setMultiTrack.Visible = true;
				for (int i = 0; i < this.grid_multiTrack.Rows.Count; i++)
				{
					if (this.grid_multiTrack[1, i].Value != null && this.grid_multiTrack[2, i].Value != null)
					{
						iTrackCount++;
					}
					else if (this.grid_multiTrack[1, i].Value != null || this.grid_multiTrack[2, i].Value != null)
					{
						MessageBox.Show("The start and end values of multi-track should be pairs.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.m_mainForm.UpdateStatus(null, false);
						return;
					}
				}
				if (iTrackCount == 0)
				{
					MessageBox.Show("There is no track data. Please insert multi-track values.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.m_mainForm.UpdateStatus(null, false);
					return;
				}
				this.m_sysParam.m_andorEM.m_iTracks = new int[iTrackCount * 2];
				this.m_sysParam.m_andorEM.m_iNumOfTrack = iTrackCount;
				for (int j = 0; j < iTrackCount; j++)
				{
					if (!int.TryParse(this.grid_multiTrack[1, j].Value.ToString(), out this.m_sysParam.m_andorEM.m_iTracks[j * 2]) || !int.TryParse(this.grid_multiTrack[2, j].Value.ToString(), out this.m_sysParam.m_andorEM.m_iTracks[j * 2 + 1]))
					{
						MessageBox.Show("The start and end values of multi-track should be integer.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.m_mainForm.UpdateStatus(null, false);
						return;
					}
				}
			}
			else
			{
				this.grid_multiTrack.Visible = false;
				this.btn_setMultiTrack.Visible = false;
			}
			this.m_sysParam.m_andorEM.m_iHSReadoutRateIdx = this.cbx_readoutRate.SelectedIndex;
			this.m_sysParam.m_andorEM.m_fCurrentHSReadoutRate = this.m_sysParam.m_andorEM.m_fHSReadoutRates[this.m_sysParam.m_andorEM.m_iHSReadoutRateIdx];
			this.m_sysParam.m_andorEM.m_iVSSpeedIdx = this.cbx_shiftSpeed.SelectedIndex;
			this.m_sysParam.m_andorEM.m_fCurrentVSSpeed = this.m_sysParam.m_andorEM.m_fVSSpeeds[this.m_sysParam.m_andorEM.m_iVSSpeedIdx];
			this.m_sysParam.m_andorEM.m_iHSPreAmpGainIdx = this.cbx_preAmplifierGain.SelectedIndex;
			this.m_sysParam.m_andorEM.m_fCurrentHSPreAmpGain = this.m_sysParam.m_andorEM.m_fHSPreAmpGains[this.m_sysParam.m_andorEM.m_iHSPreAmpGainIdx];
			if (!float.TryParse(this.tbx_exposureTime.Text, out this.m_sysParam.m_andorEM.m_fExposureTime) || this.m_sysParam.m_andorEM.m_fExposureTime <= 0f)
			{
				MessageBox.Show("Exposure time should be a floating point value greater than zero.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.m_mainForm.UpdateStatus(null, false);
				return;
			}
			if (!int.TryParse(this.tbx_numberOfAccumulations.Text, out this.m_sysParam.m_andorEM.m_iNumOfAccum) || this.m_sysParam.m_andorEM.m_iNumOfAccum <= 0)
			{
				MessageBox.Show("Number of accumulations should be an integer value greater than zero.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.m_mainForm.UpdateStatus(null, false);
				return;
			}
			if (!float.TryParse(this.tbx_accumulationCycleTime.Text, out this.m_sysParam.m_andorEM.m_fAccumCycle) || this.m_sysParam.m_andorEM.m_fAccumCycle <= 0f)
			{
				MessageBox.Show("Accumulation cycle time should be a floating point value greater than zero.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.m_mainForm.UpdateStatus(null, false);
				return;
			}
			if (!int.TryParse(this.tbx_kineticSeriesLength.Text, out this.m_sysParam.m_andorEM.m_iNumOfKinetic) || this.m_sysParam.m_andorEM.m_iNumOfKinetic <= 0)
			{
				MessageBox.Show("Kinetic series length should be an integer value greater than zero.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.m_mainForm.UpdateStatus(null, false);
				return;
			}
			if (!float.TryParse(this.tbx_kineticCycleTime.Text, out this.m_sysParam.m_andorEM.m_fKineticCycle) || this.m_sysParam.m_andorEM.m_fKineticCycle <= 0f)
			{
				MessageBox.Show("Kinetic cycle time should be a floating point value greater than zero.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.m_mainForm.UpdateStatus(null, false);
				return;
			}
			SysParam.AndorEM.ACQUISITION_MODE acquisitionMode = this.m_sysParam.m_andorEM.m_acquisitionMode;
			if (acquisitionMode != SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE)
			{
				if (acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.KINETIC)
				{
					this.m_sysParam.m_andorEM.m_fAccumCycle = 0.01f;
					this.m_sysParam.m_andorEM.m_fKineticCycle = 0.01f;
				}
			}
			else
			{
				this.m_sysParam.m_andorEM.m_fAccumCycle = 0.01f;
			}
			this.m_sysParam.m_andorEM.m_bEnableCosmicRayFilter = this.ckb_cosmicRayFilter.Checked;
			this.m_sysParam.m_andorEM.m_bEnableEMGain = this.ckb_enableEMGain.Checked;
			this.m_sysParam.m_andorEM.m_iEMGain = Convert.ToInt32(this.nud_emGainLevel.Value);
			this.m_sysParam.m_andorEM.m_bEnableBaselineClamp = this.ckb_baselineClamp.Checked;
			if (this.rbtn_shutterFullyAuto.Checked)
			{
				this.m_sysParam.m_andorEM.m_shutterMode = SysParam.AndorEM.SHUTTER_MODE.FULLY_AUTO;
			}
			else if (this.rbtn_shutterOpen.Checked)
			{
				this.m_sysParam.m_andorEM.m_shutterMode = SysParam.AndorEM.SHUTTER_MODE.PERMANENTLY_OPEN;
			}
			else if (this.rbtn_shutterClose.Checked)
			{
				this.m_sysParam.m_andorEM.m_shutterMode = SysParam.AndorEM.SHUTTER_MODE.PERMANENTLY_CLOSE;
			}
			else if (this.rbtn_shutterAuto.Checked)
			{
				this.m_sysParam.m_andorEM.m_shutterMode = SysParam.AndorEM.SHUTTER_MODE.OPEN_FOR_ANY_SERIES;
			}
			this.m_sysParam.m_andorEM.m_iTargetTemperature = this.tbar_temperature.Value;
			if (this.rbtn_coolerOn.Checked)
			{
				this.m_sysParam.m_andorEM.m_bEnableCooler = true;
			}
			else if (this.rbtn_coolerOff.Checked)
			{
				this.m_sysParam.m_andorEM.m_bEnableCooler = false;
			}
			this.m_sysParam.m_andorEM.m_bEnableCoolerAtStart = this.ckb_coolerOnAtStartup.Checked;
			if (!this.SetupAcquisition())
			{
				MessageBox.Show("Can not set acquisition parameters. Please check spectroscopy ccd.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				this.m_mainForm.UpdateStatus(null, false);
				return;
			}
			if (!this.SetupTemperature())
			{
				MessageBox.Show("Can not set temperature parameters. Please check spectroscopy ccd.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				this.m_mainForm.UpdateStatus(null, false);
				return;
			}
			if (bIsSave)
			{
				this.m_sysParam.SaveParam();
			}
			this.m_mainForm.UpdateStatus(null, false);
			this.UpdateParameter(false);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000ED3C File Offset: 0x0000CF3C
		public void UpdateParameter(bool bIsDefault = false)
		{
			this.pn_acquisitionSetting.Enabled = false;
			this.pn_shutterSetting.Enabled = false;
			this.pn_tempSetting.Enabled = false;
			this.cbx_acquisitionMode.SelectedIndexChanged -= this.cbx_acquisitionMode_SelectedIndexChanged;
			this.cbx_triggering.SelectedIndexChanged -= this.cbx_triggering_SelectedIndexChanged;
			this.cbx_readoutMode.SelectedIndexChanged -= this.cbx_readoutMode_SelectedIndexChanged;
			this.cbx_shiftSpeed.SelectedIndexChanged -= this.cbx_shiftSpeed_SelectedIndexChanged;
			this.cbx_readoutRate.SelectedIndexChanged -= this.cbx_readoutRate_SelectedIndexChanged;
			this.cbx_preAmplifierGain.SelectedIndexChanged -= this.cbx_preAmplifierGain_SelectedIndexChanged;
			this.tbx_exposureTime.KeyDown -= this.tbx_exposureTime_KeyDown;
			this.tbx_numberOfAccumulations.KeyDown -= this.tbx_numberOfAccumulations_KeyDown;
			this.tbx_accumulationCycleTime.KeyDown -= this.tbx_accumulationCycleTime_KeyDown;
			this.tbx_kineticSeriesLength.KeyDown -= this.tbx_kineticSeriesLength_KeyDown;
			this.tbx_kineticCycleTime.KeyDown -= this.tbx_kineticCycleTime_KeyDown;
			this.ckb_cosmicRayFilter.CheckedChanged -= this.ckb_cosmicRayFilter_CheckedChanged;
			this.rbtn_shutterFullyAuto.CheckedChanged -= this.rbtn_shutterFullyAuto_CheckedChanged;
			this.rbtn_shutterOpen.CheckedChanged -= this.rbtn_shutterOpen_CheckedChanged;
			this.rbtn_shutterClose.CheckedChanged -= this.rbtn_shutterClose_CheckedChanged;
			this.rbtn_shutterAuto.CheckedChanged -= this.rbtn_shutterAuto_CheckedChanged;
			this.tbar_temperature.Scroll -= this.tbar_temperature_Scroll;
			this.rbtn_coolerOn.CheckedChanged -= this.rbtn_coolerOn_CheckedChanged;
			this.ckb_coolerOnAtStartup.CheckedChanged -= this.ckb_coolerOnAtStartup_CheckedChanged;
			this.ckb_enableEMGain.CheckedChanged -= this.ckb_enableEMGain_CheckedChanged;
			this.nud_emGainLevel.ValueChanged -= this.nud_emGainLevel_ValueChanged;
			this.ckb_baselineClamp.CheckedChanged -= this.ckb_baselineClamp_CheckedChanged;
			this.tbar_temperature.Value = (int)((double)this.m_sysParam.m_andorEM.m_iMinTemperature * 0.5);
			this.tbar_temperature.Minimum = this.m_sysParam.m_andorEM.m_iMinTemperature;
			this.tbar_temperature.Maximum = this.m_sysParam.m_andorEM.m_iMaxTemperature;
			this.lb_tempMin.Text = this.m_sysParam.m_andorEM.m_iMinTemperature.ToString();
			this.lb_tempMax.Text = this.m_sysParam.m_andorEM.m_iMaxTemperature.ToString();
			if (bIsDefault)
			{
				this.cbx_acquisitionMode.SelectedIndex = this.m_sysParam.m_andorEM.m_defaultAcquisitionMode - SysParam.AndorEM.ACQUISITION_MODE.SINGLE;
				this.cbx_triggering.SelectedIndex = 0;
				this.cbx_readoutMode.SelectedIndex = (int)this.m_sysParam.m_andorEM.m_defaultReadoutMode;
				this.cbx_shiftSpeed.Items.Clear();
				for (int i = 0; i < this.m_sysParam.m_andorEM.m_fVSSpeeds.Length; i++)
				{
					this.cbx_shiftSpeed.Items.Add(this.m_sysParam.m_andorEM.m_fVSSpeeds[i].ToString());
				}
				this.cbx_shiftSpeed.SelectedIndex = this.m_sysParam.m_andorEM.m_iDefaultVSSpeedIdx;
				this.cbx_readoutRate.Items.Clear();
				for (int j = 0; j < this.m_sysParam.m_andorEM.m_fHSReadoutRates.Length; j++)
				{
					this.cbx_readoutRate.Items.Add(this.m_sysParam.m_andorEM.m_fHSReadoutRates[j].ToString() + "kHz at 16-bit");
				}
				this.cbx_readoutRate.SelectedIndex = this.m_sysParam.m_andorEM.m_fHSReadoutRates.Length - 1;
				this.cbx_preAmplifierGain.Items.Clear();
				for (int k = 0; k < this.m_sysParam.m_andorEM.m_fHSPreAmpGains.Length; k++)
				{
					this.cbx_preAmplifierGain.Items.Add(this.m_sysParam.m_andorEM.m_fHSPreAmpGains[k].ToString());
				}
				this.cbx_preAmplifierGain.SelectedIndex = this.m_sysParam.m_andorEM.m_iDefaultHSPreAmpgainIdx;
				this.tbx_exposureTime.Text = this.m_sysParam.m_andorEM.m_fDefaultExposureTime.ToString();
				this.tbx_numberOfAccumulations.Text = "1";
				this.tbx_accumulationCycleTime.Text = this.m_sysParam.m_andorEM.m_fDefaultExposureTime.ToString();
				this.tbx_kineticSeriesLength.Text = "1";
				this.tbx_kineticCycleTime.Text = this.m_sysParam.m_andorEM.m_fDefaultExposureTime.ToString();
				this.ckb_cosmicRayFilter.Checked = false;
				this.tbx_numberOfAccumulations.Enabled = false;
				this.tbx_accumulationCycleTime.Enabled = false;
				this.tbx_kineticSeriesLength.Enabled = false;
				this.tbx_kineticCycleTime.Enabled = false;
				this.grid_multiTrack.Rows.Clear();
				for (int l = 0; l < 100; l++)
				{
					this.grid_multiTrack.Rows.Add();
					this.grid_multiTrack[0, l].Value = l + 1;
				}
				this.grid_multiTrack[1, 0].Value = 10;
				this.grid_multiTrack[2, 0].Value = 20;
				this.grid_multiTrack[1, 1].Value = 50;
				this.grid_multiTrack[2, 1].Value = 60;
				this.grid_multiTrack[1, 2].Value = 100;
				this.grid_multiTrack[2, 2].Value = 110;
				this.grid_multiTrack.Visible = false;
				this.rbtn_shutterFullyAuto.Checked = true;
				this.tbar_temperature.Value = this.m_sysParam.m_andorEM.m_iTargetTemperature;
				this.rbtn_coolerOn.Checked = true;
				this.ckb_coolerOnAtStartup.Checked = true;
				this.ckb_enableEMGain.Checked = false;
				this.nud_emGainLevel.Minimum = this.m_sysParam.m_andorEM.m_iMinEMGain;
				this.nud_emGainLevel.Maximum = this.m_sysParam.m_andorEM.m_iMaxEMGain;
				this.nud_emGainLevel.Value = this.m_sysParam.m_andorEM.m_iMinEMGain;
				this.nud_emGainLevel.Enabled = false;
				this.ckb_baselineClamp.Checked = false;
			}
			else
			{
				if (this.m_sysParam.m_andorEM.m_acquisitionMode == SysParam.AndorEM.ACQUISITION_MODE.RUN_TIL_ABORT)
				{
					this.m_sysParam.m_andorEM.m_acquisitionMode = SysParam.AndorEM.ACQUISITION_MODE.SINGLE;
				}
				this.cbx_acquisitionMode.SelectedIndex = this.m_sysParam.m_andorEM.m_acquisitionMode - SysParam.AndorEM.ACQUISITION_MODE.SINGLE;
				this.cbx_triggering.SelectedIndex = (int)this.m_sysParam.m_andorEM.m_triggerMode;
				switch (this.m_sysParam.m_andorEM.m_readoutMode)
				{
				case SysParam.AndorEM.READOUT_MODE.FVB:
				case SysParam.AndorEM.READOUT_MODE.SINGLE_TRACK:
					this.cbx_readoutMode.SelectedIndex = 0;
					this.grid_multiTrack.Visible = false;
					break;
				case SysParam.AndorEM.READOUT_MODE.MULTI_TRACK:
					this.cbx_readoutMode.SelectedIndex = 2;
					this.grid_multiTrack.Visible = true;
					break;
				case SysParam.AndorEM.READOUT_MODE.IMAGE:
					this.cbx_readoutMode.SelectedIndex = 1;
					this.grid_multiTrack.Visible = false;
					break;
				}
				this.cbx_shiftSpeed.Items.Clear();
				for (int m = 0; m < this.m_sysParam.m_andorEM.m_fVSSpeeds.Length; m++)
				{
					this.cbx_shiftSpeed.Items.Add(this.m_sysParam.m_andorEM.m_fVSSpeeds[m].ToString());
				}
				this.cbx_shiftSpeed.SelectedIndex = this.m_sysParam.m_andorEM.m_iVSSpeedIdx;
				this.cbx_readoutRate.Items.Clear();
				for (int n = 0; n < this.m_sysParam.m_andorEM.m_fHSReadoutRates.Length; n++)
				{
					this.cbx_readoutRate.Items.Add(this.m_sysParam.m_andorEM.m_fHSReadoutRates[n].ToString() + "kHz at 16-bit");
				}
				this.cbx_readoutRate.SelectedIndex = this.m_sysParam.m_andorEM.m_iHSReadoutRateIdx;
				this.cbx_preAmplifierGain.Items.Clear();
				for (int i2 = 0; i2 < this.m_sysParam.m_andorEM.m_fHSPreAmpGains.Length; i2++)
				{
					this.cbx_preAmplifierGain.Items.Add(this.m_sysParam.m_andorEM.m_fHSPreAmpGains[i2].ToString());
				}
				this.cbx_preAmplifierGain.SelectedIndex = this.m_sysParam.m_andorEM.m_iHSPreAmpGainIdx;
				this.tbx_exposureTime.Text = this.m_sysParam.m_andorEM.m_fExposureTime.ToString();
				this.tbx_numberOfAccumulations.Text = this.m_sysParam.m_andorEM.m_iNumOfAccum.ToString();
				this.tbx_accumulationCycleTime.Text = this.m_sysParam.m_andorEM.m_fAccumCycle.ToString();
				this.tbx_kineticSeriesLength.Text = this.m_sysParam.m_andorEM.m_iNumOfKinetic.ToString();
				this.tbx_kineticCycleTime.Text = this.m_sysParam.m_andorEM.m_fKineticCycle.ToString();
				this.ckb_cosmicRayFilter.Checked = this.m_sysParam.m_andorEM.m_bEnableCosmicRayFilter;
				this.grid_multiTrack.Rows.Clear();
				for (int i3 = 0; i3 < 100; i3++)
				{
					this.grid_multiTrack.Rows.Add();
					this.grid_multiTrack[0, i3].Value = i3 + 1;
				}
				for (int i4 = 0; i4 < this.m_sysParam.m_andorEM.m_iNumOfTrack; i4++)
				{
					this.grid_multiTrack[1, i4].Value = this.m_sysParam.m_andorEM.m_iTracks[i4 * 2];
					this.grid_multiTrack[2, i4].Value = this.m_sysParam.m_andorEM.m_iTracks[i4 * 2 + 1];
				}
				switch (this.m_sysParam.m_andorEM.m_acquisitionMode)
				{
				case SysParam.AndorEM.ACQUISITION_MODE.SINGLE:
					this.tbx_numberOfAccumulations.Enabled = false;
					this.tbx_accumulationCycleTime.Enabled = false;
					this.tbx_kineticSeriesLength.Enabled = false;
					this.tbx_kineticCycleTime.Enabled = false;
					break;
				case SysParam.AndorEM.ACQUISITION_MODE.ACCUMULATE:
					this.tbx_numberOfAccumulations.Enabled = true;
					this.tbx_accumulationCycleTime.Enabled = true;
					this.tbx_kineticSeriesLength.Enabled = false;
					this.tbx_kineticCycleTime.Enabled = false;
					break;
				case SysParam.AndorEM.ACQUISITION_MODE.KINETIC:
					this.tbx_numberOfAccumulations.Enabled = true;
					this.tbx_accumulationCycleTime.Enabled = true;
					this.tbx_kineticSeriesLength.Enabled = true;
					this.tbx_kineticCycleTime.Enabled = true;
					break;
				}
				switch (this.m_sysParam.m_andorEM.m_shutterMode)
				{
				case SysParam.AndorEM.SHUTTER_MODE.FULLY_AUTO:
					this.rbtn_shutterFullyAuto.Checked = true;
					goto IL_BE4;
				case SysParam.AndorEM.SHUTTER_MODE.PERMANENTLY_OPEN:
					this.rbtn_shutterOpen.Checked = true;
					goto IL_BE4;
				case SysParam.AndorEM.SHUTTER_MODE.PERMANENTLY_CLOSE:
					this.rbtn_shutterClose.Checked = true;
					goto IL_BE4;
				case SysParam.AndorEM.SHUTTER_MODE.OPEN_FOR_ANY_SERIES:
					this.rbtn_shutterAuto.Checked = true;
					goto IL_BE4;
				}
				this.rbtn_shutterFullyAuto.Checked = true;
				IL_BE4:
				if (this.m_sysParam.m_andorEM.m_iTargetTemperature < this.m_sysParam.m_andorEM.m_iMinTemperature || this.m_sysParam.m_andorEM.m_iTargetTemperature > this.m_sysParam.m_andorEM.m_iMaxTemperature)
				{
					this.m_sysParam.m_andorEM.m_iTargetTemperature = this.m_sysParam.m_andorEM.m_iDefaultTemperature;
				}
				this.tbar_temperature.Value = this.m_sysParam.m_andorEM.m_iTargetTemperature;
				if (this.m_sysParam.m_andorEM.m_bEnableCooler)
				{
					this.rbtn_coolerOn.Checked = true;
				}
				else
				{
					this.rbtn_coolerOff.Checked = true;
				}
				this.ckb_coolerOnAtStartup.Checked = this.m_sysParam.m_andorEM.m_bEnableCoolerAtStart;
				this.ckb_enableEMGain.Checked = this.m_sysParam.m_andorEM.m_bEnableEMGain;
				this.nud_emGainLevel.Minimum = this.m_sysParam.m_andorEM.m_iMinEMGain;
				this.nud_emGainLevel.Maximum = this.m_sysParam.m_andorEM.m_iMaxEMGain;
				this.nud_emGainLevel.Enabled = this.m_sysParam.m_andorEM.m_bEnableEMGain;
				this.nud_emGainLevel.Value = this.m_sysParam.m_andorEM.m_iEMGain;
				this.ckb_baselineClamp.Checked = this.m_sysParam.m_andorEM.m_bEnableBaselineClamp;
			}
			this.cbx_acquisitionMode.SelectedIndexChanged += this.cbx_acquisitionMode_SelectedIndexChanged;
			this.cbx_triggering.SelectedIndexChanged += this.cbx_triggering_SelectedIndexChanged;
			this.cbx_readoutMode.SelectedIndexChanged += this.cbx_readoutMode_SelectedIndexChanged;
			this.cbx_shiftSpeed.SelectedIndexChanged += this.cbx_shiftSpeed_SelectedIndexChanged;
			this.cbx_readoutRate.SelectedIndexChanged += this.cbx_readoutRate_SelectedIndexChanged;
			this.cbx_preAmplifierGain.SelectedIndexChanged += this.cbx_preAmplifierGain_SelectedIndexChanged;
			this.tbx_exposureTime.KeyDown += this.tbx_exposureTime_KeyDown;
			this.tbx_numberOfAccumulations.KeyDown += this.tbx_numberOfAccumulations_KeyDown;
			this.tbx_accumulationCycleTime.KeyDown += this.tbx_accumulationCycleTime_KeyDown;
			this.tbx_kineticSeriesLength.KeyDown += this.tbx_kineticSeriesLength_KeyDown;
			this.tbx_kineticCycleTime.KeyDown += this.tbx_kineticCycleTime_KeyDown;
			this.ckb_cosmicRayFilter.CheckedChanged += this.ckb_cosmicRayFilter_CheckedChanged;
			this.rbtn_shutterFullyAuto.CheckedChanged += this.rbtn_shutterFullyAuto_CheckedChanged;
			this.rbtn_shutterOpen.CheckedChanged += this.rbtn_shutterOpen_CheckedChanged;
			this.rbtn_shutterClose.CheckedChanged += this.rbtn_shutterClose_CheckedChanged;
			this.rbtn_shutterAuto.CheckedChanged += this.rbtn_shutterAuto_CheckedChanged;
			this.tbar_temperature.Scroll += this.tbar_temperature_Scroll;
			this.rbtn_coolerOn.CheckedChanged += this.rbtn_coolerOn_CheckedChanged;
			this.ckb_coolerOnAtStartup.CheckedChanged += this.ckb_coolerOnAtStartup_CheckedChanged;
			this.ckb_enableEMGain.CheckedChanged += this.ckb_enableEMGain_CheckedChanged;
			this.nud_emGainLevel.ValueChanged += this.nud_emGainLevel_ValueChanged;
			this.ckb_baselineClamp.CheckedChanged += this.ckb_baselineClamp_CheckedChanged;
			this.pn_acquisitionSetting.Enabled = true;
			this.pn_shutterSetting.Enabled = true;
			this.pn_tempSetting.Enabled = true;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		private void tile_spectroSet_Click(object sender, EventArgs e)
		{
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000FCCB File Offset: 0x0000DECB
		private void tile_spectroDefault_Click(object sender, EventArgs e)
		{
			this.UpdateParameter(true);
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		private void cbx_acquisitionMode_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00008A84 File Offset: 0x00006C84
		private void cbx_triggering_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		private void cbx_shiftSpeed_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		private void cbx_readoutMode_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		private void cbx_readoutRate_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		private void cbx_preAmplifierGain_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000FCDC File Offset: 0x0000DEDC
		private void btn_setMultiTrack_Click(object sender, EventArgs e)
		{
			int iTrackCount = 0;
			for (int i = 0; i < this.grid_multiTrack.Rows.Count; i++)
			{
				if (this.grid_multiTrack[1, i].Value != null && this.grid_multiTrack[2, i].Value != null)
				{
					iTrackCount++;
				}
				else if (this.grid_multiTrack[1, i].Value != null || this.grid_multiTrack[2, i].Value != null)
				{
					MessageBox.Show("The start and end values of multi-track should be pairs.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.m_mainForm.UpdateStatus(null, false);
					return;
				}
			}
			if (iTrackCount == 0)
			{
				MessageBox.Show("There is no track data. Please insert multi-track values.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.m_mainForm.UpdateStatus(null, false);
				return;
			}
			int[] iTracks = new int[iTrackCount * 2];
			for (int j = 0; j < iTrackCount; j++)
			{
				if (!int.TryParse(this.grid_multiTrack[1, j].Value.ToString(), out iTracks[j * 2]) || !int.TryParse(this.grid_multiTrack[2, j].Value.ToString(), out iTracks[j * 2 + 1]))
				{
					MessageBox.Show("The start and end values of multi-track should be integer.", "RAON-Spec", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.m_mainForm.UpdateStatus(null, false);
					return;
				}
			}
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000FE33 File Offset: 0x0000E033
		private void tbx_exposureTime_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SetupSpectorscopyCCD(true);
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000FE33 File Offset: 0x0000E033
		private void tbx_numberOfAccumulations_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SetupSpectorscopyCCD(true);
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000FE33 File Offset: 0x0000E033
		private void tbx_accumulationCycleTime_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SetupSpectorscopyCCD(true);
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000FE33 File Offset: 0x0000E033
		private void tbx_kineticSeriesLength_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SetupSpectorscopyCCD(true);
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000FE33 File Offset: 0x0000E033
		private void tbx_kineticCycleTime_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				this.SetupSpectorscopyCCD(true);
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		private void ckb_cosmicRayFilter_CheckedChanged(object sender, EventArgs e)
		{
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000FE46 File Offset: 0x0000E046
		private void rbtn_shutterFullyAuto_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_shutterFullyAuto.Checked)
			{
				this.SetupSpectorscopyCCD(true);
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000FE5C File Offset: 0x0000E05C
		private void rbtn_shutterOpen_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_shutterOpen.Checked)
			{
				this.SetupSpectorscopyCCD(true);
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000FE72 File Offset: 0x0000E072
		private void rbtn_shutterClose_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_shutterClose.Checked)
			{
				this.SetupSpectorscopyCCD(true);
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000FE88 File Offset: 0x0000E088
		private void rbtn_shutterAuto_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_shutterAuto.Checked)
			{
				this.SetupSpectorscopyCCD(true);
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000FEA0 File Offset: 0x0000E0A0
		private void tbar_temperature_Scroll(object sender, ScrollEventArgs e)
		{
			this.lb_currentTemperature.Text = this.tbar_temperature.Value.ToString() + " ℃";
			this.lb_currentTemperature.SetBounds(this.tbar_temperature.Location.X + this.tbar_temperature.Width / 2 + (e.NewValue - e.OldValue), this.lb_currentTemperature.Location.Y, this.lb_currentTemperature.Width, this.lb_currentTemperature.Height);
			this.lb_currentTemperature.Visible = true;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000FF44 File Offset: 0x0000E144
		private void tbar_temperature_MouseUp(object sender, MouseEventArgs e)
		{
			if (this.rbtn_coolerOn.Checked)
			{
				this.SetupSpectorscopyCCD(true);
			}
			this.lb_currentTemperature.Visible = false;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000FF66 File Offset: 0x0000E166
		private void rbtn_coolerOn_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_coolerOn.Checked)
			{
				this.SetupSpectorscopyCCD(true);
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000FF7C File Offset: 0x0000E17C
		private void rbtn_coolerOff_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_coolerOff.Checked)
			{
				this.SetupSpectorscopyCCD(true);
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000FF92 File Offset: 0x0000E192
		private void ckb_coolerOnAtStartup_CheckedChanged(object sender, EventArgs e)
		{
			this.m_sysParam.m_andorEM.m_bEnableCoolerAtStart = this.ckb_coolerOnAtStartup.Checked;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		private void ckb_enableEMGain_CheckedChanged(object sender, EventArgs e)
		{
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		private void nud_emGainLevel_ValueChanged(object sender, EventArgs e)
		{
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000FCC2 File Offset: 0x0000DEC2
		private void ckb_baselineClamp_CheckedChanged(object sender, EventArgs e)
		{
			this.SetupSpectorscopyCCD(true);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000FFAF File Offset: 0x0000E1AF
		private void rbtn_accumulationSum_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_accumulationSum.Checked)
			{
				this.m_sysParam.m_andorEM.m_accumulationType = SysParam.AndorEM.ACCUMULATION_TYPE.SUM;
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000FFCF File Offset: 0x0000E1CF
		private void rbtn_accumulationAverage_CheckedChanged(object sender, EventArgs e)
		{
			if (this.rbtn_accumulationAverage.Checked)
			{
				this.m_sysParam.m_andorEM.m_accumulationType = SysParam.AndorEM.ACCUMULATION_TYPE.AVERAGE;
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000FFEF File Offset: 0x0000E1EF
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00010010 File Offset: 0x0000E210
		private void InitializeComponent()
		{
			DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
			DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
			this.panel7 = new Panel();
			this.tile_spectroDefault = new MetroTile();
			this.tile_spectroSet = new MetroTile();
			this.panel145 = new Panel();
			this.panel148 = new Panel();
			this.panel149 = new Panel();
			this.panel150 = new Panel();
			this.pn_acquisitionSetting = new Panel();
			this.panel10 = new Panel();
			this.rbtn_accumulationAverage = new MetroRadioButton();
			this.rbtn_accumulationSum = new MetroRadioButton();
			this.ckb_baselineClamp = new MetroCheckBox();
			this.nud_emGainLevel = new NumericUpDown();
			this.label_emGain = new Label();
			this.ckb_enableEMGain = new MetroCheckBox();
			this.ckb_cosmicRayFilter = new MetroCheckBox();
			this.btn_setMultiTrack = new Button();
			this.tbx_kineticCycleTime = new TextBox();
			this.grid_multiTrack = new DataGridView();
			this._Tracks = new DataGridViewTextBoxColumn();
			this._Start = new DataGridViewTextBoxColumn();
			this._End = new DataGridViewTextBoxColumn();
			this.tbx_kineticSeriesLength = new TextBox();
			this.panel18 = new Panel();
			this.panel19 = new Panel();
			this.tbx_exposureTime = new TextBox();
			this.label1 = new Label();
			this.tbx_numberOfAccumulations = new TextBox();
			this.label2 = new Label();
			this.tbx_accumulationCycleTime = new TextBox();
			this.cbx_acquisitionMode = new MetroComboBox();
			this.label13 = new Label();
			this.label4 = new Label();
			this.label12 = new Label();
			this.cbx_triggering = new MetroComboBox();
			this.label11 = new Label();
			this.label5 = new Label();
			this.label10 = new Label();
			this.cbx_readoutMode = new MetroComboBox();
			this.label9 = new Label();
			this.label6 = new Label();
			this.cbx_shiftSpeed = new MetroComboBox();
			this.label7 = new Label();
			this.cbx_readoutRate = new MetroComboBox();
			this.label8 = new Label();
			this.cbx_preAmplifierGain = new MetroComboBox();
			this.panel82 = new Panel();
			this.panel83 = new Panel();
			this.panel84 = new Panel();
			this.panel85 = new Panel();
			this.pn_shutterSetting = new Panel();
			this.rbtn_shutterAuto = new MetroRadioButton();
			this.panel21 = new Panel();
			this.panel22 = new Panel();
			this.rbtn_shutterClose = new MetroRadioButton();
			this.label17 = new Label();
			this.rbtn_shutterOpen = new MetroRadioButton();
			this.rbtn_shutterFullyAuto = new MetroRadioButton();
			this.panel1 = new Panel();
			this.panel2 = new Panel();
			this.panel3 = new Panel();
			this.panel4 = new Panel();
			this.pn_tempSetting = new Panel();
			this.lb_currentTemperature = new Label();
			this.rbtn_coolerOff = new MetroRadioButton();
			this.tbar_temperature = new MetroTrackBar();
			this.rbtn_coolerOn = new MetroRadioButton();
			this.ckb_coolerOnAtStartup = new MetroCheckBox();
			this.lb_tempMax = new Label();
			this.panel32 = new Panel();
			this.panel33 = new Panel();
			this.lb_tempMin = new Label();
			this.label18 = new Label();
			this.panel5 = new Panel();
			this.panel6 = new Panel();
			this.panel8 = new Panel();
			this.panel9 = new Panel();
			this.panel7.SuspendLayout();
			this.panel148.SuspendLayout();
			this.pn_acquisitionSetting.SuspendLayout();
			this.panel10.SuspendLayout();
			((ISupportInitialize)this.nud_emGainLevel).BeginInit();
			((ISupportInitialize)this.grid_multiTrack).BeginInit();
			this.panel18.SuspendLayout();
			this.panel83.SuspendLayout();
			this.pn_shutterSetting.SuspendLayout();
			this.panel21.SuspendLayout();
			this.panel2.SuspendLayout();
			this.pn_tempSetting.SuspendLayout();
			this.panel32.SuspendLayout();
			this.panel6.SuspendLayout();
			base.SuspendLayout();
			this.panel7.BackColor = Color.Transparent;
			this.panel7.Controls.Add(this.tile_spectroDefault);
			this.panel7.Controls.Add(this.tile_spectroSet);
			this.panel7.Dock = DockStyle.Left;
			this.panel7.Location = new Point(0, 0);
			this.panel7.Name = "panel7";
			this.panel7.Padding = new Padding(0, 5, 0, 5);
			this.panel7.Size = new Size(100, 142);
			this.panel7.TabIndex = 56;
			this.tile_spectroDefault.ActiveControl = null;
			this.tile_spectroDefault.BackColor = Color.FromArgb(0, 122, 204);
			this.tile_spectroDefault.Dock = DockStyle.Bottom;
			this.tile_spectroDefault.Location = new Point(0, 77);
			this.tile_spectroDefault.Name = "tile_spectroDefault";
			this.tile_spectroDefault.Size = new Size(100, 60);
			this.tile_spectroDefault.TabIndex = 28;
			this.tile_spectroDefault.Text = "Default";
			this.tile_spectroDefault.TileTextFontWeight = MetroTileTextWeight.Regular;
			this.tile_spectroDefault.UseCustomBackColor = true;
			this.tile_spectroDefault.UseSelectable = true;
			this.tile_spectroDefault.Click += this.tile_spectroDefault_Click;
			this.tile_spectroSet.ActiveControl = null;
			this.tile_spectroSet.BackColor = Color.FromArgb(0, 122, 204);
			this.tile_spectroSet.Dock = DockStyle.Top;
			this.tile_spectroSet.Location = new Point(0, 5);
			this.tile_spectroSet.Name = "tile_spectroSet";
			this.tile_spectroSet.Size = new Size(100, 60);
			this.tile_spectroSet.TabIndex = 27;
			this.tile_spectroSet.Text = "Set";
			this.tile_spectroSet.TileTextFontWeight = MetroTileTextWeight.Regular;
			this.tile_spectroSet.UseCustomBackColor = true;
			this.tile_spectroSet.UseSelectable = true;
			this.tile_spectroSet.Click += this.tile_spectroSet_Click;
			this.panel145.BackColor = Color.Transparent;
			this.panel145.Dock = DockStyle.Left;
			this.panel145.Location = new Point(100, 0);
			this.panel145.Name = "panel145";
			this.panel145.Padding = new Padding(0, 5, 0, 5);
			this.panel145.Size = new Size(5, 142);
			this.panel145.TabIndex = 67;
			this.panel148.BackColor = Color.Transparent;
			this.panel148.Controls.Add(this.panel149);
			this.panel148.Dock = DockStyle.Left;
			this.panel148.Location = new Point(105, 0);
			this.panel148.Name = "panel148";
			this.panel148.Padding = new Padding(0, 5, 0, 5);
			this.panel148.Size = new Size(1, 142);
			this.panel148.TabIndex = 69;
			this.panel149.BackColor = Color.DimGray;
			this.panel149.Dock = DockStyle.Fill;
			this.panel149.Location = new Point(0, 5);
			this.panel149.Name = "panel149";
			this.panel149.Padding = new Padding(0, 5, 0, 5);
			this.panel149.Size = new Size(1, 132);
			this.panel149.TabIndex = 3;
			this.panel150.BackColor = Color.Transparent;
			this.panel150.Dock = DockStyle.Left;
			this.panel150.Location = new Point(106, 0);
			this.panel150.Name = "panel150";
			this.panel150.Padding = new Padding(0, 5, 0, 5);
			this.panel150.Size = new Size(5, 142);
			this.panel150.TabIndex = 70;
			this.pn_acquisitionSetting.BackColor = Color.Transparent;
			this.pn_acquisitionSetting.Controls.Add(this.panel10);
			this.pn_acquisitionSetting.Controls.Add(this.ckb_baselineClamp);
			this.pn_acquisitionSetting.Controls.Add(this.nud_emGainLevel);
			this.pn_acquisitionSetting.Controls.Add(this.label_emGain);
			this.pn_acquisitionSetting.Controls.Add(this.ckb_enableEMGain);
			this.pn_acquisitionSetting.Controls.Add(this.ckb_cosmicRayFilter);
			this.pn_acquisitionSetting.Controls.Add(this.btn_setMultiTrack);
			this.pn_acquisitionSetting.Controls.Add(this.tbx_kineticCycleTime);
			this.pn_acquisitionSetting.Controls.Add(this.grid_multiTrack);
			this.pn_acquisitionSetting.Controls.Add(this.tbx_kineticSeriesLength);
			this.pn_acquisitionSetting.Controls.Add(this.panel18);
			this.pn_acquisitionSetting.Controls.Add(this.tbx_exposureTime);
			this.pn_acquisitionSetting.Controls.Add(this.label1);
			this.pn_acquisitionSetting.Controls.Add(this.tbx_numberOfAccumulations);
			this.pn_acquisitionSetting.Controls.Add(this.label2);
			this.pn_acquisitionSetting.Controls.Add(this.tbx_accumulationCycleTime);
			this.pn_acquisitionSetting.Controls.Add(this.cbx_acquisitionMode);
			this.pn_acquisitionSetting.Controls.Add(this.label13);
			this.pn_acquisitionSetting.Controls.Add(this.label4);
			this.pn_acquisitionSetting.Controls.Add(this.label12);
			this.pn_acquisitionSetting.Controls.Add(this.cbx_triggering);
			this.pn_acquisitionSetting.Controls.Add(this.label11);
			this.pn_acquisitionSetting.Controls.Add(this.label5);
			this.pn_acquisitionSetting.Controls.Add(this.label10);
			this.pn_acquisitionSetting.Controls.Add(this.cbx_readoutMode);
			this.pn_acquisitionSetting.Controls.Add(this.label9);
			this.pn_acquisitionSetting.Controls.Add(this.label6);
			this.pn_acquisitionSetting.Controls.Add(this.cbx_shiftSpeed);
			this.pn_acquisitionSetting.Controls.Add(this.label7);
			this.pn_acquisitionSetting.Controls.Add(this.cbx_readoutRate);
			this.pn_acquisitionSetting.Controls.Add(this.label8);
			this.pn_acquisitionSetting.Controls.Add(this.cbx_preAmplifierGain);
			this.pn_acquisitionSetting.Dock = DockStyle.Left;
			this.pn_acquisitionSetting.Location = new Point(111, 0);
			this.pn_acquisitionSetting.Name = "pn_acquisitionSetting";
			this.pn_acquisitionSetting.Padding = new Padding(0, 5, 0, 5);
			this.pn_acquisitionSetting.Size = new Size(1383, 142);
			this.pn_acquisitionSetting.TabIndex = 85;
			this.panel10.Controls.Add(this.rbtn_accumulationAverage);
			this.panel10.Controls.Add(this.rbtn_accumulationSum);
			this.panel10.Location = new Point(943, 102);
			this.panel10.Name = "panel10";
			this.panel10.Size = new Size(130, 25);
			this.panel10.TabIndex = 205;
			this.rbtn_accumulationAverage.AutoSize = true;
			this.rbtn_accumulationAverage.ForeColor = Color.White;
			this.rbtn_accumulationAverage.Location = new Point(56, 5);
			this.rbtn_accumulationAverage.Name = "rbtn_accumulationAverage";
			this.rbtn_accumulationAverage.Size = new Size(66, 15);
			this.rbtn_accumulationAverage.TabIndex = 26;
			this.rbtn_accumulationAverage.Text = "Average";
			this.rbtn_accumulationAverage.Theme = MetroThemeStyle.Dark;
			this.rbtn_accumulationAverage.UseCustomForeColor = true;
			this.rbtn_accumulationAverage.UseSelectable = true;
			this.rbtn_accumulationAverage.CheckedChanged += this.rbtn_accumulationAverage_CheckedChanged;
			this.rbtn_accumulationSum.AutoSize = true;
			this.rbtn_accumulationSum.Checked = true;
			this.rbtn_accumulationSum.ForeColor = Color.White;
			this.rbtn_accumulationSum.Location = new Point(3, 5);
			this.rbtn_accumulationSum.Name = "rbtn_accumulationSum";
			this.rbtn_accumulationSum.Size = new Size(47, 15);
			this.rbtn_accumulationSum.TabIndex = 25;
			this.rbtn_accumulationSum.TabStop = true;
			this.rbtn_accumulationSum.Text = "Sum";
			this.rbtn_accumulationSum.Theme = MetroThemeStyle.Dark;
			this.rbtn_accumulationSum.UseCustomForeColor = true;
			this.rbtn_accumulationSum.UseSelectable = true;
			this.rbtn_accumulationSum.CheckedChanged += this.rbtn_accumulationSum_CheckedChanged;
			this.ckb_baselineClamp.AutoSize = true;
			this.ckb_baselineClamp.ForeColor = Color.White;
			this.ckb_baselineClamp.Location = new Point(1214, 107);
			this.ckb_baselineClamp.Name = "ckb_baselineClamp";
			this.ckb_baselineClamp.Size = new Size(104, 15);
			this.ckb_baselineClamp.TabIndex = 203;
			this.ckb_baselineClamp.Text = "Baseline Clamp";
			this.ckb_baselineClamp.Theme = MetroThemeStyle.Dark;
			this.ckb_baselineClamp.UseCustomForeColor = true;
			this.ckb_baselineClamp.UseSelectable = true;
			this.ckb_baselineClamp.CheckedChanged += this.ckb_baselineClamp_CheckedChanged;
			this.nud_emGainLevel.BackColor = Color.FromArgb(17, 17, 17);
			this.nud_emGainLevel.ForeColor = Color.White;
			this.nud_emGainLevel.Location = new Point(1327, 71);
			NumericUpDown numericUpDown = this.nud_emGainLevel;
			int[] array = new int[4];
			array[0] = 300;
			numericUpDown.Maximum = new decimal(array);
			this.nud_emGainLevel.Name = "nud_emGainLevel";
			this.nud_emGainLevel.Size = new Size(50, 25);
			this.nud_emGainLevel.TabIndex = 202;
			this.nud_emGainLevel.TextAlign = HorizontalAlignment.Right;
			NumericUpDown numericUpDown2 = this.nud_emGainLevel;
			int[] array2 = new int[4];
			array2[0] = 1;
			numericUpDown2.Value = new decimal(array2);
			this.nud_emGainLevel.ValueChanged += this.nud_emGainLevel_ValueChanged;
			this.label_emGain.AutoSize = true;
			this.label_emGain.BackColor = Color.FromArgb(17, 17, 17);
			this.label_emGain.ForeColor = Color.White;
			this.label_emGain.Location = new Point(1214, 73);
			this.label_emGain.Name = "label_emGain";
			this.label_emGain.Size = new Size(93, 17);
			this.label_emGain.TabIndex = 201;
			this.label_emGain.Text = "EM Gain Level";
			this.label_emGain.TextAlign = ContentAlignment.MiddleLeft;
			this.ckb_enableEMGain.AutoSize = true;
			this.ckb_enableEMGain.ForeColor = Color.White;
			this.ckb_enableEMGain.Location = new Point(1214, 45);
			this.ckb_enableEMGain.Name = "ckb_enableEMGain";
			this.ckb_enableEMGain.Size = new Size(105, 15);
			this.ckb_enableEMGain.TabIndex = 78;
			this.ckb_enableEMGain.Text = "Enable EM Gain";
			this.ckb_enableEMGain.Theme = MetroThemeStyle.Dark;
			this.ckb_enableEMGain.UseCustomForeColor = true;
			this.ckb_enableEMGain.UseSelectable = true;
			this.ckb_enableEMGain.CheckedChanged += this.ckb_enableEMGain_CheckedChanged;
			this.ckb_cosmicRayFilter.AutoSize = true;
			this.ckb_cosmicRayFilter.ForeColor = Color.White;
			this.ckb_cosmicRayFilter.Location = new Point(1079, 107);
			this.ckb_cosmicRayFilter.Name = "ckb_cosmicRayFilter";
			this.ckb_cosmicRayFilter.Size = new Size(114, 15);
			this.ckb_cosmicRayFilter.TabIndex = 53;
			this.ckb_cosmicRayFilter.Text = "Cosmic Ray Filter";
			this.ckb_cosmicRayFilter.Theme = MetroThemeStyle.Dark;
			this.ckb_cosmicRayFilter.UseCustomForeColor = true;
			this.ckb_cosmicRayFilter.UseSelectable = true;
			this.btn_setMultiTrack.BackColor = Color.Transparent;
			this.btn_setMultiTrack.FlatStyle = FlatStyle.Popup;
			this.btn_setMultiTrack.ForeColor = Color.White;
			this.btn_setMultiTrack.Location = new Point(451, 37);
			this.btn_setMultiTrack.Name = "btn_setMultiTrack";
			this.btn_setMultiTrack.Size = new Size(25, 23);
			this.btn_setMultiTrack.TabIndex = 77;
			this.btn_setMultiTrack.UseVisualStyleBackColor = false;
			this.btn_setMultiTrack.Visible = false;
			this.btn_setMultiTrack.Click += this.btn_setMultiTrack_Click;
			this.tbx_kineticCycleTime.BackColor = Color.FromArgb(17, 17, 17);
			this.tbx_kineticCycleTime.BorderStyle = BorderStyle.FixedSingle;
			this.tbx_kineticCycleTime.Enabled = false;
			this.tbx_kineticCycleTime.ForeColor = Color.White;
			this.tbx_kineticCycleTime.Location = new Point(1099, 71);
			this.tbx_kineticCycleTime.Name = "tbx_kineticCycleTime";
			this.tbx_kineticCycleTime.Size = new Size(70, 25);
			this.tbx_kineticCycleTime.TabIndex = 75;
			this.tbx_kineticCycleTime.TextAlign = HorizontalAlignment.Right;
			this.tbx_kineticCycleTime.KeyDown += this.tbx_kineticCycleTime_KeyDown;
			this.grid_multiTrack.BackgroundColor = Color.FromArgb(17, 17, 17);
			this.grid_multiTrack.BorderStyle = BorderStyle.None;
			dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle.BackColor = SystemColors.Control;
			dataGridViewCellStyle.Font = new Font("맑은 고딕", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 129);
			dataGridViewCellStyle.ForeColor = Color.Black;
			dataGridViewCellStyle.SelectionBackColor = SystemColors.Highlight;
			dataGridViewCellStyle.SelectionForeColor = SystemColors.HighlightText;
			dataGridViewCellStyle.WrapMode = DataGridViewTriState.True;
			this.grid_multiTrack.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
			this.grid_multiTrack.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.grid_multiTrack.Columns.AddRange(new DataGridViewColumn[]
			{
				this._Tracks,
				this._Start,
				this._End
			});
			this.grid_multiTrack.EnableHeadersVisualStyles = false;
			this.grid_multiTrack.Location = new Point(482, 37);
			this.grid_multiTrack.Name = "grid_multiTrack";
			this.grid_multiTrack.RowHeadersWidth = 4;
			dataGridViewCellStyle2.BackColor = Color.FromArgb(17, 17, 17);
			dataGridViewCellStyle2.ForeColor = Color.DarkGray;
			this.grid_multiTrack.RowsDefaultCellStyle = dataGridViewCellStyle2;
			this.grid_multiTrack.RowTemplate.Height = 23;
			this.grid_multiTrack.Size = new Size(178, 95);
			this.grid_multiTrack.TabIndex = 76;
			this.grid_multiTrack.Visible = false;
			this._Tracks.HeaderText = "N";
			this._Tracks.Name = "_Tracks";
			this._Tracks.ReadOnly = true;
			this._Tracks.SortMode = DataGridViewColumnSortMode.NotSortable;
			this._Tracks.Width = 30;
			this._Start.HeaderText = "Start";
			this._Start.Name = "_Start";
			this._Start.SortMode = DataGridViewColumnSortMode.NotSortable;
			this._Start.Width = 63;
			this._End.HeaderText = "End";
			this._End.Name = "_End";
			this._End.SortMode = DataGridViewColumnSortMode.NotSortable;
			this._End.Width = 63;
			this.tbx_kineticSeriesLength.BackColor = Color.FromArgb(17, 17, 17);
			this.tbx_kineticSeriesLength.BorderStyle = BorderStyle.FixedSingle;
			this.tbx_kineticSeriesLength.Enabled = false;
			this.tbx_kineticSeriesLength.ForeColor = Color.White;
			this.tbx_kineticSeriesLength.Location = new Point(1099, 40);
			this.tbx_kineticSeriesLength.Name = "tbx_kineticSeriesLength";
			this.tbx_kineticSeriesLength.Size = new Size(70, 25);
			this.tbx_kineticSeriesLength.TabIndex = 74;
			this.tbx_kineticSeriesLength.TextAlign = HorizontalAlignment.Right;
			this.tbx_kineticSeriesLength.KeyDown += this.tbx_kineticSeriesLength_KeyDown;
			this.panel18.BackColor = Color.Transparent;
			this.panel18.Controls.Add(this.panel19);
			this.panel18.Dock = DockStyle.Top;
			this.panel18.Location = new Point(0, 30);
			this.panel18.Name = "panel18";
			this.panel18.Padding = new Padding(5, 0, 5, 0);
			this.panel18.Size = new Size(1383, 1);
			this.panel18.TabIndex = 31;
			this.panel19.BackColor = Color.DimGray;
			this.panel19.Dock = DockStyle.Fill;
			this.panel19.Location = new Point(5, 0);
			this.panel19.Name = "panel19";
			this.panel19.Size = new Size(1373, 1);
			this.panel19.TabIndex = 3;
			this.tbx_exposureTime.BackColor = Color.FromArgb(17, 17, 17);
			this.tbx_exposureTime.BorderStyle = BorderStyle.FixedSingle;
			this.tbx_exposureTime.ForeColor = Color.White;
			this.tbx_exposureTime.Location = new Point(867, 40);
			this.tbx_exposureTime.Name = "tbx_exposureTime";
			this.tbx_exposureTime.Size = new Size(70, 25);
			this.tbx_exposureTime.TabIndex = 73;
			this.tbx_exposureTime.TextAlign = HorizontalAlignment.Right;
			this.tbx_exposureTime.KeyDown += this.tbx_exposureTime_KeyDown;
			this.label1.BackColor = Color.Transparent;
			this.label1.Dock = DockStyle.Top;
			this.label1.ForeColor = Color.White;
			this.label1.Location = new Point(0, 5);
			this.label1.Name = "label1";
			this.label1.Size = new Size(1383, 25);
			this.label1.TabIndex = 30;
			this.label1.Text = " Acquisition Setting";
			this.label1.TextAlign = ContentAlignment.MiddleLeft;
			this.tbx_numberOfAccumulations.BackColor = Color.FromArgb(17, 17, 17);
			this.tbx_numberOfAccumulations.BorderStyle = BorderStyle.FixedSingle;
			this.tbx_numberOfAccumulations.Enabled = false;
			this.tbx_numberOfAccumulations.ForeColor = Color.White;
			this.tbx_numberOfAccumulations.Location = new Point(867, 71);
			this.tbx_numberOfAccumulations.Name = "tbx_numberOfAccumulations";
			this.tbx_numberOfAccumulations.Size = new Size(70, 25);
			this.tbx_numberOfAccumulations.TabIndex = 72;
			this.tbx_numberOfAccumulations.TextAlign = HorizontalAlignment.Right;
			this.tbx_numberOfAccumulations.KeyDown += this.tbx_numberOfAccumulations_KeyDown;
			this.label2.AutoSize = true;
			this.label2.BackColor = Color.Transparent;
			this.label2.ForeColor = Color.White;
			this.label2.Location = new Point(6, 43);
			this.label2.Name = "label2";
			this.label2.Size = new Size(114, 17);
			this.label2.TabIndex = 54;
			this.label2.Text = "Acquisition Mode";
			this.tbx_accumulationCycleTime.BackColor = Color.FromArgb(17, 17, 17);
			this.tbx_accumulationCycleTime.BorderStyle = BorderStyle.FixedSingle;
			this.tbx_accumulationCycleTime.Enabled = false;
			this.tbx_accumulationCycleTime.ForeColor = Color.White;
			this.tbx_accumulationCycleTime.Location = new Point(867, 102);
			this.tbx_accumulationCycleTime.Name = "tbx_accumulationCycleTime";
			this.tbx_accumulationCycleTime.Size = new Size(70, 25);
			this.tbx_accumulationCycleTime.TabIndex = 71;
			this.tbx_accumulationCycleTime.TextAlign = HorizontalAlignment.Right;
			this.tbx_accumulationCycleTime.KeyDown += this.tbx_accumulationCycleTime_KeyDown;
			this.cbx_acquisitionMode.FontSize = MetroComboBoxSize.Small;
			this.cbx_acquisitionMode.ForeColor = Color.White;
			this.cbx_acquisitionMode.FormattingEnabled = true;
			this.cbx_acquisitionMode.ItemHeight = 19;
			this.cbx_acquisitionMode.Items.AddRange(new object[]
			{
				"Single",
				"Accumulate",
				"Kinetic"
			});
			this.cbx_acquisitionMode.Location = new Point(126, 40);
			this.cbx_acquisitionMode.Name = "cbx_acquisitionMode";
			this.cbx_acquisitionMode.Size = new Size(95, 25);
			this.cbx_acquisitionMode.TabIndex = 55;
			this.cbx_acquisitionMode.Theme = MetroThemeStyle.Dark;
			this.cbx_acquisitionMode.UseCustomForeColor = true;
			this.cbx_acquisitionMode.UseSelectable = true;
			this.cbx_acquisitionMode.SelectedIndexChanged += this.cbx_acquisitionMode_SelectedIndexChanged;
			this.label13.AutoSize = true;
			this.label13.BackColor = Color.Transparent;
			this.label13.ForeColor = Color.White;
			this.label13.Location = new Point(940, 74);
			this.label13.Name = "label13";
			this.label13.Size = new Size(153, 17);
			this.label13.TabIndex = 70;
			this.label13.Text = "Kinetic Cycle Time (secs)";
			this.label4.AutoSize = true;
			this.label4.BackColor = Color.Transparent;
			this.label4.ForeColor = Color.White;
			this.label4.Location = new Point(6, 74);
			this.label4.Name = "label4";
			this.label4.Size = new Size(70, 17);
			this.label4.TabIndex = 56;
			this.label4.Text = "Triggering";
			this.label12.AutoSize = true;
			this.label12.BackColor = Color.Transparent;
			this.label12.ForeColor = Color.White;
			this.label12.Location = new Point(940, 43);
			this.label12.Name = "label12";
			this.label12.Size = new Size(133, 17);
			this.label12.TabIndex = 69;
			this.label12.Text = "Kinetic Series Length";
			this.cbx_triggering.Enabled = false;
			this.cbx_triggering.FontSize = MetroComboBoxSize.Small;
			this.cbx_triggering.ForeColor = Color.White;
			this.cbx_triggering.FormattingEnabled = true;
			this.cbx_triggering.ItemHeight = 19;
			this.cbx_triggering.Items.AddRange(new object[]
			{
				"Internal"
			});
			this.cbx_triggering.Location = new Point(126, 71);
			this.cbx_triggering.Name = "cbx_triggering";
			this.cbx_triggering.Size = new Size(95, 25);
			this.cbx_triggering.TabIndex = 57;
			this.cbx_triggering.Theme = MetroThemeStyle.Dark;
			this.cbx_triggering.UseCustomForeColor = true;
			this.cbx_triggering.UseSelectable = true;
			this.cbx_triggering.SelectedIndexChanged += this.cbx_triggering_SelectedIndexChanged;
			this.label11.AutoSize = true;
			this.label11.BackColor = Color.Transparent;
			this.label11.ForeColor = Color.White;
			this.label11.Location = new Point(666, 105);
			this.label11.Name = "label11";
			this.label11.Size = new Size(195, 17);
			this.label11.TabIndex = 68;
			this.label11.Text = "Accumulation Cycle Time (secs)";
			this.label5.AutoSize = true;
			this.label5.BackColor = Color.Transparent;
			this.label5.ForeColor = Color.White;
			this.label5.Location = new Point(227, 43);
			this.label5.Name = "label5";
			this.label5.Size = new Size(98, 17);
			this.label5.TabIndex = 58;
			this.label5.Text = "Readout Mode";
			this.label10.AutoSize = true;
			this.label10.BackColor = Color.Transparent;
			this.label10.ForeColor = Color.White;
			this.label10.Location = new Point(666, 74);
			this.label10.Name = "label10";
			this.label10.Size = new Size(166, 17);
			this.label10.TabIndex = 67;
			this.label10.Text = "Number of Accumulations";
			this.cbx_readoutMode.FontSize = MetroComboBoxSize.Small;
			this.cbx_readoutMode.ForeColor = Color.White;
			this.cbx_readoutMode.FormattingEnabled = true;
			this.cbx_readoutMode.ItemHeight = 19;
			this.cbx_readoutMode.Items.AddRange(new object[]
			{
				"FVB",
				"Image",
				"Multi-Track"
			});
			this.cbx_readoutMode.Location = new Point(350, 40);
			this.cbx_readoutMode.Name = "cbx_readoutMode";
			this.cbx_readoutMode.Size = new Size(95, 25);
			this.cbx_readoutMode.TabIndex = 59;
			this.cbx_readoutMode.Theme = MetroThemeStyle.Dark;
			this.cbx_readoutMode.UseCustomForeColor = true;
			this.cbx_readoutMode.UseSelectable = true;
			this.cbx_readoutMode.SelectedIndexChanged += this.cbx_readoutMode_SelectedIndexChanged;
			this.label9.AutoSize = true;
			this.label9.BackColor = Color.Transparent;
			this.label9.ForeColor = Color.White;
			this.label9.Location = new Point(666, 43);
			this.label9.Name = "label9";
			this.label9.Size = new Size(134, 17);
			this.label9.TabIndex = 66;
			this.label9.Text = "Exposure Time (secs)";
			this.label6.AutoSize = true;
			this.label6.BackColor = Color.Transparent;
			this.label6.ForeColor = Color.White;
			this.label6.Location = new Point(6, 105);
			this.label6.Name = "label6";
			this.label6.Size = new Size(76, 17);
			this.label6.TabIndex = 60;
			this.label6.Text = "Shift Speed";
			this.cbx_shiftSpeed.FontSize = MetroComboBoxSize.Small;
			this.cbx_shiftSpeed.ForeColor = Color.White;
			this.cbx_shiftSpeed.FormattingEnabled = true;
			this.cbx_shiftSpeed.ItemHeight = 19;
			this.cbx_shiftSpeed.Location = new Point(126, 102);
			this.cbx_shiftSpeed.Name = "cbx_shiftSpeed";
			this.cbx_shiftSpeed.Size = new Size(95, 25);
			this.cbx_shiftSpeed.TabIndex = 61;
			this.cbx_shiftSpeed.Theme = MetroThemeStyle.Dark;
			this.cbx_shiftSpeed.UseCustomForeColor = true;
			this.cbx_shiftSpeed.UseSelectable = true;
			this.cbx_shiftSpeed.SelectedIndexChanged += this.cbx_shiftSpeed_SelectedIndexChanged;
			this.label7.AutoSize = true;
			this.label7.BackColor = Color.Transparent;
			this.label7.ForeColor = Color.White;
			this.label7.Location = new Point(227, 74);
			this.label7.Name = "label7";
			this.label7.Size = new Size(89, 17);
			this.label7.TabIndex = 62;
			this.label7.Text = "Readout Rate";
			this.cbx_readoutRate.FontSize = MetroComboBoxSize.Small;
			this.cbx_readoutRate.ForeColor = Color.White;
			this.cbx_readoutRate.FormattingEnabled = true;
			this.cbx_readoutRate.ItemHeight = 19;
			this.cbx_readoutRate.Location = new Point(350, 71);
			this.cbx_readoutRate.Name = "cbx_readoutRate";
			this.cbx_readoutRate.Size = new Size(95, 25);
			this.cbx_readoutRate.TabIndex = 63;
			this.cbx_readoutRate.Theme = MetroThemeStyle.Dark;
			this.cbx_readoutRate.UseCustomForeColor = true;
			this.cbx_readoutRate.UseSelectable = true;
			this.cbx_readoutRate.SelectedIndexChanged += this.cbx_readoutRate_SelectedIndexChanged;
			this.label8.AutoSize = true;
			this.label8.BackColor = Color.Transparent;
			this.label8.ForeColor = Color.White;
			this.label8.Location = new Point(227, 105);
			this.label8.Name = "label8";
			this.label8.Size = new Size(117, 17);
			this.label8.TabIndex = 64;
			this.label8.Text = "Pre-Amplifier Gain";
			this.cbx_preAmplifierGain.FontSize = MetroComboBoxSize.Small;
			this.cbx_preAmplifierGain.ForeColor = Color.White;
			this.cbx_preAmplifierGain.FormattingEnabled = true;
			this.cbx_preAmplifierGain.ItemHeight = 19;
			this.cbx_preAmplifierGain.Location = new Point(350, 102);
			this.cbx_preAmplifierGain.Name = "cbx_preAmplifierGain";
			this.cbx_preAmplifierGain.Size = new Size(95, 25);
			this.cbx_preAmplifierGain.TabIndex = 65;
			this.cbx_preAmplifierGain.Theme = MetroThemeStyle.Dark;
			this.cbx_preAmplifierGain.UseCustomForeColor = true;
			this.cbx_preAmplifierGain.UseSelectable = true;
			this.cbx_preAmplifierGain.SelectedIndexChanged += this.cbx_preAmplifierGain_SelectedIndexChanged;
			this.panel82.BackColor = Color.Transparent;
			this.panel82.Dock = DockStyle.Left;
			this.panel82.Location = new Point(1500, 0);
			this.panel82.Name = "panel82";
			this.panel82.Padding = new Padding(0, 5, 0, 5);
			this.panel82.Size = new Size(5, 142);
			this.panel82.TabIndex = 98;
			this.panel83.BackColor = Color.Transparent;
			this.panel83.Controls.Add(this.panel84);
			this.panel83.Dock = DockStyle.Left;
			this.panel83.Location = new Point(1499, 0);
			this.panel83.Name = "panel83";
			this.panel83.Padding = new Padding(0, 5, 0, 5);
			this.panel83.Size = new Size(1, 142);
			this.panel83.TabIndex = 97;
			this.panel84.BackColor = Color.DimGray;
			this.panel84.Dock = DockStyle.Fill;
			this.panel84.Location = new Point(0, 5);
			this.panel84.Name = "panel84";
			this.panel84.Padding = new Padding(0, 5, 0, 5);
			this.panel84.Size = new Size(1, 132);
			this.panel84.TabIndex = 3;
			this.panel85.BackColor = Color.Transparent;
			this.panel85.Dock = DockStyle.Left;
			this.panel85.Location = new Point(1494, 0);
			this.panel85.Name = "panel85";
			this.panel85.Padding = new Padding(0, 5, 0, 5);
			this.panel85.Size = new Size(5, 142);
			this.panel85.TabIndex = 96;
			this.pn_shutterSetting.BackColor = Color.Transparent;
			this.pn_shutterSetting.Controls.Add(this.rbtn_shutterAuto);
			this.pn_shutterSetting.Controls.Add(this.panel21);
			this.pn_shutterSetting.Controls.Add(this.rbtn_shutterClose);
			this.pn_shutterSetting.Controls.Add(this.label17);
			this.pn_shutterSetting.Controls.Add(this.rbtn_shutterOpen);
			this.pn_shutterSetting.Controls.Add(this.rbtn_shutterFullyAuto);
			this.pn_shutterSetting.Dock = DockStyle.Left;
			this.pn_shutterSetting.ForeColor = Color.White;
			this.pn_shutterSetting.Location = new Point(1505, 0);
			this.pn_shutterSetting.Name = "pn_shutterSetting";
			this.pn_shutterSetting.Padding = new Padding(0, 5, 0, 5);
			this.pn_shutterSetting.Size = new Size(129, 142);
			this.pn_shutterSetting.TabIndex = 99;
			this.rbtn_shutterAuto.AutoSize = true;
			this.rbtn_shutterAuto.Checked = true;
			this.rbtn_shutterAuto.ForeColor = Color.White;
			this.rbtn_shutterAuto.Location = new Point(6, 106);
			this.rbtn_shutterAuto.Name = "rbtn_shutterAuto";
			this.rbtn_shutterAuto.Size = new Size(121, 15);
			this.rbtn_shutterAuto.TabIndex = 27;
			this.rbtn_shutterAuto.TabStop = true;
			this.rbtn_shutterAuto.Text = "Auto Open / Close";
			this.rbtn_shutterAuto.Theme = MetroThemeStyle.Dark;
			this.rbtn_shutterAuto.UseCustomForeColor = true;
			this.rbtn_shutterAuto.UseSelectable = true;
			this.rbtn_shutterAuto.CheckedChanged += this.rbtn_shutterAuto_CheckedChanged;
			this.panel21.BackColor = Color.Transparent;
			this.panel21.Controls.Add(this.panel22);
			this.panel21.Dock = DockStyle.Top;
			this.panel21.Location = new Point(0, 30);
			this.panel21.Name = "panel21";
			this.panel21.Padding = new Padding(5, 0, 5, 0);
			this.panel21.Size = new Size(129, 1);
			this.panel21.TabIndex = 31;
			this.panel22.BackColor = Color.DimGray;
			this.panel22.Dock = DockStyle.Fill;
			this.panel22.Location = new Point(5, 0);
			this.panel22.Name = "panel22";
			this.panel22.Size = new Size(119, 1);
			this.panel22.TabIndex = 3;
			this.rbtn_shutterClose.AutoSize = true;
			this.rbtn_shutterClose.ForeColor = Color.White;
			this.rbtn_shutterClose.Location = new Point(6, 85);
			this.rbtn_shutterClose.Name = "rbtn_shutterClose";
			this.rbtn_shutterClose.Size = new Size(52, 15);
			this.rbtn_shutterClose.TabIndex = 26;
			this.rbtn_shutterClose.Text = "Close";
			this.rbtn_shutterClose.Theme = MetroThemeStyle.Dark;
			this.rbtn_shutterClose.UseCustomForeColor = true;
			this.rbtn_shutterClose.UseSelectable = true;
			this.rbtn_shutterClose.CheckedChanged += this.rbtn_shutterClose_CheckedChanged;
			this.label17.BackColor = Color.Transparent;
			this.label17.Dock = DockStyle.Top;
			this.label17.ForeColor = Color.White;
			this.label17.Location = new Point(0, 5);
			this.label17.Name = "label17";
			this.label17.Size = new Size(129, 25);
			this.label17.TabIndex = 30;
			this.label17.Text = " Shutter Setting";
			this.label17.TextAlign = ContentAlignment.MiddleLeft;
			this.rbtn_shutterOpen.AutoSize = true;
			this.rbtn_shutterOpen.ForeColor = Color.White;
			this.rbtn_shutterOpen.Location = new Point(6, 64);
			this.rbtn_shutterOpen.Name = "rbtn_shutterOpen";
			this.rbtn_shutterOpen.Size = new Size(52, 15);
			this.rbtn_shutterOpen.TabIndex = 25;
			this.rbtn_shutterOpen.Text = "Open";
			this.rbtn_shutterOpen.Theme = MetroThemeStyle.Dark;
			this.rbtn_shutterOpen.UseCustomForeColor = true;
			this.rbtn_shutterOpen.UseSelectable = true;
			this.rbtn_shutterOpen.CheckedChanged += this.rbtn_shutterOpen_CheckedChanged;
			this.rbtn_shutterFullyAuto.AutoSize = true;
			this.rbtn_shutterFullyAuto.ForeColor = Color.White;
			this.rbtn_shutterFullyAuto.Location = new Point(6, 43);
			this.rbtn_shutterFullyAuto.Name = "rbtn_shutterFullyAuto";
			this.rbtn_shutterFullyAuto.Size = new Size(75, 15);
			this.rbtn_shutterFullyAuto.TabIndex = 24;
			this.rbtn_shutterFullyAuto.Text = "Fully auto";
			this.rbtn_shutterFullyAuto.Theme = MetroThemeStyle.Dark;
			this.rbtn_shutterFullyAuto.UseCustomForeColor = true;
			this.rbtn_shutterFullyAuto.UseSelectable = true;
			this.rbtn_shutterFullyAuto.CheckedChanged += this.rbtn_shutterFullyAuto_CheckedChanged;
			this.panel1.BackColor = Color.Transparent;
			this.panel1.Dock = DockStyle.Left;
			this.panel1.Location = new Point(1640, 0);
			this.panel1.Name = "panel1";
			this.panel1.Padding = new Padding(0, 5, 0, 5);
			this.panel1.Size = new Size(5, 142);
			this.panel1.TabIndex = 102;
			this.panel2.BackColor = Color.Transparent;
			this.panel2.Controls.Add(this.panel3);
			this.panel2.Dock = DockStyle.Left;
			this.panel2.Location = new Point(1639, 0);
			this.panel2.Name = "panel2";
			this.panel2.Padding = new Padding(0, 5, 0, 5);
			this.panel2.Size = new Size(1, 142);
			this.panel2.TabIndex = 101;
			this.panel3.BackColor = Color.DimGray;
			this.panel3.Dock = DockStyle.Fill;
			this.panel3.Location = new Point(0, 5);
			this.panel3.Name = "panel3";
			this.panel3.Padding = new Padding(0, 5, 0, 5);
			this.panel3.Size = new Size(1, 132);
			this.panel3.TabIndex = 3;
			this.panel4.BackColor = Color.Transparent;
			this.panel4.Dock = DockStyle.Left;
			this.panel4.Location = new Point(1634, 0);
			this.panel4.Name = "panel4";
			this.panel4.Padding = new Padding(0, 5, 0, 5);
			this.panel4.Size = new Size(5, 142);
			this.panel4.TabIndex = 100;
			this.pn_tempSetting.BackColor = Color.Transparent;
			this.pn_tempSetting.Controls.Add(this.lb_currentTemperature);
			this.pn_tempSetting.Controls.Add(this.rbtn_coolerOff);
			this.pn_tempSetting.Controls.Add(this.tbar_temperature);
			this.pn_tempSetting.Controls.Add(this.rbtn_coolerOn);
			this.pn_tempSetting.Controls.Add(this.ckb_coolerOnAtStartup);
			this.pn_tempSetting.Controls.Add(this.lb_tempMax);
			this.pn_tempSetting.Controls.Add(this.panel32);
			this.pn_tempSetting.Controls.Add(this.lb_tempMin);
			this.pn_tempSetting.Controls.Add(this.label18);
			this.pn_tempSetting.Dock = DockStyle.Left;
			this.pn_tempSetting.Location = new Point(1645, 0);
			this.pn_tempSetting.Name = "pn_tempSetting";
			this.pn_tempSetting.Padding = new Padding(0, 5, 0, 5);
			this.pn_tempSetting.Size = new Size(212, 142);
			this.pn_tempSetting.TabIndex = 103;
			this.lb_currentTemperature.AutoSize = true;
			this.lb_currentTemperature.BackColor = Color.FromArgb(17, 17, 17);
			this.lb_currentTemperature.ForeColor = Color.White;
			this.lb_currentTemperature.Location = new Point(36, 65);
			this.lb_currentTemperature.Name = "lb_currentTemperature";
			this.lb_currentTemperature.Size = new Size(27, 17);
			this.lb_currentTemperature.TabIndex = 32;
			this.lb_currentTemperature.Text = "-55";
			this.lb_currentTemperature.Visible = false;
			this.rbtn_coolerOff.AutoSize = true;
			this.rbtn_coolerOff.ForeColor = Color.White;
			this.rbtn_coolerOff.Location = new Point(100, 85);
			this.rbtn_coolerOff.Name = "rbtn_coolerOff";
			this.rbtn_coolerOff.Size = new Size(40, 15);
			this.rbtn_coolerOff.TabIndex = 12;
			this.rbtn_coolerOff.Text = "Off";
			this.rbtn_coolerOff.Theme = MetroThemeStyle.Dark;
			this.rbtn_coolerOff.UseCustomForeColor = true;
			this.rbtn_coolerOff.UseSelectable = true;
			this.rbtn_coolerOff.CheckedChanged += this.rbtn_coolerOff_CheckedChanged;
			this.tbar_temperature.BackColor = Color.FromArgb(17, 17, 17);
			this.tbar_temperature.ForeColor = Color.White;
			this.tbar_temperature.Location = new Point(46, 39);
			this.tbar_temperature.Maximum = 200;
			this.tbar_temperature.Minimum = -200;
			this.tbar_temperature.Name = "tbar_temperature";
			this.tbar_temperature.Size = new Size(125, 23);
			this.tbar_temperature.Style = MetroColorStyle.Teal;
			this.tbar_temperature.TabIndex = 9;
			this.tbar_temperature.Text = "metroTrackBar1";
			this.tbar_temperature.Theme = MetroThemeStyle.Dark;
			this.tbar_temperature.Value = -40;
			this.tbar_temperature.Scroll += this.tbar_temperature_Scroll;
			this.tbar_temperature.MouseUp += this.tbar_temperature_MouseUp;
			this.rbtn_coolerOn.AutoSize = true;
			this.rbtn_coolerOn.Checked = true;
			this.rbtn_coolerOn.ForeColor = Color.White;
			this.rbtn_coolerOn.Location = new Point(9, 85);
			this.rbtn_coolerOn.Name = "rbtn_coolerOn";
			this.rbtn_coolerOn.Size = new Size(39, 15);
			this.rbtn_coolerOn.TabIndex = 10;
			this.rbtn_coolerOn.TabStop = true;
			this.rbtn_coolerOn.Text = "On";
			this.rbtn_coolerOn.Theme = MetroThemeStyle.Dark;
			this.rbtn_coolerOn.UseCustomForeColor = true;
			this.rbtn_coolerOn.UseSelectable = true;
			this.rbtn_coolerOn.CheckedChanged += this.rbtn_coolerOn_CheckedChanged;
			this.ckb_coolerOnAtStartup.AutoSize = true;
			this.ckb_coolerOnAtStartup.ForeColor = Color.White;
			this.ckb_coolerOnAtStartup.Location = new Point(9, 107);
			this.ckb_coolerOnAtStartup.Name = "ckb_coolerOnAtStartup";
			this.ckb_coolerOnAtStartup.Size = new Size(179, 15);
			this.ckb_coolerOnAtStartup.TabIndex = 11;
			this.ckb_coolerOnAtStartup.Text = "Cooler On at program startup";
			this.ckb_coolerOnAtStartup.Theme = MetroThemeStyle.Dark;
			this.ckb_coolerOnAtStartup.UseCustomForeColor = true;
			this.ckb_coolerOnAtStartup.UseSelectable = true;
			this.ckb_coolerOnAtStartup.CheckedChanged += this.ckb_coolerOnAtStartup_CheckedChanged;
			this.lb_tempMax.AutoSize = true;
			this.lb_tempMax.BackColor = Color.FromArgb(17, 17, 17);
			this.lb_tempMax.ForeColor = Color.White;
			this.lb_tempMax.Location = new Point(177, 40);
			this.lb_tempMax.Name = "lb_tempMax";
			this.lb_tempMax.Size = new Size(29, 17);
			this.lb_tempMax.TabIndex = 11;
			this.lb_tempMax.Text = "100";
			this.panel32.BackColor = Color.Transparent;
			this.panel32.Controls.Add(this.panel33);
			this.panel32.Dock = DockStyle.Top;
			this.panel32.Location = new Point(0, 30);
			this.panel32.Name = "panel32";
			this.panel32.Padding = new Padding(5, 0, 5, 0);
			this.panel32.Size = new Size(212, 1);
			this.panel32.TabIndex = 31;
			this.panel33.BackColor = Color.DimGray;
			this.panel33.Dock = DockStyle.Fill;
			this.panel33.Location = new Point(5, 0);
			this.panel33.Name = "panel33";
			this.panel33.Size = new Size(202, 1);
			this.panel33.TabIndex = 3;
			this.lb_tempMin.AutoSize = true;
			this.lb_tempMin.BackColor = Color.FromArgb(17, 17, 17);
			this.lb_tempMin.ForeColor = Color.White;
			this.lb_tempMin.Location = new Point(6, 42);
			this.lb_tempMin.Name = "lb_tempMin";
			this.lb_tempMin.Size = new Size(34, 17);
			this.lb_tempMin.TabIndex = 10;
			this.lb_tempMin.Text = "-100";
			this.label18.BackColor = Color.Transparent;
			this.label18.Dock = DockStyle.Top;
			this.label18.ForeColor = Color.White;
			this.label18.Location = new Point(0, 5);
			this.label18.Name = "label18";
			this.label18.Size = new Size(212, 25);
			this.label18.TabIndex = 30;
			this.label18.Text = " Temperature Setting";
			this.label18.TextAlign = ContentAlignment.MiddleLeft;
			this.panel5.BackColor = Color.Transparent;
			this.panel5.Dock = DockStyle.Left;
			this.panel5.Location = new Point(1863, 0);
			this.panel5.Name = "panel5";
			this.panel5.Padding = new Padding(0, 5, 0, 5);
			this.panel5.Size = new Size(5, 142);
			this.panel5.TabIndex = 106;
			this.panel6.BackColor = Color.Transparent;
			this.panel6.Controls.Add(this.panel8);
			this.panel6.Dock = DockStyle.Left;
			this.panel6.Location = new Point(1862, 0);
			this.panel6.Name = "panel6";
			this.panel6.Padding = new Padding(0, 5, 0, 5);
			this.panel6.Size = new Size(1, 142);
			this.panel6.TabIndex = 105;
			this.panel8.BackColor = Color.DimGray;
			this.panel8.Dock = DockStyle.Fill;
			this.panel8.Location = new Point(0, 5);
			this.panel8.Name = "panel8";
			this.panel8.Padding = new Padding(0, 5, 0, 5);
			this.panel8.Size = new Size(1, 132);
			this.panel8.TabIndex = 3;
			this.panel9.BackColor = Color.Transparent;
			this.panel9.Dock = DockStyle.Left;
			this.panel9.Location = new Point(1857, 0);
			this.panel9.Name = "panel9";
			this.panel9.Padding = new Padding(0, 5, 0, 5);
			this.panel9.Size = new Size(5, 142);
			this.panel9.TabIndex = 104;
			base.AutoScaleDimensions = new SizeF(7f, 17f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.FromArgb(17, 17, 17);
			base.Controls.Add(this.panel5);
			base.Controls.Add(this.panel6);
			base.Controls.Add(this.panel9);
			base.Controls.Add(this.pn_tempSetting);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel4);
			base.Controls.Add(this.pn_shutterSetting);
			base.Controls.Add(this.panel82);
			base.Controls.Add(this.panel83);
			base.Controls.Add(this.panel85);
			base.Controls.Add(this.pn_acquisitionSetting);
			base.Controls.Add(this.panel150);
			base.Controls.Add(this.panel148);
			base.Controls.Add(this.panel145);
			base.Controls.Add(this.panel7);
			this.Font = new Font("맑은 고딕", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 129);
			base.Margin = new Padding(3, 4, 3, 4);
			base.Name = "AndorEMCCDControl";
			base.Size = new Size(1908, 142);
			this.panel7.ResumeLayout(false);
			this.panel148.ResumeLayout(false);
			this.pn_acquisitionSetting.ResumeLayout(false);
			this.pn_acquisitionSetting.PerformLayout();
			this.panel10.ResumeLayout(false);
			this.panel10.PerformLayout();
			((ISupportInitialize)this.nud_emGainLevel).EndInit();
			((ISupportInitialize)this.grid_multiTrack).EndInit();
			this.panel18.ResumeLayout(false);
			this.panel83.ResumeLayout(false);
			this.pn_shutterSetting.ResumeLayout(false);
			this.pn_shutterSetting.PerformLayout();
			this.panel21.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.pn_tempSetting.ResumeLayout(false);
			this.pn_tempSetting.PerformLayout();
			this.panel32.ResumeLayout(false);
			this.panel6.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040001C9 RID: 457
		private MainForm m_mainForm;

		// Token: 0x040001CA RID: 458
		private SysParam.CCD_TYPE m_ccdType;

		// Token: 0x040001CB RID: 459
		private SysParam m_sysParam;

		// Token: 0x040001CC RID: 460
		private AndorSDK m_andor;

		// Token: 0x040001CD RID: 461
		private string m_strErrorMsg;

		// Token: 0x040001CE RID: 462
		private IContainer components;

		// Token: 0x040001CF RID: 463
		private Panel panel7;

		// Token: 0x040001D0 RID: 464
		private MetroTile tile_spectroDefault;

		// Token: 0x040001D1 RID: 465
		private MetroTile tile_spectroSet;

		// Token: 0x040001D2 RID: 466
		private Panel panel145;

		// Token: 0x040001D3 RID: 467
		private Panel panel148;

		// Token: 0x040001D4 RID: 468
		private Panel panel149;

		// Token: 0x040001D5 RID: 469
		private Panel panel150;

		// Token: 0x040001D6 RID: 470
		private Panel pn_acquisitionSetting;

		// Token: 0x040001D7 RID: 471
		private MetroCheckBox ckb_cosmicRayFilter;

		// Token: 0x040001D8 RID: 472
		private Button btn_setMultiTrack;

		// Token: 0x040001D9 RID: 473
		private TextBox tbx_kineticCycleTime;

		// Token: 0x040001DA RID: 474
		private DataGridView grid_multiTrack;

		// Token: 0x040001DB RID: 475
		private DataGridViewTextBoxColumn _Tracks;

		// Token: 0x040001DC RID: 476
		private DataGridViewTextBoxColumn _Start;

		// Token: 0x040001DD RID: 477
		private DataGridViewTextBoxColumn _End;

		// Token: 0x040001DE RID: 478
		private TextBox tbx_kineticSeriesLength;

		// Token: 0x040001DF RID: 479
		private Panel panel18;

		// Token: 0x040001E0 RID: 480
		private Panel panel19;

		// Token: 0x040001E1 RID: 481
		private TextBox tbx_exposureTime;

		// Token: 0x040001E2 RID: 482
		private Label label1;

		// Token: 0x040001E3 RID: 483
		private TextBox tbx_numberOfAccumulations;

		// Token: 0x040001E4 RID: 484
		private Label label2;

		// Token: 0x040001E5 RID: 485
		private TextBox tbx_accumulationCycleTime;

		// Token: 0x040001E6 RID: 486
		private MetroComboBox cbx_acquisitionMode;

		// Token: 0x040001E7 RID: 487
		private Label label13;

		// Token: 0x040001E8 RID: 488
		private Label label4;

		// Token: 0x040001E9 RID: 489
		private Label label12;

		// Token: 0x040001EA RID: 490
		private MetroComboBox cbx_triggering;

		// Token: 0x040001EB RID: 491
		private Label label11;

		// Token: 0x040001EC RID: 492
		private Label label5;

		// Token: 0x040001ED RID: 493
		private Label label10;

		// Token: 0x040001EE RID: 494
		private MetroComboBox cbx_readoutMode;

		// Token: 0x040001EF RID: 495
		private Label label9;

		// Token: 0x040001F0 RID: 496
		private Label label6;

		// Token: 0x040001F1 RID: 497
		private MetroComboBox cbx_shiftSpeed;

		// Token: 0x040001F2 RID: 498
		private Label label7;

		// Token: 0x040001F3 RID: 499
		private MetroComboBox cbx_readoutRate;

		// Token: 0x040001F4 RID: 500
		private Label label8;

		// Token: 0x040001F5 RID: 501
		private MetroComboBox cbx_preAmplifierGain;

		// Token: 0x040001F6 RID: 502
		private Panel panel82;

		// Token: 0x040001F7 RID: 503
		private Panel panel83;

		// Token: 0x040001F8 RID: 504
		private Panel panel84;

		// Token: 0x040001F9 RID: 505
		private Panel panel85;

		// Token: 0x040001FA RID: 506
		private Panel pn_shutterSetting;

		// Token: 0x040001FB RID: 507
		private Panel panel21;

		// Token: 0x040001FC RID: 508
		private Panel panel22;

		// Token: 0x040001FD RID: 509
		private Label label17;

		// Token: 0x040001FE RID: 510
		private Panel panel1;

		// Token: 0x040001FF RID: 511
		private Panel panel2;

		// Token: 0x04000200 RID: 512
		private Panel panel3;

		// Token: 0x04000201 RID: 513
		private Panel panel4;

		// Token: 0x04000202 RID: 514
		private Panel pn_tempSetting;

		// Token: 0x04000203 RID: 515
		private Label lb_currentTemperature;

		// Token: 0x04000204 RID: 516
		private MetroRadioButton rbtn_coolerOff;

		// Token: 0x04000205 RID: 517
		private MetroTrackBar tbar_temperature;

		// Token: 0x04000206 RID: 518
		private MetroRadioButton rbtn_coolerOn;

		// Token: 0x04000207 RID: 519
		private MetroCheckBox ckb_coolerOnAtStartup;

		// Token: 0x04000208 RID: 520
		private Label lb_tempMax;

		// Token: 0x04000209 RID: 521
		private Panel panel32;

		// Token: 0x0400020A RID: 522
		private Panel panel33;

		// Token: 0x0400020B RID: 523
		private Label lb_tempMin;

		// Token: 0x0400020C RID: 524
		private Label label18;

		// Token: 0x0400020D RID: 525
		private NumericUpDown nud_emGainLevel;

		// Token: 0x0400020E RID: 526
		private Label label_emGain;

		// Token: 0x0400020F RID: 527
		private MetroCheckBox ckb_enableEMGain;

		// Token: 0x04000210 RID: 528
		private Panel panel5;

		// Token: 0x04000211 RID: 529
		private Panel panel6;

		// Token: 0x04000212 RID: 530
		private Panel panel8;

		// Token: 0x04000213 RID: 531
		private Panel panel9;

		// Token: 0x04000214 RID: 532
		private MetroCheckBox ckb_baselineClamp;

		// Token: 0x04000215 RID: 533
		private Panel panel10;

		// Token: 0x04000216 RID: 534
		private MetroRadioButton rbtn_accumulationAverage;

		// Token: 0x04000217 RID: 535
		private MetroRadioButton rbtn_accumulationSum;

		// Token: 0x04000218 RID: 536
		public MetroRadioButton rbtn_shutterAuto;

		// Token: 0x04000219 RID: 537
		public MetroRadioButton rbtn_shutterClose;

		// Token: 0x0400021A RID: 538
		public MetroRadioButton rbtn_shutterOpen;

		// Token: 0x0400021B RID: 539
		public MetroRadioButton rbtn_shutterFullyAuto;
	}
}

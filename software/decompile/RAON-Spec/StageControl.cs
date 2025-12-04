using System;
using System.Management;
using System.Runtime.InteropServices;

namespace RAON_Spec
{
	// Token: 0x02000014 RID: 20
	public class StageControl
	{
		// Token: 0x0600043C RID: 1084
		[DllImport("User32.dll", SetLastError = true)]
		private static extern bool MessageBeep(uint beepType);

		// Token: 0x0600043D RID: 1085
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_ConnectSimple(int lAnInterfaceType, string pcAComName, int lABaudRate, int bAShowProt);

		// Token: 0x0600043E RID: 1086
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_SetShowProt(int bAShowProt);

		// Token: 0x0600043F RID: 1087
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_GetPos(out double pdX, out double pdY, out double pdZ, out double pdA);

		// Token: 0x06000440 RID: 1088
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_MoveRelSingleAxis(int lAAxis, double dDelta, int bAWait);

		// Token: 0x06000441 RID: 1089
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_MoveAbsSingleAxis(int lAAxis, double dDelta, int bAWait);

		// Token: 0x06000442 RID: 1090
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_Calibrate();

		// Token: 0x06000443 RID: 1091
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_CalibrateEx(int lFlag);

		// Token: 0x06000444 RID: 1092
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_RMeasure();

		// Token: 0x06000445 RID: 1093
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_RMeasureEx(int iFlag);

		// Token: 0x06000446 RID: 1094
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_SetPos(double pdX, double pdY, double pdZ, double pdA);

		// Token: 0x06000447 RID: 1095
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_GetVel(out double pdX, out double pdY, out double pdZ, out double pdA);

		// Token: 0x06000448 RID: 1096
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_SetVel(double pdX, double pdY, double pdZ, double pdA);

		// Token: 0x06000449 RID: 1097
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_GetDimensions(out int plXD, out int plYD, out int plZD, out int plAD);

		// Token: 0x0600044A RID: 1098
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_SetDimensions(int lXD, int lYD, int lZD, int lAD);

		// Token: 0x0600044B RID: 1099
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_GetPitch(out double pdX, out double pdY, out double pdZ, out double pdA);

		// Token: 0x0600044C RID: 1100
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_StopAxes();

		// Token: 0x0600044D RID: 1101
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_ClearPos(int iFlag);

		// Token: 0x0600044E RID: 1102
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_GetStatus(string strStatus, int iMaxLen);

		// Token: 0x0600044F RID: 1103
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_SetAutoStatus(int iValue);

		// Token: 0x06000450 RID: 1104
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_WaitForAxisStop(int iFlag, int iATimeoutValue, ref int pbATimeout);

		// Token: 0x06000451 RID: 1105
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_MoveRelShort();

		// Token: 0x06000452 RID: 1106
		[DllImport("Tango_dll.dll", SetLastError = true)]
		private static extern int LS_SetDistance(double dX, double dY, double dZ, double dA);

		// Token: 0x06000453 RID: 1107 RVA: 0x00086514 File Offset: 0x00084714
		public StageControl(MainForm mainForm, SysParam sysParam)
		{
			this.m_mainForm = mainForm;
			this.m_sysParam = sysParam;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00086564 File Offset: 0x00084764
		public bool Initialize(bool bIsInitStageAtProgramStartup)
		{
			this.m_bIsInitStageAtProgramStartup = bIsInitStageAtProgramStartup;
			if (this.Connect())
			{
				this.m_strErrorMsg = "Stage serial port connected.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				this.m_dXAxisVelocity = this.m_sysParam.m_stage.m_dVelocityX;
				this.m_dYAxisVelocity = this.m_sysParam.m_stage.m_dVelocityY;
				this.m_dZAxisVelocity = this.m_sysParam.m_stage.m_dVelocityZ;
				this.SetVelocity(this.m_dXAxisVelocity, this.m_dYAxisVelocity, this.m_dZAxisVelocity);
				return this.MoveHome();
			}
			this.m_strErrorMsg = "Can not found connected stage.";
			this.m_mainForm.UpdateLog(this.m_strErrorMsg);
			return false;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0008661D File Offset: 0x0008481D
		public bool Dispose()
		{
			return false;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00086620 File Offset: 0x00084820
		private bool Connect()
		{
			ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_PnpEntity");
			string strPortName = "Not Found";
			string strTargetName = "";
			switch (this.m_sysParam.m_stage.m_type)
			{
			case SysParam.Stage.STAGE_TYPE.NONE:
				return false;
			case SysParam.Stage.STAGE_TYPE.TANGO_DESKTOP_MOXA:
				strTargetName = "MOXA Communication Port 1";
				break;
			case SysParam.Stage.STAGE_TYPE.TANGO_PCI_E:
				strTargetName = "Tango";
				break;
			case SysParam.Stage.STAGE_TYPE.TANGO_DESKTOP_USB:
				strTargetName = "Tango USB";
				break;
			}
			foreach (ManagementBaseObject managementBaseObject in searcher.Get())
			{
				ManagementObject queryObj = (ManagementObject)managementBaseObject;
				if (queryObj != null && queryObj["Caption"] != null)
				{
					string str = queryObj["Caption"].ToString();
					if (str.Contains("(COM") && str.Contains(strTargetName))
					{
						strPortName = str.Substring(str.IndexOf("(COM") + 1, str.Length - str.IndexOf("(COM") - 2);
					}
				}
			}
			return !(strPortName == "Not Found") && StageControl.LS_ConnectSimple(1, strPortName, 57600, 0) == 0;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00086758 File Offset: 0x00084958
		public bool MoveHome()
		{
			if (this.m_bIsInitStageAtProgramStartup)
			{
				if (StageControl.LS_CalibrateEx(3) != 0)
				{
					this.m_strErrorMsg = "Stage calibration error.";
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
				StageControl.LS_RMeasureEx(2);
				if (StageControl.LS_RMeasureEx(3) != 0)
				{
					this.m_strErrorMsg = "Stage range measuring error.";
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
				if (StageControl.LS_GetPos(out this.m_dMaxX, out this.m_dMaxY, out this.m_dMaxZ, out this.m_dMaxA) != 0)
				{
					this.m_strErrorMsg = "Get current position error.";
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
				this.m_dCenterX = this.m_dMaxX / 2.0;
				this.m_dCenterY = this.m_dMaxY / 2.0;
				this.m_dCenterZ = this.m_dMaxZ / 2.0;
				StageControl.LS_MoveAbsSingleAxis(1, this.m_dCenterX, 0);
				if (StageControl.LS_MoveAbsSingleAxis(2, this.m_dCenterY, 1) != 0)
				{
					this.m_strErrorMsg = "Set position error.";
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
			}
			else
			{
				this.m_dMaxX = (double)this.m_sysParam.m_stage.m_iStageMaxX;
				this.m_dMaxY = (double)this.m_sysParam.m_stage.m_iStageMaxY;
			}
			return true;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x000868AC File Offset: 0x00084AAC
		public bool MoveRelativeSingle(int iAxis, double dDelta, bool isWait = false)
		{
			int iErrorCode;
			if (isWait)
			{
				iErrorCode = StageControl.LS_MoveRelSingleAxis(iAxis, dDelta, 1);
			}
			else
			{
				iErrorCode = StageControl.LS_MoveRelSingleAxis(iAxis, dDelta, 0);
			}
			if (iErrorCode != 0)
			{
				this.m_strErrorMsg = "Stage moving error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x000868F4 File Offset: 0x00084AF4
		public bool MoveAbsoluteSingle(int iAxis, double dDelta, bool isWait = false)
		{
			int iErrorCode;
			if (isWait)
			{
				iErrorCode = StageControl.LS_MoveAbsSingleAxis(iAxis, dDelta, 1);
			}
			else
			{
				iErrorCode = StageControl.LS_MoveAbsSingleAxis(iAxis, dDelta, 0);
			}
			if (iErrorCode != 0)
			{
				this.m_strErrorMsg = "Stage moving error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0008693C File Offset: 0x00084B3C
		public bool GetCurrentPosition(out double dPosX, out double dPosY, out double dPosZ)
		{
			double dA = 0.0;
			if (StageControl.LS_GetPos(out dPosX, out dPosY, out dPosZ, out dA) != 0)
			{
				this.m_strErrorMsg = "Get position error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00086980 File Offset: 0x00084B80
		public bool GetVelocity(out double dX, out double dY, out double dZ)
		{
			double dA = 0.0;
			if (StageControl.LS_GetVel(out dX, out dY, out dZ, out dA) != 0)
			{
				this.m_strErrorMsg = "Get velocity error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			int iX = 0;
			int iY = 0;
			int iZ = 0;
			int iA = 0;
			if (StageControl.LS_GetDimensions(out iX, out iY, out iZ, out iA) != 0)
			{
				this.m_strErrorMsg = "Get velocity error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			if (StageControl.LS_SetDimensions(2, 2, 2, 2) != 0)
			{
				this.m_strErrorMsg = "Get velocity error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			if (StageControl.LS_GetVel(out dX, out dY, out dZ, out dA) != 0)
			{
				this.m_strErrorMsg = "Get velocity error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			if (StageControl.LS_GetDimensions(out iX, out iY, out iZ, out iA) != 0)
			{
				this.m_strErrorMsg = "Get velocity error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00086A78 File Offset: 0x00084C78
		public bool SetVelocity(double dX, double dY, double dZ)
		{
			double dA = 0.0;
			if (StageControl.LS_SetVel(dX, dY, dZ, dA) != 0)
			{
				this.m_strErrorMsg = "Set velocity error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00086ABC File Offset: 0x00084CBC
		public bool SetDimension(int iX, int iY, int iZ)
		{
			int iA = 0;
			if (StageControl.LS_SetDimensions(iX, iY, iZ, iA) != 0)
			{
				this.m_strErrorMsg = "Set dimension error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00086AF8 File Offset: 0x00084CF8
		public bool GetPitch(out double dX, out double dY, out double dZ)
		{
			double dA = 0.0;
			if (StageControl.LS_GetPitch(out dX, out dY, out dZ, out dA) != 0)
			{
				this.m_strErrorMsg = "Get pitch error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00086B3A File Offset: 0x00084D3A
		public bool ClearPosition(int iFlag)
		{
			if (StageControl.LS_ClearPos(iFlag) != 0)
			{
				this.m_strErrorMsg = "ClearPos error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00086B63 File Offset: 0x00084D63
		public string GetAxisStatus()
		{
			string text = "";
			StageControl.LS_GetStatus(text, 16);
			return text;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00086B74 File Offset: 0x00084D74
		public bool WaitForAxisStop()
		{
			int iValue = 0;
			StageControl.LS_WaitForAxisStop(3, 1, ref iValue);
			return iValue == 0;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00086B93 File Offset: 0x00084D93
		public bool Stop()
		{
			if (StageControl.LS_StopAxes() != 0)
			{
				this.m_strErrorMsg = "Stage stop error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00086BBB File Offset: 0x00084DBB
		public bool SetDistance(double dX, double dY, double dZ)
		{
			if (StageControl.LS_SetDistance(dX, dY, dZ, 0.0) != 0)
			{
				this.m_strErrorMsg = "Set Distance error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00086BEF File Offset: 0x00084DEF
		public bool MoveRelativeShort()
		{
			if (StageControl.LS_MoveRelShort() != 0)
			{
				this.m_strErrorMsg = "Stage moving error.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x040005B0 RID: 1456
		private MainForm m_mainForm;

		// Token: 0x040005B1 RID: 1457
		private SysParam m_sysParam;

		// Token: 0x040005B2 RID: 1458
		private string m_strErrorMsg;

		// Token: 0x040005B3 RID: 1459
		public double m_dMaxX = 75.0;

		// Token: 0x040005B4 RID: 1460
		public double m_dMaxY = 50.0;

		// Token: 0x040005B5 RID: 1461
		public double m_dMaxZ;

		// Token: 0x040005B6 RID: 1462
		public double m_dMaxA;

		// Token: 0x040005B7 RID: 1463
		public double m_dCenterX;

		// Token: 0x040005B8 RID: 1464
		public double m_dCenterY;

		// Token: 0x040005B9 RID: 1465
		public double m_dCenterZ;

		// Token: 0x040005BA RID: 1466
		public double m_dXAxisVelocity;

		// Token: 0x040005BB RID: 1467
		public double m_dYAxisVelocity;

		// Token: 0x040005BC RID: 1468
		public double m_dZAxisVelocity;

		// Token: 0x040005BD RID: 1469
		public double m_dBacklash = 0.002;

		// Token: 0x040005BE RID: 1470
		public double m_dCurrentPosX;

		// Token: 0x040005BF RID: 1471
		public double m_dCurrentPosY;

		// Token: 0x040005C0 RID: 1472
		public double m_dCurrentPosZ;

		// Token: 0x040005C1 RID: 1473
		private bool m_bIsInitStageAtProgramStartup;
	}
}

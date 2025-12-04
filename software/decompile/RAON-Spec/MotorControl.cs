using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Ports;
using System.Management;
using System.Net;
using System.Threading;
using FASTECH;

namespace RAON_Spec
{
	// Token: 0x02000010 RID: 16
	internal class MotorControl
	{
		// Token: 0x060003DB RID: 987 RVA: 0x00079E71 File Offset: 0x00078071
		public MotorControl(MainForm mainForm, SysParam sysParam)
		{
			this.m_mainForm = mainForm;
			this.m_sysParam = sysParam;
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00079E87 File Offset: 0x00078087
		public void SetSysParam(SysParam sysParam)
		{
			this.m_sysParam = sysParam;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00079E90 File Offset: 0x00078090
		public bool Initialize()
		{
			this.m_strErrorMsg = "";
			if (this.Connect())
			{
				this.m_strErrorMsg = "Motor serial port connected.";
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return this.MotorSetting();
			}
			this.m_strErrorMsg = "Can not found motor.";
			this.m_mainForm.UpdateLog(this.m_strErrorMsg);
			return false;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00079EF4 File Offset: 0x000780F4
		public bool Connect()
		{
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType != SysParam.Motor.DEVICE_TYPE.RS232)
			{
				if (devType != SysParam.Motor.DEVICE_TYPE.ETHERNET)
				{
					goto IL_364;
				}
			}
			else
			{
				ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_PnpEntity");
				string strPortName = "Not Found";
				foreach (ManagementBaseObject managementBaseObject in searcher.Get())
				{
					ManagementObject queryObj = (ManagementObject)managementBaseObject;
					if (queryObj["Caption"] != null)
					{
						string str = queryObj["Caption"].ToString();
						if (str.Contains("(COM"))
						{
							string strTargetPort = "MOXA Communication Port " + this.m_sysParam.m_motor.m_iPortNum.ToString();
							if (str.Contains(strTargetPort))
							{
								strPortName = str.Substring(str.IndexOf("(COM") + 1, str.Length - str.IndexOf("(COM") - 2);
							}
						}
					}
				}
				if (strPortName == "Not Found")
				{
					return false;
				}
				strPortName = strPortName.Substring(strPortName.IndexOf("COM") + 3, strPortName.Length - 3);
				this.m_byPortNo = byte.Parse(strPortName);
				if (!EziMOTIONPlusRLib.FAS_Connect(this.m_byPortNo, 115200U))
				{
					return false;
				}
				List<byte> listSlaveNo = new List<byte>();
				for (int i = 0; i < 20; i++)
				{
					if (EziMOTIONPlusRLib.FAS_IsSlaveExist(this.m_byPortNo, (byte)i))
					{
						listSlaveNo.Add((byte)i);
					}
				}
				for (int j = 0; j < listSlaveNo.Count; j++)
				{
					if (!EziMOTIONPlusRLib.FAS_IsSlaveExist(this.m_byPortNo, listSlaveNo[j]))
					{
						return false;
					}
				}
				if (this.m_sysParam._gratingType != SysParam.GRATING_TYPE.ENCODER)
				{
					goto IL_364;
				}
				foreach (ManagementBaseObject managementBaseObject2 in searcher.Get())
				{
					ManagementObject queryObj2 = (ManagementObject)managementBaseObject2;
					if (queryObj2["Caption"] != null)
					{
						string str2 = queryObj2["Caption"].ToString();
						if (str2.Contains("COM") && str2.Contains("STMicroelectronics Virtual COM Port"))
						{
							strPortName = str2.Substring(str2.IndexOf("(COM") + 1, str2.Length - str2.IndexOf("(COM") - 2);
						}
					}
				}
				if (strPortName == "Not Found")
				{
					this.m_mainForm.UpdateLog("Can not found encoder");
					return false;
				}
				this.m_port = new SerialPort(strPortName);
				this.m_port.BaudRate = 19200;
				this.m_port.DataBits = 8;
				this.m_port.Parity = Parity.None;
				this.m_port.StopBits = StopBits.One;
				this.m_port.DataReceived += this.serialPort_DataReceived;
				try
				{
					this.m_port.Open();
					goto IL_364;
				}
				catch (Exception)
				{
					return false;
				}
			}
			for (int k = 0; k < this.m_sysParam.m_motor.m_iTotalMotors; k++)
			{
				if (this.m_sysParam.m_motor.m_motorInfos[k].m_bEnable)
				{
					IPAddress addr = null;
					if (!IPAddress.TryParse(this.m_sysParam.m_motor.m_motorInfos[k].m_strIPAddr, out addr))
					{
						this.m_bIsConnected = false;
						break;
					}
					EziMOTIONPlusELib.FAS_Connect(addr, (int)this.m_sysParam.m_motor.m_motorInfos[k].m_byMotorNum);
				}
			}
			IL_364:
			this.m_bIsConnected = true;
			return true;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0007A298 File Offset: 0x00078498
		public void Dispose()
		{
			if (this.m_bIsConnected)
			{
				SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
				if (devType != SysParam.Motor.DEVICE_TYPE.RS232)
				{
					if (devType != SysParam.Motor.DEVICE_TYPE.ETHERNET)
					{
						return;
					}
				}
				else
				{
					EziMOTIONPlusRLib.FAS_Close(this.m_byPortNo);
					if (this.m_port == null || !this.m_port.IsOpen)
					{
						return;
					}
					try
					{
						this.m_port.Close();
						this.m_port.Dispose();
						return;
					}
					catch (Exception)
					{
						return;
					}
				}
				for (int i = 0; i < this.m_sysParam.m_motor.m_iTotalMotors; i++)
				{
					if (this.m_sysParam.m_motor.m_motorInfos[i].m_bEnable)
					{
						EziMOTIONPlusELib.FAS_Close((int)this.m_sysParam.m_motor.m_motorInfos[i].m_byMotorNum);
					}
				}
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0007A364 File Offset: 0x00078564
		public bool MotorSetting()
		{
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType != SysParam.Motor.DEVICE_TYPE.RS232)
			{
				if (devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
				{
					int iErrorCode = EziMOTIONPlusELib.FAS_SetIOOutput(0, 32768U, 0U);
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
					for (int i = 0; i < this.m_sysParam.m_motor.m_iTotalMotors; i++)
					{
						if (this.m_sysParam.m_motor.m_motorInfos[i].m_bEnable)
						{
							iErrorCode = EziMOTIONPlusELib.FAS_ServoEnable((int)this.m_sysParam.m_motor.m_motorInfos[i].m_byMotorNum, 1);
							if (iErrorCode != 0)
							{
								this.m_strErrorMsg = "FAS_ServoEnable Error" + iErrorCode.ToString();
								this.m_mainForm.UpdateLog(this.m_strErrorMsg);
								return false;
							}
							Thread.Sleep(1000);
							iErrorCode = EziMOTIONPlusELib.FAS_MoveOriginSingleAxis((int)this.m_sysParam.m_motor.m_motorInfos[i].m_byMotorNum);
							if (iErrorCode != 0)
							{
								this.m_strErrorMsg = "FAS_MoveOriginSingleAxis Error" + iErrorCode.ToString();
								this.m_mainForm.UpdateLog(this.m_strErrorMsg);
								return false;
							}
						}
					}
					int iHomingCount;
					do
					{
						Thread.Sleep(1);
						iHomingCount = 0;
						for (int j = 0; j < this.m_sysParam.m_motor.m_iTotalMotors; j++)
						{
							if (this.m_sysParam.m_motor.m_motorInfos[j].m_bEnable)
							{
								uint iStatus = 0U;
								if (EziMOTIONPlusELib.FAS_GetAxisStatus((int)this.m_sysParam.m_motor.m_motorInfos[j].m_byMotorNum, ref iStatus) == 0 && (iStatus & 134217728U) == 0U)
								{
									iHomingCount++;
									iErrorCode = EziMOTIONPlusELib.FAS_SetCommandPos((int)this.m_sysParam.m_motor.m_motorInfos[j].m_byMotorNum, 0);
								}
							}
						}
					}
					while (iHomingCount != this.m_sysParam.m_motor.m_iConnectedMotors);
					iErrorCode = EziMOTIONPlusELib.FAS_SetIOOutput(0, 0U, 32768U);
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
					Thread.Sleep(1000);
					if (this.m_sysParam.m_motor.m_motorInfos[2].m_bEnable)
					{
						this.MotorMove(2, this.m_sysParam.m_motor.m_motorInfos[2].m_iOffset);
						iErrorCode = EziMOTIONPlusELib.FAS_SetCommandPos((int)this.m_sysParam.m_motor.m_motorInfos[2].m_byMotorNum, 0);
						if (iErrorCode != 0)
						{
							this.m_strErrorMsg = "FAS_SetCommandPos Error" + iErrorCode.ToString();
							this.m_mainForm.UpdateLog(this.m_strErrorMsg);
							return false;
						}
					}
					if (this.m_sysParam.m_motor.m_motorInfos[0].m_bEnable)
					{
						this.MotorMove(0, -this.m_sysParam.m_motor.m_motorInfos[0].m_iPosTable[0]);
					}
					if (this.m_sysParam.m_motor.m_motorInfos[4].m_bEnable)
					{
						this.MotorMove(4, -this.m_sysParam.m_motor.m_motorInfos[4].m_iPosTable[0]);
					}
					if (this.m_sysParam.m_motor.m_motorInfos[1].m_bEnable)
					{
						this.MotorMove(1, -this.m_sysParam.m_motor.m_motorInfos[1].m_iPosTable[0]);
					}
					for (int k = 0; k < this.m_sysParam.m_motor.m_iTotalMotors; k++)
					{
						if (this.m_sysParam.m_motor.m_motorInfos[k].m_bEnable)
						{
							this.GetCurrentPos(k, ref this.m_sysParam.m_motor.m_motorInfos[k].m_iCurrentPosition);
						}
					}
				}
			}
			else
			{
				int iErrorCode = EziMOTIONPlusRLib.FAS_SetIOOutput(this.m_byPortNo, 0, 32768, 0);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
				for (int l = 0; l < this.m_sysParam.m_motor.m_iTotalMotors; l++)
				{
					if (this.m_sysParam.m_motor.m_motorInfos[l].m_bEnable)
					{
						iErrorCode = EziMOTIONPlusRLib.FAS_ServoEnable(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[l].m_byMotorNum, true);
						if (iErrorCode != 0)
						{
							this.m_strErrorMsg = "FAS_ServoEnable Error" + iErrorCode.ToString();
							this.m_mainForm.UpdateLog(this.m_strErrorMsg);
							return false;
						}
						Thread.Sleep(1000);
						iErrorCode = EziMOTIONPlusRLib.FAS_MoveOriginSingleAxis(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[l].m_byMotorNum);
						if (iErrorCode != 0)
						{
							this.m_strErrorMsg = "FAS_MoveOriginSingleAxis Error" + iErrorCode.ToString();
							this.m_mainForm.UpdateLog(this.m_strErrorMsg);
							return false;
						}
					}
				}
				int iHomingCount2;
				do
				{
					Thread.Sleep(1);
					iHomingCount2 = 0;
					for (int m = 0; m < this.m_sysParam.m_motor.m_iTotalMotors; m++)
					{
						if (this.m_sysParam.m_motor.m_motorInfos[m].m_bEnable)
						{
							int iStatus2 = 0;
							if (EziMOTIONPlusRLib.FAS_GetAxisStatus(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[m].m_byMotorNum, ref iStatus2) == 0 && ((long)iStatus2 & 134217728L) == 0L)
							{
								iHomingCount2++;
								iErrorCode = EziMOTIONPlusRLib.FAS_SetCommandPos(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[m].m_byMotorNum, 0);
							}
						}
					}
				}
				while (iHomingCount2 != this.m_sysParam.m_motor.m_iConnectedMotors);
				iErrorCode = EziMOTIONPlusRLib.FAS_SetIOOutput(this.m_byPortNo, 0, 0, 32768);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
				Thread.Sleep(1000);
				if (this.m_sysParam.m_motor.m_motorInfos[2].m_bEnable)
				{
					this.MotorMove(2, this.m_sysParam.m_motor.m_motorInfos[2].m_iOffset);
					iErrorCode = EziMOTIONPlusRLib.FAS_SetCommandPos(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[2].m_byMotorNum, 0);
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_SetCommandPos Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
				}
				if (this.m_sysParam.m_motor.m_motorInfos[0].m_bEnable)
				{
					this.MotorMove(0, -this.m_sysParam.m_motor.m_motorInfos[0].m_iPosTable[0]);
				}
				if (this.m_sysParam.m_motor.m_motorInfos[4].m_bEnable)
				{
					this.MotorMove(4, -this.m_sysParam.m_motor.m_motorInfos[4].m_iPosTable[0]);
				}
				if (this.m_sysParam.m_motor.m_motorInfos[1].m_bEnable)
				{
					this.MotorMove(1, -this.m_sysParam.m_motor.m_motorInfos[1].m_iPosTable[0]);
				}
				for (int n = 0; n < this.m_sysParam.m_motor.m_iTotalMotors; n++)
				{
					if (this.m_sysParam.m_motor.m_motorInfos[n].m_bEnable)
					{
						this.GetCurrentPos(n, ref this.m_sysParam.m_motor.m_motorInfos[n].m_iCurrentPosition);
					}
				}
			}
			return true;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0007AB00 File Offset: 0x00078D00
		public bool MoveHome(int iIdx)
		{
			if (!this.m_sysParam.m_motor.m_motorInfos[iIdx].m_bEnable)
			{
				return false;
			}
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType != SysParam.Motor.DEVICE_TYPE.RS232)
			{
				if (devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
				{
					int iErrorCode = EziMOTIONPlusELib.FAS_SetIOOutput(0, 32768U, 0U);
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
					Thread.Sleep(1000);
					iErrorCode = EziMOTIONPlusELib.FAS_MoveOriginSingleAxis((int)this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum);
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_MoveOriginSingleAxis Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
					this.CheckHomePosition(iIdx);
					iErrorCode = EziMOTIONPlusELib.FAS_SetIOOutput(0, 0U, 32768U);
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
					Thread.Sleep(1000);
				}
			}
			else
			{
				int iErrorCode = EziMOTIONPlusRLib.FAS_SetIOOutput(this.m_byPortNo, 0, 32768, 0);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
				Thread.Sleep(1000);
				iErrorCode = EziMOTIONPlusRLib.FAS_MoveOriginSingleAxis(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_MoveOriginSingleAxis Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
				this.CheckHomePosition(iIdx);
				iErrorCode = EziMOTIONPlusRLib.FAS_SetIOOutput(this.m_byPortNo, 0, 0, 32768);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
				Thread.Sleep(1000);
			}
			return true;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0007AD18 File Offset: 0x00078F18
		public bool MoveHomeAllAxis()
		{
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType != SysParam.Motor.DEVICE_TYPE.RS232)
			{
				if (devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
				{
					int iErrorCode = EziMOTIONPlusELib.FAS_SetIOOutput(0, 32768U, 0U);
					if (iErrorCode != 0)
					{
						return false;
					}
					Thread.Sleep(1000);
					for (int i = 0; i < this.m_sysParam.m_motor.m_iTotalMotors; i++)
					{
						if (this.m_sysParam.m_motor.m_motorInfos[i].m_bEnable)
						{
							iErrorCode = EziMOTIONPlusELib.FAS_MoveOriginSingleAxis((int)this.m_sysParam.m_motor.m_motorInfos[i].m_byMotorNum);
							if (iErrorCode != 0)
							{
								this.m_strErrorMsg = "FAS_MoveOriginSingleAxis Error" + iErrorCode.ToString();
								this.m_mainForm.UpdateLog(this.m_strErrorMsg);
								return false;
							}
						}
					}
					int iHomeCount;
					do
					{
						Thread.Sleep(1);
						iHomeCount = 0;
						for (int j = 0; j < this.m_sysParam.m_motor.m_iTotalMotors; j++)
						{
							if (this.m_sysParam.m_motor.m_motorInfos[j].m_bEnable)
							{
								uint iStatus = 0U;
								if (EziMOTIONPlusELib.FAS_GetAxisStatus((int)this.m_sysParam.m_motor.m_motorInfos[j].m_byMotorNum, ref iStatus) == 0 && (iStatus & 134217728U) == 0U)
								{
									iHomeCount++;
									iErrorCode = EziMOTIONPlusELib.FAS_SetCommandPos((int)this.m_sysParam.m_motor.m_motorInfos[j].m_byMotorNum, 0);
								}
							}
						}
					}
					while (iHomeCount != this.m_sysParam.m_motor.m_iConnectedMotors);
					iErrorCode = EziMOTIONPlusELib.FAS_SetIOOutput(0, 0U, 32768U);
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
					Thread.Sleep(1000);
				}
			}
			else
			{
				int iErrorCode = EziMOTIONPlusRLib.FAS_SetIOOutput(this.m_byPortNo, 0, 32768, 0);
				if (iErrorCode != 0)
				{
					return false;
				}
				Thread.Sleep(1000);
				for (int k = 0; k < this.m_sysParam.m_motor.m_iTotalMotors; k++)
				{
					if (this.m_sysParam.m_motor.m_motorInfos[k].m_bEnable)
					{
						iErrorCode = EziMOTIONPlusRLib.FAS_MoveOriginSingleAxis(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[k].m_byMotorNum);
						if (iErrorCode != 0)
						{
							this.m_strErrorMsg = "FAS_MoveOriginSingleAxis Error" + iErrorCode.ToString();
							this.m_mainForm.UpdateLog(this.m_strErrorMsg);
							return false;
						}
					}
				}
				int iHomeCount;
				do
				{
					Thread.Sleep(1);
					iHomeCount = 0;
					for (int l = 0; l < this.m_sysParam.m_motor.m_iTotalMotors; l++)
					{
						if (this.m_sysParam.m_motor.m_motorInfos[l].m_bEnable)
						{
							int iStatus2 = 0;
							if (EziMOTIONPlusRLib.FAS_GetAxisStatus(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[l].m_byMotorNum, ref iStatus2) == 0 && ((long)iStatus2 & 134217728L) == 0L)
							{
								iHomeCount++;
								iErrorCode = EziMOTIONPlusRLib.FAS_SetCommandPos(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[l].m_byMotorNum, 0);
							}
						}
					}
				}
				while (iHomeCount != this.m_sysParam.m_motor.m_iConnectedMotors);
				iErrorCode = EziMOTIONPlusRLib.FAS_SetIOOutput(this.m_byPortNo, 0, 0, 32768);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
				Thread.Sleep(1000);
			}
			return true;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0007B090 File Offset: 0x00079290
		public bool CheckHomePosition(int iIdx)
		{
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType == SysParam.Motor.DEVICE_TYPE.RS232)
			{
				int iStatus;
				int iErrorCode;
				do
				{
					Thread.Sleep(1);
					iStatus = 0;
					iErrorCode = EziMOTIONPlusRLib.FAS_GetAxisStatus(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, ref iStatus);
					if (iErrorCode != 0)
					{
						goto IL_5F;
					}
				}
				while (((long)iStatus & 134217728L) != 0L);
				iErrorCode = EziMOTIONPlusRLib.FAS_SetCommandPos(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, 0);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_SetCommandPos Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
				return true;
				IL_5F:
				this.m_strErrorMsg = "FAS_GetAxisStatus Error" + iErrorCode.ToString();
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			if (devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
			{
				int iErrorCode;
				uint iStatus2;
				do
				{
					Thread.Sleep(1);
					iStatus2 = 0U;
					iErrorCode = EziMOTIONPlusELib.FAS_GetAxisStatus((int)this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, ref iStatus2);
					if (iErrorCode != 0)
					{
						goto IL_112;
					}
				}
				while ((iStatus2 & 134217728U) != 0U);
				iErrorCode = EziMOTIONPlusELib.FAS_SetCommandPos((int)this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, 0);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_SetCommandPos Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
				return true;
				IL_112:
				this.m_strErrorMsg = "FAS_GetAxisStatus Error" + iErrorCode.ToString();
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0007B228 File Offset: 0x00079428
		public bool MotorMove(int iIdx, int iValue)
		{
			if (!this.m_sysParam.m_motor.m_motorInfos[iIdx].m_bEnable)
			{
				return false;
			}
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType != SysParam.Motor.DEVICE_TYPE.RS232)
			{
				if (devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
				{
					int iErrorCode = EziMOTIONPlusELib.FAS_MoveSingleAxisAbsPos((int)this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, iValue, (uint)this.m_sysParam.m_motor.m_motorInfos[iIdx].m_iMovingVelocity);
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_MoveSingleAxisAbsPos Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
				}
			}
			else
			{
				int iErrorCode = EziMOTIONPlusRLib.FAS_MoveSingleAxisAbsPos(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, iValue, this.m_sysParam.m_motor.m_motorInfos[iIdx].m_iMovingVelocity);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_MoveSingleAxisAbsPos Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
			}
			this.CheckMoving(iIdx);
			return true;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0007B348 File Offset: 0x00079548
		public bool CheckMoving(int iIdx)
		{
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType == SysParam.Motor.DEVICE_TYPE.RS232)
			{
				int iStatus;
				int iErrorCode;
				do
				{
					Thread.Sleep(1);
					iStatus = 0;
					iErrorCode = EziMOTIONPlusRLib.FAS_GetAxisStatus(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, ref iStatus);
					if (iErrorCode != 0)
					{
						goto IL_5F;
					}
				}
				while (((long)iStatus & 134217728L) != 0L);
				return true;
				IL_5F:
				this.m_strErrorMsg = "FAS_GetAxisStatus Error" + iErrorCode.ToString();
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			if (devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
			{
				int iErrorCode;
				uint iStatus2;
				do
				{
					Thread.Sleep(1);
					iStatus2 = 0U;
					iErrorCode = EziMOTIONPlusELib.FAS_GetAxisStatus((int)this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, ref iStatus2);
					if (iErrorCode != 0)
					{
						goto IL_BE;
					}
				}
				while ((iStatus2 & 134217728U) != 0U);
				return true;
				IL_BE:
				this.m_strErrorMsg = "FAS_GetAxisStatus Error" + iErrorCode.ToString();
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
				return false;
			}
			return true;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0007B440 File Offset: 0x00079640
		public bool GetCurrentPos(int iIdx, ref int iCmdPos)
		{
			if (!this.m_sysParam.m_motor.m_motorInfos[iIdx].m_bEnable)
			{
				return false;
			}
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType != SysParam.Motor.DEVICE_TYPE.RS232)
			{
				if (devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
				{
					int iErrorCode = EziMOTIONPlusELib.FAS_GetCommandPos((int)this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, ref iCmdPos);
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_GetCommandPos Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
				}
			}
			else
			{
				int iErrorCode = EziMOTIONPlusRLib.FAS_GetCommandPos(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, ref iCmdPos);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_GetCommandPos Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
			}
			return true;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0007B524 File Offset: 0x00079724
		public bool GetActualPos(int iIdx, ref int iActualPos)
		{
			if (!this.m_sysParam.m_motor.m_motorInfos[iIdx].m_bEnable)
			{
				return false;
			}
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType != SysParam.Motor.DEVICE_TYPE.RS232)
			{
				if (devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
				{
					int iErrorCode = EziMOTIONPlusELib.FAS_GetActualPos((int)this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, ref iActualPos);
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_GetActualPos Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
				}
			}
			else
			{
				int iErrorCode = EziMOTIONPlusRLib.FAS_GetActualPos(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, ref iActualPos);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_GetActualPos Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
			}
			return true;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0007B608 File Offset: 0x00079808
		public bool MotorStop(int iIdx)
		{
			return true;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0007B60C File Offset: 0x0007980C
		public bool MoveGrating(int iIdx, int mode = 0)
		{
			bool bRes = false;
			if (this.m_sysParam.m_motor.m_motorInfos[3].m_bEnable)
			{
				if (mode == 0)
				{
					SysParam.GRATING_TYPE gratingType = this.m_sysParam._gratingType;
					if (gratingType != SysParam.GRATING_TYPE.HARMONIC)
					{
						if (gratingType - SysParam.GRATING_TYPE.ENCODER <= 1)
						{
							int iMovement = this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset + iIdx;
							bRes = this.MotorMove(3, iMovement);
						}
					}
					else
					{
						int iMovement = this.m_sysParam.m_motor.m_motorInfos[3].m_iOffset + iIdx;
						if (this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition > iMovement)
						{
							bRes = this.MotorMove(3, iMovement);
						}
						else
						{
							bRes = this.MotorMove(3, iMovement + 5000);
							bRes = this.MotorMove(3, iMovement);
						}
					}
				}
				else
				{
					int iMovement = this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition + iIdx;
					SysParam.GRATING_TYPE gratingType = this.m_sysParam._gratingType;
					if (gratingType != SysParam.GRATING_TYPE.HARMONIC)
					{
						if (gratingType - SysParam.GRATING_TYPE.ENCODER <= 1)
						{
							bRes = this.MotorMove(3, iMovement);
						}
					}
					else if (iIdx < 0)
					{
						bRes = this.MotorMove(3, iMovement);
					}
					else
					{
						bRes = this.MotorMove(3, iMovement + 5000);
						bRes = this.MotorMove(3, iMovement);
					}
				}
				this.GetCurrentPos(3, ref this.m_sysParam.m_motor.m_motorInfos[3].m_iCurrentPosition);
			}
			return bRes;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0007B760 File Offset: 0x00079960
		public bool MovePinHole(int iIdx)
		{
			bool bRes = false;
			if (this.m_sysParam.m_motor.m_motorInfos[2].m_bEnable)
			{
				bRes = this.MotorMove(2, iIdx * this.m_sysParam.m_motor.m_motorInfos[2].m_iStep + 500);
				bRes = this.MotorMove(2, iIdx * this.m_sysParam.m_motor.m_motorInfos[2].m_iStep);
				this.m_sysParam.m_motor.m_iCurrentPinHole = this.m_sysParam.m_motor.m_motorInfos[2].m_iPosTable[iIdx];
				this.GetCurrentPos(2, ref this.m_sysParam.m_motor.m_motorInfos[2].m_iCurrentPosition);
			}
			return bRes;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0007B81C File Offset: 0x00079A1C
		public bool MoveNDFilter(int mode, int iIdx)
		{
			bool bRes = false;
			if (this.m_sysParam.m_motor.m_motorInfos[0].m_bEnable)
			{
				if (mode != 0)
				{
					if (mode == 1)
					{
						bRes = this.MotorMove(0, -iIdx);
						this.m_sysParam.m_motor.m_motorInfos[0].m_iCurrentPosition = iIdx;
					}
				}
				else
				{
					bRes = this.MotorMove(0, -this.m_sysParam.m_motor.m_motorInfos[0].m_iPosTable[iIdx]);
					this.m_sysParam.m_motor.m_dCurrentNDFilter = double.Parse(this.m_sysParam.m_motor.m_strNDFilterKeys[iIdx + 1]);
				}
				this.GetCurrentPos(0, ref this.m_sysParam.m_motor.m_motorInfos[0].m_iCurrentPosition);
			}
			return bRes;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0007B8E0 File Offset: 0x00079AE0
		public bool MoveLaserFilter(int iIdx)
		{
			bool bRes = false;
			if (this.m_sysParam.m_motor.m_motorInfos[1].m_bEnable)
			{
				bRes = this.MotorMove(1, -this.m_sysParam.m_motor.m_motorInfos[1].m_iPosTable[iIdx]);
				if (!double.TryParse(this.m_sysParam.m_motor.m_strLaserFilterKeys[iIdx], out this.m_sysParam.m_motor.m_dCurrentLaserFilter))
				{
					this.m_sysParam.m_motor.m_dCurrentLaserFilter = 0.0;
				}
				this.GetCurrentPos(1, ref this.m_sysParam.m_motor.m_motorInfos[1].m_iCurrentPosition);
			}
			return bRes;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0007B990 File Offset: 0x00079B90
		public bool MoveBeamSplitter(int iIdx)
		{
			bool bRes = false;
			if (this.m_sysParam.m_motor.m_motorInfos[4].m_bEnable)
			{
				bRes = this.MotorMove(4, -this.m_sysParam.m_motor.m_motorInfos[4].m_iPosTable[iIdx]);
				this.GetCurrentPos(4, ref this.m_sysParam.m_motor.m_motorInfos[4].m_iCurrentPosition);
			}
			return bRes;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0007B9FC File Offset: 0x00079BFC
		public bool LedOnOff(bool bIsOn)
		{
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType != SysParam.Motor.DEVICE_TYPE.RS232)
			{
				if (devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
				{
					if (bIsOn)
					{
						int iErrorCode = EziMOTIONPlusELib.FAS_SetIOOutput(1, 32768U, 0U);
						if (iErrorCode != 0)
						{
							this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
							this.m_mainForm.UpdateLog(this.m_strErrorMsg);
							return false;
						}
					}
					else
					{
						int iErrorCode = EziMOTIONPlusELib.FAS_SetIOOutput(1, 0U, 32768U);
						if (iErrorCode != 0)
						{
							this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
							this.m_mainForm.UpdateLog(this.m_strErrorMsg);
							return false;
						}
					}
				}
			}
			else if (bIsOn)
			{
				int iErrorCode = EziMOTIONPlusRLib.FAS_SetIOOutput(this.m_byPortNo, 1, 32768, 0);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
			}
			else
			{
				int iErrorCode = EziMOTIONPlusRLib.FAS_SetIOOutput(this.m_byPortNo, 1, 0, 32768);
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
			}
			return true;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0007BB2C File Offset: 0x00079D2C
		public bool SetCmdPos(int iIdx, int iPos)
		{
			int iErrorCode = 0;
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType != SysParam.Motor.DEVICE_TYPE.RS232)
			{
				if (devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
				{
					if (this.m_sysParam.m_motor.m_motorInfos[iIdx].m_bEnable)
					{
						iErrorCode = EziMOTIONPlusELib.FAS_SetCommandPos((int)this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, 0);
					}
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
				}
			}
			else
			{
				if (this.m_sysParam.m_motor.m_motorInfos[iIdx].m_bEnable)
				{
					iErrorCode = EziMOTIONPlusRLib.FAS_SetCommandPos(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, 0);
				}
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_SetIOOutput Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
			}
			return true;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0007BC2C File Offset: 0x00079E2C
		public bool SetActualPos(int iIdx, int iPos)
		{
			int iErrorCode = 0;
			SysParam.Motor.DEVICE_TYPE devType = this.m_sysParam.m_motor.m_devType;
			if (devType != SysParam.Motor.DEVICE_TYPE.RS232)
			{
				if (devType == SysParam.Motor.DEVICE_TYPE.ETHERNET)
				{
					if (this.m_sysParam.m_motor.m_motorInfos[iIdx].m_bEnable)
					{
						iErrorCode = EziMOTIONPlusELib.FAS_SetActualPos((int)this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, iPos);
					}
					if (iErrorCode != 0)
					{
						this.m_strErrorMsg = "FAS_SetActualPos Error" + iErrorCode.ToString();
						this.m_mainForm.UpdateLog(this.m_strErrorMsg);
						return false;
					}
				}
			}
			else
			{
				if (this.m_sysParam.m_motor.m_motorInfos[iIdx].m_bEnable)
				{
					iErrorCode = EziMOTIONPlusRLib.FAS_SetActualPos(this.m_byPortNo, this.m_sysParam.m_motor.m_motorInfos[iIdx].m_byMotorNum, iPos);
				}
				if (iErrorCode != 0)
				{
					this.m_strErrorMsg = "FAS_SetActualPos Error" + iErrorCode.ToString();
					this.m_mainForm.UpdateLog(this.m_strErrorMsg);
					return false;
				}
			}
			return true;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0007BD2C File Offset: 0x00079F2C
		private void serialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			int iReceivedByte = this.m_port.BytesToRead;
			char[] chReceivedData = new char[iReceivedByte];
			this.m_strReceiveMsg = "";
			try
			{
				this.m_port.Read(chReceivedData, 0, iReceivedByte);
				for (int i = 0; i < iReceivedByte; i++)
				{
					this.m_strReceiveMsg += chReceivedData[i].ToString();
				}
				this.m_strReceiveMsg.Contains("\r");
				this.m_bIsReceived = true;
			}
			catch (Exception ex)
			{
				this.m_strErrorMsg = ex.Message;
				this.m_mainForm.UpdateLog(this.m_strErrorMsg);
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0007BDDC File Offset: 0x00079FDC
		private void WriteMessage(string strMsg)
		{
			if (this.m_port != null && this.m_port.IsOpen)
			{
				this.m_port.Write(strMsg);
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0007BE00 File Offset: 0x0007A000
		public double GetGratingActualPos()
		{
			SysParam.GRATING_TYPE gratingType = this.m_sysParam._gratingType;
			if (gratingType != SysParam.GRATING_TYPE.ENCODER)
			{
				if (gratingType == SysParam.GRATING_TYPE.COMBINED_ENCODER)
				{
					int iPos = 0;
					if (this.GetActualPos(3, ref iPos))
					{
						this.m_dDegree = (double)iPos * 0.0002;
					}
				}
			}
			else
			{
				this.m_dDegree = this.EncoderGetCurrentPos();
			}
			return this.m_dDegree;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0007BE58 File Offset: 0x0007A058
		public void SetGratingActualPos(double dPos)
		{
			SysParam.GRATING_TYPE gratingType = this.m_sysParam._gratingType;
			if (gratingType == SysParam.GRATING_TYPE.ENCODER)
			{
				this.EncoderSetZero();
				return;
			}
			if (gratingType != SysParam.GRATING_TYPE.COMBINED_ENCODER)
			{
				return;
			}
			this.SetActualPos(3, (int)dPos);
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0007BE8C File Offset: 0x0007A08C
		private double EncoderGetCurrentPos()
		{
			this.m_bIsReceived = false;
			this.WriteMessage("<");
			while (!this.m_bIsReceived)
			{
				Constants.Delay(1);
			}
			string s = this.m_strReceiveMsg.Substring(0, 8);
			this.m_strReceiveMsg.Substring(8, 8);
			int iCount = int.Parse(s, NumberStyles.HexNumber);
			this.m_dCount = (double)iCount;
			this.m_dDegree = this.m_dCount * 0.0002;
			return this.m_dDegree;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0007BF06 File Offset: 0x0007A106
		private void EncoderSetZero()
		{
			this.WriteMessage("z");
		}

		// Token: 0x0400052A RID: 1322
		private const string _version = "v";

		// Token: 0x0400052B RID: 1323
		private const string _serialNumber = "s";

		// Token: 0x0400052C RID: 1324
		private const string _productSerialNumber = "r";

		// Token: 0x0400052D RID: 1325
		private const string _getEncoderPosition1 = "?";

		// Token: 0x0400052E RID: 1326
		private const string _getEncoderPosition2 = "!";

		// Token: 0x0400052F RID: 1327
		private const string _getEncoderPosition3 = ">";

		// Token: 0x04000530 RID: 1328
		private const string _getEncoderPosition4 = "<";

		// Token: 0x04000531 RID: 1329
		private const string _beginIndexMode = "I";

		// Token: 0x04000532 RID: 1330
		private const string _stopIndexMode = "i";

		// Token: 0x04000533 RID: 1331
		private const string _clearStatus = "c";

		// Token: 0x04000534 RID: 1332
		private const string _setZero = "z";

		// Token: 0x04000535 RID: 1333
		private const string _clearZeroOffset = "a";

		// Token: 0x04000536 RID: 1334
		private const string _getSupplyStatus = "e";

		// Token: 0x04000537 RID: 1335
		private const string _turnOn = "n";

		// Token: 0x04000538 RID: 1336
		private const string _turnOff = "f";

		// Token: 0x04000539 RID: 1337
		private const string _getPinStatus = "p";

		// Token: 0x0400053A RID: 1338
		private const string _beginAutoTransmission = "1";

		// Token: 0x0400053B RID: 1339
		private const string _stopAutoTransmission = "0";

		// Token: 0x0400053C RID: 1340
		private string m_strErrorMsg;

		// Token: 0x0400053D RID: 1341
		private bool m_bIsConnected;

		// Token: 0x0400053E RID: 1342
		private byte m_byPortNo;

		// Token: 0x0400053F RID: 1343
		private int m_iConnectedMotors;

		// Token: 0x04000540 RID: 1344
		private const string strETX = "\r";

		// Token: 0x04000541 RID: 1345
		private SerialPort m_port;

		// Token: 0x04000542 RID: 1346
		private string m_strPort;

		// Token: 0x04000543 RID: 1347
		private int m_iPort;

		// Token: 0x04000544 RID: 1348
		private string m_strReceiveMsg;

		// Token: 0x04000545 RID: 1349
		private bool m_bIsReceived;

		// Token: 0x04000546 RID: 1350
		public double m_dCount;

		// Token: 0x04000547 RID: 1351
		public double m_dDegree;

		// Token: 0x04000548 RID: 1352
		private MainForm m_mainForm;

		// Token: 0x04000549 RID: 1353
		private SysParam m_sysParam;

		// Token: 0x0400054A RID: 1354
		private IniFile m_iniFile;

		// Token: 0x02000077 RID: 119
		public class Motor
		{
			// Token: 0x06000631 RID: 1585 RVA: 0x00090112 File Offset: 0x0008E312
			public Motor(byte byMotorNum)
			{
				this.m_byMotorNum = byMotorNum;
			}

			// Token: 0x040007EE RID: 2030
			public byte m_byMotorNum;

			// Token: 0x040007EF RID: 2031
			public int m_iHomingVelocity;

			// Token: 0x040007F0 RID: 2032
			public int m_iMovingVelocity;

			// Token: 0x040007F1 RID: 2033
			public int m_iOffset;

			// Token: 0x040007F2 RID: 2034
			public int m_iCurrentPosition;
		}
	}
}

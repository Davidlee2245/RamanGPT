using System;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;

namespace FASTECH
{
	// Token: 0x02000003 RID: 3
	public class EziMOTIONPlusELib
	{
		// Token: 0x06000139 RID: 313
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_Connect(byte sb1, byte sb2, byte sb3, byte sb4, int iBdID);

		// Token: 0x0600013A RID: 314 RVA: 0x00004FE8 File Offset: 0x000031E8
		public static bool FAS_Connect(IPAddress ipaddr, int iBdID)
		{
			byte[] addr = ipaddr.GetAddressBytes();
			return EziMOTIONPlusELib.FAS_Connect(addr[0], addr[1], addr[2], addr[3], iBdID) != 0;
		}

		// Token: 0x0600013B RID: 315
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_ConnectTCP(byte sb1, byte sb2, byte sb3, byte sb4, int iBdID);

		// Token: 0x0600013C RID: 316 RVA: 0x00005014 File Offset: 0x00003214
		public static bool FAS_ConnectTCP(IPAddress ipaddr, int iBdID)
		{
			byte[] addr = ipaddr.GetAddressBytes();
			return EziMOTIONPlusELib.FAS_ConnectTCP(addr[0], addr[1], addr[2], addr[3], iBdID) != 0;
		}

		// Token: 0x0600013D RID: 317
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_IsBdIDExist(int iBdID, ref byte sb1, ref byte sb2, ref byte sb3, ref byte sb4);

		// Token: 0x0600013E RID: 318 RVA: 0x00005040 File Offset: 0x00003240
		public static bool FAS_IsBdIDExist(int iBdID, ref IPAddress ipaddr)
		{
			byte sb = 0;
			byte sb2 = 0;
			byte sb3 = 0;
			byte sb4 = 0;
			int bRtn = EziMOTIONPlusELib.FAS_IsBdIDExist(iBdID, ref sb, ref sb2, ref sb3, ref sb4);
			ipaddr = new IPAddress(new byte[]
			{
				sb,
				sb2,
				sb3,
				sb4
			});
			return bRtn != 0;
		}

		// Token: 0x0600013F RID: 319
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_IsIPAddressExist(byte sb1, byte sb2, byte sb3, byte sb4, ref int iBdID);

		// Token: 0x06000140 RID: 320 RVA: 0x0000508C File Offset: 0x0000328C
		public static bool FAS_IsIPAddressExist(IPAddress ipaddr, ref int iBdID)
		{
			byte[] addr = ipaddr.GetAddressBytes();
			return EziMOTIONPlusELib.FAS_IsIPAddressExist(addr[0], addr[1], addr[2], addr[3], ref iBdID) != 0;
		}

		// Token: 0x06000141 RID: 321
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_Reconnect(int iBdID);

		// Token: 0x06000142 RID: 322
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetAutoReconnect(int bSET);

		// Token: 0x06000143 RID: 323
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern void FAS_Close(int iBdID);

		// Token: 0x06000144 RID: 324
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_IsSlaveExist(int iBdID);

		// Token: 0x06000145 RID: 325
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern void FAS_EnableLog(int bEnable);

		// Token: 0x06000146 RID: 326
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern void FAS_SetLogLevel(int level);

		// Token: 0x06000147 RID: 327 RVA: 0x000050B5 File Offset: 0x000032B5
		public static void FAS_SetLogLevel(EziMOTIONPlusELib.LOG_LEVEL level)
		{
			switch (level)
			{
			case EziMOTIONPlusELib.LOG_LEVEL.LOG_LEVEL_COMM:
				EziMOTIONPlusELib.FAS_SetLogLevel(0);
				return;
			case EziMOTIONPlusELib.LOG_LEVEL.LOG_LEVEL_PARAM:
				EziMOTIONPlusELib.FAS_SetLogLevel(1);
				return;
			case EziMOTIONPlusELib.LOG_LEVEL.LOG_LEVEL_MOTION:
				EziMOTIONPlusELib.FAS_SetLogLevel(2);
				return;
			default:
				EziMOTIONPlusELib.FAS_SetLogLevel(3);
				return;
			}
		}

		// Token: 0x06000148 RID: 328
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetLogPath([MarshalAs(UnmanagedType.LPWStr)] string lpPath);

		// Token: 0x06000149 RID: 329
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_PrintCustomLog(int iBdID, int level, [MarshalAs(UnmanagedType.LPWStr)] string lpszMsg);

		// Token: 0x0600014A RID: 330 RVA: 0x000050E8 File Offset: 0x000032E8
		public static int FAS_PrintCustomLog(int iBdID, EziMOTIONPlusELib.LOG_LEVEL level, string lpszMsg)
		{
			int nRtn;
			switch (level)
			{
			case EziMOTIONPlusELib.LOG_LEVEL.LOG_LEVEL_COMM:
				nRtn = EziMOTIONPlusELib.FAS_PrintCustomLog(iBdID, 0, lpszMsg);
				break;
			case EziMOTIONPlusELib.LOG_LEVEL.LOG_LEVEL_PARAM:
				nRtn = EziMOTIONPlusELib.FAS_PrintCustomLog(iBdID, 1, lpszMsg);
				break;
			case EziMOTIONPlusELib.LOG_LEVEL.LOG_LEVEL_MOTION:
				nRtn = EziMOTIONPlusELib.FAS_PrintCustomLog(iBdID, 2, lpszMsg);
				break;
			default:
				nRtn = EziMOTIONPlusELib.FAS_PrintCustomLog(iBdID, 3, lpszMsg);
				break;
			}
			return nRtn;
		}

		// Token: 0x0600014B RID: 331
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetEthernetAddr(int iBdID, ref uint gateway, ref uint subnet, ref uint ip);

		// Token: 0x0600014C RID: 332
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetEthernetAddr(int iBdID, uint gateway, uint subnet, uint ip);

		// Token: 0x0600014D RID: 333
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetMACAddress(int iBdID, ref ulong MACAddress);

		// Token: 0x0600014E RID: 334
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_GetSlaveInfo(int iBdID, ref byte pType, StringBuilder lpBuff, int nBuffSize);

		// Token: 0x0600014F RID: 335 RVA: 0x00005138 File Offset: 0x00003338
		public static int FAS_GetSlaveInfo(int iBdID, ref byte pType, ref string version)
		{
			byte type = 0;
			StringBuilder sb = new StringBuilder(256);
			int num = EziMOTIONPlusELib.FAS_GetSlaveInfo(iBdID, ref type, sb, 256);
			if (num == 0)
			{
				pType = type;
				version = sb.ToString();
			}
			return num;
		}

		// Token: 0x06000150 RID: 336
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_GetMotorInfo(int iBdID, ref byte pType, StringBuilder lpBuff, int nBuffSize);

		// Token: 0x06000151 RID: 337 RVA: 0x00005170 File Offset: 0x00003370
		public static int FAS_GetMotorInfo(int iBdID, ref byte pType, ref string motor)
		{
			byte type = 0;
			StringBuilder sb = new StringBuilder(256);
			int num = EziMOTIONPlusELib.FAS_GetMotorInfo(iBdID, ref type, sb, 256);
			if (num == 0)
			{
				pType = type;
				motor = sb.ToString();
			}
			return num;
		}

		// Token: 0x06000152 RID: 338
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_GetSlaveInfoEx(int iBdID, byte[] lpDriveInfo);

		// Token: 0x06000153 RID: 339 RVA: 0x000051A8 File Offset: 0x000033A8
		public static int FAS_GetSlaveInfoEx(int iBdID, ref EziMOTIONPlusELib.DRIVE_INFO DriveInfo)
		{
			byte[] buffer = new byte[70];
			int num = EziMOTIONPlusELib.FAS_GetSlaveInfoEx(iBdID, buffer);
			if (num == 0)
			{
				DriveInfo.copy(buffer);
			}
			return num;
		}

		// Token: 0x06000154 RID: 340
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SaveAllParameters(int iBdID);

		// Token: 0x06000155 RID: 341
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetParameter(int iBdID, byte iParamNo, int lParamValue);

		// Token: 0x06000156 RID: 342
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetParameter(int iBdID, byte iParamNo, ref int lParamValue);

		// Token: 0x06000157 RID: 343
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetROMParameter(int iBdID, byte iParamNo, ref int lRomParam);

		// Token: 0x06000158 RID: 344
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetIOInput(int iBdID, uint dwIOSETMask, uint dwIOCLRMask);

		// Token: 0x06000159 RID: 345
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetIOInput(int iBdID, ref uint dwIOInput);

		// Token: 0x0600015A RID: 346
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetIOOutput(int iBdID, uint dwIOSETMask, uint dwIOCLRMask);

		// Token: 0x0600015B RID: 347
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetIOOutput(int iBdID, ref uint dwIOOutput);

		// Token: 0x0600015C RID: 348
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetIOAssignMap(int iBdID, byte iIOPinNo, ref uint dwIOLogicMask, ref byte bLevel);

		// Token: 0x0600015D RID: 349
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetIOAssignMap(int iBdID, byte iIOPinNo, uint dwIOLogicMask, byte bLevel);

		// Token: 0x0600015E RID: 350
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_IOAssignMapReadROM(int iBdID);

		// Token: 0x0600015F RID: 351
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_ServoEnable(int iBdID, int bOnOff);

		// Token: 0x06000160 RID: 352
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_ServoAlarmReset(int iBdID);

		// Token: 0x06000161 RID: 353
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_StepAlarmReset(int iBdID, int bReset);

		// Token: 0x06000162 RID: 354
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_BrakeSet(int iBdID, int bSet, ref int nResult);

		// Token: 0x06000163 RID: 355
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetAxisStatus(int iBdID, ref uint dwAxisStatus);

		// Token: 0x06000164 RID: 356
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetIOAxisStatus(int iBdID, ref uint dwInStatus, ref uint dwOutStatus, ref uint dwAxisStatus);

		// Token: 0x06000165 RID: 357
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetMotionStatus(int iBdID, ref int lCmdPos, ref int lActPos, ref int lPosErr, ref int lActVel, ref ushort wPosItemNo);

		// Token: 0x06000166 RID: 358
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetAllStatus(int iBdID, ref uint dwInStatus, ref uint dwOutStatus, ref uint dwAxisStatus, ref int lCmdPos, ref int lActPos, ref int lPosErr, ref int lActVel, ref ushort wPosItemNo);

		// Token: 0x06000167 RID: 359
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetAllStatusEx(int iBdID, byte[] pTypes, int[] pDatas);

		// Token: 0x06000168 RID: 360
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetCommandPos(int iBdID, int lCmdPos);

		// Token: 0x06000169 RID: 361
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetActualPos(int iBdID, int lActPos);

		// Token: 0x0600016A RID: 362
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_ClearPosition(int iBdID);

		// Token: 0x0600016B RID: 363
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetCommandPos(int iBdID, ref int lCmdPos);

		// Token: 0x0600016C RID: 364
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetActualPos(int iBdID, ref int lActPos);

		// Token: 0x0600016D RID: 365
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetPosError(int iBdID, ref int lPosErr);

		// Token: 0x0600016E RID: 366
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetActualVel(int iBdID, ref int lActVel);

		// Token: 0x0600016F RID: 367
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetAlarmType(int iBdID, ref byte nAlarmType);

		// Token: 0x06000170 RID: 368
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveStop(int iBdID);

		// Token: 0x06000171 RID: 369
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_EmergencyStop(int iBdID);

		// Token: 0x06000172 RID: 370
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MovePause(int iBdID, int bPause);

		// Token: 0x06000173 RID: 371
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveOriginSingleAxis(int iBdID);

		// Token: 0x06000174 RID: 372
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveSingleAxisAbsPos(int iBdID, int lAbsPos, uint lVelocity);

		// Token: 0x06000175 RID: 373
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveSingleAxisIncPos(int iBdID, int lIncPos, uint lVelocity);

		// Token: 0x06000176 RID: 374
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveToLimit(int iBdID, uint lVelocity, int iLimitDir);

		// Token: 0x06000177 RID: 375
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveVelocity(int iBdID, uint lVelocity, int iVelDir);

		// Token: 0x06000178 RID: 376
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_PositionAbsOverride(int iBdID, int lOverridePos);

		// Token: 0x06000179 RID: 377
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_PositionIncOverride(int iBdID, int lOverridePos);

		// Token: 0x0600017A RID: 378
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_VelocityOverride(int iBdID, uint lVelocity);

		// Token: 0x0600017B RID: 379
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveLinearAbsPos(byte nNoOfBds, int[] iBdID, int[] lplAbsPos, uint lFeedrate, ushort wAccelTime);

		// Token: 0x0600017C RID: 380
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveLinearIncPos(byte nNoOfBds, int[] iBdID, int[] lplIncPos, uint lFeedrate, ushort wAccelTime);

		// Token: 0x0600017D RID: 381
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveLinearAbsPos2(byte nNoOfBds, int[] iBdID, int[] lplAbsPos, uint lFeedrate, ushort wAccelTime);

		// Token: 0x0600017E RID: 382
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveLinearIncPos2(byte nNoOfBds, int[] iBdID, int[] lplIncPos, uint lFeedrate, ushort wAccelTime);

		// Token: 0x0600017F RID: 383
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveCircleAbsPos1(byte nNoOfBds, int[] iBdID, int[] lplCirEndAbs, int[] lplCirCenterAbs, int iDirection, uint lFeedrate, ushort wAccelTime, int bSCurve);

		// Token: 0x06000180 RID: 384
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveCircleIncPos1(byte nNoOfBds, int[] iBdID, int[] lplCirEndInc, int[] lplCirCenterInc, int iDirection, uint lFeedrate, ushort wAccelTime, int bSCurve);

		// Token: 0x06000181 RID: 385
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveCircleAbsPos2(byte nNoOfBds, int[] iBdID, int[] lplCirEndAbs, uint lRadius, int iDirection, uint lFeedrate, ushort wAccelTime, int bSCurve);

		// Token: 0x06000182 RID: 386
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveCircleIncPos2(byte nNoOfBds, int[] iBdID, int[] lplCirEndInc, uint lRadius, int iDirection, uint lFeedrate, ushort wAccelTime, int bSCurve);

		// Token: 0x06000183 RID: 387
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveCircleAbsPos3(byte nNoOfBds, int[] iBdID, int[] lplCirCenterAbs, uint nAngle, int iDirecion, uint lFeedrate, ushort wAccelTime, int bSCurve);

		// Token: 0x06000184 RID: 388
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MoveCircleIncPos3(byte nNoOfBds, int[] iBdID, int[] lplCirCenterInc, uint nAngle, int iDirecion, uint lFeedrate, ushort wAccelTime, int bSCurve);

		// Token: 0x06000185 RID: 389
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_TriggerOutput_RunA(int iBdID, int bStartTrigger, int lStartPos, uint dwPeriod, uint dwPulseTime);

		// Token: 0x06000186 RID: 390
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_TriggerOutput_Status(int iBdID, ref byte bTriggerStatus);

		// Token: 0x06000187 RID: 391
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetTriggerOutputEx(int iBdID, byte nOutputNo, byte bRun, ushort wOnTime, byte nTriggerCount, int[] arrTriggerPosition);

		// Token: 0x06000188 RID: 392
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetTriggerOutputEx(int iBdID, byte nOutputNo, ref byte bRun, ref ushort wOnTime, ref byte nTriggerCount, int[] arrTriggerPosition);

		// Token: 0x06000189 RID: 393
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_MovePush(int iBdID, uint dwStartSpd, uint dwMoveSpd, int lPosition, ushort wAccel, ushort wDecel, ushort wPushRate, uint dwPushSpd, int lEndPosition, ushort wPushMode);

		// Token: 0x0600018A RID: 394
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetPushStatus(int iBdID, ref byte nPushStatus);

		// Token: 0x0600018B RID: 395
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_MoveSingleAxisAbsPosEx(int iBdID, int lAbsPos, uint lVelocity, byte[] lpExOption);

		// Token: 0x0600018C RID: 396 RVA: 0x000051D0 File Offset: 0x000033D0
		public static int FAS_MoveSingleAxisAbsPosEx(int iBdID, int lAbsPos, uint lVelocity, EziMOTIONPlusELib.MOTION_OPTION_EX ExOption)
		{
			byte[] buff = new byte[32];
			ExOption.copyto(buff);
			return EziMOTIONPlusELib.FAS_MoveSingleAxisAbsPosEx(iBdID, lAbsPos, lVelocity, buff);
		}

		// Token: 0x0600018D RID: 397
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_MoveSingleAxisIncPosEx(int iBdID, int lIncPos, uint lVelocity, byte[] lpExOption);

		// Token: 0x0600018E RID: 398 RVA: 0x000051F8 File Offset: 0x000033F8
		public static int FAS_MoveSingleAxisIncPosEx(int iBdID, int lAbsPos, uint lVelocity, EziMOTIONPlusELib.MOTION_OPTION_EX ExOption)
		{
			byte[] buff = new byte[32];
			ExOption.copyto(buff);
			return EziMOTIONPlusELib.FAS_MoveSingleAxisIncPosEx(iBdID, lAbsPos, lVelocity, buff);
		}

		// Token: 0x0600018F RID: 399
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_MoveVelocityEx(int iBdID, uint lVelocity, int iVelDir, byte[] lpExOption);

		// Token: 0x06000190 RID: 400 RVA: 0x00005220 File Offset: 0x00003420
		public static int FAS_MoveVelocityEx(int iBdID, uint lVelocity, int iVelDir, EziMOTIONPlusELib.VELOCITY_OPTION_EX ExOption)
		{
			byte[] buff = new byte[32];
			ExOption.copyto(buff);
			return EziMOTIONPlusELib.FAS_MoveVelocityEx(iBdID, lVelocity, iVelDir, buff);
		}

		// Token: 0x06000191 RID: 401
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_PosTableReadItem(int iBdID, ushort wItemNo, byte[] lpItem);

		// Token: 0x06000192 RID: 402 RVA: 0x00005248 File Offset: 0x00003448
		public static int FAS_PosTableReadItem(int iBdID, ushort wItemNo, ref EziMOTIONPlusELib.ITEM_NODE Item)
		{
			byte[] buff = new byte[64];
			int num = EziMOTIONPlusELib.FAS_PosTableReadItem(iBdID, wItemNo, buff);
			if (num == 0)
			{
				Item.copyfrom(buff);
			}
			return num;
		}

		// Token: 0x06000193 RID: 403
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_PosTableWriteItem(int iBdID, ushort wItemNo, byte[] lpItem);

		// Token: 0x06000194 RID: 404 RVA: 0x00005270 File Offset: 0x00003470
		public static int FAS_PosTableWriteItem(int iBdID, ushort wItemNo, EziMOTIONPlusELib.ITEM_NODE Item)
		{
			byte[] buff = new byte[64];
			Item.copyto(buff);
			return EziMOTIONPlusELib.FAS_PosTableWriteItem(iBdID, wItemNo, buff);
		}

		// Token: 0x06000195 RID: 405
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_PosTableWriteROM(int iBdID);

		// Token: 0x06000196 RID: 406
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_PosTableReadROM(int iBdID);

		// Token: 0x06000197 RID: 407
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_PosTableRunItem(int iBdID, ushort wItemNo);

		// Token: 0x06000198 RID: 408
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_PosTableReadOneItem(int iBdID, ushort wItemNo, ushort wOffset, ref int lPosItemVal);

		// Token: 0x06000199 RID: 409
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_PosTableWriteOneItem(int iBdID, ushort wItemNo, ushort wOffset, int lPosItemVal);

		// Token: 0x0600019A RID: 410
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_PosTableSingleRunItem(int iBdID, int bNextMove, ushort wItemNo);

		// Token: 0x0600019B RID: 411
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GapControlEnable(int iBdID, ushort wItemNo, int lGapCompSpeed, int lGapAccTime, int lGapDecTime, int lGapStartSpeed);

		// Token: 0x0600019C RID: 412
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GapControlDisable(int iBdID);

		// Token: 0x0600019D RID: 413
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_IsGapControlEnable(int iBdID, ref int bIsEnable, ref ushort wCurrentItemNo);

		// Token: 0x0600019E RID: 414
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GapControlGetADCValue(int iBdID, ref int lADCValue);

		// Token: 0x0600019F RID: 415
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GapOneResultMonitor(int iBdID, ref byte bUpdated, ref int iIndex, ref int lGapValue, ref int lCmdPos, ref int lActPos, ref int lCompValue, ref int lReserved);

		// Token: 0x060001A0 RID: 416
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_GetAlarmLogs(int iBdID, byte[] pAlarmLog);

		// Token: 0x060001A1 RID: 417 RVA: 0x00005294 File Offset: 0x00003494
		public static int FAS_GetAlarmLogs(int iBdID, ref EziMOTIONPlusELib.ALARM_LOG AlarmLog)
		{
			byte[] buff = new byte[31];
			int num = EziMOTIONPlusELib.FAS_GetAlarmLogs(iBdID, buff);
			if (num == 0)
			{
				AlarmLog.copy(buff);
			}
			return num;
		}

		// Token: 0x060001A2 RID: 418
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_ResetAlarmLogs(int iBdID);

		// Token: 0x060001A3 RID: 419
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetInput(int iBdID, ref uint uInput, ref uint uLatch);

		// Token: 0x060001A4 RID: 420
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_ClearLatch(int iBdID, uint uLatchMask);

		// Token: 0x060001A5 RID: 421
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetLatchCount(int iBdID, uint iInputNo, ref uint uCount);

		// Token: 0x060001A6 RID: 422
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetLatchCountAll(int iBdID, uint[] ppuAllCount);

		// Token: 0x060001A7 RID: 423
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetLatchCountAll32(int iBdID, uint[] ppuAllCount);

		// Token: 0x060001A8 RID: 424
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_ClearLatchCount(int iBdID, uint uInputMask);

		// Token: 0x060001A9 RID: 425
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetOutput(int iBdID, ref uint uOutput, ref uint uStatus);

		// Token: 0x060001AA RID: 426
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetOutput(int iBdID, uint uSetMask, uint uClearMask);

		// Token: 0x060001AB RID: 427
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_SetTrigger(int iBdID, byte uOutputNo, byte[] pTrigger);

		// Token: 0x060001AC RID: 428 RVA: 0x000052BB File Offset: 0x000034BB
		public static int FAS_SetTrigger(int iBdID, byte uOutputNo, EziMOTIONPlusELib.TRIGGER_INFO trigger)
		{
			return EziMOTIONPlusELib.FAS_SetTrigger(iBdID, uOutputNo, trigger.ByteArray);
		}

		// Token: 0x060001AD RID: 429
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetRunStop(int iBdID, uint uRunMask, uint uStopMask);

		// Token: 0x060001AE RID: 430
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetTriggerCount(int iBdID, uint uOutputNo, ref uint uCount);

		// Token: 0x060001AF RID: 431
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetIOLevel(int iBdID, ref uint uIOLevel);

		// Token: 0x060001B0 RID: 432
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetIOLevel(int iBdID, uint uIOLevel);

		// Token: 0x060001B1 RID: 433
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_LoadIOLevel(int iBdID);

		// Token: 0x060001B2 RID: 434
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SaveIOLevel(int iBdID);

		// Token: 0x060001B3 RID: 435
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetInputFilter(int iBdID, ref ushort filter);

		// Token: 0x060001B4 RID: 436
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetInputFilter(int iBdID, ushort filter);

		// Token: 0x060001B5 RID: 437
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetIODirection(int iBdID, ref uint direction);

		// Token: 0x060001B6 RID: 438
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetIODirection(int iBdID, uint direction);

		// Token: 0x060001B7 RID: 439
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetADConfig(int iBdID, byte channel, int type, int value, ref int recv);

		// Token: 0x060001B8 RID: 440
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetADConfig(int iBdID, byte channel, int type, ref int value);

		// Token: 0x060001B9 RID: 441
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_LoadADConfig(int iBdID);

		// Token: 0x060001BA RID: 442
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SaveADConfig(int iBdID);

		// Token: 0x060001BB RID: 443
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_ReadADValue(int iBdID, byte channel, ref short advalue);

		// Token: 0x060001BC RID: 444
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_ReadADAllValue(int iBdID, byte offset, byte[] adbuffer);

		// Token: 0x060001BD RID: 445 RVA: 0x000052CC File Offset: 0x000034CC
		public static int FAS_ReadADAllValue(int iBdID, byte offset, out EziMOTIONPlusELib.AD_BUFFER adbuffer)
		{
			byte[] buffer = new byte[16];
			int result = EziMOTIONPlusELib.FAS_ReadADAllValue(iBdID, offset, buffer);
			adbuffer = new EziMOTIONPlusELib.AD_BUFFER(buffer);
			return result;
		}

		// Token: 0x060001BE RID: 446
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_GetAllADResult(int iBdID, byte[] result);

		// Token: 0x060001BF RID: 447 RVA: 0x000052F4 File Offset: 0x000034F4
		public static int FAS_GetAllADResult(int iBdID, out EziMOTIONPlusELib.AD_RESULT result)
		{
			byte[] buffer = new byte[112];
			int result2 = EziMOTIONPlusELib.FAS_GetAllADResult(iBdID, buffer);
			result = new EziMOTIONPlusELib.AD_RESULT(buffer);
			return result2;
		}

		// Token: 0x060001C0 RID: 448
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetADResult(int iBdID, byte channel, ref float adresult);

		// Token: 0x060001C1 RID: 449
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_SetADRange(int iBdID, byte channel, int range);

		// Token: 0x060001C2 RID: 450 RVA: 0x00005318 File Offset: 0x00003518
		public static int FAS_SetADRange(int iBdID, byte channel, EziMOTIONPlusELib.AD_RANGE range)
		{
			return EziMOTIONPlusELib.FAS_SetADRange(iBdID, channel, (int)range);
		}

		// Token: 0x060001C3 RID: 451
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetDACConfig(int iBdID, byte channel, EziMOTIONPlusELib.DAC_CONFIG type, int data, ref int recv);

		// Token: 0x060001C4 RID: 452
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetDACConfig(int iBdID, byte channel, EziMOTIONPlusELib.DAC_CONFIG type, ref int data);

		// Token: 0x060001C5 RID: 453
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_LoadDACConfig(int iBdID);

		// Token: 0x060001C6 RID: 454
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SaveDACConfig(int iBdID);

		// Token: 0x060001C7 RID: 455
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetDACValue(int iBdID, byte channel, int bEnable, int value);

		// Token: 0x060001C8 RID: 456
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetDACValue(int iBdID, byte channel, ref int bEnable, ref int value);

		// Token: 0x060001C9 RID: 457
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_CounterCommand(int iBdID, byte channel, EziMOTIONPlusELib.COUNTER_CMD cmd, int data);

		// Token: 0x060001CA RID: 458
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetCounterValue(int iBdID, byte channel, EziMOTIONPlusELib.COUNTER_VALUE type, ref int value);

		// Token: 0x060001CB RID: 459
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetCounterStatus(int iBdID, ref uint dwStatus);

		// Token: 0x060001CC RID: 460
		[DllImport("EziMOTIONPlusE.dll")]
		protected static extern int FAS_SetCounterTrigger(int iBdID, byte channel, int bStartTrigger, int lStartPos, uint dwPeriod, uint dwPulseTime, uint dwTriggerCnt);

		// Token: 0x060001CD RID: 461 RVA: 0x00005322 File Offset: 0x00003522
		public static int FAS_SetCounterTrigger(int iBdID, byte channel, bool bStartTrigger, int lStartPos, uint dwPeriod, uint dwPulseTime, uint dwTriggerCnt)
		{
			return EziMOTIONPlusELib.FAS_SetCounterTrigger(iBdID, channel, bStartTrigger ? 1 : 0, lStartPos, dwPeriod, dwPulseTime, dwTriggerCnt);
		}

		// Token: 0x060001CE RID: 462
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SetCounterConfig(int iBdID, byte channel, EziMOTIONPlusELib.COUNTER_CONFIG type, int data, ref int recv);

		// Token: 0x060001CF RID: 463
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_GetCounterConfig(int iBdID, byte channel, EziMOTIONPlusELib.COUNTER_CONFIG type, ref int data);

		// Token: 0x060001D0 RID: 464
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_LoadCounterConfig(int iBdID);

		// Token: 0x060001D1 RID: 465
		[DllImport("EziMOTIONPlusE.dll")]
		public static extern int FAS_SaveCounterConfig(int iBdID);

		// Token: 0x04000045 RID: 69
		public const int FMM_OK = 0;

		// Token: 0x04000046 RID: 70
		public const int FMM_NOT_OPEN = 1;

		// Token: 0x04000047 RID: 71
		public const int FMM_INVALID_PORT_NUM = 2;

		// Token: 0x04000048 RID: 72
		public const int FMM_INVALID_SLAVE_NUM = 3;

		// Token: 0x04000049 RID: 73
		public const int FMC_DISCONNECTED = 5;

		// Token: 0x0400004A RID: 74
		public const int FMC_TIMEOUT_ERROR = 6;

		// Token: 0x0400004B RID: 75
		public const int FMC_CRCFAILED_ERROR = 7;

		// Token: 0x0400004C RID: 76
		public const int FMC_RECVPACKET_ERROR = 8;

		// Token: 0x0400004D RID: 77
		public const int FMM_POSTABLE_ERROR = 9;

		// Token: 0x0400004E RID: 78
		public const int FMP_FRAMETYPEERROR = 128;

		// Token: 0x0400004F RID: 79
		public const int FMP_DATAERROR = 129;

		// Token: 0x04000050 RID: 80
		public const int FMP_PACKETERROR = 130;

		// Token: 0x04000051 RID: 81
		public const int FMP_RUNFAIL = 133;

		// Token: 0x04000052 RID: 82
		public const int FMP_RESETFAIL = 134;

		// Token: 0x04000053 RID: 83
		public const int FMP_SERVOONFAIL1 = 135;

		// Token: 0x04000054 RID: 84
		public const int FMP_SERVOONFAIL2 = 136;

		// Token: 0x04000055 RID: 85
		public const int FMP_SERVOONFAIL3 = 137;

		// Token: 0x04000056 RID: 86
		public const int FMP_SERVOOFF_FAIL = 138;

		// Token: 0x04000057 RID: 87
		public const int FMP_ROMACCESS = 139;

		// Token: 0x04000058 RID: 88
		public const int FMP_PACKETCRCERROR = 170;

		// Token: 0x04000059 RID: 89
		public const int FMM_UNKNOWN_ERROR = 255;

		// Token: 0x0400005A RID: 90
		public const byte DEVTYPE_EZI_SERVO2_PLUS_E_ST = 100;

		// Token: 0x0400005B RID: 91
		public const string DEVNAME_EZI_SERVO2_PLUS_E_ST = "Ezi-SERVO II Plus-E-ST";

		// Token: 0x0400005C RID: 92
		public const byte DEVTYPE_S_SERVO_PLUS_E_ST = 102;

		// Token: 0x0400005D RID: 93
		public const string DEVNAME_S_SERVO_PLUS_E_ST = "S-SERVO Plus-E-ST";

		// Token: 0x0400005E RID: 94
		public const byte DEVTYPE_EZI_IO_PLUS_E_IN16 = 150;

		// Token: 0x0400005F RID: 95
		public const string DEVNAME_EZI_IO_PLUS_E_IN16 = "Ezi-IO Ethernet-IN16";

		// Token: 0x04000060 RID: 96
		public const byte DEVTYPE_EZI_IO_PLUS_E_IN32 = 151;

		// Token: 0x04000061 RID: 97
		public const string DEVNAME_EZI_IO_PLUS_E_IN32 = "Ezi-IO Ethernet-IN32";

		// Token: 0x04000062 RID: 98
		public const byte DEVTYPE_EZI_IO_PLUS_E_OUT16 = 160;

		// Token: 0x04000063 RID: 99
		public const string DEVNAME_EZI_IO_PLUS_E_OUT16 = "Ezi-IO Ethernet-OUT16";

		// Token: 0x04000064 RID: 100
		public const byte DEVTYPE_EZI_IO_PLUS_E_OUT32 = 161;

		// Token: 0x04000065 RID: 101
		public const string DEVNAME_EZI_IO_PLUS_E_OUT32 = "Ezi-IO Ethernet-OUT32";

		// Token: 0x04000066 RID: 102
		public const byte DEVTYPE_EZI_IO_PLUS_E_I8O8 = 155;

		// Token: 0x04000067 RID: 103
		public const string DEVNAME_EZI_IO_PLUS_E_I8O8 = "Ezi-IO Ethernet-I8O8";

		// Token: 0x04000068 RID: 104
		public const byte DEVTYPE_EZI_IO_PLUS_E_I16O16 = 156;

		// Token: 0x04000069 RID: 105
		public const string DEVNAME_EZI_IO_PLUS_E_I16O16 = "Ezi-IO Ethernet-I16O16";

		// Token: 0x0400006A RID: 106
		public const byte DEVTYPE_EZI_IO_PLUS_E_IO16 = 152;

		// Token: 0x0400006B RID: 107
		public const string DEVNAME_EZI_IO_PLUS_E_IO16 = "Ezi-IO Ethernet-IO16";

		// Token: 0x0400006C RID: 108
		public const int DIR_INC = 1;

		// Token: 0x0400006D RID: 109
		public const int DIR_DEC = 0;

		// Token: 0x0400006E RID: 110
		public const byte MAX_AXIS_STATUS = 32;

		// Token: 0x0400006F RID: 111
		public const byte ALLSTATUSEX_ITEM_COUNT = 12;

		// Token: 0x04000070 RID: 112
		public const byte STATUSEX_TYPE_NONE = 0;

		// Token: 0x04000071 RID: 113
		public const byte STATUSEX_TYPE_INPUT = 1;

		// Token: 0x04000072 RID: 114
		public const byte STATUSEX_TYPE_OUTPUT = 2;

		// Token: 0x04000073 RID: 115
		public const byte STATUSEX_TYPE_AXISSTATUS = 3;

		// Token: 0x04000074 RID: 116
		public const byte STATUSEX_TYPE_CMDPOS = 4;

		// Token: 0x04000075 RID: 117
		public const byte STATUSEX_TYPE_ACTPOS = 5;

		// Token: 0x04000076 RID: 118
		public const byte STATUSEX_TYPE_ACTVEL = 6;

		// Token: 0x04000077 RID: 119
		public const byte STATUSEX_TYPE_POSERR = 7;

		// Token: 0x04000078 RID: 120
		public const byte STATUSEX_TYPE_PTNO = 8;

		// Token: 0x04000079 RID: 121
		public const byte STATUSEX_TYPE_ALARMTYPE = 9;

		// Token: 0x0400007A RID: 122
		public const byte STATUSEX_TYPE_TEMPERATURE = 10;

		// Token: 0x0400007B RID: 123
		public const byte STATUSEX_TYPE_CURRENT = 11;

		// Token: 0x0400007C RID: 124
		public const byte STATUSEX_TYPE_LOAD = 12;

		// Token: 0x0400007D RID: 125
		public const byte STATUSEX_TYPE_PEAKLOAD = 13;

		// Token: 0x0400007E RID: 126
		public const byte STATUSEX_TYPE_ENCVEL = 14;

		// Token: 0x0400007F RID: 127
		public const byte STATUSEX_TYPE_INPUT_HIGH = 15;

		// Token: 0x04000080 RID: 128
		public const byte STATUSEX_TYPE_PTNO_RUNNING = 16;

		// Token: 0x04000081 RID: 129
		public const byte STATUSEX_TYPE_ADVALUE0 = 30;

		// Token: 0x04000082 RID: 130
		public const byte STATUSEX_TYPE_ADVALUE2 = 31;

		// Token: 0x04000083 RID: 131
		public const byte STATUSEX_TYPE_ADVALUE4 = 32;

		// Token: 0x04000084 RID: 132
		public const byte STATUSEX_TYPE_ADVALUE6 = 33;

		// Token: 0x04000085 RID: 133
		public const byte LEVEL_LOW_ACTIVE = 0;

		// Token: 0x04000086 RID: 134
		public const byte LEVEL_HIGH_ACTIVE = 1;

		// Token: 0x04000087 RID: 135
		public const byte IN_LOGIC_NONE = 0;

		// Token: 0x04000088 RID: 136
		public const byte OUT_LOGIC_NONE = 0;

		// Token: 0x04000089 RID: 137
		public const ushort MAX_LOOP_COUNT = 100;

		// Token: 0x0400008A RID: 138
		public const ushort MAX_WAIT_TIME = 60000;

		// Token: 0x0400008B RID: 139
		public const ushort PUSH_RATIO_MIN = 20;

		// Token: 0x0400008C RID: 140
		public const ushort PUSH_RATIO_MAX = 90;

		// Token: 0x0400008D RID: 141
		public const uint PUSH_SPEED_MIN = 1U;

		// Token: 0x0400008E RID: 142
		public const uint PUSH_SPEED_MAX = 100000U;

		// Token: 0x0400008F RID: 143
		public const uint PUSH_PULSECOUNT_MIN = 1U;

		// Token: 0x04000090 RID: 144
		public const uint PUSH_PULSECOUNT_MAX = 10000U;

		// Token: 0x04000091 RID: 145
		public const ushort CMD_ABS_LOWSPEED = 0;

		// Token: 0x04000092 RID: 146
		public const ushort CMD_ABS_HIGHSPEED = 1;

		// Token: 0x04000093 RID: 147
		public const ushort CMD_ABS_HIGHSPEEDDECEL = 2;

		// Token: 0x04000094 RID: 148
		public const ushort CMD_ABS_NORMALMOTION = 3;

		// Token: 0x04000095 RID: 149
		public const ushort CMD_INC_LOWSPEED = 4;

		// Token: 0x04000096 RID: 150
		public const ushort CMD_INC_HIGHSPEED = 5;

		// Token: 0x04000097 RID: 151
		public const ushort CMD_INC_HIGHSPEEDDECEL = 6;

		// Token: 0x04000098 RID: 152
		public const ushort CMD_INC_NORMALMOTION = 7;

		// Token: 0x04000099 RID: 153
		public const ushort CMD_MOVE_ORIGIN = 8;

		// Token: 0x0400009A RID: 154
		public const ushort CMD_COUNTERCLEAR = 9;

		// Token: 0x0400009B RID: 155
		public const ushort CMD_PUSH_ABSMOTION = 10;

		// Token: 0x0400009C RID: 156
		public const ushort CMD_STOP = 11;

		// Token: 0x0400009D RID: 157
		public const ushort CMD_MAX_COUNT = 12;

		// Token: 0x0400009E RID: 158
		public const ushort CMD_NO_COMMAND = 65535;

		// Token: 0x0400009F RID: 159
		public const ushort OFFSET_POSITION = 0;

		// Token: 0x040000A0 RID: 160
		public const ushort OFFSET_LOWSPEED = 4;

		// Token: 0x040000A1 RID: 161
		public const ushort OFFSET_HIGHSPEED = 8;

		// Token: 0x040000A2 RID: 162
		public const ushort OFFSET_ACCELTIME = 12;

		// Token: 0x040000A3 RID: 163
		public const ushort OFFSET_DECELTIME = 14;

		// Token: 0x040000A4 RID: 164
		public const ushort OFFSET_COMMAND = 16;

		// Token: 0x040000A5 RID: 165
		public const ushort OFFSET_WAITTIME = 18;

		// Token: 0x040000A6 RID: 166
		public const ushort OFFSET_CONTINUOUS = 20;

		// Token: 0x040000A7 RID: 167
		public const ushort OFFSET_JUMPTABLENO = 22;

		// Token: 0x040000A8 RID: 168
		public const ushort OFFSET_JUMPPT0 = 24;

		// Token: 0x040000A9 RID: 169
		public const ushort OFFSET_JUMPPT1 = 26;

		// Token: 0x040000AA RID: 170
		public const ushort OFFSET_JUMPPT2 = 28;

		// Token: 0x040000AB RID: 171
		public const ushort OFFSET_LOOPCOUNT = 30;

		// Token: 0x040000AC RID: 172
		public const ushort OFFSET_LOOPJUMPTABLENO = 32;

		// Token: 0x040000AD RID: 173
		public const ushort OFFSET_PTSET = 34;

		// Token: 0x040000AE RID: 174
		public const ushort OFFSET_LOOPCOUNTCLEAR = 36;

		// Token: 0x040000AF RID: 175
		public const ushort OFFSET_CHECKINPOSITION = 38;

		// Token: 0x040000B0 RID: 176
		public const ushort OFFSET_TRIGGERPOSITION = 40;

		// Token: 0x040000B1 RID: 177
		public const ushort OFFSET_TRIGGERONTIME = 44;

		// Token: 0x040000B2 RID: 178
		public const ushort OFFSET_PUSHRATIO = 46;

		// Token: 0x040000B3 RID: 179
		public const ushort OFFSET_PUSHSPEED = 48;

		// Token: 0x040000B4 RID: 180
		public const ushort OFFSET_PUSHPOSITION = 52;

		// Token: 0x040000B5 RID: 181
		public const ushort OFFSET_PUSHMODE = 56;

		// Token: 0x040000B6 RID: 182
		public const ushort OFFSET_BLANK = 58;

		// Token: 0x040000B7 RID: 183
		public const ushort ALARM_NONE = 0;

		// Token: 0x040000B8 RID: 184
		public const ushort ALARM_OVERCURRENT = 1;

		// Token: 0x040000B9 RID: 185
		public const ushort ALARM_OVERSPEED = 2;

		// Token: 0x040000BA RID: 186
		public const ushort ALARM_STEPOUT = 3;

		// Token: 0x040000BB RID: 187
		public const ushort ALARM_OVERLOAD = 4;

		// Token: 0x040000BC RID: 188
		public const ushort ALARM_OVERTEMPERATURE = 5;

		// Token: 0x040000BD RID: 189
		public const ushort ALARM_OVERBACKEMF = 6;

		// Token: 0x040000BE RID: 190
		public const ushort ALARM_MOTORCONNECT = 7;

		// Token: 0x040000BF RID: 191
		public const ushort ALARM_ENCODERCONNECT = 8;

		// Token: 0x040000C0 RID: 192
		public const ushort ALARM_LOWMOTORPOWER = 9;

		// Token: 0x040000C1 RID: 193
		public const ushort ALARM_INPOSITION = 10;

		// Token: 0x040000C2 RID: 194
		public const ushort ALARM_SYSTEMHALT = 11;

		// Token: 0x040000C3 RID: 195
		public const ushort ALARM_ROMDEVICE = 12;

		// Token: 0x040000C4 RID: 196
		public const ushort ALARM_HIGHINPUTVOLTAGE = 14;

		// Token: 0x040000C5 RID: 197
		public const ushort ALARM_POSITIONOVERFLOW = 15;

		// Token: 0x040000C6 RID: 198
		public const ushort ALARM_POSITIONCHANGED = 16;

		// Token: 0x040000C7 RID: 199
		public static string[] ALARM_DESCRIPTION = new string[]
		{
			"Over Current",
			"Over Speed",
			"Position Tracking",
			"Over Load",
			"Over Temperature",
			"Over Back EMF",
			"No Motor Connect",
			"No Encoder Connect",
			"Low Motor Power",
			"Inposition Error",
			"System Halt",
			"ROM Device Error",
			"",
			"High Input Voltage",
			"Position Overflow",
			"Position Changed"
		};

		// Token: 0x040000C8 RID: 200
		public const ushort MAX_ALARM_LOG = 30;

		// Token: 0x040000C9 RID: 201
		public const uint CNTSTATUS_CH1_ENABLED = 1U;

		// Token: 0x040000CA RID: 202
		public const uint CNTSTATUS_CH1_LTCA_EN = 2U;

		// Token: 0x040000CB RID: 203
		public const uint CNTSTATUS_CH1_LTCB_EN = 4U;

		// Token: 0x040000CC RID: 204
		public const uint CNTSTATUS_CH1_ZLTC_EN = 8U;

		// Token: 0x040000CD RID: 205
		public const uint CNTSTATUS_CH1_LTCA_LATCHED = 16U;

		// Token: 0x040000CE RID: 206
		public const uint CNTSTATUS_CH1_LTCB_LATCHED = 32U;

		// Token: 0x040000CF RID: 207
		public const uint CNTSTATUS_CH1_ZLTC_LATCHED = 64U;

		// Token: 0x040000D0 RID: 208
		public const uint CNTSTATUS_CH1_RESET = 128U;

		// Token: 0x040000D1 RID: 209
		public const uint CNTSTATUS_CH1_TRIGGER = 256U;

		// Token: 0x040000D2 RID: 210
		public const uint CNTSTATUS_CH1_COMPARISON = 512U;

		// Token: 0x040000D3 RID: 211
		public const uint CNTSTATUS_CH2_ENABLED = 65536U;

		// Token: 0x040000D4 RID: 212
		public const uint CNTSTATUS_CH2_LTCA_EN = 131072U;

		// Token: 0x040000D5 RID: 213
		public const uint CNTSTATUS_CH2_LTCB_EN = 262144U;

		// Token: 0x040000D6 RID: 214
		public const uint CNTSTATUS_CH2_ZLTC_EN = 524288U;

		// Token: 0x040000D7 RID: 215
		public const uint CNTSTATUS_CH2_LTCA_LATCHED = 1048576U;

		// Token: 0x040000D8 RID: 216
		public const uint CNTSTATUS_CH2_LTCB_LATCHED = 2097152U;

		// Token: 0x040000D9 RID: 217
		public const uint CNTSTATUS_CH2_ZLTC_LATCHED = 4194304U;

		// Token: 0x040000DA RID: 218
		public const uint CNTSTATUS_CH2_RESET = 8388608U;

		// Token: 0x040000DB RID: 219
		public const uint CNTSTATUS_CH2_TRIGGER = 16777216U;

		// Token: 0x040000DC RID: 220
		public const uint CNTSTATUS_CH2_COMPARISON = 33554432U;

		// Token: 0x02000033 RID: 51
		public class ITEM_NODE
		{
			// Token: 0x060004DE RID: 1246 RVA: 0x0008E6FD File Offset: 0x0008C8FD
			public ITEM_NODE()
			{
				this.buffer = new byte[64];
			}

			// Token: 0x060004DF RID: 1247 RVA: 0x0008E714 File Offset: 0x0008C914
			public void copyfrom(byte[] data)
			{
				int size = (data.GetLength(0) < 64) ? data.GetLength(0) : 64;
				Buffer.BlockCopy(data, 0, this.buffer, 0, size);
			}

			// Token: 0x060004E0 RID: 1248 RVA: 0x0008E748 File Offset: 0x0008C948
			public void copyto(byte[] data)
			{
				int size = (data.GetLength(0) < 64) ? data.GetLength(0) : 64;
				Buffer.BlockCopy(this.buffer, 0, data, 0, size);
			}

			// Token: 0x060004E1 RID: 1249 RVA: 0x0008E77C File Offset: 0x0008C97C
			public void Clear()
			{
				for (int i = 0; i < 64; i++)
				{
					this.buffer[i] = 0;
				}
				this.wCommand = ushort.MaxValue;
				this.wBranch = ushort.MaxValue;
				this.wCond_branch0 = ushort.MaxValue;
				this.wCond_branch1 = ushort.MaxValue;
				this.wCond_branch2 = ushort.MaxValue;
				this.wBranchAfterLoop = ushort.MaxValue;
				this.wLoopCountCLR = ushort.MaxValue;
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0008E7EC File Offset: 0x0008C9EC
			// (set) Token: 0x060004E3 RID: 1251 RVA: 0x0008E7FA File Offset: 0x0008C9FA
			public int lPosition
			{
				get
				{
					return BitConverter.ToInt32(this.buffer, 0);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 0, 4);
				}
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060004E4 RID: 1252 RVA: 0x0008E810 File Offset: 0x0008CA10
			// (set) Token: 0x060004E5 RID: 1253 RVA: 0x0008E81E File Offset: 0x0008CA1E
			public uint dwStartSpd
			{
				get
				{
					return BitConverter.ToUInt32(this.buffer, 4);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 4, 4);
				}
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x060004E6 RID: 1254 RVA: 0x0008E834 File Offset: 0x0008CA34
			// (set) Token: 0x060004E7 RID: 1255 RVA: 0x0008E842 File Offset: 0x0008CA42
			public uint dwMoveSpd
			{
				get
				{
					return BitConverter.ToUInt32(this.buffer, 8);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 8, 4);
				}
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x060004E8 RID: 1256 RVA: 0x0008E858 File Offset: 0x0008CA58
			// (set) Token: 0x060004E9 RID: 1257 RVA: 0x0008E867 File Offset: 0x0008CA67
			public ushort wAccelTime
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 12);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 12, 2);
				}
			}

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x060004EA RID: 1258 RVA: 0x0008E87E File Offset: 0x0008CA7E
			// (set) Token: 0x060004EB RID: 1259 RVA: 0x0008E88D File Offset: 0x0008CA8D
			public ushort wDecelTime
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 14);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 14, 2);
				}
			}

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x060004EC RID: 1260 RVA: 0x0008E8A4 File Offset: 0x0008CAA4
			// (set) Token: 0x060004ED RID: 1261 RVA: 0x0008E8B3 File Offset: 0x0008CAB3
			public ushort wCommand
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 16);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 16, 2);
				}
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x060004EE RID: 1262 RVA: 0x0008E8CA File Offset: 0x0008CACA
			// (set) Token: 0x060004EF RID: 1263 RVA: 0x0008E8D9 File Offset: 0x0008CAD9
			public ushort wWaitTime
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 18);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 18, 2);
				}
			}

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0008E8F0 File Offset: 0x0008CAF0
			// (set) Token: 0x060004F1 RID: 1265 RVA: 0x0008E8FF File Offset: 0x0008CAFF
			public ushort wContinuous
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 20);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 20, 2);
				}
			}

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0008E916 File Offset: 0x0008CB16
			// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0008E925 File Offset: 0x0008CB25
			public ushort wBranch
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 22);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 22, 2);
				}
			}

			// Token: 0x1700003E RID: 62
			// (get) Token: 0x060004F4 RID: 1268 RVA: 0x0008E93C File Offset: 0x0008CB3C
			// (set) Token: 0x060004F5 RID: 1269 RVA: 0x0008E94B File Offset: 0x0008CB4B
			public ushort wCond_branch0
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 24);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 24, 2);
				}
			}

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0008E962 File Offset: 0x0008CB62
			// (set) Token: 0x060004F7 RID: 1271 RVA: 0x0008E971 File Offset: 0x0008CB71
			public ushort wCond_branch1
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 26);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 26, 2);
				}
			}

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0008E988 File Offset: 0x0008CB88
			// (set) Token: 0x060004F9 RID: 1273 RVA: 0x0008E997 File Offset: 0x0008CB97
			public ushort wCond_branch2
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 28);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 28, 2);
				}
			}

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x060004FA RID: 1274 RVA: 0x0008E9AE File Offset: 0x0008CBAE
			// (set) Token: 0x060004FB RID: 1275 RVA: 0x0008E9BD File Offset: 0x0008CBBD
			public ushort wLoopCount
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 30);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 30, 2);
				}
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060004FC RID: 1276 RVA: 0x0008E9D4 File Offset: 0x0008CBD4
			// (set) Token: 0x060004FD RID: 1277 RVA: 0x0008E9E3 File Offset: 0x0008CBE3
			public ushort wBranchAfterLoop
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 32);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 32, 2);
				}
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x060004FE RID: 1278 RVA: 0x0008E9FA File Offset: 0x0008CBFA
			// (set) Token: 0x060004FF RID: 1279 RVA: 0x0008EA09 File Offset: 0x0008CC09
			public ushort wPTSet
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 34);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 34, 2);
				}
			}

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x06000500 RID: 1280 RVA: 0x0008EA20 File Offset: 0x0008CC20
			// (set) Token: 0x06000501 RID: 1281 RVA: 0x0008EA2F File Offset: 0x0008CC2F
			public ushort wLoopCountCLR
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 36);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 36, 2);
				}
			}

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x06000502 RID: 1282 RVA: 0x0008EA46 File Offset: 0x0008CC46
			// (set) Token: 0x06000503 RID: 1283 RVA: 0x0008EA55 File Offset: 0x0008CC55
			public ushort bCheckInpos
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 38);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 38, 2);
				}
			}

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x06000504 RID: 1284 RVA: 0x0008EA6C File Offset: 0x0008CC6C
			// (set) Token: 0x06000505 RID: 1285 RVA: 0x0008EA7B File Offset: 0x0008CC7B
			public int lTriggerPos
			{
				get
				{
					return BitConverter.ToInt32(this.buffer, 40);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 40, 4);
				}
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x06000506 RID: 1286 RVA: 0x0008EA92 File Offset: 0x0008CC92
			// (set) Token: 0x06000507 RID: 1287 RVA: 0x0008EAA1 File Offset: 0x0008CCA1
			public ushort wTriggerOnTime
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 44);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 44, 2);
				}
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x06000508 RID: 1288 RVA: 0x0008EAB8 File Offset: 0x0008CCB8
			// (set) Token: 0x06000509 RID: 1289 RVA: 0x0008EAC7 File Offset: 0x0008CCC7
			public ushort wPushRatio
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 46);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 46, 2);
				}
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x0600050A RID: 1290 RVA: 0x0008EADE File Offset: 0x0008CCDE
			// (set) Token: 0x0600050B RID: 1291 RVA: 0x0008EAED File Offset: 0x0008CCED
			public uint dwPushSpeed
			{
				get
				{
					return BitConverter.ToUInt32(this.buffer, 48);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 48, 4);
				}
			}

			// Token: 0x1700004A RID: 74
			// (get) Token: 0x0600050C RID: 1292 RVA: 0x0008EB04 File Offset: 0x0008CD04
			// (set) Token: 0x0600050D RID: 1293 RVA: 0x0008EB13 File Offset: 0x0008CD13
			public int lPushPosition
			{
				get
				{
					return BitConverter.ToInt32(this.buffer, 52);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 52, 4);
				}
			}

			// Token: 0x1700004B RID: 75
			// (get) Token: 0x0600050E RID: 1294 RVA: 0x0008EB2A File Offset: 0x0008CD2A
			// (set) Token: 0x0600050F RID: 1295 RVA: 0x0008EB39 File Offset: 0x0008CD39
			public ushort wPushMode
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 56);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 56, 2);
				}
			}

			// Token: 0x04000704 RID: 1796
			private byte[] buffer;

			// Token: 0x04000705 RID: 1797
			public const int BUFF_SIZE = 64;
		}

		// Token: 0x02000034 RID: 52
		public class MOTION_OPTION_EX
		{
			// Token: 0x06000510 RID: 1296 RVA: 0x0008EB50 File Offset: 0x0008CD50
			public MOTION_OPTION_EX()
			{
				this.buffer = new byte[32];
			}

			// Token: 0x06000511 RID: 1297 RVA: 0x0008EB68 File Offset: 0x0008CD68
			public void copyto(byte[] data)
			{
				int size = (data.GetLength(0) < 32) ? data.GetLength(0) : 32;
				Buffer.BlockCopy(this.buffer, 0, data, 0, size);
			}

			// Token: 0x06000512 RID: 1298 RVA: 0x0008EB9C File Offset: 0x0008CD9C
			public void Clear()
			{
				for (int i = 0; i < 32; i++)
				{
					this.buffer[i] = 0;
				}
			}

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x06000513 RID: 1299 RVA: 0x0008EBBF File Offset: 0x0008CDBF
			// (set) Token: 0x06000514 RID: 1300 RVA: 0x0008EBCD File Offset: 0x0008CDCD
			public int dwOptionFlag
			{
				get
				{
					return BitConverter.ToInt32(this.buffer, 0);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 0, 4);
				}
			}

			// Token: 0x1700004D RID: 77
			// (get) Token: 0x06000515 RID: 1301 RVA: 0x0008EBE3 File Offset: 0x0008CDE3
			// (set) Token: 0x06000516 RID: 1302 RVA: 0x0008EBF4 File Offset: 0x0008CDF4
			public bool BIT_IGNOREEXSTOP
			{
				get
				{
					return (this.buffer[0] & 1) > 0;
				}
				set
				{
					byte by = value ? (this.buffer[0] | 1) : (this.buffer[0] & 254);
					this.buffer[0] = by;
				}
			}

			// Token: 0x1700004E RID: 78
			// (get) Token: 0x06000517 RID: 1303 RVA: 0x0008EC2A File Offset: 0x0008CE2A
			// (set) Token: 0x06000518 RID: 1304 RVA: 0x0008EC3C File Offset: 0x0008CE3C
			public bool BIT_USE_CUSTOMACCEL
			{
				get
				{
					return (this.buffer[0] & 2) > 0;
				}
				set
				{
					byte by = value ? (this.buffer[0] | 2) : (this.buffer[0] & 253);
					this.buffer[0] = by;
				}
			}

			// Token: 0x1700004F RID: 79
			// (get) Token: 0x06000519 RID: 1305 RVA: 0x0008EC72 File Offset: 0x0008CE72
			// (set) Token: 0x0600051A RID: 1306 RVA: 0x0008EC84 File Offset: 0x0008CE84
			public bool BIT_USE_CUSTOMDECEL
			{
				get
				{
					return (this.buffer[0] & 4) > 0;
				}
				set
				{
					byte by = value ? (this.buffer[0] | 4) : (this.buffer[0] & 251);
					this.buffer[0] = by;
				}
			}

			// Token: 0x17000050 RID: 80
			// (get) Token: 0x0600051B RID: 1307 RVA: 0x0008ECBA File Offset: 0x0008CEBA
			// (set) Token: 0x0600051C RID: 1308 RVA: 0x0008ECC8 File Offset: 0x0008CEC8
			public ushort wCustomAccelTime
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 4);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 4, 2);
				}
			}

			// Token: 0x17000051 RID: 81
			// (get) Token: 0x0600051D RID: 1309 RVA: 0x0008ECDE File Offset: 0x0008CEDE
			// (set) Token: 0x0600051E RID: 1310 RVA: 0x0008ECEC File Offset: 0x0008CEEC
			public ushort wCustomDecelTime
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 6);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 6, 2);
				}
			}

			// Token: 0x04000706 RID: 1798
			private byte[] buffer;

			// Token: 0x04000707 RID: 1799
			public const int BUFF_SIZE = 32;
		}

		// Token: 0x02000035 RID: 53
		public class VELOCITY_OPTION_EX
		{
			// Token: 0x0600051F RID: 1311 RVA: 0x0008ED02 File Offset: 0x0008CF02
			public VELOCITY_OPTION_EX()
			{
				this.buffer = new byte[32];
			}

			// Token: 0x06000520 RID: 1312 RVA: 0x0008ED18 File Offset: 0x0008CF18
			public void copyto(byte[] data)
			{
				int size = (data.GetLength(0) < 32) ? data.GetLength(0) : 32;
				Buffer.BlockCopy(this.buffer, 0, data, 0, size);
			}

			// Token: 0x06000521 RID: 1313 RVA: 0x0008ED4C File Offset: 0x0008CF4C
			public void Clear()
			{
				for (int i = 0; i < 32; i++)
				{
					this.buffer[i] = 0;
				}
			}

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x06000522 RID: 1314 RVA: 0x0008ED6F File Offset: 0x0008CF6F
			// (set) Token: 0x06000523 RID: 1315 RVA: 0x0008ED7D File Offset: 0x0008CF7D
			public int dwOptionFlag
			{
				get
				{
					return BitConverter.ToInt32(this.buffer, 0);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 0, 4);
				}
			}

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x06000524 RID: 1316 RVA: 0x0008ED93 File Offset: 0x0008CF93
			// (set) Token: 0x06000525 RID: 1317 RVA: 0x0008EDA4 File Offset: 0x0008CFA4
			public bool BIT_IGNOREEXSTOP
			{
				get
				{
					return (this.buffer[0] & 1) > 0;
				}
				set
				{
					byte by = value ? (this.buffer[0] | 1) : (this.buffer[0] & 254);
					this.buffer[0] = by;
				}
			}

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x06000526 RID: 1318 RVA: 0x0008EDDA File Offset: 0x0008CFDA
			// (set) Token: 0x06000527 RID: 1319 RVA: 0x0008EDEC File Offset: 0x0008CFEC
			public bool BIT_USE_CUSTOMACCDEC
			{
				get
				{
					return (this.buffer[0] & 2) > 0;
				}
				set
				{
					byte by = value ? (this.buffer[0] | 2) : (this.buffer[0] & 253);
					this.buffer[0] = by;
				}
			}

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x06000528 RID: 1320 RVA: 0x0008EE22 File Offset: 0x0008D022
			// (set) Token: 0x06000529 RID: 1321 RVA: 0x0008EE30 File Offset: 0x0008D030
			public ushort wCustomAccDecTime
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 4);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 4, 2);
				}
			}

			// Token: 0x04000708 RID: 1800
			private byte[] buffer;

			// Token: 0x04000709 RID: 1801
			public const int BUFF_SIZE = 32;
		}

		// Token: 0x02000036 RID: 54
		public class ALARM_LOG
		{
			// Token: 0x0600052A RID: 1322 RVA: 0x0008EE46 File Offset: 0x0008D046
			public ALARM_LOG()
			{
				this.buffer = new byte[31];
			}

			// Token: 0x0600052B RID: 1323 RVA: 0x0008EE5C File Offset: 0x0008D05C
			public void copy(byte[] data)
			{
				int size = (data.GetLength(0) < 31) ? data.GetLength(0) : 31;
				Buffer.BlockCopy(data, 0, this.buffer, 0, size);
			}

			// Token: 0x0600052C RID: 1324 RVA: 0x0008EE90 File Offset: 0x0008D090
			public void Clear()
			{
				for (int i = 0; i < 31; i++)
				{
					this.buffer[i] = 0;
				}
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x0600052D RID: 1325 RVA: 0x0008EEB3 File Offset: 0x0008D0B3
			// (set) Token: 0x0600052E RID: 1326 RVA: 0x0008EEBD File Offset: 0x0008D0BD
			public byte nAlarmCount
			{
				get
				{
					return this.buffer[0];
				}
				set
				{
					this.buffer[0] = this.nAlarmCount;
				}
			}

			// Token: 0x0600052F RID: 1327 RVA: 0x0008EECD File Offset: 0x0008D0CD
			public byte nAlarmLog(uint index)
			{
				if (index >= 30U)
				{
					return 0;
				}
				return this.buffer[(int)(index + 1U)];
			}

			// Token: 0x0400070A RID: 1802
			private byte[] buffer;

			// Token: 0x0400070B RID: 1803
			public const int BUFF_SIZE = 31;
		}

		// Token: 0x02000037 RID: 55
		public class DRIVE_INFO
		{
			// Token: 0x06000530 RID: 1328 RVA: 0x0008EEE0 File Offset: 0x0008D0E0
			public DRIVE_INFO()
			{
				this.buffer = new byte[70];
			}

			// Token: 0x06000531 RID: 1329 RVA: 0x0008EEF8 File Offset: 0x0008D0F8
			public void copy(byte[] data)
			{
				int size = (data.GetLength(0) < 70) ? data.GetLength(0) : 70;
				Buffer.BlockCopy(data, 0, this.buffer, 0, size);
			}

			// Token: 0x06000532 RID: 1330 RVA: 0x0008EF2C File Offset: 0x0008D12C
			public void Clear()
			{
				for (int i = 0; i < 70; i++)
				{
					this.buffer[i] = 0;
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x06000533 RID: 1331 RVA: 0x0008EF4F File Offset: 0x0008D14F
			public ushort nVersionNo0
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 0);
				}
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x06000534 RID: 1332 RVA: 0x0008EF5D File Offset: 0x0008D15D
			public ushort nVersionNo1
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 2);
				}
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x06000535 RID: 1333 RVA: 0x0008EF6B File Offset: 0x0008D16B
			public ushort nVersionNo2
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 4);
				}
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x06000536 RID: 1334 RVA: 0x0008EF79 File Offset: 0x0008D179
			public ushort nVersionNo3
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 6);
				}
			}

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x06000537 RID: 1335 RVA: 0x0008EF88 File Offset: 0x0008D188
			public string sVersion
			{
				get
				{
					byte[] byVal = new byte[30];
					int index = 0;
					while (index < 30 && this.buffer[8 + index] != 0)
					{
						index++;
					}
					Buffer.BlockCopy(this.buffer, 8, byVal, 0, Math.Min(30, index + 1));
					return Encoding.Default.GetString(byVal).Replace("\0", "");
				}
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x06000538 RID: 1336 RVA: 0x0008EFE8 File Offset: 0x0008D1E8
			public ushort nDriveType
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 38);
				}
			}

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x06000539 RID: 1337 RVA: 0x0008EFF7 File Offset: 0x0008D1F7
			public ushort nMotorType
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 40);
				}
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x0600053A RID: 1338 RVA: 0x0008F008 File Offset: 0x0008D208
			public string sMotorInfo
			{
				get
				{
					byte[] byVal = new byte[20];
					int index = 0;
					while (index < 20 && this.buffer[42 + index] != 0)
					{
						index++;
					}
					Buffer.BlockCopy(this.buffer, 42, byVal, 0, Math.Min(20, index + 1));
					return Encoding.Default.GetString(byVal).Replace("\0", "");
				}
			}

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x0600053B RID: 1339 RVA: 0x0008F06A File Offset: 0x0008D26A
			public ushort nInPinNo
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 62);
				}
			}

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x0600053C RID: 1340 RVA: 0x0008F079 File Offset: 0x0008D279
			public ushort nOutPinNo
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 64);
				}
			}

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x0600053D RID: 1341 RVA: 0x0008F088 File Offset: 0x0008D288
			public ushort nPTNum
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 66);
				}
			}

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x0600053E RID: 1342 RVA: 0x0008F097 File Offset: 0x0008D297
			public ushort nFirmwareType
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 68);
				}
			}

			// Token: 0x0400070C RID: 1804
			private byte[] buffer;

			// Token: 0x0400070D RID: 1805
			public const int BUFF_SIZE = 70;
		}

		// Token: 0x02000038 RID: 56
		public class TRIGGER_INFO
		{
			// Token: 0x17000063 RID: 99
			// (get) Token: 0x0600053F RID: 1343 RVA: 0x0008F0A6 File Offset: 0x0008D2A6
			public byte[] ByteArray
			{
				get
				{
					return this.buffer;
				}
			}

			// Token: 0x06000540 RID: 1344 RVA: 0x0008F0AE File Offset: 0x0008D2AE
			public TRIGGER_INFO()
			{
				this.buffer = new byte[12];
			}

			// Token: 0x06000541 RID: 1345 RVA: 0x0008F0C4 File Offset: 0x0008D2C4
			public void copy(byte[] data)
			{
				int size = (data.GetLength(0) < 12) ? data.GetLength(0) : 12;
				Buffer.BlockCopy(data, 0, this.buffer, 0, size);
			}

			// Token: 0x06000542 RID: 1346 RVA: 0x0008F0F8 File Offset: 0x0008D2F8
			public void Clear()
			{
				for (int i = 0; i < 12; i++)
				{
					this.buffer[i] = 0;
				}
			}

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x06000543 RID: 1347 RVA: 0x0008F11B File Offset: 0x0008D31B
			// (set) Token: 0x06000544 RID: 1348 RVA: 0x0008F129 File Offset: 0x0008D329
			public ushort wPeriod
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 0);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 0, 2);
				}
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x06000545 RID: 1349 RVA: 0x0008F11B File Offset: 0x0008D31B
			// (set) Token: 0x06000546 RID: 1350 RVA: 0x0008F13F File Offset: 0x0008D33F
			public ushort wReserved1
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 0);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 2, 2);
				}
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x06000547 RID: 1351 RVA: 0x0008F11B File Offset: 0x0008D31B
			// (set) Token: 0x06000548 RID: 1352 RVA: 0x0008F155 File Offset: 0x0008D355
			public ushort wOnTime
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 0);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 4, 2);
				}
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x06000549 RID: 1353 RVA: 0x0008F11B File Offset: 0x0008D31B
			// (set) Token: 0x0600054A RID: 1354 RVA: 0x0008F16B File Offset: 0x0008D36B
			public ushort wReserved2
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 0);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 6, 2);
				}
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x0600054B RID: 1355 RVA: 0x0008F181 File Offset: 0x0008D381
			// (set) Token: 0x0600054C RID: 1356 RVA: 0x0008F18F File Offset: 0x0008D38F
			public uint wCount
			{
				get
				{
					return BitConverter.ToUInt32(this.buffer, 0);
				}
				set
				{
					Buffer.BlockCopy(BitConverter.GetBytes(value), 0, this.buffer, 8, 4);
				}
			}

			// Token: 0x0400070E RID: 1806
			private byte[] buffer;

			// Token: 0x0400070F RID: 1807
			public const int BUFF_SIZE = 12;
		}

		// Token: 0x02000039 RID: 57
		public enum AD_RANGE
		{
			// Token: 0x04000711 RID: 1809
			ADRANGE_10_to_10,
			// Token: 0x04000712 RID: 1810
			ADRANGE_5_to_5,
			// Token: 0x04000713 RID: 1811
			ADRANGE_2_5_to_2_5,
			// Token: 0x04000714 RID: 1812
			ADRANGE_0_to_10,
			// Token: 0x04000715 RID: 1813
			ADRANGE_0_to_20_C,
			// Token: 0x04000716 RID: 1814
			ADRANGE_EX_10_to_10 = 16,
			// Token: 0x04000717 RID: 1815
			ADRANGE_EX_5_to_5,
			// Token: 0x04000718 RID: 1816
			ADRANGE_EX_2_5_to_2_5,
			// Token: 0x04000719 RID: 1817
			ADRANGE_EX_0_to_10
		}

		// Token: 0x0200003A RID: 58
		public class AD_RESULT
		{
			// Token: 0x0600054D RID: 1357 RVA: 0x0008F1A8 File Offset: 0x0008D3A8
			public AD_RESULT(byte[] data)
			{
				this.range = new char[this.MAX_CHANNEL_COUNT];
				this.rawdata = new short[this.MAX_CHANNEL_COUNT];
				this.converted = new float[this.MAX_CHANNEL_COUNT];
				this.copyfrom(data);
			}

			// Token: 0x0600054E RID: 1358 RVA: 0x0008F200 File Offset: 0x0008D400
			private void copyfrom(byte[] data)
			{
				byte[] buffer = new byte[112];
				int size = (data.GetLength(0) < 112) ? data.GetLength(0) : 112;
				Buffer.BlockCopy(data, 0, buffer, 0, size);
				for (int i = 0; i < this.MAX_CHANNEL_COUNT; i++)
				{
					this.range[i] = (char)buffer[i * 7];
					this.rawdata[i] = BitConverter.ToInt16(buffer, i * 7 + 1);
					this.converted[i] = (float)((short)BitConverter.ToSingle(buffer, i * 7 + 3));
				}
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x0600054F RID: 1359 RVA: 0x0008F27C File Offset: 0x0008D47C
			public char[] Range
			{
				get
				{
					return this.range;
				}
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x06000550 RID: 1360 RVA: 0x0008F284 File Offset: 0x0008D484
			public short[] RawData
			{
				get
				{
					return this.rawdata;
				}
			}

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x06000551 RID: 1361 RVA: 0x0008F28C File Offset: 0x0008D48C
			public float[] Converted
			{
				get
				{
					return this.converted;
				}
			}

			// Token: 0x0400071A RID: 1818
			private char[] range;

			// Token: 0x0400071B RID: 1819
			private short[] rawdata;

			// Token: 0x0400071C RID: 1820
			private float[] converted;

			// Token: 0x0400071D RID: 1821
			public int MAX_CHANNEL_COUNT = 16;

			// Token: 0x0400071E RID: 1822
			public const int BUFF_SIZE = 112;
		}

		// Token: 0x0200003B RID: 59
		public enum AD_DATA_TYPE
		{
			// Token: 0x04000720 RID: 1824
			TYPE_AD_RANGE,
			// Token: 0x04000721 RID: 1825
			TYPE_AD_FILTER_LENGTH,
			// Token: 0x04000722 RID: 1826
			TYPE_AD_FILTER_OFFSET
		}

		// Token: 0x0200003C RID: 60
		public class AD_BUFFER
		{
			// Token: 0x06000552 RID: 1362 RVA: 0x0008F294 File Offset: 0x0008D494
			public AD_BUFFER(byte[] buffer)
			{
				this.channel = new short[8];
				if (buffer.Length == 16)
				{
					for (int i = 0; i < 8; i++)
					{
						this.channel[i] = BitConverter.ToInt16(buffer, i * 2);
					}
				}
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000553 RID: 1363 RVA: 0x0008F2D7 File Offset: 0x0008D4D7
			public short[] Channel
			{
				get
				{
					return this.channel;
				}
			}

			// Token: 0x04000723 RID: 1827
			private short[] channel;

			// Token: 0x04000724 RID: 1828
			public const int MAX_CHANNEL_COUNT = 8;
		}

		// Token: 0x0200003D RID: 61
		public enum DA_RANGE
		{
			// Token: 0x04000726 RID: 1830
			DARANGE_0_to_5,
			// Token: 0x04000727 RID: 1831
			DARANGE_10_to_10,
			// Token: 0x04000728 RID: 1832
			DARANGE_0_to_10,
			// Token: 0x04000729 RID: 1833
			DARANGE_1_to_5,
			// Token: 0x0400072A RID: 1834
			DARANGE_0_to_20_C,
			// Token: 0x0400072B RID: 1835
			DARANGE_4_to_20_C,
			// Token: 0x0400072C RID: 1836
			DARANGE_EX_0_to_5 = 16,
			// Token: 0x0400072D RID: 1837
			DARANGE_EX_10_to_10,
			// Token: 0x0400072E RID: 1838
			DARANGE_EX_0_to_20_C,
			// Token: 0x0400072F RID: 1839
			DARANGE_EX_4_to_20_C
		}

		// Token: 0x0200003E RID: 62
		public enum DAC_CONFIG
		{
			// Token: 0x04000731 RID: 1841
			DAC_RANGE,
			// Token: 0x04000732 RID: 1842
			DAC_CALIBRATION_HIGH,
			// Token: 0x04000733 RID: 1843
			DAC_CALIBRATION_LOW
		}

		// Token: 0x0200003F RID: 63
		public enum COUNTER_CMD
		{
			// Token: 0x04000735 RID: 1845
			CNTCMD_CH_ENABLE,
			// Token: 0x04000736 RID: 1846
			CNTCMD_LATCHA_ENABLE,
			// Token: 0x04000737 RID: 1847
			CNTCMD_LATCHB_ENABLE,
			// Token: 0x04000738 RID: 1848
			CNTCMD_ZLATCH_ENABLE,
			// Token: 0x04000739 RID: 1849
			CNTCMD_RESET_ALL,
			// Token: 0x0400073A RID: 1850
			CNTCMD_RESET_COUNT,
			// Token: 0x0400073B RID: 1851
			CNTCMD_RESET_LATCH
		}

		// Token: 0x02000040 RID: 64
		public enum COUNTER_VALUE
		{
			// Token: 0x0400073D RID: 1853
			CNT_COUNT_VALUE,
			// Token: 0x0400073E RID: 1854
			CNT_LATCHA_VALUE,
			// Token: 0x0400073F RID: 1855
			CNT_LATCHB_VALUE,
			// Token: 0x04000740 RID: 1856
			CNT_ZLATCH_VALUE
		}

		// Token: 0x02000041 RID: 65
		public enum COUNTER_CONFIG
		{
			// Token: 0x04000742 RID: 1858
			CFG_INPUT_MODE,
			// Token: 0x04000743 RID: 1859
			CFG_COUNT_DIRECTION,
			// Token: 0x04000744 RID: 1860
			CFG_LATCHA_MODE,
			// Token: 0x04000745 RID: 1861
			CFG_LATCHB_MODE,
			// Token: 0x04000746 RID: 1862
			CFG_ZLATCH_MODE,
			// Token: 0x04000747 RID: 1863
			CFG_LATCHA_LOGIC,
			// Token: 0x04000748 RID: 1864
			CFG_LATCHB_LOGIC,
			// Token: 0x04000749 RID: 1865
			CFG_ZLATCH_LOGIC,
			// Token: 0x0400074A RID: 1866
			CFG_RESET_LOGIC,
			// Token: 0x0400074B RID: 1867
			CFG_CP_LOGIC
		}

		// Token: 0x02000042 RID: 66
		public enum LOG_LEVEL
		{
			// Token: 0x0400074D RID: 1869
			LOG_LEVEL_COMM,
			// Token: 0x0400074E RID: 1870
			LOG_LEVEL_PARAM,
			// Token: 0x0400074F RID: 1871
			LOG_LEVEL_MOTION,
			// Token: 0x04000750 RID: 1872
			LOG_LEVEL_ALL
		}
	}
}

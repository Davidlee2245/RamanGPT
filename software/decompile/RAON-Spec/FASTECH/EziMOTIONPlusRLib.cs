using System;
using System.Runtime.InteropServices;
using System.Text;

namespace FASTECH
{
	// Token: 0x02000004 RID: 4
	public class EziMOTIONPlusRLib
	{
		// Token: 0x060001D4 RID: 468
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern bool FAS_Connect(byte byPortNo, uint iBaud);

		// Token: 0x060001D5 RID: 469
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern void FAS_Close(byte byPortNo);

		// Token: 0x060001D6 RID: 470
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern bool FAS_IsSlaveExist(byte byPortNo, byte bySlaveNo);

		// Token: 0x060001D7 RID: 471
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_GetSlaveInfo(byte byPortNo, byte bySlaveNo, ref byte byType, ref string strBuff, int iBuffSize);

		// Token: 0x060001D8 RID: 472
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_GetMotorInfo(byte byPortNo, byte bySlaveNo, ref byte byType, ref string strBuff, int iBuffSize);

		// Token: 0x060001D9 RID: 473
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_SaveAllParameters(byte byPortNo, byte bySlaveNo);

		// Token: 0x060001DA RID: 474
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_GetParameter(byte byPortNo, byte bySlaveNo, byte byParamNo, ref int lParamValue);

		// Token: 0x060001DB RID: 475
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_SetParameter(byte byPortNo, byte bySlaveNo, byte byParamNo, int lParamValue);

		// Token: 0x060001DC RID: 476
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_GetROMParameter(byte byPortNo, byte bySlaveNo, byte byParamNo, ref int lRomParam);

		// Token: 0x060001DD RID: 477
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_MoveToLimit(byte byPortNo, byte bySlaveNo, int iVelocity, int iLimitDir);

		// Token: 0x060001DE RID: 478
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_SetActualPos(byte byPortNo, byte bySlaveNo, int lActPos);

		// Token: 0x060001DF RID: 479
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_GetActualPos(byte byPortNo, byte bySlaveNo, ref int lActPos);

		// Token: 0x060001E0 RID: 480
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_MoveStop(byte byPortNo, byte bySlaveNo);

		// Token: 0x060001E1 RID: 481
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_EmergencyStop(byte byPortNo, byte bySlaveNo);

		// Token: 0x060001E2 RID: 482
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_MoveSingleAxisAbsPos(byte byPortNo, byte bySlaveNo, int lAbsPos, int iVelocity);

		// Token: 0x060001E3 RID: 483
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_SetCommandPos(byte byPortNo, byte bySlaveNo, int lCmdPos);

		// Token: 0x060001E4 RID: 484
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_GetCommandPos(byte byPortNo, byte bySlaveNo, ref int iCmdPos);

		// Token: 0x060001E5 RID: 485
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_GetAxisStatus(byte byPortNo, byte bySlaveNo, ref int iAxisStatus);

		// Token: 0x060001E6 RID: 486
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_MoveOriginSingleAxis(byte byPortNo, byte bySlaveNo);

		// Token: 0x060001E7 RID: 487
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_ServoEnable(byte byPortNo, byte bySlaveNo, bool bOnOff);

		// Token: 0x060001E8 RID: 488
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_SetIOOutput(byte byPortNo, byte bySlaveNo, int iIOSETMask, int iIOCLRMask);

		// Token: 0x060001E9 RID: 489
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_GetAllStatus(byte byPortNo, byte bySlaveNo, ref int iInStatus, ref int iOutStatus, ref int iAxisStatus, ref int iCmdPos, ref int iActPos, ref int iPosErr, ref int iActVel, ref short nPosItemNo);

		// Token: 0x060001EA RID: 490
		[DllImport("EziMOTIONPlusRx64.dll", CallingConvention = CallingConvention.StdCall)]
		public static extern int FAS_GetIOAxisStatus(byte byPortNo, byte bySlaveNo, ref int iInStatus, ref int iOutStatus, ref int iAxisStatus);

		// Token: 0x040000DD RID: 221
		public const uint FFLAG_ERRORALL = 1U;

		// Token: 0x040000DE RID: 222
		public const uint FFLAG_HWPOSILMT = 2U;

		// Token: 0x040000DF RID: 223
		public const uint FFLAG_HWNEGALMT = 4U;

		// Token: 0x040000E0 RID: 224
		public const uint FFLAG_SWPOGILMT = 8U;

		// Token: 0x040000E1 RID: 225
		public const uint FFLAG_SWNEGALMT = 16U;

		// Token: 0x040000E2 RID: 226
		public const uint FFLAG_RESERVED0 = 32U;

		// Token: 0x040000E3 RID: 227
		public const uint FFLAG_RESERVED1 = 64U;

		// Token: 0x040000E4 RID: 228
		public const uint FFLAG_ERRPOSOVERFLOW = 128U;

		// Token: 0x040000E5 RID: 229
		public const uint FFLAG_ERROVERCURRENT = 256U;

		// Token: 0x040000E6 RID: 230
		public const uint FFLAG_ERROVERSPEED = 512U;

		// Token: 0x040000E7 RID: 231
		public const uint FFLAG_ERRPOSTRACKING = 1024U;

		// Token: 0x040000E8 RID: 232
		public const uint FFLAG_ERROVERLOAD = 2048U;

		// Token: 0x040000E9 RID: 233
		public const uint FFLAG_ERROVERHEAT = 4096U;

		// Token: 0x040000EA RID: 234
		public const uint FFLAG_ERRBACKEMF = 8192U;

		// Token: 0x040000EB RID: 235
		public const uint FFLAG_ERRMOTORPOWER = 16384U;

		// Token: 0x040000EC RID: 236
		public const uint FFLAG_ERRINPOSITION = 32768U;

		// Token: 0x040000ED RID: 237
		public const uint FFLAG_EMGSTOP = 65536U;

		// Token: 0x040000EE RID: 238
		public const uint FFLAG_SLOWSTOP = 131072U;

		// Token: 0x040000EF RID: 239
		public const uint FFLAG_ORIGINRETURNING = 262144U;

		// Token: 0x040000F0 RID: 240
		public const uint FFLAG_INPOSITION = 524288U;

		// Token: 0x040000F1 RID: 241
		public const uint FFLAG_SERVOON = 1048576U;

		// Token: 0x040000F2 RID: 242
		public const uint FFLAG_ALARMRESET = 2097152U;

		// Token: 0x040000F3 RID: 243
		public const uint FFLAG_PTSTOPPED = 4194304U;

		// Token: 0x040000F4 RID: 244
		public const uint FFLAG_ORIGINSENSOR = 8388608U;

		// Token: 0x040000F5 RID: 245
		public const uint FFLAG_ZPULSE = 16777216U;

		// Token: 0x040000F6 RID: 246
		public const uint FFLAG_ORIGINRETOK = 33554432U;

		// Token: 0x040000F7 RID: 247
		public const uint FFLAG_MOTIONDIR = 67108864U;

		// Token: 0x040000F8 RID: 248
		public const uint FFLAG_MOTIONING = 134217728U;

		// Token: 0x040000F9 RID: 249
		public const uint FFLAG_MOTIONPAUSE = 268435456U;

		// Token: 0x040000FA RID: 250
		public const uint FFLAG_MOTIONACCEL = 536870912U;

		// Token: 0x040000FB RID: 251
		public const uint FFLAG_MOTIONDECEL = 1073741824U;

		// Token: 0x040000FC RID: 252
		public const uint FFLAG_MOTIONCONST = 2147483648U;

		// Token: 0x040000FD RID: 253
		public const byte DEVTYPE_EZI_SERVO_PLUS_R_ST = 1;

		// Token: 0x040000FE RID: 254
		public const string DEVNAME_EZI_SERVO_PLUS_R_ST = "Ezi-SERVO Plus-R-ST";

		// Token: 0x040000FF RID: 255
		public const byte DEVTYPE_EZI_SERVO_PLUS_R_ADC_ST = 3;

		// Token: 0x04000100 RID: 256
		public const string DEVNAME_EZI_SERVO_PLUS_R_ADC_ST = "Ezi-SERVO Plus-R-ADC";

		// Token: 0x04000101 RID: 257
		public const byte DEVTYPE_EZI_MOTIONLINK = 10;

		// Token: 0x04000102 RID: 258
		public const string DEVNAME_EZI_MOTIONLINK = "Ezi-MotionLink";

		// Token: 0x04000103 RID: 259
		public const byte DEVTYPE_EZI_MOTIONLINK2 = 11;

		// Token: 0x04000104 RID: 260
		public const string DEVNAME_EZI_MOTIONLINK2 = "Ezi-MotionLink2";

		// Token: 0x04000105 RID: 261
		public const byte DEVTYPE_EZI_STEP_PLUS_R_ST = 20;

		// Token: 0x04000106 RID: 262
		public const string DEVNAME_EZI_STEP_PLUS_R_ST = "Ezi-STEP Plus-R-ST";

		// Token: 0x04000107 RID: 263
		public const byte DEVTYPE_EZI_SERVO_PLUS_R_ALL_ST = 30;

		// Token: 0x04000108 RID: 264
		public const string DEVNAME_EZI_SERVO_PLUS_R_ALL_ST = "Ezi-SERVO Plus-R-ALL";

		// Token: 0x04000109 RID: 265
		public const byte DEVTYPE_EZI_SERVO_PLUS_R_ALL_ABS = 35;

		// Token: 0x0400010A RID: 266
		public const string DEVNAME_EZI_SERVO_PLUS_R_ALL_ABS = "Ezi-SERVO Plus-R-ALL Abs";

		// Token: 0x0400010B RID: 267
		public const byte DEVTYPE_EZI_STEP_PLUS_R_ALL_ST = 40;

		// Token: 0x0400010C RID: 268
		public const string DEVNAME_EZI_STEP_PLUS_R_ALL_ST = "Ezi-STEP Plus-R-ALL";

		// Token: 0x0400010D RID: 269
		public const byte DEVTYPE_EZI_SERVO_PLUS_R_MINI = 50;

		// Token: 0x0400010E RID: 270
		public const string DEVNAME_EZI_SERVO_PLUS_R_MINI = "Ezi-SERVO Plus-R-Mini";

		// Token: 0x0400010F RID: 271
		public const byte DEVTYPE_EZI_STEP_PLUS_R_MINI = 60;

		// Token: 0x04000110 RID: 272
		public const string DEVNAME_EZI_STEP_PLUS_R_MINI = "Ezi-STEP Plus-R-Mini";

		// Token: 0x04000111 RID: 273
		public const byte DEVTYPE_EZI_SERVO_PLUS_R_ALL60I = 31;

		// Token: 0x04000112 RID: 274
		public const string DEVNAME_EZI_SERVO_PLUS_R_ALL60I = "Ezi-SERVO Plus-R-ALL 60i";

		// Token: 0x04000113 RID: 275
		public const byte DEVTYPE_EZI_SERVO2_PLUS_R_ST = 100;

		// Token: 0x04000114 RID: 276
		public const string DEVNAME_EZI_SERVO2_PLUS_R_ST = "Ezi-SERVO II Plus-R-ST";

		// Token: 0x04000115 RID: 277
		public const byte DEVTYPE_S_SERVO_PLUS_R_ST = 102;

		// Token: 0x04000116 RID: 278
		public const string DEVNAME_S_SERVO_PLUS_R_ST = "S-SERVO Plus-R-ST";

		// Token: 0x04000117 RID: 279
		public const byte DEVTYPE_EZI_IO_PLUS_R_IN16 = 150;

		// Token: 0x04000118 RID: 280
		public const string DEVNAME_EZI_IO_PLUS_R_IN16 = "Ezi-IO RS-485-IN16";

		// Token: 0x04000119 RID: 281
		public const byte DEVTYPE_EZI_IO_PLUS_R_OUT16 = 160;

		// Token: 0x0400011A RID: 282
		public const string DEVNAME_EZI_IO_PLUS_R_OUT16 = "Ezi-IO RS-485-OUT16";

		// Token: 0x0400011B RID: 283
		public const byte DEVTYPE_EZI_IO_PLUS_R_I8O8 = 155;

		// Token: 0x0400011C RID: 284
		public const string DEVNAME_EZI_IO_PLUS_R_I8O8 = "Ezi-IO RS-485-I8O8";

		// Token: 0x0400011D RID: 285
		public const int DIR_INC = 1;

		// Token: 0x0400011E RID: 286
		public const int DIR_DEC = 0;

		// Token: 0x0400011F RID: 287
		public const byte MAX_AXIS_STATUS = 32;

		// Token: 0x04000120 RID: 288
		public const byte ALLSTATUSEX_ITEM_COUNT = 12;

		// Token: 0x04000121 RID: 289
		public const byte STATUSEX_TYPE_NONE = 0;

		// Token: 0x04000122 RID: 290
		public const byte STATUSEX_TYPE_INPUT = 1;

		// Token: 0x04000123 RID: 291
		public const byte STATUSEX_TYPE_OUTPUT = 2;

		// Token: 0x04000124 RID: 292
		public const byte STATUSEX_TYPE_AXISSTATUS = 3;

		// Token: 0x04000125 RID: 293
		public const byte STATUSEX_TYPE_CMDPOS = 4;

		// Token: 0x04000126 RID: 294
		public const byte STATUSEX_TYPE_ACTPOS = 5;

		// Token: 0x04000127 RID: 295
		public const byte STATUSEX_TYPE_ACTVEL = 6;

		// Token: 0x04000128 RID: 296
		public const byte STATUSEX_TYPE_POSERR = 7;

		// Token: 0x04000129 RID: 297
		public const byte STATUSEX_TYPE_PTNO = 8;

		// Token: 0x0400012A RID: 298
		public const byte STATUSEX_TYPE_ALARMTYPE = 9;

		// Token: 0x0400012B RID: 299
		public const byte STATUSEX_TYPE_TEMPERATURE = 10;

		// Token: 0x0400012C RID: 300
		public const byte STATUSEX_TYPE_CURRENT = 11;

		// Token: 0x0400012D RID: 301
		public const byte STATUSEX_TYPE_LOAD = 12;

		// Token: 0x0400012E RID: 302
		public const byte STATUSEX_TYPE_PEAKLOAD = 13;

		// Token: 0x0400012F RID: 303
		public const byte STATUSEX_TYPE_ENCVEL = 14;

		// Token: 0x04000130 RID: 304
		public const byte STATUSEX_TYPE_INPUT_HIGH = 15;

		// Token: 0x04000131 RID: 305
		public const byte STATUSEX_TYPE_PTNO_RUNNING = 16;

		// Token: 0x04000132 RID: 306
		public const byte STATUSEX_TYPE_ADVALUE0 = 30;

		// Token: 0x04000133 RID: 307
		public const byte STATUSEX_TYPE_ADVALUE2 = 31;

		// Token: 0x04000134 RID: 308
		public const byte STATUSEX_TYPE_ADVALUE4 = 32;

		// Token: 0x04000135 RID: 309
		public const byte STATUSEX_TYPE_ADVALUE6 = 33;

		// Token: 0x04000136 RID: 310
		public const byte LEVEL_LOW_ACTIVE = 0;

		// Token: 0x04000137 RID: 311
		public const byte LEVEL_HIGH_ACTIVE = 1;

		// Token: 0x04000138 RID: 312
		public const byte IN_LOGIC_NONE = 0;

		// Token: 0x04000139 RID: 313
		public const byte OUT_LOGIC_NONE = 0;

		// Token: 0x0400013A RID: 314
		public const ushort MAX_LOOP_COUNT = 100;

		// Token: 0x0400013B RID: 315
		public const ushort MAX_WAIT_TIME = 60000;

		// Token: 0x0400013C RID: 316
		public const ushort PUSH_RATIO_MIN = 20;

		// Token: 0x0400013D RID: 317
		public const ushort PUSH_RATIO_MAX = 90;

		// Token: 0x0400013E RID: 318
		public const uint PUSH_SPEED_MIN = 1U;

		// Token: 0x0400013F RID: 319
		public const uint PUSH_SPEED_MAX = 100000U;

		// Token: 0x04000140 RID: 320
		public const uint PUSH_PULSECOUNT_MIN = 1U;

		// Token: 0x04000141 RID: 321
		public const uint PUSH_PULSECOUNT_MAX = 10000U;

		// Token: 0x04000142 RID: 322
		public const ushort CMD_ABS_LOWSPEED = 0;

		// Token: 0x04000143 RID: 323
		public const ushort CMD_ABS_HIGHSPEED = 1;

		// Token: 0x04000144 RID: 324
		public const ushort CMD_ABS_HIGHSPEEDDECEL = 2;

		// Token: 0x04000145 RID: 325
		public const ushort CMD_ABS_NORMALMOTION = 3;

		// Token: 0x04000146 RID: 326
		public const ushort CMD_INC_LOWSPEED = 4;

		// Token: 0x04000147 RID: 327
		public const ushort CMD_INC_HIGHSPEED = 5;

		// Token: 0x04000148 RID: 328
		public const ushort CMD_INC_HIGHSPEEDDECEL = 6;

		// Token: 0x04000149 RID: 329
		public const ushort CMD_INC_NORMALMOTION = 7;

		// Token: 0x0400014A RID: 330
		public const ushort CMD_MOVE_ORIGIN = 8;

		// Token: 0x0400014B RID: 331
		public const ushort CMD_COUNTERCLEAR = 9;

		// Token: 0x0400014C RID: 332
		public const ushort CMD_PUSH_ABSMOTION = 10;

		// Token: 0x0400014D RID: 333
		public const ushort CMD_STOP = 11;

		// Token: 0x0400014E RID: 334
		public const ushort CMD_MAX_COUNT = 12;

		// Token: 0x0400014F RID: 335
		public const ushort CMD_NO_COMMAND = 65535;

		// Token: 0x04000150 RID: 336
		public const ushort OFFSET_POSITION = 0;

		// Token: 0x04000151 RID: 337
		public const ushort OFFSET_LOWSPEED = 4;

		// Token: 0x04000152 RID: 338
		public const ushort OFFSET_HIGHSPEED = 8;

		// Token: 0x04000153 RID: 339
		public const ushort OFFSET_ACCELTIME = 12;

		// Token: 0x04000154 RID: 340
		public const ushort OFFSET_DECELTIME = 14;

		// Token: 0x04000155 RID: 341
		public const ushort OFFSET_COMMAND = 16;

		// Token: 0x04000156 RID: 342
		public const ushort OFFSET_WAITTIME = 18;

		// Token: 0x04000157 RID: 343
		public const ushort OFFSET_CONTINUOUS = 20;

		// Token: 0x04000158 RID: 344
		public const ushort OFFSET_JUMPTABLENO = 22;

		// Token: 0x04000159 RID: 345
		public const ushort OFFSET_JUMPPT0 = 24;

		// Token: 0x0400015A RID: 346
		public const ushort OFFSET_JUMPPT1 = 26;

		// Token: 0x0400015B RID: 347
		public const ushort OFFSET_JUMPPT2 = 28;

		// Token: 0x0400015C RID: 348
		public const ushort OFFSET_LOOPCOUNT = 30;

		// Token: 0x0400015D RID: 349
		public const ushort OFFSET_LOOPJUMPTABLENO = 32;

		// Token: 0x0400015E RID: 350
		public const ushort OFFSET_PTSET = 34;

		// Token: 0x0400015F RID: 351
		public const ushort OFFSET_LOOPCOUNTCLEAR = 36;

		// Token: 0x04000160 RID: 352
		public const ushort OFFSET_CHECKINPOSITION = 38;

		// Token: 0x04000161 RID: 353
		public const ushort OFFSET_TRIGGERPOSITION = 40;

		// Token: 0x04000162 RID: 354
		public const ushort OFFSET_TRIGGERONTIME = 44;

		// Token: 0x04000163 RID: 355
		public const ushort OFFSET_PUSHRATIO = 46;

		// Token: 0x04000164 RID: 356
		public const ushort OFFSET_PUSHSPEED = 48;

		// Token: 0x04000165 RID: 357
		public const ushort OFFSET_PUSHPOSITION = 52;

		// Token: 0x04000166 RID: 358
		public const ushort OFFSET_PUSHMODE = 56;

		// Token: 0x04000167 RID: 359
		public const ushort OFFSET_BLANK = 58;

		// Token: 0x04000168 RID: 360
		public const ushort ALARM_NONE = 0;

		// Token: 0x04000169 RID: 361
		public const ushort ALARM_OVERCURRENT = 1;

		// Token: 0x0400016A RID: 362
		public const ushort ALARM_OVERSPEED = 2;

		// Token: 0x0400016B RID: 363
		public const ushort ALARM_STEPOUT = 3;

		// Token: 0x0400016C RID: 364
		public const ushort ALARM_OVERLOAD = 4;

		// Token: 0x0400016D RID: 365
		public const ushort ALARM_OVERTEMPERATURE = 5;

		// Token: 0x0400016E RID: 366
		public const ushort ALARM_OVERBACKEMF = 6;

		// Token: 0x0400016F RID: 367
		public const ushort ALARM_MOTORCONNECT = 7;

		// Token: 0x04000170 RID: 368
		public const ushort ALARM_ENCODERCONNECT = 8;

		// Token: 0x04000171 RID: 369
		public const ushort ALARM_LOWMOTORPOWER = 9;

		// Token: 0x04000172 RID: 370
		public const ushort ALARM_INPOSITION = 10;

		// Token: 0x04000173 RID: 371
		public const ushort ALARM_SYSTEMHALT = 11;

		// Token: 0x04000174 RID: 372
		public const ushort ALARM_ROMDEVICE = 12;

		// Token: 0x04000175 RID: 373
		public const ushort ALARM_HIGHINPUTVOLTAGE = 14;

		// Token: 0x04000176 RID: 374
		public const ushort ALARM_POSITIONOVERFLOW = 15;

		// Token: 0x04000177 RID: 375
		public const ushort ALARM_POSITIONCHANGED = 16;

		// Token: 0x04000178 RID: 376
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

		// Token: 0x04000179 RID: 377
		public const ushort MAX_ALARM_LOG = 30;

		// Token: 0x02000043 RID: 67
		public class ITEM_NODE
		{
			// Token: 0x06000554 RID: 1364 RVA: 0x0008F2DF File Offset: 0x0008D4DF
			public ITEM_NODE()
			{
				this.buffer = new byte[64];
			}

			// Token: 0x06000555 RID: 1365 RVA: 0x0008F2F4 File Offset: 0x0008D4F4
			public void copyfrom(byte[] data)
			{
				int size = (data.GetLength(0) < 64) ? data.GetLength(0) : 64;
				Buffer.BlockCopy(data, 0, this.buffer, 0, size);
			}

			// Token: 0x06000556 RID: 1366 RVA: 0x0008F328 File Offset: 0x0008D528
			public void copyto(byte[] data)
			{
				int size = (data.GetLength(0) < 64) ? data.GetLength(0) : 64;
				Buffer.BlockCopy(this.buffer, 0, data, 0, size);
			}

			// Token: 0x06000557 RID: 1367 RVA: 0x0008F35C File Offset: 0x0008D55C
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

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x06000558 RID: 1368 RVA: 0x0008F3CC File Offset: 0x0008D5CC
			// (set) Token: 0x06000559 RID: 1369 RVA: 0x0008F3DA File Offset: 0x0008D5DA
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

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x0600055A RID: 1370 RVA: 0x0008F3F0 File Offset: 0x0008D5F0
			// (set) Token: 0x0600055B RID: 1371 RVA: 0x0008F3FE File Offset: 0x0008D5FE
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

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x0600055C RID: 1372 RVA: 0x0008F414 File Offset: 0x0008D614
			// (set) Token: 0x0600055D RID: 1373 RVA: 0x0008F422 File Offset: 0x0008D622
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

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x0600055E RID: 1374 RVA: 0x0008F438 File Offset: 0x0008D638
			// (set) Token: 0x0600055F RID: 1375 RVA: 0x0008F447 File Offset: 0x0008D647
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

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000560 RID: 1376 RVA: 0x0008F45E File Offset: 0x0008D65E
			// (set) Token: 0x06000561 RID: 1377 RVA: 0x0008F46D File Offset: 0x0008D66D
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

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x06000562 RID: 1378 RVA: 0x0008F484 File Offset: 0x0008D684
			// (set) Token: 0x06000563 RID: 1379 RVA: 0x0008F493 File Offset: 0x0008D693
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

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x06000564 RID: 1380 RVA: 0x0008F4AA File Offset: 0x0008D6AA
			// (set) Token: 0x06000565 RID: 1381 RVA: 0x0008F4B9 File Offset: 0x0008D6B9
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

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000566 RID: 1382 RVA: 0x0008F4D0 File Offset: 0x0008D6D0
			// (set) Token: 0x06000567 RID: 1383 RVA: 0x0008F4DF File Offset: 0x0008D6DF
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

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000568 RID: 1384 RVA: 0x0008F4F6 File Offset: 0x0008D6F6
			// (set) Token: 0x06000569 RID: 1385 RVA: 0x0008F505 File Offset: 0x0008D705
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

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x0600056A RID: 1386 RVA: 0x0008F51C File Offset: 0x0008D71C
			// (set) Token: 0x0600056B RID: 1387 RVA: 0x0008F52B File Offset: 0x0008D72B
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

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x0600056C RID: 1388 RVA: 0x0008F542 File Offset: 0x0008D742
			// (set) Token: 0x0600056D RID: 1389 RVA: 0x0008F551 File Offset: 0x0008D751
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

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x0600056E RID: 1390 RVA: 0x0008F568 File Offset: 0x0008D768
			// (set) Token: 0x0600056F RID: 1391 RVA: 0x0008F577 File Offset: 0x0008D777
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

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x06000570 RID: 1392 RVA: 0x0008F58E File Offset: 0x0008D78E
			// (set) Token: 0x06000571 RID: 1393 RVA: 0x0008F59D File Offset: 0x0008D79D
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

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x06000572 RID: 1394 RVA: 0x0008F5B4 File Offset: 0x0008D7B4
			// (set) Token: 0x06000573 RID: 1395 RVA: 0x0008F5C3 File Offset: 0x0008D7C3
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

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x06000574 RID: 1396 RVA: 0x0008F5DA File Offset: 0x0008D7DA
			// (set) Token: 0x06000575 RID: 1397 RVA: 0x0008F5E9 File Offset: 0x0008D7E9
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

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x06000576 RID: 1398 RVA: 0x0008F600 File Offset: 0x0008D800
			// (set) Token: 0x06000577 RID: 1399 RVA: 0x0008F60F File Offset: 0x0008D80F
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

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000578 RID: 1400 RVA: 0x0008F626 File Offset: 0x0008D826
			// (set) Token: 0x06000579 RID: 1401 RVA: 0x0008F635 File Offset: 0x0008D835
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

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x0600057A RID: 1402 RVA: 0x0008F64C File Offset: 0x0008D84C
			// (set) Token: 0x0600057B RID: 1403 RVA: 0x0008F65B File Offset: 0x0008D85B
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

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x0600057C RID: 1404 RVA: 0x0008F672 File Offset: 0x0008D872
			// (set) Token: 0x0600057D RID: 1405 RVA: 0x0008F681 File Offset: 0x0008D881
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

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x0600057E RID: 1406 RVA: 0x0008F698 File Offset: 0x0008D898
			// (set) Token: 0x0600057F RID: 1407 RVA: 0x0008F6A7 File Offset: 0x0008D8A7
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

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x06000580 RID: 1408 RVA: 0x0008F6BE File Offset: 0x0008D8BE
			// (set) Token: 0x06000581 RID: 1409 RVA: 0x0008F6CD File Offset: 0x0008D8CD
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

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x06000582 RID: 1410 RVA: 0x0008F6E4 File Offset: 0x0008D8E4
			// (set) Token: 0x06000583 RID: 1411 RVA: 0x0008F6F3 File Offset: 0x0008D8F3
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

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x06000584 RID: 1412 RVA: 0x0008F70A File Offset: 0x0008D90A
			// (set) Token: 0x06000585 RID: 1413 RVA: 0x0008F719 File Offset: 0x0008D919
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

			// Token: 0x04000751 RID: 1873
			private byte[] buffer;

			// Token: 0x04000752 RID: 1874
			public const int BUFF_SIZE = 64;
		}

		// Token: 0x02000044 RID: 68
		public class MOTION_OPTION_EX
		{
			// Token: 0x06000586 RID: 1414 RVA: 0x0008F730 File Offset: 0x0008D930
			public MOTION_OPTION_EX()
			{
				this.buffer = new byte[32];
			}

			// Token: 0x06000587 RID: 1415 RVA: 0x0008F748 File Offset: 0x0008D948
			public void copyto(byte[] data)
			{
				int size = (data.GetLength(0) < 32) ? data.GetLength(0) : 32;
				Buffer.BlockCopy(this.buffer, 0, data, 0, size);
			}

			// Token: 0x06000588 RID: 1416 RVA: 0x0008F77C File Offset: 0x0008D97C
			public void Clear()
			{
				for (int i = 0; i < 32; i++)
				{
					this.buffer[i] = 0;
				}
			}

			// Token: 0x17000084 RID: 132
			// (get) Token: 0x06000589 RID: 1417 RVA: 0x0008F79F File Offset: 0x0008D99F
			// (set) Token: 0x0600058A RID: 1418 RVA: 0x0008F7AD File Offset: 0x0008D9AD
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

			// Token: 0x17000085 RID: 133
			// (get) Token: 0x0600058B RID: 1419 RVA: 0x0008F7C3 File Offset: 0x0008D9C3
			// (set) Token: 0x0600058C RID: 1420 RVA: 0x0008F7D4 File Offset: 0x0008D9D4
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

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x0600058D RID: 1421 RVA: 0x0008F80A File Offset: 0x0008DA0A
			// (set) Token: 0x0600058E RID: 1422 RVA: 0x0008F81C File Offset: 0x0008DA1C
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

			// Token: 0x17000087 RID: 135
			// (get) Token: 0x0600058F RID: 1423 RVA: 0x0008F852 File Offset: 0x0008DA52
			// (set) Token: 0x06000590 RID: 1424 RVA: 0x0008F864 File Offset: 0x0008DA64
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

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x06000591 RID: 1425 RVA: 0x0008F89A File Offset: 0x0008DA9A
			// (set) Token: 0x06000592 RID: 1426 RVA: 0x0008F8A8 File Offset: 0x0008DAA8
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

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x06000593 RID: 1427 RVA: 0x0008F8BE File Offset: 0x0008DABE
			// (set) Token: 0x06000594 RID: 1428 RVA: 0x0008F8CC File Offset: 0x0008DACC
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

			// Token: 0x04000753 RID: 1875
			private byte[] buffer;

			// Token: 0x04000754 RID: 1876
			public const int BUFF_SIZE = 32;
		}

		// Token: 0x02000045 RID: 69
		public class VELOCITY_OPTION_EX
		{
			// Token: 0x06000595 RID: 1429 RVA: 0x0008F8E2 File Offset: 0x0008DAE2
			public VELOCITY_OPTION_EX()
			{
				this.buffer = new byte[32];
			}

			// Token: 0x06000596 RID: 1430 RVA: 0x0008F8F8 File Offset: 0x0008DAF8
			public void copyto(byte[] data)
			{
				int size = (data.GetLength(0) < 32) ? data.GetLength(0) : 32;
				Buffer.BlockCopy(this.buffer, 0, data, 0, size);
			}

			// Token: 0x06000597 RID: 1431 RVA: 0x0008F92C File Offset: 0x0008DB2C
			public void Clear()
			{
				for (int i = 0; i < 32; i++)
				{
					this.buffer[i] = 0;
				}
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x06000598 RID: 1432 RVA: 0x0008F94F File Offset: 0x0008DB4F
			// (set) Token: 0x06000599 RID: 1433 RVA: 0x0008F95D File Offset: 0x0008DB5D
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

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x0600059A RID: 1434 RVA: 0x0008F973 File Offset: 0x0008DB73
			// (set) Token: 0x0600059B RID: 1435 RVA: 0x0008F984 File Offset: 0x0008DB84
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

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x0600059C RID: 1436 RVA: 0x0008F9BA File Offset: 0x0008DBBA
			// (set) Token: 0x0600059D RID: 1437 RVA: 0x0008F9CC File Offset: 0x0008DBCC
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

			// Token: 0x1700008D RID: 141
			// (get) Token: 0x0600059E RID: 1438 RVA: 0x0008FA02 File Offset: 0x0008DC02
			// (set) Token: 0x0600059F RID: 1439 RVA: 0x0008FA10 File Offset: 0x0008DC10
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

			// Token: 0x04000755 RID: 1877
			private byte[] buffer;

			// Token: 0x04000756 RID: 1878
			public const int BUFF_SIZE = 32;
		}

		// Token: 0x02000046 RID: 70
		public class ALARM_LOG
		{
			// Token: 0x060005A0 RID: 1440 RVA: 0x0008FA26 File Offset: 0x0008DC26
			public ALARM_LOG()
			{
				this.buffer = new byte[31];
			}

			// Token: 0x060005A1 RID: 1441 RVA: 0x0008FA3C File Offset: 0x0008DC3C
			public void copy(byte[] data)
			{
				int size = (data.GetLength(0) < 31) ? data.GetLength(0) : 31;
				Buffer.BlockCopy(data, 0, this.buffer, 0, size);
			}

			// Token: 0x060005A2 RID: 1442 RVA: 0x0008FA70 File Offset: 0x0008DC70
			public void Clear()
			{
				for (int i = 0; i < 31; i++)
				{
					this.buffer[i] = 0;
				}
			}

			// Token: 0x1700008E RID: 142
			// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0008FA93 File Offset: 0x0008DC93
			// (set) Token: 0x060005A4 RID: 1444 RVA: 0x0008FA9D File Offset: 0x0008DC9D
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

			// Token: 0x060005A5 RID: 1445 RVA: 0x0008FAAD File Offset: 0x0008DCAD
			public byte nAlarmLog(uint index)
			{
				if (index >= 30U)
				{
					return 0;
				}
				return this.buffer[(int)(index + 1U)];
			}

			// Token: 0x04000757 RID: 1879
			private byte[] buffer;

			// Token: 0x04000758 RID: 1880
			public const int BUFF_SIZE = 31;
		}

		// Token: 0x02000047 RID: 71
		public class DRIVE_INFO
		{
			// Token: 0x060005A6 RID: 1446 RVA: 0x0008FAC0 File Offset: 0x0008DCC0
			public DRIVE_INFO()
			{
				this.buffer = new byte[70];
			}

			// Token: 0x060005A7 RID: 1447 RVA: 0x0008FAD8 File Offset: 0x0008DCD8
			public void copy(byte[] data)
			{
				int size = (data.GetLength(0) < 70) ? data.GetLength(0) : 70;
				Buffer.BlockCopy(data, 0, this.buffer, 0, size);
			}

			// Token: 0x060005A8 RID: 1448 RVA: 0x0008FB0C File Offset: 0x0008DD0C
			public void Clear()
			{
				for (int i = 0; i < 70; i++)
				{
					this.buffer[i] = 0;
				}
			}

			// Token: 0x1700008F RID: 143
			// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0008FB2F File Offset: 0x0008DD2F
			public ushort nVersionNo0
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 0);
				}
			}

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x060005AA RID: 1450 RVA: 0x0008FB3D File Offset: 0x0008DD3D
			public ushort nVersionNo1
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 2);
				}
			}

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x060005AB RID: 1451 RVA: 0x0008FB4B File Offset: 0x0008DD4B
			public ushort nVersionNo2
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 4);
				}
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x060005AC RID: 1452 RVA: 0x0008FB59 File Offset: 0x0008DD59
			public ushort nVersionNo3
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 6);
				}
			}

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x060005AD RID: 1453 RVA: 0x0008FB68 File Offset: 0x0008DD68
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

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x060005AE RID: 1454 RVA: 0x0008FBC8 File Offset: 0x0008DDC8
			public ushort nDriveType
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 38);
				}
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x060005AF RID: 1455 RVA: 0x0008FBD7 File Offset: 0x0008DDD7
			public ushort nMotorType
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 40);
				}
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0008FBE8 File Offset: 0x0008DDE8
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

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0008FC4A File Offset: 0x0008DE4A
			public ushort nInPinNo
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 62);
				}
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0008FC59 File Offset: 0x0008DE59
			public ushort nOutPinNo
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 64);
				}
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0008FC68 File Offset: 0x0008DE68
			public ushort nPTNum
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 66);
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0008FC77 File Offset: 0x0008DE77
			public ushort nFirmwareType
			{
				get
				{
					return BitConverter.ToUInt16(this.buffer, 68);
				}
			}

			// Token: 0x04000759 RID: 1881
			private byte[] buffer;

			// Token: 0x0400075A RID: 1882
			public const int BUFF_SIZE = 70;
		}

		// Token: 0x02000048 RID: 72
		public class TRIGGER_INFO
		{
			// Token: 0x1700009B RID: 155
			// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0008FC86 File Offset: 0x0008DE86
			public byte[] ByteArray
			{
				get
				{
					return this.buffer;
				}
			}

			// Token: 0x060005B6 RID: 1462 RVA: 0x0008FC8E File Offset: 0x0008DE8E
			public TRIGGER_INFO()
			{
				this.buffer = new byte[12];
			}

			// Token: 0x060005B7 RID: 1463 RVA: 0x0008FCA4 File Offset: 0x0008DEA4
			public void copy(byte[] data)
			{
				int size = (data.GetLength(0) < 12) ? data.GetLength(0) : 12;
				Buffer.BlockCopy(data, 0, this.buffer, 0, size);
			}

			// Token: 0x060005B8 RID: 1464 RVA: 0x0008FCD8 File Offset: 0x0008DED8
			public void Clear()
			{
				for (int i = 0; i < 12; i++)
				{
					this.buffer[i] = 0;
				}
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0008FCFB File Offset: 0x0008DEFB
			// (set) Token: 0x060005BA RID: 1466 RVA: 0x0008FD09 File Offset: 0x0008DF09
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

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x060005BB RID: 1467 RVA: 0x0008FCFB File Offset: 0x0008DEFB
			// (set) Token: 0x060005BC RID: 1468 RVA: 0x0008FD1F File Offset: 0x0008DF1F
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

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x060005BD RID: 1469 RVA: 0x0008FCFB File Offset: 0x0008DEFB
			// (set) Token: 0x060005BE RID: 1470 RVA: 0x0008FD35 File Offset: 0x0008DF35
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

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x060005BF RID: 1471 RVA: 0x0008FCFB File Offset: 0x0008DEFB
			// (set) Token: 0x060005C0 RID: 1472 RVA: 0x0008FD4B File Offset: 0x0008DF4B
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

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0008FD61 File Offset: 0x0008DF61
			// (set) Token: 0x060005C2 RID: 1474 RVA: 0x0008FD6F File Offset: 0x0008DF6F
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

			// Token: 0x0400075B RID: 1883
			private byte[] buffer;

			// Token: 0x0400075C RID: 1884
			public const int BUFF_SIZE = 12;
		}

		// Token: 0x02000049 RID: 73
		public enum AD_RANGE
		{
			// Token: 0x0400075E RID: 1886
			ADRANGE_10_to_10,
			// Token: 0x0400075F RID: 1887
			ADRANGE_5_to_5,
			// Token: 0x04000760 RID: 1888
			ADRANGE_2_5_to_2_5,
			// Token: 0x04000761 RID: 1889
			ADRANGE_0_to_10,
			// Token: 0x04000762 RID: 1890
			ADRANGE_0_to_20_C,
			// Token: 0x04000763 RID: 1891
			ADRANGE_EX_10_to_10 = 16,
			// Token: 0x04000764 RID: 1892
			ADRANGE_EX_5_to_5,
			// Token: 0x04000765 RID: 1893
			ADRANGE_EX_2_5_to_2_5,
			// Token: 0x04000766 RID: 1894
			ADRANGE_EX_0_to_10
		}

		// Token: 0x0200004A RID: 74
		public class AD_RESULT
		{
			// Token: 0x060005C3 RID: 1475 RVA: 0x0008FD85 File Offset: 0x0008DF85
			public AD_RESULT(byte[] data)
			{
				this.range = new char[16];
				this.rawdata = new short[16];
				this.converted = new float[16];
				this.copyfrom(data);
			}

			// Token: 0x060005C4 RID: 1476 RVA: 0x0008FDBC File Offset: 0x0008DFBC
			private void copyfrom(byte[] data)
			{
				byte[] buffer = new byte[112];
				int size = (data.GetLength(0) < 112) ? data.GetLength(0) : 112;
				Buffer.BlockCopy(data, 0, buffer, 0, size);
				for (int i = 0; i < 16; i++)
				{
					this.range[i] = (char)buffer[i * 7];
					this.rawdata[i] = BitConverter.ToInt16(buffer, i * 7 + 1);
					this.converted[i] = (float)((short)BitConverter.ToSingle(buffer, i * 7 + 3));
				}
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0008FE34 File Offset: 0x0008E034
			public char[] Range
			{
				get
				{
					return this.range;
				}
			}

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0008FE3C File Offset: 0x0008E03C
			public short[] RawData
			{
				get
				{
					return this.rawdata;
				}
			}

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0008FE44 File Offset: 0x0008E044
			public float[] Converted
			{
				get
				{
					return this.converted;
				}
			}

			// Token: 0x04000767 RID: 1895
			private char[] range;

			// Token: 0x04000768 RID: 1896
			private short[] rawdata;

			// Token: 0x04000769 RID: 1897
			private float[] converted;

			// Token: 0x0400076A RID: 1898
			public const int BUFF_SIZE = 112;
		}

		// Token: 0x0200004B RID: 75
		public enum AD_DATA_TYPE
		{
			// Token: 0x0400076C RID: 1900
			TYPE_AD_RANGE,
			// Token: 0x0400076D RID: 1901
			TYPE_AD_FILTER_LENGTH,
			// Token: 0x0400076E RID: 1902
			TYPE_AD_FILTER_OFFSET
		}

		// Token: 0x0200004C RID: 76
		public class AD_BUFFER
		{
			// Token: 0x060005C8 RID: 1480 RVA: 0x0008FE4C File Offset: 0x0008E04C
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

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0008FE8F File Offset: 0x0008E08F
			public short[] Channel
			{
				get
				{
					return this.channel;
				}
			}

			// Token: 0x0400076F RID: 1903
			private short[] channel;

			// Token: 0x04000770 RID: 1904
			public const int BUFF_SIZE = 8;
		}

		// Token: 0x0200004D RID: 77
		public enum LOG_LEVEL
		{
			// Token: 0x04000772 RID: 1906
			LOG_LEVEL_COMM,
			// Token: 0x04000773 RID: 1907
			LOG_LEVEL_PARAM,
			// Token: 0x04000774 RID: 1908
			LOG_LEVEL_MOTION,
			// Token: 0x04000775 RID: 1909
			LOG_LEVEL_ALL
		}
	}
}

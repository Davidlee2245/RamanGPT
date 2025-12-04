using System;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002AE RID: 686
	public enum Code : ushort
	{
		// Token: 0x04000D13 RID: 3347
		UNKNOWN1 = 256,
		// Token: 0x04000D14 RID: 3348
		UNKNOWN2,
		// Token: 0x04000D15 RID: 3349
		Add = 88,
		// Token: 0x04000D16 RID: 3350
		Add_Ovf = 214,
		// Token: 0x04000D17 RID: 3351
		Add_Ovf_Un,
		// Token: 0x04000D18 RID: 3352
		And = 95,
		// Token: 0x04000D19 RID: 3353
		Arglist = 65024,
		// Token: 0x04000D1A RID: 3354
		Beq = 59,
		// Token: 0x04000D1B RID: 3355
		Beq_S = 46,
		// Token: 0x04000D1C RID: 3356
		Bge = 60,
		// Token: 0x04000D1D RID: 3357
		Bge_S = 47,
		// Token: 0x04000D1E RID: 3358
		Bge_Un = 65,
		// Token: 0x04000D1F RID: 3359
		Bge_Un_S = 52,
		// Token: 0x04000D20 RID: 3360
		Bgt = 61,
		// Token: 0x04000D21 RID: 3361
		Bgt_S = 48,
		// Token: 0x04000D22 RID: 3362
		Bgt_Un = 66,
		// Token: 0x04000D23 RID: 3363
		Bgt_Un_S = 53,
		// Token: 0x04000D24 RID: 3364
		Ble = 62,
		// Token: 0x04000D25 RID: 3365
		Ble_S = 49,
		// Token: 0x04000D26 RID: 3366
		Ble_Un = 67,
		// Token: 0x04000D27 RID: 3367
		Ble_Un_S = 54,
		// Token: 0x04000D28 RID: 3368
		Blt = 63,
		// Token: 0x04000D29 RID: 3369
		Blt_S = 50,
		// Token: 0x04000D2A RID: 3370
		Blt_Un = 68,
		// Token: 0x04000D2B RID: 3371
		Blt_Un_S = 55,
		// Token: 0x04000D2C RID: 3372
		Bne_Un = 64,
		// Token: 0x04000D2D RID: 3373
		Bne_Un_S = 51,
		// Token: 0x04000D2E RID: 3374
		Box = 140,
		// Token: 0x04000D2F RID: 3375
		Br = 56,
		// Token: 0x04000D30 RID: 3376
		Br_S = 43,
		// Token: 0x04000D31 RID: 3377
		Break = 1,
		// Token: 0x04000D32 RID: 3378
		Brfalse = 57,
		// Token: 0x04000D33 RID: 3379
		Brfalse_S = 44,
		// Token: 0x04000D34 RID: 3380
		Brtrue = 58,
		// Token: 0x04000D35 RID: 3381
		Brtrue_S = 45,
		// Token: 0x04000D36 RID: 3382
		Call = 40,
		// Token: 0x04000D37 RID: 3383
		Calli,
		// Token: 0x04000D38 RID: 3384
		Callvirt = 111,
		// Token: 0x04000D39 RID: 3385
		Castclass = 116,
		// Token: 0x04000D3A RID: 3386
		Ceq = 65025,
		// Token: 0x04000D3B RID: 3387
		Cgt,
		// Token: 0x04000D3C RID: 3388
		Cgt_Un,
		// Token: 0x04000D3D RID: 3389
		Ckfinite = 195,
		// Token: 0x04000D3E RID: 3390
		Clt = 65028,
		// Token: 0x04000D3F RID: 3391
		Clt_Un,
		// Token: 0x04000D40 RID: 3392
		Constrained = 65046,
		// Token: 0x04000D41 RID: 3393
		Conv_I = 211,
		// Token: 0x04000D42 RID: 3394
		Conv_I1 = 103,
		// Token: 0x04000D43 RID: 3395
		Conv_I2,
		// Token: 0x04000D44 RID: 3396
		Conv_I4,
		// Token: 0x04000D45 RID: 3397
		Conv_I8,
		// Token: 0x04000D46 RID: 3398
		Conv_Ovf_I = 212,
		// Token: 0x04000D47 RID: 3399
		Conv_Ovf_I_Un = 138,
		// Token: 0x04000D48 RID: 3400
		Conv_Ovf_I1 = 179,
		// Token: 0x04000D49 RID: 3401
		Conv_Ovf_I1_Un = 130,
		// Token: 0x04000D4A RID: 3402
		Conv_Ovf_I2 = 181,
		// Token: 0x04000D4B RID: 3403
		Conv_Ovf_I2_Un = 131,
		// Token: 0x04000D4C RID: 3404
		Conv_Ovf_I4 = 183,
		// Token: 0x04000D4D RID: 3405
		Conv_Ovf_I4_Un = 132,
		// Token: 0x04000D4E RID: 3406
		Conv_Ovf_I8 = 185,
		// Token: 0x04000D4F RID: 3407
		Conv_Ovf_I8_Un = 133,
		// Token: 0x04000D50 RID: 3408
		Conv_Ovf_U = 213,
		// Token: 0x04000D51 RID: 3409
		Conv_Ovf_U_Un = 139,
		// Token: 0x04000D52 RID: 3410
		Conv_Ovf_U1 = 180,
		// Token: 0x04000D53 RID: 3411
		Conv_Ovf_U1_Un = 134,
		// Token: 0x04000D54 RID: 3412
		Conv_Ovf_U2 = 182,
		// Token: 0x04000D55 RID: 3413
		Conv_Ovf_U2_Un = 135,
		// Token: 0x04000D56 RID: 3414
		Conv_Ovf_U4 = 184,
		// Token: 0x04000D57 RID: 3415
		Conv_Ovf_U4_Un = 136,
		// Token: 0x04000D58 RID: 3416
		Conv_Ovf_U8 = 186,
		// Token: 0x04000D59 RID: 3417
		Conv_Ovf_U8_Un = 137,
		// Token: 0x04000D5A RID: 3418
		Conv_R_Un = 118,
		// Token: 0x04000D5B RID: 3419
		Conv_R4 = 107,
		// Token: 0x04000D5C RID: 3420
		Conv_R8,
		// Token: 0x04000D5D RID: 3421
		Conv_U = 224,
		// Token: 0x04000D5E RID: 3422
		Conv_U1 = 210,
		// Token: 0x04000D5F RID: 3423
		Conv_U2 = 209,
		// Token: 0x04000D60 RID: 3424
		Conv_U4 = 109,
		// Token: 0x04000D61 RID: 3425
		Conv_U8,
		// Token: 0x04000D62 RID: 3426
		Cpblk = 65047,
		// Token: 0x04000D63 RID: 3427
		Cpobj = 112,
		// Token: 0x04000D64 RID: 3428
		Div = 91,
		// Token: 0x04000D65 RID: 3429
		Div_Un,
		// Token: 0x04000D66 RID: 3430
		Dup = 37,
		// Token: 0x04000D67 RID: 3431
		Endfilter = 65041,
		// Token: 0x04000D68 RID: 3432
		Endfinally = 220,
		// Token: 0x04000D69 RID: 3433
		Initblk = 65048,
		// Token: 0x04000D6A RID: 3434
		Initobj = 65045,
		// Token: 0x04000D6B RID: 3435
		Isinst = 117,
		// Token: 0x04000D6C RID: 3436
		Jmp = 39,
		// Token: 0x04000D6D RID: 3437
		Ldarg = 65033,
		// Token: 0x04000D6E RID: 3438
		Ldarg_0 = 2,
		// Token: 0x04000D6F RID: 3439
		Ldarg_1,
		// Token: 0x04000D70 RID: 3440
		Ldarg_2,
		// Token: 0x04000D71 RID: 3441
		Ldarg_3,
		// Token: 0x04000D72 RID: 3442
		Ldarg_S = 14,
		// Token: 0x04000D73 RID: 3443
		Ldarga = 65034,
		// Token: 0x04000D74 RID: 3444
		Ldarga_S = 15,
		// Token: 0x04000D75 RID: 3445
		Ldc_I4 = 32,
		// Token: 0x04000D76 RID: 3446
		Ldc_I4_0 = 22,
		// Token: 0x04000D77 RID: 3447
		Ldc_I4_1,
		// Token: 0x04000D78 RID: 3448
		Ldc_I4_2,
		// Token: 0x04000D79 RID: 3449
		Ldc_I4_3,
		// Token: 0x04000D7A RID: 3450
		Ldc_I4_4,
		// Token: 0x04000D7B RID: 3451
		Ldc_I4_5,
		// Token: 0x04000D7C RID: 3452
		Ldc_I4_6,
		// Token: 0x04000D7D RID: 3453
		Ldc_I4_7,
		// Token: 0x04000D7E RID: 3454
		Ldc_I4_8,
		// Token: 0x04000D7F RID: 3455
		Ldc_I4_M1 = 21,
		// Token: 0x04000D80 RID: 3456
		Ldc_I4_S = 31,
		// Token: 0x04000D81 RID: 3457
		Ldc_I8 = 33,
		// Token: 0x04000D82 RID: 3458
		Ldc_R4,
		// Token: 0x04000D83 RID: 3459
		Ldc_R8,
		// Token: 0x04000D84 RID: 3460
		Ldelem = 163,
		// Token: 0x04000D85 RID: 3461
		Ldelem_I = 151,
		// Token: 0x04000D86 RID: 3462
		Ldelem_I1 = 144,
		// Token: 0x04000D87 RID: 3463
		Ldelem_I2 = 146,
		// Token: 0x04000D88 RID: 3464
		Ldelem_I4 = 148,
		// Token: 0x04000D89 RID: 3465
		Ldelem_I8 = 150,
		// Token: 0x04000D8A RID: 3466
		Ldelem_R4 = 152,
		// Token: 0x04000D8B RID: 3467
		Ldelem_R8,
		// Token: 0x04000D8C RID: 3468
		Ldelem_Ref,
		// Token: 0x04000D8D RID: 3469
		Ldelem_U1 = 145,
		// Token: 0x04000D8E RID: 3470
		Ldelem_U2 = 147,
		// Token: 0x04000D8F RID: 3471
		Ldelem_U4 = 149,
		// Token: 0x04000D90 RID: 3472
		Ldelema = 143,
		// Token: 0x04000D91 RID: 3473
		Ldfld = 123,
		// Token: 0x04000D92 RID: 3474
		Ldflda,
		// Token: 0x04000D93 RID: 3475
		Ldftn = 65030,
		// Token: 0x04000D94 RID: 3476
		Ldind_I = 77,
		// Token: 0x04000D95 RID: 3477
		Ldind_I1 = 70,
		// Token: 0x04000D96 RID: 3478
		Ldind_I2 = 72,
		// Token: 0x04000D97 RID: 3479
		Ldind_I4 = 74,
		// Token: 0x04000D98 RID: 3480
		Ldind_I8 = 76,
		// Token: 0x04000D99 RID: 3481
		Ldind_R4 = 78,
		// Token: 0x04000D9A RID: 3482
		Ldind_R8,
		// Token: 0x04000D9B RID: 3483
		Ldind_Ref,
		// Token: 0x04000D9C RID: 3484
		Ldind_U1 = 71,
		// Token: 0x04000D9D RID: 3485
		Ldind_U2 = 73,
		// Token: 0x04000D9E RID: 3486
		Ldind_U4 = 75,
		// Token: 0x04000D9F RID: 3487
		Ldlen = 142,
		// Token: 0x04000DA0 RID: 3488
		Ldloc = 65036,
		// Token: 0x04000DA1 RID: 3489
		Ldloc_0 = 6,
		// Token: 0x04000DA2 RID: 3490
		Ldloc_1,
		// Token: 0x04000DA3 RID: 3491
		Ldloc_2,
		// Token: 0x04000DA4 RID: 3492
		Ldloc_3,
		// Token: 0x04000DA5 RID: 3493
		Ldloc_S = 17,
		// Token: 0x04000DA6 RID: 3494
		Ldloca = 65037,
		// Token: 0x04000DA7 RID: 3495
		Ldloca_S = 18,
		// Token: 0x04000DA8 RID: 3496
		Ldnull = 20,
		// Token: 0x04000DA9 RID: 3497
		Ldobj = 113,
		// Token: 0x04000DAA RID: 3498
		Ldsfld = 126,
		// Token: 0x04000DAB RID: 3499
		Ldsflda,
		// Token: 0x04000DAC RID: 3500
		Ldstr = 114,
		// Token: 0x04000DAD RID: 3501
		Ldtoken = 208,
		// Token: 0x04000DAE RID: 3502
		Ldvirtftn = 65031,
		// Token: 0x04000DAF RID: 3503
		Leave = 221,
		// Token: 0x04000DB0 RID: 3504
		Leave_S,
		// Token: 0x04000DB1 RID: 3505
		Localloc = 65039,
		// Token: 0x04000DB2 RID: 3506
		Mkrefany = 198,
		// Token: 0x04000DB3 RID: 3507
		Mul = 90,
		// Token: 0x04000DB4 RID: 3508
		Mul_Ovf = 216,
		// Token: 0x04000DB5 RID: 3509
		Mul_Ovf_Un,
		// Token: 0x04000DB6 RID: 3510
		Neg = 101,
		// Token: 0x04000DB7 RID: 3511
		Newarr = 141,
		// Token: 0x04000DB8 RID: 3512
		Newobj = 115,
		// Token: 0x04000DB9 RID: 3513
		Nop = 0,
		// Token: 0x04000DBA RID: 3514
		Not = 102,
		// Token: 0x04000DBB RID: 3515
		Or = 96,
		// Token: 0x04000DBC RID: 3516
		Pop = 38,
		// Token: 0x04000DBD RID: 3517
		Prefix1 = 254,
		// Token: 0x04000DBE RID: 3518
		Prefix2 = 253,
		// Token: 0x04000DBF RID: 3519
		Prefix3 = 252,
		// Token: 0x04000DC0 RID: 3520
		Prefix4 = 251,
		// Token: 0x04000DC1 RID: 3521
		Prefix5 = 250,
		// Token: 0x04000DC2 RID: 3522
		Prefix6 = 249,
		// Token: 0x04000DC3 RID: 3523
		Prefix7 = 248,
		// Token: 0x04000DC4 RID: 3524
		Prefixref = 255,
		// Token: 0x04000DC5 RID: 3525
		Readonly = 65054,
		// Token: 0x04000DC6 RID: 3526
		Refanytype = 65053,
		// Token: 0x04000DC7 RID: 3527
		Refanyval = 194,
		// Token: 0x04000DC8 RID: 3528
		Rem = 93,
		// Token: 0x04000DC9 RID: 3529
		Rem_Un,
		// Token: 0x04000DCA RID: 3530
		Ret = 42,
		// Token: 0x04000DCB RID: 3531
		Rethrow = 65050,
		// Token: 0x04000DCC RID: 3532
		Shl = 98,
		// Token: 0x04000DCD RID: 3533
		Shr,
		// Token: 0x04000DCE RID: 3534
		Shr_Un,
		// Token: 0x04000DCF RID: 3535
		Sizeof = 65052,
		// Token: 0x04000DD0 RID: 3536
		Starg = 65035,
		// Token: 0x04000DD1 RID: 3537
		Starg_S = 16,
		// Token: 0x04000DD2 RID: 3538
		Stelem = 164,
		// Token: 0x04000DD3 RID: 3539
		Stelem_I = 155,
		// Token: 0x04000DD4 RID: 3540
		Stelem_I1,
		// Token: 0x04000DD5 RID: 3541
		Stelem_I2,
		// Token: 0x04000DD6 RID: 3542
		Stelem_I4,
		// Token: 0x04000DD7 RID: 3543
		Stelem_I8,
		// Token: 0x04000DD8 RID: 3544
		Stelem_R4,
		// Token: 0x04000DD9 RID: 3545
		Stelem_R8,
		// Token: 0x04000DDA RID: 3546
		Stelem_Ref,
		// Token: 0x04000DDB RID: 3547
		Stfld = 125,
		// Token: 0x04000DDC RID: 3548
		Stind_I = 223,
		// Token: 0x04000DDD RID: 3549
		Stind_I1 = 82,
		// Token: 0x04000DDE RID: 3550
		Stind_I2,
		// Token: 0x04000DDF RID: 3551
		Stind_I4,
		// Token: 0x04000DE0 RID: 3552
		Stind_I8,
		// Token: 0x04000DE1 RID: 3553
		Stind_R4,
		// Token: 0x04000DE2 RID: 3554
		Stind_R8,
		// Token: 0x04000DE3 RID: 3555
		Stind_Ref = 81,
		// Token: 0x04000DE4 RID: 3556
		Stloc = 65038,
		// Token: 0x04000DE5 RID: 3557
		Stloc_0 = 10,
		// Token: 0x04000DE6 RID: 3558
		Stloc_1,
		// Token: 0x04000DE7 RID: 3559
		Stloc_2,
		// Token: 0x04000DE8 RID: 3560
		Stloc_3,
		// Token: 0x04000DE9 RID: 3561
		Stloc_S = 19,
		// Token: 0x04000DEA RID: 3562
		Stobj = 129,
		// Token: 0x04000DEB RID: 3563
		Stsfld = 128,
		// Token: 0x04000DEC RID: 3564
		Sub = 89,
		// Token: 0x04000DED RID: 3565
		Sub_Ovf = 218,
		// Token: 0x04000DEE RID: 3566
		Sub_Ovf_Un,
		// Token: 0x04000DEF RID: 3567
		Switch = 69,
		// Token: 0x04000DF0 RID: 3568
		Tailcall = 65044,
		// Token: 0x04000DF1 RID: 3569
		Throw = 122,
		// Token: 0x04000DF2 RID: 3570
		Unaligned = 65042,
		// Token: 0x04000DF3 RID: 3571
		Unbox = 121,
		// Token: 0x04000DF4 RID: 3572
		Unbox_Any = 165,
		// Token: 0x04000DF5 RID: 3573
		Volatile = 65043,
		// Token: 0x04000DF6 RID: 3574
		Xor = 97
	}
}

using System;
using System.Runtime.InteropServices;

namespace MS.Win32.Pointer
{
	// Token: 0x0200005E RID: 94
	internal class UnsafeNativeMethods
	{
		// Token: 0x0600010B RID: 267
		[DllImport("user32.dll", SetLastError = true)]
		internal static extern bool GetPointerDevices([In] [Out] ref uint deviceCount, [In] [Out] UnsafeNativeMethods.POINTER_DEVICE_INFO[] devices);

		// Token: 0x0600010C RID: 268
		[DllImport("user32.dll", SetLastError = true)]
		internal static extern bool GetPointerDeviceCursors([In] IntPtr device, [In] [Out] ref uint cursorCount, [In] [Out] UnsafeNativeMethods.POINTER_DEVICE_CURSOR_INFO[] cursors);

		// Token: 0x0600010D RID: 269
		[DllImport("user32.dll", SetLastError = true)]
		internal static extern bool GetPointerInfo([In] uint pointerId, [In] [Out] ref UnsafeNativeMethods.POINTER_INFO pointerInfo);

		// Token: 0x0600010E RID: 270
		[DllImport("user32.dll", SetLastError = true)]
		internal static extern bool GetPointerInfoHistory([In] uint pointerId, [In] [Out] ref uint entriesCount, [In] [Out] UnsafeNativeMethods.POINTER_INFO[] pointerInfo);

		// Token: 0x0600010F RID: 271
		[DllImport("user32.dll", SetLastError = true)]
		internal static extern bool GetPointerDeviceProperties([In] IntPtr device, [In] [Out] ref uint propertyCount, [In] [Out] UnsafeNativeMethods.POINTER_DEVICE_PROPERTY[] pointerProperties);

		// Token: 0x06000110 RID: 272
		[DllImport("user32.dll", SetLastError = true)]
		internal static extern bool GetPointerDeviceRects([In] IntPtr device, [In] [Out] ref UnsafeNativeMethods.RECT pointerDeviceRect, [In] [Out] ref UnsafeNativeMethods.RECT displayRect);

		// Token: 0x06000111 RID: 273
		[DllImport("user32.dll", SetLastError = true)]
		internal static extern bool GetPointerCursorId([In] uint pointerId, [In] [Out] ref uint cursorId);

		// Token: 0x06000112 RID: 274
		[DllImport("user32.dll", SetLastError = true)]
		internal static extern bool GetPointerPenInfo([In] uint pointerId, [In] [Out] ref UnsafeNativeMethods.POINTER_PEN_INFO penInfo);

		// Token: 0x06000113 RID: 275
		[DllImport("user32.dll", SetLastError = true)]
		internal static extern bool GetPointerTouchInfo([In] uint pointerId, [In] [Out] ref UnsafeNativeMethods.POINTER_TOUCH_INFO touchInfo);

		// Token: 0x06000114 RID: 276
		[DllImport("user32.dll", SetLastError = true)]
		internal static extern bool GetRawPointerDeviceData([In] uint pointerId, [In] uint historyCount, [In] uint propertiesCount, [In] UnsafeNativeMethods.POINTER_DEVICE_PROPERTY[] pProperties, [In] [Out] int[] pValues);

		// Token: 0x06000115 RID: 277
		[DllImport("ninput.dll", SetLastError = true)]
		internal static extern void CreateInteractionContext(out IntPtr interactionContext);

		// Token: 0x06000116 RID: 278
		[DllImport("ninput.dll", SetLastError = true)]
		internal static extern void DestroyInteractionContext([In] IntPtr interactionContext);

		// Token: 0x06000117 RID: 279
		[DllImport("ninput.dll", SetLastError = true)]
		internal static extern void SetInteractionConfigurationInteractionContext([In] IntPtr interactionContext, [In] uint configurationCount, [In] UnsafeNativeMethods.INTERACTION_CONTEXT_CONFIGURATION[] configuration);

		// Token: 0x06000118 RID: 280
		[DllImport("ninput.dll", PreserveSig = false, SetLastError = true)]
		internal static extern void RegisterOutputCallbackInteractionContext([In] IntPtr interactionContext, [In] UnsafeNativeMethods.INTERACTION_CONTEXT_OUTPUT_CALLBACK outputCallback, [In] [Optional] IntPtr clientData);

		// Token: 0x06000119 RID: 281
		[DllImport("ninput.dll", SetLastError = true)]
		internal static extern void SetPropertyInteractionContext([In] IntPtr interactionContext, [In] UnsafeNativeMethods.INTERACTION_CONTEXT_PROPERTY contextProperty, [In] uint value);

		// Token: 0x0600011A RID: 282
		[DllImport("ninput.dll", PreserveSig = false, SetLastError = true)]
		internal static extern void BufferPointerPacketsInteractionContext([In] IntPtr interactionContext, [In] uint entriesCount, [In] UnsafeNativeMethods.POINTER_INFO[] pointerInfo);

		// Token: 0x0600011B RID: 283
		[DllImport("ninput.dll", PreserveSig = false, SetLastError = true)]
		internal static extern void ProcessBufferedPacketsInteractionContext([In] IntPtr interactionContext);

		// Token: 0x04000119 RID: 281
		internal const int POINTER_DEVICE_PRODUCT_STRING_MAX = 520;

		// Token: 0x0200005F RID: 95
		[Flags]
		internal enum TOUCH_FLAGS : uint
		{
			// Token: 0x0400011B RID: 283
			TOUCH_FLAG_NONE = 0U
		}

		// Token: 0x02000060 RID: 96
		[Flags]
		internal enum TOUCH_MASK : uint
		{
			// Token: 0x0400011D RID: 285
			TOUCH_MASK_NONE = 0U,
			// Token: 0x0400011E RID: 286
			TOUCH_MASK_CONTACTAREA = 1U,
			// Token: 0x0400011F RID: 287
			TOUCH_MASK_ORIENTATION = 2U,
			// Token: 0x04000120 RID: 288
			TOUCH_MASK_PRESSURE = 4U
		}

		// Token: 0x02000061 RID: 97
		[Flags]
		internal enum PEN_MASK : uint
		{
			// Token: 0x04000122 RID: 290
			PEN_MASK_NONE = 0U,
			// Token: 0x04000123 RID: 291
			PEN_MASK_PRESSURE = 1U,
			// Token: 0x04000124 RID: 292
			PEN_MASK_ROTATION = 2U,
			// Token: 0x04000125 RID: 293
			PEN_MASK_TILT_X = 4U,
			// Token: 0x04000126 RID: 294
			PEN_MASK_TILT_Y = 8U
		}

		// Token: 0x02000062 RID: 98
		[Flags]
		internal enum PEN_FLAGS : uint
		{
			// Token: 0x04000128 RID: 296
			PEN_FLAG_NONE = 0U,
			// Token: 0x04000129 RID: 297
			PEN_FLAG_BARREL = 1U,
			// Token: 0x0400012A RID: 298
			PEN_FLAG_INVERTED = 2U,
			// Token: 0x0400012B RID: 299
			PEN_FLAG_ERASER = 4U
		}

		// Token: 0x02000063 RID: 99
		internal enum POINTER_DEVICE_CURSOR_TYPE : uint
		{
			// Token: 0x0400012D RID: 301
			POINTER_DEVICE_CURSOR_TYPE_UNKNOWN,
			// Token: 0x0400012E RID: 302
			POINTER_DEVICE_CURSOR_TYPE_TIP,
			// Token: 0x0400012F RID: 303
			POINTER_DEVICE_CURSOR_TYPE_ERASER,
			// Token: 0x04000130 RID: 304
			POINTER_DEVICE_CURSOR_TYPE_MAX = 4294967295U
		}

		// Token: 0x02000064 RID: 100
		internal enum POINTER_DEVICE_TYPE : uint
		{
			// Token: 0x04000132 RID: 306
			POINTER_DEVICE_TYPE_INTEGRATED_PEN = 1U,
			// Token: 0x04000133 RID: 307
			POINTER_DEVICE_TYPE_EXTERNAL_PEN,
			// Token: 0x04000134 RID: 308
			POINTER_DEVICE_TYPE_TOUCH,
			// Token: 0x04000135 RID: 309
			POINTER_DEVICE_TYPE_TOUCH_PAD,
			// Token: 0x04000136 RID: 310
			POINTER_DEVICE_TYPE_MAX = 4294967295U
		}

		// Token: 0x02000065 RID: 101
		internal enum POINTER_INPUT_TYPE : uint
		{
			// Token: 0x04000138 RID: 312
			PT_POINTER = 1U,
			// Token: 0x04000139 RID: 313
			PT_TOUCH,
			// Token: 0x0400013A RID: 314
			PT_PEN,
			// Token: 0x0400013B RID: 315
			PT_MOUSE,
			// Token: 0x0400013C RID: 316
			PT_TOUCHPAD
		}

		// Token: 0x02000066 RID: 102
		[Flags]
		internal enum POINTER_FLAGS : uint
		{
			// Token: 0x0400013E RID: 318
			POINTER_FLAG_NONE = 0U,
			// Token: 0x0400013F RID: 319
			POINTER_FLAG_NEW = 1U,
			// Token: 0x04000140 RID: 320
			POINTER_FLAG_INRANGE = 2U,
			// Token: 0x04000141 RID: 321
			POINTER_FLAG_INCONTACT = 4U,
			// Token: 0x04000142 RID: 322
			POINTER_FLAG_FIRSTBUTTON = 16U,
			// Token: 0x04000143 RID: 323
			POINTER_FLAG_SECONDBUTTON = 32U,
			// Token: 0x04000144 RID: 324
			POINTER_FLAG_THIRDBUTTON = 64U,
			// Token: 0x04000145 RID: 325
			POINTER_FLAG_FOURTHBUTTON = 128U,
			// Token: 0x04000146 RID: 326
			POINTER_FLAG_FIFTHBUTTON = 256U,
			// Token: 0x04000147 RID: 327
			POINTER_FLAG_PRIMARY = 8192U,
			// Token: 0x04000148 RID: 328
			POINTER_FLAG_CONFIDENCE = 16384U,
			// Token: 0x04000149 RID: 329
			POINTER_FLAG_CANCELED = 32768U,
			// Token: 0x0400014A RID: 330
			POINTER_FLAG_DOWN = 65536U,
			// Token: 0x0400014B RID: 331
			POINTER_FLAG_UPDATE = 131072U,
			// Token: 0x0400014C RID: 332
			POINTER_FLAG_UP = 262144U,
			// Token: 0x0400014D RID: 333
			POINTER_FLAG_WHEEL = 524288U,
			// Token: 0x0400014E RID: 334
			POINTER_FLAG_HWHEEL = 1048576U,
			// Token: 0x0400014F RID: 335
			POINTER_FLAG_CAPTURECHANGED = 2097152U,
			// Token: 0x04000150 RID: 336
			POINTER_FLAG_HASTRANSFORM = 4194304U
		}

		// Token: 0x02000067 RID: 103
		internal enum POINTER_BUTTON_CHANGE_TYPE : uint
		{
			// Token: 0x04000152 RID: 338
			POINTER_CHANGE_NONE,
			// Token: 0x04000153 RID: 339
			POINTER_CHANGE_FIRSTBUTTON_DOWN,
			// Token: 0x04000154 RID: 340
			POINTER_CHANGE_FIRSTBUTTON_UP,
			// Token: 0x04000155 RID: 341
			POINTER_CHANGE_SECONDBUTTON_DOWN,
			// Token: 0x04000156 RID: 342
			POINTER_CHANGE_SECONDBUTTON_UP,
			// Token: 0x04000157 RID: 343
			POINTER_CHANGE_THIRDBUTTON_DOWN,
			// Token: 0x04000158 RID: 344
			POINTER_CHANGE_THIRDBUTTON_UP,
			// Token: 0x04000159 RID: 345
			POINTER_CHANGE_FOURTHBUTTON_DOWN,
			// Token: 0x0400015A RID: 346
			POINTER_CHANGE_FOURTHBUTTON_UP,
			// Token: 0x0400015B RID: 347
			POINTER_CHANGE_FIFTHBUTTON_DOWN,
			// Token: 0x0400015C RID: 348
			POINTER_CHANGE_FIFTHBUTTON_UP
		}

		// Token: 0x02000068 RID: 104
		internal enum InteractionMeasurementUnits : uint
		{
			// Token: 0x0400015E RID: 350
			HiMetric,
			// Token: 0x0400015F RID: 351
			Screen
		}

		// Token: 0x02000069 RID: 105
		internal enum INTERACTION_CONTEXT_PROPERTY : uint
		{
			// Token: 0x04000161 RID: 353
			INTERACTION_CONTEXT_PROPERTY_MEASUREMENT_UNITS = 1U,
			// Token: 0x04000162 RID: 354
			INTERACTION_CONTEXT_PROPERTY_INTERACTION_UI_FEEDBACK,
			// Token: 0x04000163 RID: 355
			INTERACTION_CONTEXT_PROPERTY_FILTER_POINTERS,
			// Token: 0x04000164 RID: 356
			INTERACTION_CONTEXT_PROPERTY_MAX = 4294967295U
		}

		// Token: 0x0200006A RID: 106
		[Flags]
		internal enum CROSS_SLIDE_FLAGS : uint
		{
			// Token: 0x04000166 RID: 358
			CROSS_SLIDE_FLAGS_NONE = 0U,
			// Token: 0x04000167 RID: 359
			CROSS_SLIDE_FLAGS_SELECT = 1U,
			// Token: 0x04000168 RID: 360
			CROSS_SLIDE_FLAGS_SPEED_BUMP = 2U,
			// Token: 0x04000169 RID: 361
			CROSS_SLIDE_FLAGS_REARRANGE = 4U,
			// Token: 0x0400016A RID: 362
			CROSS_SLIDE_FLAGS_MAX = 4294967295U
		}

		// Token: 0x0200006B RID: 107
		internal enum MANIPULATION_RAILS_STATE : uint
		{
			// Token: 0x0400016C RID: 364
			MANIPULATION_RAILS_STATE_UNDECIDED,
			// Token: 0x0400016D RID: 365
			MANIPULATION_RAILS_STATE_FREE,
			// Token: 0x0400016E RID: 366
			MANIPULATION_RAILS_STATE_RAILED,
			// Token: 0x0400016F RID: 367
			MANIPULATION_RAILS_STATE_MAX = 4294967295U
		}

		// Token: 0x0200006C RID: 108
		[Flags]
		internal enum INTERACTION_FLAGS : uint
		{
			// Token: 0x04000171 RID: 369
			INTERACTION_FLAG_NONE = 0U,
			// Token: 0x04000172 RID: 370
			INTERACTION_FLAG_BEGIN = 1U,
			// Token: 0x04000173 RID: 371
			INTERACTION_FLAG_END = 2U,
			// Token: 0x04000174 RID: 372
			INTERACTION_FLAG_CANCEL = 4U,
			// Token: 0x04000175 RID: 373
			INTERACTION_FLAG_INERTIA = 8U,
			// Token: 0x04000176 RID: 374
			INTERACTION_FLAG_MAX = 4294967295U
		}

		// Token: 0x0200006D RID: 109
		internal enum INTERACTION_ID : uint
		{
			// Token: 0x04000178 RID: 376
			INTERACTION_ID_NONE,
			// Token: 0x04000179 RID: 377
			INTERACTION_ID_MANIPULATION,
			// Token: 0x0400017A RID: 378
			INTERACTION_ID_TAP,
			// Token: 0x0400017B RID: 379
			INTERACTION_ID_SECONDARY_TAP,
			// Token: 0x0400017C RID: 380
			INTERACTION_ID_HOLD,
			// Token: 0x0400017D RID: 381
			INTERACTION_ID_DRAG,
			// Token: 0x0400017E RID: 382
			INTERACTION_ID_CROSS_SLIDE,
			// Token: 0x0400017F RID: 383
			INTERACTION_ID_MAX = 4294967295U
		}

		// Token: 0x0200006E RID: 110
		[Flags]
		internal enum INTERACTION_CONFIGURATION_FLAGS : uint
		{
			// Token: 0x04000181 RID: 385
			INTERACTION_CONFIGURATION_FLAG_NONE = 0U,
			// Token: 0x04000182 RID: 386
			INTERACTION_CONFIGURATION_FLAG_MANIPULATION = 1U,
			// Token: 0x04000183 RID: 387
			INTERACTION_CONFIGURATION_FLAG_MANIPULATION_TRANSLATION_X = 2U,
			// Token: 0x04000184 RID: 388
			INTERACTION_CONFIGURATION_FLAG_MANIPULATION_TRANSLATION_Y = 4U,
			// Token: 0x04000185 RID: 389
			INTERACTION_CONFIGURATION_FLAG_MANIPULATION_ROTATION = 8U,
			// Token: 0x04000186 RID: 390
			INTERACTION_CONFIGURATION_FLAG_MANIPULATION_SCALING = 16U,
			// Token: 0x04000187 RID: 391
			INTERACTION_CONFIGURATION_FLAG_MANIPULATION_TRANSLATION_INERTIA = 32U,
			// Token: 0x04000188 RID: 392
			INTERACTION_CONFIGURATION_FLAG_MANIPULATION_ROTATION_INERTIA = 64U,
			// Token: 0x04000189 RID: 393
			INTERACTION_CONFIGURATION_FLAG_MANIPULATION_SCALING_INERTIA = 128U,
			// Token: 0x0400018A RID: 394
			INTERACTION_CONFIGURATION_FLAG_MANIPULATION_RAILS_X = 256U,
			// Token: 0x0400018B RID: 395
			INTERACTION_CONFIGURATION_FLAG_MANIPULATION_RAILS_Y = 512U,
			// Token: 0x0400018C RID: 396
			INTERACTION_CONFIGURATION_FLAG_MANIPULATION_EXACT = 1024U,
			// Token: 0x0400018D RID: 397
			INTERACTION_CONFIGURATION_FLAG_CROSS_SLIDE = 1U,
			// Token: 0x0400018E RID: 398
			INTERACTION_CONFIGURATION_FLAG_CROSS_SLIDE_HORIZONTAL = 2U,
			// Token: 0x0400018F RID: 399
			INTERACTION_CONFIGURATION_FLAG_CROSS_SLIDE_SELECT = 4U,
			// Token: 0x04000190 RID: 400
			INTERACTION_CONFIGURATION_FLAG_CROSS_SLIDE_SPEED_BUMP = 8U,
			// Token: 0x04000191 RID: 401
			INTERACTION_CONFIGURATION_FLAG_CROSS_SLIDE_REARRANGE = 16U,
			// Token: 0x04000192 RID: 402
			INTERACTION_CONFIGURATION_FLAG_CROSS_SLIDE_EXACT = 32U,
			// Token: 0x04000193 RID: 403
			INTERACTION_CONFIGURATION_FLAG_TAP = 1U,
			// Token: 0x04000194 RID: 404
			INTERACTION_CONFIGURATION_FLAG_TAP_DOUBLE = 2U,
			// Token: 0x04000195 RID: 405
			INTERACTION_CONFIGURATION_FLAG_SECONDARY_TAP = 1U,
			// Token: 0x04000196 RID: 406
			INTERACTION_CONFIGURATION_FLAG_HOLD = 1U,
			// Token: 0x04000197 RID: 407
			INTERACTION_CONFIGURATION_FLAG_HOLD_MOUSE = 2U,
			// Token: 0x04000198 RID: 408
			INTERACTION_CONFIGURATION_FLAG_DRAG = 1U,
			// Token: 0x04000199 RID: 409
			INTERACTION_CONFIGURATION_FLAG_MAX = 4294967295U
		}

		// Token: 0x0200006F RID: 111
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct POINTER_TOUCH_INFO
		{
			// Token: 0x0400019A RID: 410
			internal UnsafeNativeMethods.POINTER_INFO pointerInfo;

			// Token: 0x0400019B RID: 411
			internal UnsafeNativeMethods.TOUCH_FLAGS touchFlags;

			// Token: 0x0400019C RID: 412
			internal UnsafeNativeMethods.TOUCH_MASK touchMask;

			// Token: 0x0400019D RID: 413
			internal UnsafeNativeMethods.RECT rcContact;

			// Token: 0x0400019E RID: 414
			internal UnsafeNativeMethods.RECT rcContactRaw;

			// Token: 0x0400019F RID: 415
			internal uint orientation;

			// Token: 0x040001A0 RID: 416
			internal uint pressure;
		}

		// Token: 0x02000070 RID: 112
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct POINTER_INFO
		{
			// Token: 0x040001A1 RID: 417
			internal UnsafeNativeMethods.POINTER_INPUT_TYPE pointerType;

			// Token: 0x040001A2 RID: 418
			internal uint pointerId;

			// Token: 0x040001A3 RID: 419
			internal uint frameId;

			// Token: 0x040001A4 RID: 420
			internal UnsafeNativeMethods.POINTER_FLAGS pointerFlags;

			// Token: 0x040001A5 RID: 421
			internal IntPtr sourceDevice;

			// Token: 0x040001A6 RID: 422
			internal IntPtr hwndTarget;

			// Token: 0x040001A7 RID: 423
			internal UnsafeNativeMethods.POINT ptPixelLocation;

			// Token: 0x040001A8 RID: 424
			internal UnsafeNativeMethods.POINT ptHimetricLocation;

			// Token: 0x040001A9 RID: 425
			internal UnsafeNativeMethods.POINT ptPixelLocationRaw;

			// Token: 0x040001AA RID: 426
			internal UnsafeNativeMethods.POINT ptHimetricLocationRaw;

			// Token: 0x040001AB RID: 427
			internal uint dwTime;

			// Token: 0x040001AC RID: 428
			internal uint historyCount;

			// Token: 0x040001AD RID: 429
			internal int inputData;

			// Token: 0x040001AE RID: 430
			internal uint dwKeyStates;

			// Token: 0x040001AF RID: 431
			internal ulong PerformanceCount;

			// Token: 0x040001B0 RID: 432
			internal UnsafeNativeMethods.POINTER_BUTTON_CHANGE_TYPE ButtonChangeType;
		}

		// Token: 0x02000071 RID: 113
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct RECT
		{
			// Token: 0x040001B1 RID: 433
			internal int left;

			// Token: 0x040001B2 RID: 434
			internal int top;

			// Token: 0x040001B3 RID: 435
			internal int right;

			// Token: 0x040001B4 RID: 436
			internal int bottom;
		}

		// Token: 0x02000072 RID: 114
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct POINTER_DEVICE_PROPERTY
		{
			// Token: 0x040001B5 RID: 437
			internal int logicalMin;

			// Token: 0x040001B6 RID: 438
			internal int logicalMax;

			// Token: 0x040001B7 RID: 439
			internal int physicalMin;

			// Token: 0x040001B8 RID: 440
			internal int physicalMax;

			// Token: 0x040001B9 RID: 441
			internal uint unit;

			// Token: 0x040001BA RID: 442
			internal uint unitExponent;

			// Token: 0x040001BB RID: 443
			internal ushort usagePageId;

			// Token: 0x040001BC RID: 444
			internal ushort usageId;
		}

		// Token: 0x02000073 RID: 115
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct POINTER_DEVICE_CURSOR_INFO
		{
			// Token: 0x040001BD RID: 445
			internal uint cursorId;

			// Token: 0x040001BE RID: 446
			internal UnsafeNativeMethods.POINTER_DEVICE_CURSOR_TYPE cursor;
		}

		// Token: 0x02000074 RID: 116
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct POINTER_DEVICE_INFO
		{
			// Token: 0x040001BF RID: 447
			internal uint displayOrientation;

			// Token: 0x040001C0 RID: 448
			internal IntPtr device;

			// Token: 0x040001C1 RID: 449
			internal UnsafeNativeMethods.POINTER_DEVICE_TYPE pointerDeviceType;

			// Token: 0x040001C2 RID: 450
			internal IntPtr monitor;

			// Token: 0x040001C3 RID: 451
			internal uint startingCursorId;

			// Token: 0x040001C4 RID: 452
			internal ushort maxActiveContacts;

			// Token: 0x040001C5 RID: 453
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 520)]
			internal string productString;
		}

		// Token: 0x02000075 RID: 117
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct POINT
		{
			// Token: 0x0600011D RID: 285 RVA: 0x0008625A File Offset: 0x0008485A
			public override string ToString()
			{
				return string.Format("X: {0}, Y: {1}", this.X, this.Y);
			}

			// Token: 0x040001C6 RID: 454
			internal int X;

			// Token: 0x040001C7 RID: 455
			internal int Y;
		}

		// Token: 0x02000076 RID: 118
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct POINTER_PEN_INFO
		{
			// Token: 0x040001C8 RID: 456
			internal UnsafeNativeMethods.POINTER_INFO pointerInfo;

			// Token: 0x040001C9 RID: 457
			internal UnsafeNativeMethods.PEN_FLAGS penFlags;

			// Token: 0x040001CA RID: 458
			internal UnsafeNativeMethods.PEN_MASK penMask;

			// Token: 0x040001CB RID: 459
			internal uint pressure;

			// Token: 0x040001CC RID: 460
			internal uint rotation;

			// Token: 0x040001CD RID: 461
			internal int tiltX;

			// Token: 0x040001CE RID: 462
			internal int tiltY;
		}

		// Token: 0x02000077 RID: 119
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct MANIPULATION_VELOCITY
		{
			// Token: 0x040001CF RID: 463
			internal float velocityX;

			// Token: 0x040001D0 RID: 464
			internal float velocityY;

			// Token: 0x040001D1 RID: 465
			internal float velocityExpansion;

			// Token: 0x040001D2 RID: 466
			internal float velocityAngular;
		}

		// Token: 0x02000078 RID: 120
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct MANIPULATION_TRANSFORM
		{
			// Token: 0x040001D3 RID: 467
			internal float translationX;

			// Token: 0x040001D4 RID: 468
			internal float translationY;

			// Token: 0x040001D5 RID: 469
			internal float scale;

			// Token: 0x040001D6 RID: 470
			internal float expansion;

			// Token: 0x040001D7 RID: 471
			internal float rotation;
		}

		// Token: 0x02000079 RID: 121
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct INTERACTION_ARGUMENTS_MANIPULATION
		{
			// Token: 0x040001D8 RID: 472
			internal UnsafeNativeMethods.MANIPULATION_TRANSFORM delta;

			// Token: 0x040001D9 RID: 473
			internal UnsafeNativeMethods.MANIPULATION_TRANSFORM cumulative;

			// Token: 0x040001DA RID: 474
			internal UnsafeNativeMethods.MANIPULATION_VELOCITY velocity;

			// Token: 0x040001DB RID: 475
			internal UnsafeNativeMethods.MANIPULATION_RAILS_STATE railsState;
		}

		// Token: 0x0200007A RID: 122
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct INTERACTION_CONTEXT_CONFIGURATION
		{
			// Token: 0x040001DC RID: 476
			internal UnsafeNativeMethods.INTERACTION_ID interactionId;

			// Token: 0x040001DD RID: 477
			internal UnsafeNativeMethods.INTERACTION_CONFIGURATION_FLAGS enable;
		}

		// Token: 0x0200007B RID: 123
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct INTERACTION_ARGUMENTS_TAP
		{
			// Token: 0x040001DE RID: 478
			internal uint count;
		}

		// Token: 0x0200007C RID: 124
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct INTERACTION_ARGUMENTS_CROSS_SLIDE
		{
			// Token: 0x040001DF RID: 479
			internal UnsafeNativeMethods.CROSS_SLIDE_FLAGS flags;
		}

		// Token: 0x0200007D RID: 125
		[StructLayout(LayoutKind.Explicit)]
		internal struct INTERACTION_CONTEXT_OUTPUT_UNION
		{
			// Token: 0x040001E0 RID: 480
			[FieldOffset(0)]
			internal UnsafeNativeMethods.INTERACTION_ARGUMENTS_MANIPULATION manipulation;

			// Token: 0x040001E1 RID: 481
			[FieldOffset(0)]
			internal UnsafeNativeMethods.INTERACTION_ARGUMENTS_TAP tap;

			// Token: 0x040001E2 RID: 482
			[FieldOffset(0)]
			internal UnsafeNativeMethods.INTERACTION_ARGUMENTS_CROSS_SLIDE crossSlide;
		}

		// Token: 0x0200007E RID: 126
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct INTERACTION_CONTEXT_OUTPUT
		{
			// Token: 0x040001E3 RID: 483
			internal UnsafeNativeMethods.INTERACTION_ID interactionId;

			// Token: 0x040001E4 RID: 484
			internal UnsafeNativeMethods.INTERACTION_FLAGS interactionFlags;

			// Token: 0x040001E5 RID: 485
			internal UnsafeNativeMethods.POINTER_INPUT_TYPE inputType;

			// Token: 0x040001E6 RID: 486
			internal float x;

			// Token: 0x040001E7 RID: 487
			internal float y;

			// Token: 0x040001E8 RID: 488
			internal UnsafeNativeMethods.INTERACTION_CONTEXT_OUTPUT_UNION arguments;
		}

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x0600011F RID: 287
		internal delegate void INTERACTION_CONTEXT_OUTPUT_CALLBACK(IntPtr clientData, ref UnsafeNativeMethods.INTERACTION_CONTEXT_OUTPUT output);
	}
}

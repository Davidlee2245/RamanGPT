using System;
using System.Windows.Input;

namespace System.Windows
{
	// Token: 0x02000105 RID: 261
	public interface IInputElement
	{
		// Token: 0x06000D07 RID: 3335
		void RaiseEvent(RoutedEventArgs e);

		// Token: 0x06000D08 RID: 3336
		void AddHandler(RoutedEvent routedEvent, Delegate handler);

		// Token: 0x06000D09 RID: 3337
		void RemoveHandler(RoutedEvent routedEvent, Delegate handler);

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000D0A RID: 3338
		bool IsMouseOver { get; }

		// Token: 0x14000128 RID: 296
		// (add) Token: 0x06000D0B RID: 3339
		// (remove) Token: 0x06000D0C RID: 3340
		event MouseButtonEventHandler PreviewMouseLeftButtonDown;

		// Token: 0x14000129 RID: 297
		// (add) Token: 0x06000D0D RID: 3341
		// (remove) Token: 0x06000D0E RID: 3342
		event MouseButtonEventHandler MouseLeftButtonDown;

		// Token: 0x1400012A RID: 298
		// (add) Token: 0x06000D0F RID: 3343
		// (remove) Token: 0x06000D10 RID: 3344
		event MouseButtonEventHandler PreviewMouseLeftButtonUp;

		// Token: 0x1400012B RID: 299
		// (add) Token: 0x06000D11 RID: 3345
		// (remove) Token: 0x06000D12 RID: 3346
		event MouseButtonEventHandler MouseLeftButtonUp;

		// Token: 0x1400012C RID: 300
		// (add) Token: 0x06000D13 RID: 3347
		// (remove) Token: 0x06000D14 RID: 3348
		event MouseButtonEventHandler PreviewMouseRightButtonDown;

		// Token: 0x1400012D RID: 301
		// (add) Token: 0x06000D15 RID: 3349
		// (remove) Token: 0x06000D16 RID: 3350
		event MouseButtonEventHandler MouseRightButtonDown;

		// Token: 0x1400012E RID: 302
		// (add) Token: 0x06000D17 RID: 3351
		// (remove) Token: 0x06000D18 RID: 3352
		event MouseButtonEventHandler PreviewMouseRightButtonUp;

		// Token: 0x1400012F RID: 303
		// (add) Token: 0x06000D19 RID: 3353
		// (remove) Token: 0x06000D1A RID: 3354
		event MouseButtonEventHandler MouseRightButtonUp;

		// Token: 0x14000130 RID: 304
		// (add) Token: 0x06000D1B RID: 3355
		// (remove) Token: 0x06000D1C RID: 3356
		event MouseEventHandler PreviewMouseMove;

		// Token: 0x14000131 RID: 305
		// (add) Token: 0x06000D1D RID: 3357
		// (remove) Token: 0x06000D1E RID: 3358
		event MouseEventHandler MouseMove;

		// Token: 0x14000132 RID: 306
		// (add) Token: 0x06000D1F RID: 3359
		// (remove) Token: 0x06000D20 RID: 3360
		event MouseWheelEventHandler PreviewMouseWheel;

		// Token: 0x14000133 RID: 307
		// (add) Token: 0x06000D21 RID: 3361
		// (remove) Token: 0x06000D22 RID: 3362
		event MouseWheelEventHandler MouseWheel;

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000D23 RID: 3363
		bool IsMouseDirectlyOver { get; }

		// Token: 0x14000134 RID: 308
		// (add) Token: 0x06000D24 RID: 3364
		// (remove) Token: 0x06000D25 RID: 3365
		event MouseEventHandler MouseEnter;

		// Token: 0x14000135 RID: 309
		// (add) Token: 0x06000D26 RID: 3366
		// (remove) Token: 0x06000D27 RID: 3367
		event MouseEventHandler MouseLeave;

		// Token: 0x14000136 RID: 310
		// (add) Token: 0x06000D28 RID: 3368
		// (remove) Token: 0x06000D29 RID: 3369
		event MouseEventHandler GotMouseCapture;

		// Token: 0x14000137 RID: 311
		// (add) Token: 0x06000D2A RID: 3370
		// (remove) Token: 0x06000D2B RID: 3371
		event MouseEventHandler LostMouseCapture;

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000D2C RID: 3372
		bool IsMouseCaptured { get; }

		// Token: 0x06000D2D RID: 3373
		bool CaptureMouse();

		// Token: 0x06000D2E RID: 3374
		void ReleaseMouseCapture();

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000D2F RID: 3375
		bool IsStylusOver { get; }

		// Token: 0x14000138 RID: 312
		// (add) Token: 0x06000D30 RID: 3376
		// (remove) Token: 0x06000D31 RID: 3377
		event StylusDownEventHandler PreviewStylusDown;

		// Token: 0x14000139 RID: 313
		// (add) Token: 0x06000D32 RID: 3378
		// (remove) Token: 0x06000D33 RID: 3379
		event StylusDownEventHandler StylusDown;

		// Token: 0x1400013A RID: 314
		// (add) Token: 0x06000D34 RID: 3380
		// (remove) Token: 0x06000D35 RID: 3381
		event StylusEventHandler PreviewStylusUp;

		// Token: 0x1400013B RID: 315
		// (add) Token: 0x06000D36 RID: 3382
		// (remove) Token: 0x06000D37 RID: 3383
		event StylusEventHandler StylusUp;

		// Token: 0x1400013C RID: 316
		// (add) Token: 0x06000D38 RID: 3384
		// (remove) Token: 0x06000D39 RID: 3385
		event StylusEventHandler PreviewStylusMove;

		// Token: 0x1400013D RID: 317
		// (add) Token: 0x06000D3A RID: 3386
		// (remove) Token: 0x06000D3B RID: 3387
		event StylusEventHandler StylusMove;

		// Token: 0x1400013E RID: 318
		// (add) Token: 0x06000D3C RID: 3388
		// (remove) Token: 0x06000D3D RID: 3389
		event StylusEventHandler PreviewStylusInAirMove;

		// Token: 0x1400013F RID: 319
		// (add) Token: 0x06000D3E RID: 3390
		// (remove) Token: 0x06000D3F RID: 3391
		event StylusEventHandler StylusInAirMove;

		// Token: 0x14000140 RID: 320
		// (add) Token: 0x06000D40 RID: 3392
		// (remove) Token: 0x06000D41 RID: 3393
		event StylusEventHandler StylusEnter;

		// Token: 0x14000141 RID: 321
		// (add) Token: 0x06000D42 RID: 3394
		// (remove) Token: 0x06000D43 RID: 3395
		event StylusEventHandler StylusLeave;

		// Token: 0x14000142 RID: 322
		// (add) Token: 0x06000D44 RID: 3396
		// (remove) Token: 0x06000D45 RID: 3397
		event StylusEventHandler PreviewStylusInRange;

		// Token: 0x14000143 RID: 323
		// (add) Token: 0x06000D46 RID: 3398
		// (remove) Token: 0x06000D47 RID: 3399
		event StylusEventHandler StylusInRange;

		// Token: 0x14000144 RID: 324
		// (add) Token: 0x06000D48 RID: 3400
		// (remove) Token: 0x06000D49 RID: 3401
		event StylusEventHandler PreviewStylusOutOfRange;

		// Token: 0x14000145 RID: 325
		// (add) Token: 0x06000D4A RID: 3402
		// (remove) Token: 0x06000D4B RID: 3403
		event StylusEventHandler StylusOutOfRange;

		// Token: 0x14000146 RID: 326
		// (add) Token: 0x06000D4C RID: 3404
		// (remove) Token: 0x06000D4D RID: 3405
		event StylusSystemGestureEventHandler PreviewStylusSystemGesture;

		// Token: 0x14000147 RID: 327
		// (add) Token: 0x06000D4E RID: 3406
		// (remove) Token: 0x06000D4F RID: 3407
		event StylusSystemGestureEventHandler StylusSystemGesture;

		// Token: 0x14000148 RID: 328
		// (add) Token: 0x06000D50 RID: 3408
		// (remove) Token: 0x06000D51 RID: 3409
		event StylusButtonEventHandler StylusButtonDown;

		// Token: 0x14000149 RID: 329
		// (add) Token: 0x06000D52 RID: 3410
		// (remove) Token: 0x06000D53 RID: 3411
		event StylusButtonEventHandler PreviewStylusButtonDown;

		// Token: 0x1400014A RID: 330
		// (add) Token: 0x06000D54 RID: 3412
		// (remove) Token: 0x06000D55 RID: 3413
		event StylusButtonEventHandler PreviewStylusButtonUp;

		// Token: 0x1400014B RID: 331
		// (add) Token: 0x06000D56 RID: 3414
		// (remove) Token: 0x06000D57 RID: 3415
		event StylusButtonEventHandler StylusButtonUp;

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000D58 RID: 3416
		bool IsStylusDirectlyOver { get; }

		// Token: 0x1400014C RID: 332
		// (add) Token: 0x06000D59 RID: 3417
		// (remove) Token: 0x06000D5A RID: 3418
		event StylusEventHandler GotStylusCapture;

		// Token: 0x1400014D RID: 333
		// (add) Token: 0x06000D5B RID: 3419
		// (remove) Token: 0x06000D5C RID: 3420
		event StylusEventHandler LostStylusCapture;

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000D5D RID: 3421
		bool IsStylusCaptured { get; }

		// Token: 0x06000D5E RID: 3422
		bool CaptureStylus();

		// Token: 0x06000D5F RID: 3423
		void ReleaseStylusCapture();

		// Token: 0x1400014E RID: 334
		// (add) Token: 0x06000D60 RID: 3424
		// (remove) Token: 0x06000D61 RID: 3425
		event KeyEventHandler PreviewKeyDown;

		// Token: 0x1400014F RID: 335
		// (add) Token: 0x06000D62 RID: 3426
		// (remove) Token: 0x06000D63 RID: 3427
		event KeyEventHandler KeyDown;

		// Token: 0x14000150 RID: 336
		// (add) Token: 0x06000D64 RID: 3428
		// (remove) Token: 0x06000D65 RID: 3429
		event KeyEventHandler PreviewKeyUp;

		// Token: 0x14000151 RID: 337
		// (add) Token: 0x06000D66 RID: 3430
		// (remove) Token: 0x06000D67 RID: 3431
		event KeyEventHandler KeyUp;

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000D68 RID: 3432
		bool IsKeyboardFocusWithin { get; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000D69 RID: 3433
		bool IsKeyboardFocused { get; }

		// Token: 0x06000D6A RID: 3434
		bool Focus();

		// Token: 0x14000152 RID: 338
		// (add) Token: 0x06000D6B RID: 3435
		// (remove) Token: 0x06000D6C RID: 3436
		event KeyboardFocusChangedEventHandler PreviewGotKeyboardFocus;

		// Token: 0x14000153 RID: 339
		// (add) Token: 0x06000D6D RID: 3437
		// (remove) Token: 0x06000D6E RID: 3438
		event KeyboardFocusChangedEventHandler GotKeyboardFocus;

		// Token: 0x14000154 RID: 340
		// (add) Token: 0x06000D6F RID: 3439
		// (remove) Token: 0x06000D70 RID: 3440
		event KeyboardFocusChangedEventHandler PreviewLostKeyboardFocus;

		// Token: 0x14000155 RID: 341
		// (add) Token: 0x06000D71 RID: 3441
		// (remove) Token: 0x06000D72 RID: 3442
		event KeyboardFocusChangedEventHandler LostKeyboardFocus;

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000D73 RID: 3443
		bool IsEnabled { get; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000D74 RID: 3444
		// (set) Token: 0x06000D75 RID: 3445
		bool Focusable { get; set; }

		// Token: 0x14000156 RID: 342
		// (add) Token: 0x06000D76 RID: 3446
		// (remove) Token: 0x06000D77 RID: 3447
		event TextCompositionEventHandler PreviewTextInput;

		// Token: 0x14000157 RID: 343
		// (add) Token: 0x06000D78 RID: 3448
		// (remove) Token: 0x06000D79 RID: 3449
		event TextCompositionEventHandler TextInput;
	}
}

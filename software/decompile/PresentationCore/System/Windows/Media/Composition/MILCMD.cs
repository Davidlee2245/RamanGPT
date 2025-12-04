using System;

namespace System.Windows.Media.Composition
{
	// Token: 0x0200058C RID: 1420
	internal enum MILCMD
	{
		// Token: 0x040024D5 RID: 9429
		MilCmdInvalid,
		// Token: 0x040024D6 RID: 9430
		MilCmdTransportSyncFlush,
		// Token: 0x040024D7 RID: 9431
		MilCmdTransportDestroyResourcesOnChannel,
		// Token: 0x040024D8 RID: 9432
		MilCmdPartitionRegisterForNotifications,
		// Token: 0x040024D9 RID: 9433
		MilCmdChannelRequestTier,
		// Token: 0x040024DA RID: 9434
		MilCmdPartitionSetVBlankSyncMode,
		// Token: 0x040024DB RID: 9435
		MilCmdPartitionNotifyPresent,
		// Token: 0x040024DC RID: 9436
		MilCmdChannelCreateResource,
		// Token: 0x040024DD RID: 9437
		MilCmdChannelDeleteResource,
		// Token: 0x040024DE RID: 9438
		MilCmdChannelDuplicateHandle,
		// Token: 0x040024DF RID: 9439
		MilCmdD3DImage,
		// Token: 0x040024E0 RID: 9440
		MilCmdD3DImagePresent,
		// Token: 0x040024E1 RID: 9441
		MilCmdBitmapSource,
		// Token: 0x040024E2 RID: 9442
		MilCmdBitmapInvalidate,
		// Token: 0x040024E3 RID: 9443
		MilCmdDoubleResource,
		// Token: 0x040024E4 RID: 9444
		MilCmdColorResource,
		// Token: 0x040024E5 RID: 9445
		MilCmdPointResource,
		// Token: 0x040024E6 RID: 9446
		MilCmdRectResource,
		// Token: 0x040024E7 RID: 9447
		MilCmdSizeResource,
		// Token: 0x040024E8 RID: 9448
		MilCmdMatrixResource,
		// Token: 0x040024E9 RID: 9449
		MilCmdPoint3DResource,
		// Token: 0x040024EA RID: 9450
		MilCmdVector3DResource,
		// Token: 0x040024EB RID: 9451
		MilCmdQuaternionResource,
		// Token: 0x040024EC RID: 9452
		MilCmdMediaPlayer,
		// Token: 0x040024ED RID: 9453
		MilCmdRenderData,
		// Token: 0x040024EE RID: 9454
		MilCmdEtwEventResource,
		// Token: 0x040024EF RID: 9455
		MilCmdVisualCreate,
		// Token: 0x040024F0 RID: 9456
		MilCmdVisualSetOffset,
		// Token: 0x040024F1 RID: 9457
		MilCmdVisualSetTransform,
		// Token: 0x040024F2 RID: 9458
		MilCmdVisualSetEffect,
		// Token: 0x040024F3 RID: 9459
		MilCmdVisualSetCacheMode,
		// Token: 0x040024F4 RID: 9460
		MilCmdVisualSetClip,
		// Token: 0x040024F5 RID: 9461
		MilCmdVisualSetAlpha,
		// Token: 0x040024F6 RID: 9462
		MilCmdVisualSetRenderOptions,
		// Token: 0x040024F7 RID: 9463
		MilCmdVisualSetContent,
		// Token: 0x040024F8 RID: 9464
		MilCmdVisualSetAlphaMask,
		// Token: 0x040024F9 RID: 9465
		MilCmdVisualRemoveAllChildren,
		// Token: 0x040024FA RID: 9466
		MilCmdVisualRemoveChild,
		// Token: 0x040024FB RID: 9467
		MilCmdVisualInsertChildAt,
		// Token: 0x040024FC RID: 9468
		MilCmdVisualSetGuidelineCollection,
		// Token: 0x040024FD RID: 9469
		MilCmdVisualSetScrollableAreaClip,
		// Token: 0x040024FE RID: 9470
		MilCmdViewport3DVisualSetCamera,
		// Token: 0x040024FF RID: 9471
		MilCmdViewport3DVisualSetViewport,
		// Token: 0x04002500 RID: 9472
		MilCmdViewport3DVisualSet3DChild,
		// Token: 0x04002501 RID: 9473
		MilCmdVisual3DSetContent,
		// Token: 0x04002502 RID: 9474
		MilCmdVisual3DSetTransform,
		// Token: 0x04002503 RID: 9475
		MilCmdVisual3DRemoveAllChildren,
		// Token: 0x04002504 RID: 9476
		MilCmdVisual3DRemoveChild,
		// Token: 0x04002505 RID: 9477
		MilCmdVisual3DInsertChildAt,
		// Token: 0x04002506 RID: 9478
		MilCmdHwndTargetCreate,
		// Token: 0x04002507 RID: 9479
		MilCmdHwndTargetSuppressLayered,
		// Token: 0x04002508 RID: 9480
		MilCmdTargetUpdateWindowSettings,
		// Token: 0x04002509 RID: 9481
		MilCmdGenericTargetCreate,
		// Token: 0x0400250A RID: 9482
		MilCmdTargetSetRoot,
		// Token: 0x0400250B RID: 9483
		MilCmdTargetSetClearColor,
		// Token: 0x0400250C RID: 9484
		MilCmdTargetInvalidate,
		// Token: 0x0400250D RID: 9485
		MilCmdTargetSetFlags,
		// Token: 0x0400250E RID: 9486
		MilCmdHwndTargetDpiChanged,
		// Token: 0x0400250F RID: 9487
		MilCmdGlyphRunCreate,
		// Token: 0x04002510 RID: 9488
		MilCmdDoubleBufferedBitmap,
		// Token: 0x04002511 RID: 9489
		MilCmdDoubleBufferedBitmapCopyForward,
		// Token: 0x04002512 RID: 9490
		MilCmdPartitionNotifyPolicyChangeForNonInteractiveMode,
		// Token: 0x04002513 RID: 9491
		MilDrawLine,
		// Token: 0x04002514 RID: 9492
		MilDrawLineAnimate,
		// Token: 0x04002515 RID: 9493
		MilDrawRectangle,
		// Token: 0x04002516 RID: 9494
		MilDrawRectangleAnimate,
		// Token: 0x04002517 RID: 9495
		MilDrawRoundedRectangle,
		// Token: 0x04002518 RID: 9496
		MilDrawRoundedRectangleAnimate,
		// Token: 0x04002519 RID: 9497
		MilDrawEllipse,
		// Token: 0x0400251A RID: 9498
		MilDrawEllipseAnimate,
		// Token: 0x0400251B RID: 9499
		MilDrawGeometry,
		// Token: 0x0400251C RID: 9500
		MilDrawImage,
		// Token: 0x0400251D RID: 9501
		MilDrawImageAnimate,
		// Token: 0x0400251E RID: 9502
		MilDrawGlyphRun,
		// Token: 0x0400251F RID: 9503
		MilDrawDrawing,
		// Token: 0x04002520 RID: 9504
		MilDrawVideo,
		// Token: 0x04002521 RID: 9505
		MilDrawVideoAnimate,
		// Token: 0x04002522 RID: 9506
		MilPushClip,
		// Token: 0x04002523 RID: 9507
		MilPushOpacityMask,
		// Token: 0x04002524 RID: 9508
		MilPushOpacity,
		// Token: 0x04002525 RID: 9509
		MilPushOpacityAnimate,
		// Token: 0x04002526 RID: 9510
		MilPushTransform,
		// Token: 0x04002527 RID: 9511
		MilPushGuidelineSet,
		// Token: 0x04002528 RID: 9512
		MilPushGuidelineY1,
		// Token: 0x04002529 RID: 9513
		MilPushGuidelineY2,
		// Token: 0x0400252A RID: 9514
		MilPushEffect,
		// Token: 0x0400252B RID: 9515
		MilPop,
		// Token: 0x0400252C RID: 9516
		MilCmdAxisAngleRotation3D,
		// Token: 0x0400252D RID: 9517
		MilCmdQuaternionRotation3D,
		// Token: 0x0400252E RID: 9518
		MilCmdPerspectiveCamera,
		// Token: 0x0400252F RID: 9519
		MilCmdOrthographicCamera,
		// Token: 0x04002530 RID: 9520
		MilCmdMatrixCamera,
		// Token: 0x04002531 RID: 9521
		MilCmdModel3DGroup,
		// Token: 0x04002532 RID: 9522
		MilCmdAmbientLight,
		// Token: 0x04002533 RID: 9523
		MilCmdDirectionalLight,
		// Token: 0x04002534 RID: 9524
		MilCmdPointLight,
		// Token: 0x04002535 RID: 9525
		MilCmdSpotLight,
		// Token: 0x04002536 RID: 9526
		MilCmdGeometryModel3D,
		// Token: 0x04002537 RID: 9527
		MilCmdMeshGeometry3D,
		// Token: 0x04002538 RID: 9528
		MilCmdMaterialGroup,
		// Token: 0x04002539 RID: 9529
		MilCmdDiffuseMaterial,
		// Token: 0x0400253A RID: 9530
		MilCmdSpecularMaterial,
		// Token: 0x0400253B RID: 9531
		MilCmdEmissiveMaterial,
		// Token: 0x0400253C RID: 9532
		MilCmdTransform3DGroup,
		// Token: 0x0400253D RID: 9533
		MilCmdTranslateTransform3D,
		// Token: 0x0400253E RID: 9534
		MilCmdScaleTransform3D,
		// Token: 0x0400253F RID: 9535
		MilCmdRotateTransform3D,
		// Token: 0x04002540 RID: 9536
		MilCmdMatrixTransform3D,
		// Token: 0x04002541 RID: 9537
		MilCmdPixelShader,
		// Token: 0x04002542 RID: 9538
		MilCmdImplicitInputBrush,
		// Token: 0x04002543 RID: 9539
		MilCmdBlurEffect,
		// Token: 0x04002544 RID: 9540
		MilCmdDropShadowEffect,
		// Token: 0x04002545 RID: 9541
		MilCmdShaderEffect,
		// Token: 0x04002546 RID: 9542
		MilCmdDrawingImage,
		// Token: 0x04002547 RID: 9543
		MilCmdTransformGroup,
		// Token: 0x04002548 RID: 9544
		MilCmdTranslateTransform,
		// Token: 0x04002549 RID: 9545
		MilCmdScaleTransform,
		// Token: 0x0400254A RID: 9546
		MilCmdSkewTransform,
		// Token: 0x0400254B RID: 9547
		MilCmdRotateTransform,
		// Token: 0x0400254C RID: 9548
		MilCmdMatrixTransform,
		// Token: 0x0400254D RID: 9549
		MilCmdLineGeometry,
		// Token: 0x0400254E RID: 9550
		MilCmdRectangleGeometry,
		// Token: 0x0400254F RID: 9551
		MilCmdEllipseGeometry,
		// Token: 0x04002550 RID: 9552
		MilCmdGeometryGroup,
		// Token: 0x04002551 RID: 9553
		MilCmdCombinedGeometry,
		// Token: 0x04002552 RID: 9554
		MilCmdPathGeometry,
		// Token: 0x04002553 RID: 9555
		MilCmdSolidColorBrush,
		// Token: 0x04002554 RID: 9556
		MilCmdLinearGradientBrush,
		// Token: 0x04002555 RID: 9557
		MilCmdRadialGradientBrush,
		// Token: 0x04002556 RID: 9558
		MilCmdImageBrush,
		// Token: 0x04002557 RID: 9559
		MilCmdDrawingBrush,
		// Token: 0x04002558 RID: 9560
		MilCmdVisualBrush,
		// Token: 0x04002559 RID: 9561
		MilCmdBitmapCacheBrush,
		// Token: 0x0400255A RID: 9562
		MilCmdDashStyle,
		// Token: 0x0400255B RID: 9563
		MilCmdPen,
		// Token: 0x0400255C RID: 9564
		MilCmdGeometryDrawing,
		// Token: 0x0400255D RID: 9565
		MilCmdGlyphRunDrawing,
		// Token: 0x0400255E RID: 9566
		MilCmdImageDrawing,
		// Token: 0x0400255F RID: 9567
		MilCmdVideoDrawing,
		// Token: 0x04002560 RID: 9568
		MilCmdDrawingGroup,
		// Token: 0x04002561 RID: 9569
		MilCmdGuidelineSet,
		// Token: 0x04002562 RID: 9570
		MilCmdBitmapCache
	}
}

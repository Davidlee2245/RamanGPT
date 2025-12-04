using System;

namespace MS.Internal
{
	// Token: 0x02000091 RID: 145
	internal enum MILPropIDs : uint
	{
		// Token: 0x040002C7 RID: 711
		MILPropertyItemIdInvalid,
		// Token: 0x040002C8 RID: 712
		MILPropertyItemIdNewSubfileType = 254U,
		// Token: 0x040002C9 RID: 713
		MILPropertyItemIdSubfileType,
		// Token: 0x040002CA RID: 714
		MILPropertyItemIdImageWidth,
		// Token: 0x040002CB RID: 715
		MILPropertyItemIdImageHeight,
		// Token: 0x040002CC RID: 716
		MILPropertyItemIdBitsPerSample,
		// Token: 0x040002CD RID: 717
		MILPropertyItemIdCompression,
		// Token: 0x040002CE RID: 718
		MILPropertyItemIdPhotometricInterp = 262U,
		// Token: 0x040002CF RID: 719
		MILPropertyItemIdThreshHolding,
		// Token: 0x040002D0 RID: 720
		MILPropertyItemIdCellWidth,
		// Token: 0x040002D1 RID: 721
		MILPropertyItemIdCellHeight,
		// Token: 0x040002D2 RID: 722
		MILPropertyItemIdFillOrder,
		// Token: 0x040002D3 RID: 723
		MILPropertyItemIdDocumentName = 269U,
		// Token: 0x040002D4 RID: 724
		MILPropertyItemIdImageDescription,
		// Token: 0x040002D5 RID: 725
		MILPropertyItemIdEquipMake,
		// Token: 0x040002D6 RID: 726
		MILPropertyItemIdEquipModel,
		// Token: 0x040002D7 RID: 727
		MILPropertyItemIdStripOffsets,
		// Token: 0x040002D8 RID: 728
		MILPropertyItemIdOrientation,
		// Token: 0x040002D9 RID: 729
		MILPropertyItemIdSamplesPerPixel = 277U,
		// Token: 0x040002DA RID: 730
		MILPropertyItemIdRowsPerStrip,
		// Token: 0x040002DB RID: 731
		MILPropertyItemIdStripBytesCount,
		// Token: 0x040002DC RID: 732
		MILPropertyItemIdMinSampleValue,
		// Token: 0x040002DD RID: 733
		MILPropertyItemIdMaxSampleValue,
		// Token: 0x040002DE RID: 734
		MILPropertyItemIdXResolution,
		// Token: 0x040002DF RID: 735
		MILPropertyItemIdYResolution,
		// Token: 0x040002E0 RID: 736
		MILPropertyItemIdPlanarConfig,
		// Token: 0x040002E1 RID: 737
		MILPropertyItemIdPageName,
		// Token: 0x040002E2 RID: 738
		MILPropertyItemIdXPosition,
		// Token: 0x040002E3 RID: 739
		MILPropertyItemIdYPosition,
		// Token: 0x040002E4 RID: 740
		MILPropertyItemIdFreeOffset,
		// Token: 0x040002E5 RID: 741
		MILPropertyItemIdFreeByteCounts,
		// Token: 0x040002E6 RID: 742
		MILPropertyItemIdGrayResponseUnit,
		// Token: 0x040002E7 RID: 743
		MILPropertyItemIdGrayResponseCurve,
		// Token: 0x040002E8 RID: 744
		MILPropertyItemIdT4Option,
		// Token: 0x040002E9 RID: 745
		MILPropertyItemIdT6Option,
		// Token: 0x040002EA RID: 746
		MILPropertyItemIdResolutionUnit = 296U,
		// Token: 0x040002EB RID: 747
		MILPropertyItemIdPageNumber,
		// Token: 0x040002EC RID: 748
		MILPropertyItemIdTransferFuncition = 301U,
		// Token: 0x040002ED RID: 749
		MILPropertyItemIdSoftwareUsed = 305U,
		// Token: 0x040002EE RID: 750
		MILPropertyItemIdDateTime,
		// Token: 0x040002EF RID: 751
		MILPropertyItemIdArtist = 315U,
		// Token: 0x040002F0 RID: 752
		MILPropertyItemIdHostComputer,
		// Token: 0x040002F1 RID: 753
		MILPropertyItemIdPredictor,
		// Token: 0x040002F2 RID: 754
		MILPropertyItemIdWhitePoint,
		// Token: 0x040002F3 RID: 755
		MILPropertyItemIdPrimaryChromaticities,
		// Token: 0x040002F4 RID: 756
		MILPropertyItemIdColorMap,
		// Token: 0x040002F5 RID: 757
		MILPropertyItemIdHalftoneHints,
		// Token: 0x040002F6 RID: 758
		MILPropertyItemIdTileWidth,
		// Token: 0x040002F7 RID: 759
		MILPropertyItemIdTileLength,
		// Token: 0x040002F8 RID: 760
		MILPropertyItemIdTileOffset,
		// Token: 0x040002F9 RID: 761
		MILPropertyItemIdTileByteCounts,
		// Token: 0x040002FA RID: 762
		MILPropertyItemIdInkSet = 332U,
		// Token: 0x040002FB RID: 763
		MILPropertyItemIdInkNames,
		// Token: 0x040002FC RID: 764
		MILPropertyItemIdNumberOfInks,
		// Token: 0x040002FD RID: 765
		MILPropertyItemIdDotRange = 336U,
		// Token: 0x040002FE RID: 766
		MILPropertyItemIdTargetPrinter,
		// Token: 0x040002FF RID: 767
		MILPropertyItemIdExtraSamples,
		// Token: 0x04000300 RID: 768
		MILPropertyItemIdSampleFormat,
		// Token: 0x04000301 RID: 769
		MILPropertyItemIdSMinSampleValue,
		// Token: 0x04000302 RID: 770
		MILPropertyItemIdSMaxSampleValue,
		// Token: 0x04000303 RID: 771
		MILPropertyItemIdTransferRange,
		// Token: 0x04000304 RID: 772
		MILPropertyItemIdScreenWidth,
		// Token: 0x04000305 RID: 773
		MILPropertyItemIdScreenHeight,
		// Token: 0x04000306 RID: 774
		MILPropertyItemIdJPEGProc = 512U,
		// Token: 0x04000307 RID: 775
		MILPropertyItemIdJPEGInterFormat,
		// Token: 0x04000308 RID: 776
		MILPropertyItemIdJPEGInterLength,
		// Token: 0x04000309 RID: 777
		MILPropertyItemIdJPEGRestartInterval,
		// Token: 0x0400030A RID: 778
		MILPropertyItemIdJPEGLosslessPredictors = 517U,
		// Token: 0x0400030B RID: 779
		MILPropertyItemIdJPEGPointTransforms,
		// Token: 0x0400030C RID: 780
		MILPropertyItemIdJPEGQTables,
		// Token: 0x0400030D RID: 781
		MILPropertyItemIdJPEGDCTables,
		// Token: 0x0400030E RID: 782
		MILPropertyItemIdJPEGACTables,
		// Token: 0x0400030F RID: 783
		MILPropertyItemIdYCbCrCoefficients = 529U,
		// Token: 0x04000310 RID: 784
		MILPropertyItemIdYCbCrSubsampling,
		// Token: 0x04000311 RID: 785
		MILPropertyItemIdYCbCrPositioning,
		// Token: 0x04000312 RID: 786
		MILPropertyItemIdREFBlackWhite,
		// Token: 0x04000313 RID: 787
		MILPropertyItemIdInterlaced,
		// Token: 0x04000314 RID: 788
		MILPropertyItemIdGamma = 769U,
		// Token: 0x04000315 RID: 789
		MILPropertyItemIdICCProfileDescriptor,
		// Token: 0x04000316 RID: 790
		MILPropertyItemIdSRGBRenderingIntent,
		// Token: 0x04000317 RID: 791
		MILPropertyItemIdICCProfile = 34675U,
		// Token: 0x04000318 RID: 792
		MILPropertyItemIdImageTitle = 800U,
		// Token: 0x04000319 RID: 793
		MILPropertyItemIdCopyright = 33432U,
		// Token: 0x0400031A RID: 794
		MILPropertyItemIdResolutionXUnit = 20481U,
		// Token: 0x0400031B RID: 795
		MILPropertyItemIdResolutionYUnit,
		// Token: 0x0400031C RID: 796
		MILPropertyItemIdResolutionXLengthUnit,
		// Token: 0x0400031D RID: 797
		MILPropertyItemIdResolutionYLengthUnit,
		// Token: 0x0400031E RID: 798
		MILPropertyItemIdPrintFlags,
		// Token: 0x0400031F RID: 799
		MILPropertyItemIdPrintFlagsVersion,
		// Token: 0x04000320 RID: 800
		MILPropertyItemIdPrintFlagsCrop,
		// Token: 0x04000321 RID: 801
		MILPropertyItemIdPrintFlagsBleedWidth,
		// Token: 0x04000322 RID: 802
		MILPropertyItemIdPrintFlagsBleedWidthScale,
		// Token: 0x04000323 RID: 803
		MILPropertyItemIdHalftoneLPI,
		// Token: 0x04000324 RID: 804
		MILPropertyItemIdHalftoneLPIUnit,
		// Token: 0x04000325 RID: 805
		MILPropertyItemIdHalftoneDegree,
		// Token: 0x04000326 RID: 806
		MILPropertyItemIdHalftoneShape,
		// Token: 0x04000327 RID: 807
		MILPropertyItemIdHalftoneMisc,
		// Token: 0x04000328 RID: 808
		MILPropertyItemIdHalftoneScreen,
		// Token: 0x04000329 RID: 809
		MILPropertyItemIdJPEGQuality,
		// Token: 0x0400032A RID: 810
		MILPropertyItemIdGridSize,
		// Token: 0x0400032B RID: 811
		MILPropertyItemIdThumbnailFormat,
		// Token: 0x0400032C RID: 812
		MILPropertyItemIdThumbnailWidth,
		// Token: 0x0400032D RID: 813
		MILPropertyItemIdThumbnailHeight,
		// Token: 0x0400032E RID: 814
		MILPropertyItemIdThumbnailColorDepth,
		// Token: 0x0400032F RID: 815
		MILPropertyItemIdThumbnailPlanes,
		// Token: 0x04000330 RID: 816
		MILPropertyItemIdThumbnailRawBytes,
		// Token: 0x04000331 RID: 817
		MILPropertyItemIdThumbnailSize,
		// Token: 0x04000332 RID: 818
		MILPropertyItemIdThumbnailCompressedSize,
		// Token: 0x04000333 RID: 819
		MILPropertyItemIdColorTransferFunction,
		// Token: 0x04000334 RID: 820
		MILPropertyItemIdThumbnailData,
		// Token: 0x04000335 RID: 821
		MILPropertyItemIdThumbnailImageWidth = 20512U,
		// Token: 0x04000336 RID: 822
		MILPropertyItemIdThumbnailImageHeight,
		// Token: 0x04000337 RID: 823
		MILPropertyItemIdThumbnailBitsPerSample,
		// Token: 0x04000338 RID: 824
		MILPropertyItemIdThumbnailCompression,
		// Token: 0x04000339 RID: 825
		MILPropertyItemIdThumbnailPhotometricInterp,
		// Token: 0x0400033A RID: 826
		MILPropertyItemIdThumbnailImageDescription,
		// Token: 0x0400033B RID: 827
		MILPropertyItemIdThumbnailEquipMake,
		// Token: 0x0400033C RID: 828
		MILPropertyItemIdThumbnailEquipModel,
		// Token: 0x0400033D RID: 829
		MILPropertyItemIdThumbnailStripOffsets,
		// Token: 0x0400033E RID: 830
		MILPropertyItemIdThumbnailOrientation,
		// Token: 0x0400033F RID: 831
		MILPropertyItemIdThumbnailSamplesPerPixel,
		// Token: 0x04000340 RID: 832
		MILPropertyItemIdThumbnailRowsPerStrip,
		// Token: 0x04000341 RID: 833
		MILPropertyItemIdThumbnailStripBytesCount,
		// Token: 0x04000342 RID: 834
		MILPropertyItemIdThumbnailResolutionX,
		// Token: 0x04000343 RID: 835
		MILPropertyItemIdThumbnailResolutionY,
		// Token: 0x04000344 RID: 836
		MILPropertyItemIdThumbnailPlanarConfig,
		// Token: 0x04000345 RID: 837
		MILPropertyItemIdThumbnailResolutionUnit,
		// Token: 0x04000346 RID: 838
		MILPropertyItemIdThumbnailTransferFunction,
		// Token: 0x04000347 RID: 839
		MILPropertyItemIdThumbnailSoftwareUsed,
		// Token: 0x04000348 RID: 840
		MILPropertyItemIdThumbnailDateTime,
		// Token: 0x04000349 RID: 841
		MILPropertyItemIdThumbnailArtist,
		// Token: 0x0400034A RID: 842
		MILPropertyItemIdThumbnailWhitePoint,
		// Token: 0x0400034B RID: 843
		MILPropertyItemIdThumbnailPrimaryChromaticities,
		// Token: 0x0400034C RID: 844
		MILPropertyItemIdThumbnailYCbCrCoefficients,
		// Token: 0x0400034D RID: 845
		MILPropertyItemIdThumbnailYCbCrSubsampling,
		// Token: 0x0400034E RID: 846
		MILPropertyItemIdThumbnailYCbCrPositioning,
		// Token: 0x0400034F RID: 847
		MILPropertyItemIdThumbnailRefBlackWhite,
		// Token: 0x04000350 RID: 848
		MILPropertyItemIdThumbnailCopyRight,
		// Token: 0x04000351 RID: 849
		MILPropertyItemIdLuminanceTable = 20624U,
		// Token: 0x04000352 RID: 850
		MILPropertyItemIdChrominanceTable,
		// Token: 0x04000353 RID: 851
		MILPropertyItemIdFrameDelay = 20736U,
		// Token: 0x04000354 RID: 852
		MILPropertyItemIdLoopCount,
		// Token: 0x04000355 RID: 853
		MILPropertyItemIdGlobalPalette,
		// Token: 0x04000356 RID: 854
		MILPropertyItemIdIndexBackground,
		// Token: 0x04000357 RID: 855
		MILPropertyItemIdIndexTransparent,
		// Token: 0x04000358 RID: 856
		MILPropertyItemIdPixelUnit = 20752U,
		// Token: 0x04000359 RID: 857
		MILPropertyItemIdPixelPerUnitX,
		// Token: 0x0400035A RID: 858
		MILPropertyItemIdPixelPerUnitY,
		// Token: 0x0400035B RID: 859
		MILPropertyItemIdPaletteHistogram,
		// Token: 0x0400035C RID: 860
		MILPropertyItemIdExifIFD = 34665U,
		// Token: 0x0400035D RID: 861
		MILPropertyItemIdExifExposureTime = 33434U,
		// Token: 0x0400035E RID: 862
		MILPropertyItemIdExifFNumber = 33437U,
		// Token: 0x0400035F RID: 863
		MILPropertyItemIdExifExposureProg = 34850U,
		// Token: 0x04000360 RID: 864
		MILPropertyItemIdExifSpectralSense = 34852U,
		// Token: 0x04000361 RID: 865
		MILPropertyItemIdExifISOSpeed = 34855U,
		// Token: 0x04000362 RID: 866
		MILPropertyItemIdExifOECF,
		// Token: 0x04000363 RID: 867
		MILPropertyItemIdExifVer = 36864U,
		// Token: 0x04000364 RID: 868
		MILPropertyItemIdExifDTOrig = 36867U,
		// Token: 0x04000365 RID: 869
		MILPropertyItemIdExifDTDigitized,
		// Token: 0x04000366 RID: 870
		MILPropertyItemIdExifCompConfig = 37121U,
		// Token: 0x04000367 RID: 871
		MILPropertyItemIdExifCompBPP,
		// Token: 0x04000368 RID: 872
		MILPropertyItemIdExifShutterSpeed = 37377U,
		// Token: 0x04000369 RID: 873
		MILPropertyItemIdExifAperture,
		// Token: 0x0400036A RID: 874
		MILPropertyItemIdExifBrightness,
		// Token: 0x0400036B RID: 875
		MILPropertyItemIdExifExposureBias,
		// Token: 0x0400036C RID: 876
		MILPropertyItemIdExifMaxAperture,
		// Token: 0x0400036D RID: 877
		MILPropertyItemIdExifSubjectDist,
		// Token: 0x0400036E RID: 878
		MILPropertyItemIdExifMeteringMode,
		// Token: 0x0400036F RID: 879
		MILPropertyItemIdExifLightSource,
		// Token: 0x04000370 RID: 880
		MILPropertyItemIdExifFlash,
		// Token: 0x04000371 RID: 881
		MILPropertyItemIdExifFocalLength,
		// Token: 0x04000372 RID: 882
		MILPropertyItemIdExifMakerNote = 37500U,
		// Token: 0x04000373 RID: 883
		MILPropertyItemIdExifUserComment = 37510U,
		// Token: 0x04000374 RID: 884
		MILPropertyItemIdExifDTSubsec = 37520U,
		// Token: 0x04000375 RID: 885
		MILPropertyItemIdExifDTOrigSS,
		// Token: 0x04000376 RID: 886
		MILPropertyItemIdExifDTDigSS,
		// Token: 0x04000377 RID: 887
		MILPropertyItemIdExifFPXVer = 40960U,
		// Token: 0x04000378 RID: 888
		MILPropertyItemIdExifColorSpace,
		// Token: 0x04000379 RID: 889
		MILPropertyItemIdExifPixXDim,
		// Token: 0x0400037A RID: 890
		MILPropertyItemIdExifPixYDim,
		// Token: 0x0400037B RID: 891
		MILPropertyItemIdExifRelatedWav,
		// Token: 0x0400037C RID: 892
		MILPropertyItemIdExifInterop,
		// Token: 0x0400037D RID: 893
		MILPropertyItemIdExifFlashEnergy = 41483U,
		// Token: 0x0400037E RID: 894
		MILPropertyItemIdExifSpatialFR,
		// Token: 0x0400037F RID: 895
		MILPropertyItemIdExifFocalXRes = 41486U,
		// Token: 0x04000380 RID: 896
		MILPropertyItemIdExifFocalYRes,
		// Token: 0x04000381 RID: 897
		MILPropertyItemIdExifFocalResUnit,
		// Token: 0x04000382 RID: 898
		MILPropertyItemIdExifSubjectLoc = 41492U,
		// Token: 0x04000383 RID: 899
		MILPropertyItemIdExifExposureIndex,
		// Token: 0x04000384 RID: 900
		MILPropertyItemIdExifSensingMethod = 41495U,
		// Token: 0x04000385 RID: 901
		MILPropertyItemIdExifFileSource = 41728U,
		// Token: 0x04000386 RID: 902
		MILPropertyItemIdExifSceneType,
		// Token: 0x04000387 RID: 903
		MILPropertyItemIdExifCfaPattern,
		// Token: 0x04000388 RID: 904
		MILPropertyItemIdMax = 65535U
	}
}

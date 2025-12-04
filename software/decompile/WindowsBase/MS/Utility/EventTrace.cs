using System;
using Microsoft.Win32;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000027 RID: 39
	internal static class EventTrace
	{
		// Token: 0x060002B4 RID: 692 RVA: 0x0002A00A File Offset: 0x0002860A
		internal static void EasyTraceEvent(EventTrace.Keyword keywords, EventTrace.Event eventID)
		{
			if (EventTrace.IsEnabled(keywords, EventTrace.Level.Info))
			{
				EventTrace.EventProvider.TraceEvent(eventID, keywords, EventTrace.Level.Info);
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0002A023 File Offset: 0x00028623
		internal static void EasyTraceEvent(EventTrace.Keyword keywords, EventTrace.Level level, EventTrace.Event eventID)
		{
			if (EventTrace.IsEnabled(keywords, level))
			{
				EventTrace.EventProvider.TraceEvent(eventID, keywords, level);
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0002A03C File Offset: 0x0002863C
		internal static void EasyTraceEvent(EventTrace.Keyword keywords, EventTrace.Event eventID, object param1)
		{
			if (EventTrace.IsEnabled(keywords, EventTrace.Level.Info))
			{
				EventTrace.EventProvider.TraceEvent(eventID, keywords, EventTrace.Level.Info, param1);
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0002A056 File Offset: 0x00028656
		internal static void EasyTraceEvent(EventTrace.Keyword keywords, EventTrace.Level level, EventTrace.Event eventID, object param1)
		{
			if (EventTrace.IsEnabled(keywords, level))
			{
				EventTrace.EventProvider.TraceEvent(eventID, keywords, level, param1);
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0002A070 File Offset: 0x00028670
		internal static void EasyTraceEvent(EventTrace.Keyword keywords, EventTrace.Event eventID, object param1, object param2)
		{
			if (EventTrace.IsEnabled(keywords, EventTrace.Level.Info))
			{
				EventTrace.EventProvider.TraceEvent(eventID, keywords, EventTrace.Level.Info, new object[]
				{
					param1,
					param2
				});
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0002A097 File Offset: 0x00028697
		internal static void EasyTraceEvent(EventTrace.Keyword keywords, EventTrace.Level level, EventTrace.Event eventID, object param1, object param2)
		{
			if (EventTrace.IsEnabled(keywords, EventTrace.Level.Info))
			{
				EventTrace.EventProvider.TraceEvent(eventID, keywords, EventTrace.Level.Info, new object[]
				{
					param1,
					param2
				});
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0002A0BF File Offset: 0x000286BF
		internal static void EasyTraceEvent(EventTrace.Keyword keywords, EventTrace.Event eventID, object param1, object param2, object param3)
		{
			if (EventTrace.IsEnabled(keywords, EventTrace.Level.Info))
			{
				EventTrace.EventProvider.TraceEvent(eventID, keywords, EventTrace.Level.Info, new object[]
				{
					param1,
					param2,
					param3
				});
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0002A0EB File Offset: 0x000286EB
		internal static bool IsEnabled(EventTrace.Keyword flag, EventTrace.Level level)
		{
			return EventTrace.EventProvider.IsEnabled(flag, level);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0002A0FC File Offset: 0x000286FC
		static EventTrace()
		{
			Guid providerGuid = new Guid("E13B77A8-14B6-11DE-8069-001B212B5009");
			if (Environment.OSVersion.Version.Major < 6 || EventTrace.IsClassicETWRegistryEnabled())
			{
				EventTrace.EventProvider = new ClassicTraceProvider();
			}
			else
			{
				EventTrace.EventProvider = new ManifestTraceProvider();
			}
			EventTrace.EventProvider.Register(providerGuid);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0002A150 File Offset: 0x00028750
		private static bool IsClassicETWRegistryEnabled()
		{
			string keyName = "HKEY_CURRENT_USER\\Software\\Microsoft\\Avalon.Graphics\\";
			return object.Equals(1, Registry.GetValue(keyName, "ClassicETW", 0));
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0002A180 File Offset: 0x00028780
		internal static Guid GetGuidForEvent(EventTrace.Event arg)
		{
			if (arg <= EventTrace.Event.WClientParseXamlEnd)
			{
				if (arg <= EventTrace.Event.WClientFontCache)
				{
					switch (arg)
					{
					case EventTrace.Event.WClientCreateVisual:
						return new Guid(767479650, 20970, 18746, 141, 208, 75, 238, 28, 203, 232, 170);
					case EventTrace.Event.WClientAppCtor:
						return new Guid(4193274054U, 8209, 19722, 129, 42, 35, 164, 164, 216, 1, 245);
					case EventTrace.Event.WClientAppRun:
						return new Guid(145168854U, 60025, 19132, 151, 153, 56, 237, 237, 96, 33, 51);
					case EventTrace.Event.WClientString:
					case EventTrace.Event.WClientStringBegin:
					case EventTrace.Event.WClientStringEnd:
						return new Guid(1799094872U, 40411, 17785, 134, 96, 65, 195, 173, 162, 92, 52);
					case EventTrace.Event.WClientPropParentCheck:
						return new Guid(2199644679U, 23084, 17228, 142, 248, 126, 186, 65, 200, 129, 251);
					case EventTrace.Event.UpdateVisualStateStart:
					case EventTrace.Event.UpdateVisualStateEnd:
						return new Guid(128441699U, 46381, 20223, 172, 63, 36, 72, 218, 249, 116, 153);
					case EventTrace.Event.PerfElementIDName:
					case EventTrace.Event.PerfElementIDAssignment:
						return new Guid(2690701696U, 19480, 18771, 129, 223, 207, 223, 211, 69, 197, 202);
					default:
						if (arg == EventTrace.Event.WClientFontCache)
						{
							return new Guid(4080410886U, 47201, 18816, 154, 172, 177, 239, 11, 171, 117, 170);
						}
						break;
					}
				}
				else
				{
					switch (arg)
					{
					case EventTrace.Event.WClientInputMessage:
						return new Guid(1254595500, 32251, 17410, 169, 16, 253, 175, 225, 111, 41, 178);
					case EventTrace.Event.StylusEventQueued:
						return new Guid(1106039032U, 62886, 19118, 158, 133, 202, 236, 225, 25, 184, 83);
					case EventTrace.Event.TouchDownReported:
						return new Guid(2205864826U, 36079, 19468, 148, 74, 174, 59, 31, 28, 37, 87);
					case EventTrace.Event.TouchMoveReported:
						return new Guid(4252077631U, 21602, 16935, 166, 16, 117, 213, 191, 137, 103, 162);
					case EventTrace.Event.TouchUpReported:
						return new Guid(3266086307U, 57707, 19719, 144, 222, 30, 104, 99, 148, 184, 49);
					case EventTrace.Event.ManipulationReportFrame:
						return new Guid(3783643286U, 28345, 16830, 129, 244, 117, 217, 36, 66, 88, 114);
					case EventTrace.Event.ManipulationEventRaised:
						return new Guid(1375110635U, 45329, 16397, 179, 227, 70, 2, 47, 102, 168, 148);
					case EventTrace.Event.PenThreadPoolThreadAcquisition:
						return new Guid(1815239734, 19807, 17192, 177, 198, 225, 100, 121, 109, 254, 43);
					default:
						switch (arg)
						{
						case EventTrace.Event.CreateStickyNoteBegin:
						case EventTrace.Event.CreateStickyNoteEnd:
							return new Guid(3822845868U, 7826, 20296, 166, 90, 194, 144, 189, 95, 95, 21);
						case EventTrace.Event.DeleteTextNoteBegin:
						case EventTrace.Event.DeleteTextNoteEnd:
							return new Guid(1982243577U, 39521, 17315, 183, 204, 187, 132, 194, 73, 58, 167);
						case EventTrace.Event.DeleteInkNoteBegin:
						case EventTrace.Event.DeleteInkNoteEnd:
							return new Guid(3212716691U, 40298, 17726, 186, 219, 63, 143, 96, 7, 92, 242);
						case EventTrace.Event.CreateHighlightBegin:
						case EventTrace.Event.CreateHighlightEnd:
							return new Guid(3265654200U, 44147, 16879, 169, 67, 168, 164, 159, 162, 132, 177);
						case EventTrace.Event.ClearHighlightBegin:
						case EventTrace.Event.ClearHighlightEnd:
							return new Guid(3785724231U, 53901, 19551, 185, 128, 105, 27, 226, 253, 66, 8);
						case EventTrace.Event.LoadAnnotationsBegin:
						case EventTrace.Event.LoadAnnotationsEnd:
							return new Guid(3476695102U, 49156, 20093, 179, 185, 204, 155, 88, 42, 74, 95);
						case EventTrace.Event.AddAnnotationBegin:
						case EventTrace.Event.AddAnnotationEnd:
							return new Guid(2404069290U, 9430, 20194, 153, 53, 187, 248, 69, 247, 88, 162);
						case EventTrace.Event.DeleteAnnotationBegin:
						case EventTrace.Event.DeleteAnnotationEnd:
							return new Guid(1300439600U, 38186, 17508, 128, 175, 170, 178, 172, 134, 23, 3);
						case EventTrace.Event.GetAnnotationByIdBegin:
						case EventTrace.Event.GetAnnotationByIdEnd:
							return new Guid(1025996095U, 60298, 20085, 157, 91, 130, 251, 165, 92, 222, 209);
						case EventTrace.Event.GetAnnotationByLocBegin:
						case EventTrace.Event.GetAnnotationByLocEnd:
							return new Guid(1947877820U, 36557, 17361, 167, 241, 210, 250, 202, 115, 98, 239);
						case EventTrace.Event.GetAnnotationsBegin:
						case EventTrace.Event.GetAnnotationsEnd:
							return new Guid(3449774103U, 32356, 19553, 185, 237, 92, 47, 200, 196, 216, 73);
						case EventTrace.Event.SerializeAnnotationBegin:
						case EventTrace.Event.SerializeAnnotationEnd:
							return new Guid(21533259, 23530, 17385, 179, 237, 57, 156, 161, 59, 53, 235);
						case EventTrace.Event.DeserializeAnnotationBegin:
						case EventTrace.Event.DeserializeAnnotationEnd:
							return new Guid(775078485U, 55003, 19943, 158, 98, 149, 134, 55, 119, 120, 213);
						case EventTrace.Event.UpdateAnnotationWithSNCBegin:
						case EventTrace.Event.UpdateAnnotationWithSNCEnd:
							return new Guid(543033944, 15485, 18781, 179, 237, 24, 195, 251, 56, 146, 63);
						case EventTrace.Event.UpdateSNCWithAnnotationBegin:
						case EventTrace.Event.UpdateSNCWithAnnotationEnd:
							return new Guid(1505966030U, 40130, 19078, 155, 250, 6, 31, 233, 84, 8, 107);
						case EventTrace.Event.AnnotationTextChangedBegin:
						case EventTrace.Event.AnnotationTextChangedEnd:
							return new Guid(2344161977U, 14813, 16904, 173, 98, 190, 102, 254, 91, 123, 165);
						case EventTrace.Event.AnnotationInkChangedBegin:
						case EventTrace.Event.AnnotationInkChangedEnd:
							return new Guid(304669012U, 61809, 17006, 182, 114, 94, 225, 155, 117, 94, 223);
						case EventTrace.Event.AddAttachedSNBegin:
						case EventTrace.Event.AddAttachedSNEnd:
							return new Guid(2628149494U, 36220, 19088, 169, 47, 116, 72, 45, 156, 193, 207);
						case EventTrace.Event.RemoveAttachedSNBegin:
						case EventTrace.Event.RemoveAttachedSNEnd:
							return new Guid(2353818103U, 4485, 18143, 165, 245, 227, 26, 199, 233, 108, 7);
						case EventTrace.Event.AddAttachedHighlightBegin:
						case EventTrace.Event.AddAttachedHighlightEnd:
							return new Guid(1456655077, 24256, 17659, 152, 194, 69, 62, 135, 160, 135, 123);
						case EventTrace.Event.RemoveAttachedHighlightBegin:
						case EventTrace.Event.RemoveAttachedHighlightEnd:
							return new Guid(1283576976U, 36868, 18897, 135, 215, 40, 157, 83, 163, 20, 239);
						case EventTrace.Event.AddAttachedMHBegin:
						case EventTrace.Event.AddAttachedMHEnd:
							return new Guid(2124535112U, 51735, 51735, 161, 168, 241, 133, 125, 182, 48, 46);
						case EventTrace.Event.RemoveAttachedMHBegin:
						case EventTrace.Event.RemoveAttachedMHEnd:
							return new Guid(694974817U, 47477, 17675, 137, 117, 191, 134, 43, 108, 113, 89);
						default:
							switch (arg)
							{
							case EventTrace.Event.WClientParseBamlBegin:
							case EventTrace.Event.WClientParseBamlEnd:
								return new Guid(2317236981U, 14957, 17794, 134, 209, 89, 1, 71, 30, 187, 222);
							case EventTrace.Event.WClientParseXmlBegin:
							case EventTrace.Event.WClientParseXmlEnd:
								return new Guid(3213288895U, 16308, 17455, 163, 74, 178, 7, 163, 177, 156, 59);
							case EventTrace.Event.WClientParseFefCrInstBegin:
							case EventTrace.Event.WClientParseFefCrInstEnd:
								return new Guid(4149563745U, 27674, 18962, 130, 141, 132, 146, 167, 105, 154, 73);
							case EventTrace.Event.WClientParseInstVisTreeBegin:
							case EventTrace.Event.WClientParseInstVisTreeEnd:
								return new Guid(2831399360U, 22059, 17673, 190, 203, 160, 142, 72, 26, 114, 115);
							case EventTrace.Event.WClientParseRdrCrInstBegin:
							case EventTrace.Event.WClientParseRdrCrInstEnd:
								return new Guid(2343105820U, 1909, 19167, 158, 237, 177, 101, 76, 160, 136, 245);
							case EventTrace.Event.WClientParseRdrCrInFTypBegin:
							case EventTrace.Event.WClientParseRdrCrInFTypEnd:
								return new Guid(228679000U, 50087, 16606, 145, 19, 114, 219, 12, 74, 147, 81);
							case EventTrace.Event.WClientResourceFindBegin:
							case EventTrace.Event.WClientResourceFindEnd:
								return new Guid(579702997, 32281, 17536, 158, 86, 58, 242, 233, 15, 141, 166);
							case EventTrace.Event.WClientResourceCacheValue:
								return new Guid(992296493, 29349, 18590, 140, 101, 86, 193, 230, 200, 89, 181);
							case EventTrace.Event.WClientResourceCacheNull:
								return new Guid(2019993179, 12088, 17334, 171, 210, 223, 67, 59, 188, 160, 115);
							case EventTrace.Event.WClientResourceCacheMiss:
								return new Guid(69236063U, 54294, 20245, 147, 159, 62, 44, 211, 252, 234, 35);
							case EventTrace.Event.WClientResourceStock:
								return new Guid(116457188, 29405, 18434, 189, 61, 9, 133, 19, 159, 169, 26);
							case EventTrace.Event.WClientResourceBamlAssembly:
								return new Guid(434062195, 26240, 18948, 140, 119, 210, 246, 128, 156, 167, 3);
							case EventTrace.Event.WClientParseXamlBegin:
								return new Guid(828646778U, 51646, 19510, 157, 143, 9, 177, 138, 200, 128, 166);
							case EventTrace.Event.WClientParseXamlBamlInfo:
								return new Guid(12654544U, 33332, 20218, 172, 227, 115, 186, 28, 101, 95, 40);
							case EventTrace.Event.WClientParseXamlEnd:
								return new Guid(828646778U, 51646, 19510, 157, 143, 9, 177, 138, 200, 128, 166);
							}
							break;
						}
						break;
					}
				}
			}
			else if (arg <= EventTrace.Event.WClientLayoutInvalidated)
			{
				switch (arg)
				{
				case EventTrace.Event.WClientDRXFlushPageStart:
				case EventTrace.Event.WClientDRXFlushPageStop:
					return new Guid(1392760146, 10411, 19884, 139, 205, 15, 125, 86, 117, 161, 88);
				case EventTrace.Event.WClientDRXSerializeTreeStart:
				case EventTrace.Event.WClientDRXSerializeTreeEnd:
					return new Guid(1392760146, 10411, 19884, 139, 205, 15, 125, 86, 117, 161, 90);
				case EventTrace.Event.WClientDRXGetVisualStart:
				case EventTrace.Event.WClientDRXGetVisualEnd:
					return new Guid(1392760146, 10411, 19884, 139, 205, 15, 125, 86, 117, 161, 89);
				case EventTrace.Event.WClientDRXReleaseWriterStart:
				case EventTrace.Event.WClientDRXReleaseWriterEnd:
					return new Guid(1392760146, 10411, 19884, 139, 205, 15, 125, 86, 117, 161, 91);
				case EventTrace.Event.WClientDRXGetPrintCapStart:
				case EventTrace.Event.WClientDRXGetPrintCapEnd:
					return new Guid(1392760146, 10411, 19884, 139, 205, 15, 125, 86, 117, 161, 92);
				case EventTrace.Event.WClientDRXPTProviderStart:
				case EventTrace.Event.WClientDRXPTProviderEnd:
					return new Guid(1392760146, 10411, 19884, 139, 205, 15, 125, 86, 117, 161, 93);
				case EventTrace.Event.WClientDRXRasterStart:
				case EventTrace.Event.WClientDRXRasterEnd:
					return new Guid(1392760146, 10411, 19884, 139, 205, 15, 125, 86, 117, 161, 94);
				case EventTrace.Event.WClientDRXOpenPackageBegin:
				case EventTrace.Event.WClientDRXOpenPackageEnd:
					return new Guid(730822131U, 63737, 16501, 185, 20, 90, 232, 83, 199, 98, 118);
				case EventTrace.Event.WClientDRXGetStreamBegin:
				case EventTrace.Event.WClientDRXGetStreamEnd:
					return new Guid(1061490923U, 40680, 19328, 158, 199, 119, 94, 254, 177, 186, 114);
				case EventTrace.Event.WClientDRXPageVisible:
					return new Guid(719832577, 2796, 19609, 186, 128, 46, 202, 113, 45, 27, 151);
				case EventTrace.Event.WClientDRXPageLoaded:
					return new Guid(1711441477U, 57378, 19856, 167, 189, 168, 204, 218, 205, 178, 225);
				case EventTrace.Event.WClientDRXInvalidateView:
					return new Guid(1004762127, 2609, 19746, 162, 163, 77, 75, 109, 58, 184, 153);
				case EventTrace.Event.WClientDRXStyleCreated:
					return new Guid(1769176117, 5686, 17342, 163, 82, 66, 140, 163, 109, 27, 44);
				case EventTrace.Event.WClientDRXFindBegin:
				case EventTrace.Event.WClientDRXFindEnd:
					return new Guid(4287560564U, 61354, 16973, 144, 34, 238, 141, 33, 173, 128, 78);
				case EventTrace.Event.WClientDRXZoom:
					return new Guid(777012641U, 36268, 19600, 153, 149, 50, 96, 222, 22, 108, 143);
				case EventTrace.Event.WClientDRXEnsureOMBegin:
				case EventTrace.Event.WClientDRXEnsureOMEnd:
					return new Guid(686008507U, 44731, 18664, 134, 182, 50, 117, 155, 71, 252, 190);
				case EventTrace.Event.WClientDRXTreeFlattenBegin:
				case EventTrace.Event.WClientDRXTreeFlattenEnd:
					return new Guid(3025499220U, 8491, 20311, 185, 202, 43, 169, 213, 130, 115, 179);
				case EventTrace.Event.WClientDRXAlphaFlattenBegin:
				case EventTrace.Event.WClientDRXAlphaFlattenEnd:
					return new Guid(808387305U, 61477, 16515, 171, 213, 44, 227, 170, 169, 163, 207);
				case EventTrace.Event.WClientDRXGetDevModeBegin:
				case EventTrace.Event.WClientDRXGetDevModeEnd:
					return new Guid(1463724252U, 56172, 17088, 145, 248, 150, 78, 57, 203, 106, 112);
				case EventTrace.Event.WClientDRXStartDocBegin:
				case EventTrace.Event.WClientDRXStartDocEnd:
					return new Guid(4093355622U, 64015, 17543, 184, 70, 159, 32, 72, 17, 191, 61);
				case EventTrace.Event.WClientDRXEndDocBegin:
				case EventTrace.Event.WClientDRXEndDocEnd:
					return new Guid(1950208975U, 48078, 20073, 164, 219, 133, 34, 110, 198, 164, 69);
				case EventTrace.Event.WClientDRXStartPageBegin:
				case EventTrace.Event.WClientDRXStartPageEnd:
					return new Guid(1392760146, 10411, 19884, 139, 205, 15, 125, 86, 117, 161, 87);
				case EventTrace.Event.WClientDRXEndPageBegin:
				case EventTrace.Event.WClientDRXEndPageEnd:
					return new Guid(3792690676U, 6054, 20063, 134, 147, 61, 215, 203, 4, 148, 34);
				case EventTrace.Event.WClientDRXCommitPageBegin:
				case EventTrace.Event.WClientDRXCommitPageEnd:
					return new Guid(2105467277U, 44709, 18751, 158, 242, 187, 219, 54, 252, 170, 120);
				case EventTrace.Event.WClientDRXConvertFontBegin:
				case EventTrace.Event.WClientDRXConvertFontEnd:
					return new Guid(2298228034U, 45534, 17800, 140, 59, 220, 91, 236, 3, 169, 172);
				case EventTrace.Event.WClientDRXConvertImageBegin:
				case EventTrace.Event.WClientDRXConvertImageEnd:
					return new Guid(402513884U, 41406, 17331, 178, 238, 245, 232, 155, 123, 27, 38);
				case EventTrace.Event.WClientDRXSaveXpsBegin:
				case EventTrace.Event.WClientDRXSaveXpsEnd:
					return new Guid(3120767189U, 8852, 16487, 139, 25, 239, 156, 221, 173, 75, 26);
				case EventTrace.Event.WClientDRXLoadPrimitiveBegin:
				case EventTrace.Event.WClientDRXLoadPrimitiveEnd:
					return new Guid(3501657241U, 17678, 18546, 162, 212, 251, 251, 29, 199, 151, 250);
				case EventTrace.Event.WClientDRXSavePageBegin:
				case EventTrace.Event.WClientDRXSavePageEnd:
					return new Guid(2967725963U, 39623, 18236, 137, 3, 181, 210, 18, 57, 158, 59);
				case EventTrace.Event.WClientDRXSerializationBegin:
				case EventTrace.Event.WClientDRXSerializationEnd:
					return new Guid(86452076U, 54260, 17043, 184, 140, 236, 223, 124, 172, 68, 48);
				case EventTrace.Event.WClientDRXReadStreamBegin:
				case EventTrace.Event.WClientDRXReadStreamEnd:
					return new Guid(3266400293U, 30738, 20036, 139, 104, 125, 115, 67, 3, 67, 138);
				case EventTrace.Event.WClientDRXGetPageBegin:
				case EventTrace.Event.WClientDRXGetPageEnd:
					return new Guid(2697032281U, 50865, 18512, 169, 171, 19, 101, 159, 230, 220, 88);
				case EventTrace.Event.WClientDRXLineDown:
					return new Guid(3061494060U, 10687, 16416, 182, 120, 240, 67, 146, 91, 130, 53);
				case EventTrace.Event.WClientDRXPageDown:
					return new Guid(3620596562U, 23459, 19970, 177, 20, 56, 90, 97, 231, 186, 157);
				case EventTrace.Event.WClientDRXPageJump:
					return new Guid(4033392951U, 31497, 17569, 132, 208, 79, 241, 89, 46, 10, 193);
				case EventTrace.Event.WClientDRXLayoutBegin:
				case EventTrace.Event.WClientDRXLayoutEnd:
					return new Guid(888924736, 568, 18831, 177, 42, 99, 31, 90, 142, 249, 165);
				case EventTrace.Event.WClientDRXInstantiated:
					return new Guid(2649126881U, 37194, 17004, 188, 217, 44, 205, 234, 54, 72, 223);
				default:
					if (arg - EventTrace.Event.WClientTimeManagerTickBegin <= 1)
					{
						return new Guid(3929754470U, 45663, 20061, 139, 212, 236, 98, 187, 68, 88, 62);
					}
					switch (arg)
					{
					case EventTrace.Event.WClientLayoutBegin:
					case EventTrace.Event.WClientLayoutEnd:
						return new Guid(2750265104U, 8700, 20369, 151, 244, 172, 43, 13, 241, 194, 15);
					case EventTrace.Event.WClientMeasureBegin:
					case EventTrace.Event.WClientMeasureAbort:
					case EventTrace.Event.WClientMeasureEnd:
					case EventTrace.Event.WClientMeasureElementBegin:
					case EventTrace.Event.WClientMeasureElementEnd:
						return new Guid(805693051, 4764, 19693, 188, 170, 145, 215, 215, 59, 21, 68);
					case EventTrace.Event.WClientArrangeBegin:
					case EventTrace.Event.WClientArrangeAbort:
					case EventTrace.Event.WClientArrangeEnd:
					case EventTrace.Event.WClientArrangeElementBegin:
					case EventTrace.Event.WClientArrangeElementEnd:
						return new Guid(1259271121, 3259, 18503, 185, 143, 22, 64, 142, 126, 131, 243);
					case EventTrace.Event.WClientLayoutAbort:
					case EventTrace.Event.WClientLayoutFireSizeChangedBegin:
					case EventTrace.Event.WClientLayoutFireSizeChangedEnd:
					case EventTrace.Event.WClientLayoutFireLayoutUpdatedBegin:
					case EventTrace.Event.WClientLayoutFireLayoutUpdatedEnd:
					case EventTrace.Event.WClientLayoutFireAutomationEventsBegin:
					case EventTrace.Event.WClientLayoutFireAutomationEventsEnd:
					case EventTrace.Event.WClientLayoutException:
					case EventTrace.Event.WClientLayoutInvalidated:
						return new Guid(2750265104U, 8700, 20369, 151, 244, 172, 43, 13, 241, 194, 15);
					}
					break;
				}
			}
			else
			{
				switch (arg)
				{
				case EventTrace.Event.WpfHostUm_WinMainStart:
				case EventTrace.Event.WpfHostUm_WinMainEnd:
				case EventTrace.Event.WpfHostUm_InvokingBrowser:
				case EventTrace.Event.WpfHostUm_LaunchingRestrictedProcess:
				case EventTrace.Event.WpfHostUm_EnteringMessageLoop:
				case EventTrace.Event.WpfHostUm_ClassFactoryCreateInstance:
				case EventTrace.Event.WpfHostUm_ReadingDeplManifestStart:
				case EventTrace.Event.WpfHostUm_ReadingDeplManifestEnd:
				case EventTrace.Event.WpfHostUm_ReadingAppManifestStart:
				case EventTrace.Event.WpfHostUm_ReadingAppManifestEnd:
				case EventTrace.Event.WpfHostUm_ParsingMarkupVersionStart:
				case EventTrace.Event.WpfHostUm_ParsingMarkupVersionEnd:
				case EventTrace.Event.WpfHostUm_IPersistFileLoad:
				case EventTrace.Event.WpfHostUm_IPersistMonikerLoadStart:
				case EventTrace.Event.WpfHostUm_IPersistMonikerLoadEnd:
				case EventTrace.Event.WpfHostUm_BindProgress:
				case EventTrace.Event.WpfHostUm_OnStopBinding:
				case EventTrace.Event.WpfHostUm_VersionAttach:
				case EventTrace.Event.WpfHostUm_VersionActivateStart:
				case EventTrace.Event.WpfHostUm_VersionActivateEnd:
				case EventTrace.Event.WpfHostUm_StartingCLRStart:
				case EventTrace.Event.WpfHostUm_StartingCLREnd:
				case EventTrace.Event.WpfHostUm_IHlinkTargetNavigateStart:
				case EventTrace.Event.WpfHostUm_IHlinkTargetNavigateEnd:
				case EventTrace.Event.WpfHostUm_ReadyStateChanged:
				case EventTrace.Event.WpfHostUm_InitDocHostStart:
				case EventTrace.Event.WpfHostUm_InitDocHostEnd:
				case EventTrace.Event.WpfHostUm_MergingMenusStart:
				case EventTrace.Event.WpfHostUm_MergingMenusEnd:
				case EventTrace.Event.WpfHostUm_UIActivationStart:
				case EventTrace.Event.WpfHostUm_UIActivationEnd:
				case EventTrace.Event.WpfHostUm_LoadingResourceDLLStart:
				case EventTrace.Event.WpfHostUm_LoadingResourceDLLEnd:
				case EventTrace.Event.WpfHostUm_OleCmdQueryStatusStart:
				case EventTrace.Event.WpfHostUm_OleCmdQueryStatusEnd:
				case EventTrace.Event.WpfHostUm_OleCmdExecStart:
				case EventTrace.Event.WpfHostUm_OleCmdExecEnd:
				case EventTrace.Event.WpfHostUm_ProgressPageShown:
				case EventTrace.Event.WpfHostUm_AdHocProfile1Start:
				case EventTrace.Event.WpfHostUm_AdHocProfile1End:
				case EventTrace.Event.WpfHostUm_AdHocProfile2Start:
				case EventTrace.Event.WpfHostUm_AdHocProfile2End:
					return new Guid(3978631008U, 31676, 19237, 131, 40, 205, 127, 39, 31, 238, 137);
				case EventTrace.Event.WpfHost_DocObjHostCreated:
				case EventTrace.Event.WpfHost_XappLauncherAppStartup:
				case EventTrace.Event.WpfHost_XappLauncherAppExit:
				case EventTrace.Event.WpfHost_DocObjHostRunApplicationStart:
				case EventTrace.Event.WpfHost_DocObjHostRunApplicationEnd:
				case EventTrace.Event.WpfHost_ClickOnceActivationStart:
				case EventTrace.Event.WpfHost_ClickOnceActivationEnd:
				case EventTrace.Event.WpfHost_InitAppProxyStart:
				case EventTrace.Event.WpfHost_InitAppProxyEnd:
				case EventTrace.Event.WpfHost_AppProxyCtor:
				case EventTrace.Event.WpfHost_RootBrowserWindowSetupStart:
				case EventTrace.Event.WpfHost_RootBrowserWindowSetupEnd:
				case EventTrace.Event.WpfHost_AppProxyRunStart:
				case EventTrace.Event.WpfHost_AppProxyRunEnd:
				case EventTrace.Event.WpfHost_AppDomainManagerCctor:
				case EventTrace.Event.WpfHost_ApplicationActivatorCreateInstanceStart:
				case EventTrace.Event.WpfHost_ApplicationActivatorCreateInstanceEnd:
				case EventTrace.Event.WpfHost_DetermineApplicationTrustStart:
				case EventTrace.Event.WpfHost_DetermineApplicationTrustEnd:
				case EventTrace.Event.WpfHost_FirstTimeActivation:
				case EventTrace.Event.WpfHost_GetDownloadPageStart:
				case EventTrace.Event.WpfHost_GetDownloadPageEnd:
				case EventTrace.Event.WpfHost_DownloadDeplManifestStart:
				case EventTrace.Event.WpfHost_DownloadDeplManifestEnd:
				case EventTrace.Event.WpfHost_AssertAppRequirementsStart:
				case EventTrace.Event.WpfHost_AssertAppRequirementsEnd:
				case EventTrace.Event.WpfHost_DownloadApplicationStart:
				case EventTrace.Event.WpfHost_DownloadApplicationEnd:
				case EventTrace.Event.WpfHost_DownloadProgressUpdate:
				case EventTrace.Event.WpfHost_XappLauncherAppNavigated:
				case EventTrace.Event.WpfHost_UpdateBrowserCommandsStart:
				case EventTrace.Event.WpfHost_UpdateBrowserCommandsEnd:
				case EventTrace.Event.WpfHost_PostShutdown:
				case EventTrace.Event.WpfHost_AbortingActivation:
				case EventTrace.Event.WpfHost_IBHSRunStart:
				case EventTrace.Event.WpfHost_IBHSRunEnd:
					return new Guid(1610003845, 32697, 16777, 190, 179, 84, 200, 44, 228, 215, 209);
				case (EventTrace.Event)9075:
				case (EventTrace.Event)9076:
					break;
				case EventTrace.Event.Wpf_NavigationAsyncWorkItem:
				case EventTrace.Event.Wpf_NavigationWebResponseReceived:
				case EventTrace.Event.Wpf_NavigationEnd:
				case EventTrace.Event.Wpf_NavigationContentRendered:
				case EventTrace.Event.Wpf_NavigationStart:
				case EventTrace.Event.Wpf_NavigationLaunchBrowser:
				case EventTrace.Event.Wpf_NavigationPageFunctionReturn:
					return new Guid(1878760485, 23690, 16529, 152, 156, 91, 89, 106, 178, 134, 160);
				default:
					switch (arg)
					{
					case EventTrace.Event.DrawBitmapInfo:
						return new Guid(2817650589U, 39865, 19581, 147, 173, 17, 145, 155, 18, 47, 162);
					case EventTrace.Event.BitmapCopyInfo:
						return new Guid(1543685679U, 44737, 20236, 180, 167, 81, 29, 40, 1, 132, 253);
					case EventTrace.Event.SetClipInfo:
						return new Guid(1791686128U, 54080, 17267, 168, 81, 254, 161, 38, 122, 162, 16);
					case EventTrace.Event.DWMDraw_ClearStart:
					case EventTrace.Event.DWMDraw_ClearEnd:
						return new Guid(3365275952U, 48937, 19462, 133, 116, 212, 190, 128, 63, 19, 249);
					case EventTrace.Event.DWMDraw_BitmapStart:
					case EventTrace.Event.DWMDraw_BitmapEnd:
					case EventTrace.Event.DWMDraw_RectangleStart:
					case EventTrace.Event.DWMDraw_RectangleEnd:
					case EventTrace.Event.DWMDraw_GeometryStart:
					case EventTrace.Event.DWMDraw_GeometryEnd:
					case EventTrace.Event.DWMDraw_ImageStart:
					case EventTrace.Event.DWMDraw_ImageEnd:
					case EventTrace.Event.DWMDraw_GlyphRunStart:
					case EventTrace.Event.DWMDraw_GlyphRunEnd:
					case EventTrace.Event.DWMDraw_BeginLayerStart:
					case EventTrace.Event.DWMDraw_BeginLayerEnd:
					case EventTrace.Event.DWMDraw_EndLayerStart:
					case EventTrace.Event.DWMDraw_EndLayerEnd:
					case EventTrace.Event.DWMDraw_ClippedBitmapStart:
					case EventTrace.Event.DWMDraw_ClippedBitmapEnd:
					case EventTrace.Event.DWMDraw_Info:
						return new Guid(3303600999U, 15265, 19573, 185, 133, 250, 203, 180, 39, 77, 215);
					case EventTrace.Event.LayerEventStart:
					case EventTrace.Event.LayerEventEnd:
						return new Guid(3940132123U, 54227, 19211, 141, 37, 228, 145, 78, 212, 193, 237);
					case EventTrace.Event.WClientDesktopRTCreateBegin:
					case EventTrace.Event.WClientDesktopRTCreateEnd:
						return new Guid(778224575, 31825, 17403, 140, 220, 145, 93, 74, 188, 9, 221);
					case EventTrace.Event.WClientUceProcessQueueBegin:
					case EventTrace.Event.WClientUceProcessQueueEnd:
					case EventTrace.Event.WClientUceProcessQueueInfo:
						return new Guid(3083335314U, 62132, 17530, 181, 223, 250, 108, 49, 72, 137, 174);
					case EventTrace.Event.WClientUcePrecomputeBegin:
					case EventTrace.Event.WClientUcePrecomputeEnd:
						return new Guid(3729895008U, 18093, 19648, 154, 41, 66, 106, 135, 232, 142, 159);
					case EventTrace.Event.WClientUceRenderBegin:
					case EventTrace.Event.WClientUceRenderEnd:
						return new Guid(2462732300U, 26545, 17535, 148, 151, 207, 214, 213, 42, 91, 14);
					case EventTrace.Event.WClientUcePresentBegin:
					case EventTrace.Event.WClientUcePresentEnd:
						return new Guid(1279842031U, 44052, 19844, 186, 55, 73, 169, 75, 168, 210, 175);
					case EventTrace.Event.WClientUceResponse:
						return new Guid(1277508388, 29232, 20385, 151, 72, 172, 76, 89, 207, 40, 140);
					case EventTrace.Event.WClientUceCheckDeviceStateInfo:
						return new Guid(1986010477U, 50900, 20109, 172, 110, 63, 155, 79, 23, 69, 224);
					case EventTrace.Event.VisualCacheAlloc:
						return new Guid(2246796534U, 56452, 17350, 177, 76, 59, 214, 7, 244, 44, 13);
					case EventTrace.Event.VisualCacheUpdate:
						return new Guid(2768089687U, 61782, 18678, 176, 245, 196, 169, 68, 181, 83, 251);
					case EventTrace.Event.CreateChannel:
						return new Guid(474045442, 5190, 18444, 168, 30, 178, 150, 126, 231, 226, 10);
					case EventTrace.Event.CreateOrAddResourceOnChannel:
						return new Guid(2850974682U, 61663, 20013, 163, 221, 37, 202, 143, 179, 159, 31);
					case EventTrace.Event.CreateWpfGfxResource:
						return new Guid(2648880491U, 31140, 18812, 136, 242, 213, 190, 220, 4, 42, 157);
					case EventTrace.Event.ReleaseOnChannel:
						return new Guid(2321647371U, 42900, 18302, 144, 147, 40, 46, 9, 234, 190, 89);
					case EventTrace.Event.UnexpectedSoftwareFallback:
						return new Guid(2100069176U, 49468, 19548, 134, 122, 197, 108, 152, 3, 84, 228);
					case EventTrace.Event.WClientInterlockedRenderBegin:
					case EventTrace.Event.WClientInterlockedRenderEnd:
						return new Guid(2146001677U, 37853, 17841, 148, 89, 33, 199, 164, 17, 49, 116);
					case EventTrace.Event.WClientRenderHandlerBegin:
					case EventTrace.Event.WClientRenderHandlerEnd:
						return new Guid(1998837943, 18571, 20352, 176, 137, 70, 164, 198, 172, 161, 196);
					case EventTrace.Event.WClientAnimRenderHandlerBegin:
					case EventTrace.Event.WClientAnimRenderHandlerEnd:
						return new Guid(1377574029U, 64170, 17243, 173, 140, 29, 100, 68, 43, 253, 112);
					case EventTrace.Event.WClientMediaRenderBegin:
					case EventTrace.Event.WClientMediaRenderEnd:
						return new Guid(1747444807, 3598, 19294, 174, 129, 183, 154, 0, 236, 131, 73);
					case EventTrace.Event.WClientPostRender:
						return new Guid(4218015045U, 49165, 19491, 151, 101, 105, 192, 3, 68, 178, 197);
					case EventTrace.Event.WClientQPCFrequency:
						return new Guid(820904087, 2124, 16523, 144, 56, 115, 190, 208, 71, 152, 115);
					case EventTrace.Event.WClientPrecomputeSceneBegin:
					case EventTrace.Event.WClientPrecomputeSceneEnd:
						return new Guid(858866191, 31291, 17078, 141, 254, 170, 191, 71, 40, 1, 218);
					case EventTrace.Event.WClientCompileSceneBegin:
					case EventTrace.Event.WClientCompileSceneEnd:
						return new Guid(2939616437U, 22757, 18640, 136, 208, 216, 244, 220, 181, 106, 18);
					case EventTrace.Event.WClientUIResponse:
						return new Guid(2871613531U, 18324, 17509, 145, 230, 157, 245, 134, 28, 136, 197);
					case EventTrace.Event.WClientUICommitChannel:
						return new Guid(4190123822U, 24765, 18121, 188, 100, 148, 254, 95, 211, 31, 228);
					case EventTrace.Event.WClientUceNotifyPresent:
						return new Guid(617419894U, 57669, 20058, 139, 252, 80, 195, 107, 189, 249, 204);
					case EventTrace.Event.WClientScheduleRender:
						return new Guid(1834674931U, 42035, 19882, 139, 49, 216, 174, 73, 207, 107, 209);
					case EventTrace.Event.WClientOnRenderBegin:
					case EventTrace.Event.WClientOnRenderEnd:
						return new Guid(977755375, 3626, 17563, 152, 110, 239, byte.MaxValue, 93, 98, 96, 231);
					case EventTrace.Event.WClientCreateIRT:
						return new Guid(3580787486U, 57932, 19211, 156, 74, 136, 129, 247, 0, 86, 51);
					case EventTrace.Event.WClientPotentialIRTResource:
						return new Guid(1079360470U, 47681, 19408, 188, 13, 107, 103, 150, 82, 41, 190);
					default:
						switch (arg)
						{
						case EventTrace.Event.WClientUIContextDispatchBegin:
						case EventTrace.Event.WClientUIContextDispatchEnd:
							return new Guid(612475764U, 39327, 19154, 159, 34, 107, 124, 142, 42, 93, 176);
						case EventTrace.Event.WClientUIContextPost:
							return new Guid(1982364399U, 63092, 16481, 166, 10, 118, 249, 85, 80, 239, 235);
						case EventTrace.Event.WClientUIContextAbort:
							return new Guid(960515497, 16703, 17793, 160, 161, 71, 21, 22, 139, 90, 216);
						case EventTrace.Event.WClientUIContextPromote:
							return new Guid(1663913630U, 47496, 19250, 171, 42, 179, 122, 163, 73, 39, 238);
						case EventTrace.Event.WClientUIContextIdle:
							return new Guid(3324439535U, 1920, 18559, 129, 215, 56, 211, 240, 166, 240, 94);
						}
						break;
					}
					break;
				}
			}
			throw new ArgumentException(SR.Get("InvalidEvent"), "arg");
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0002C320 File Offset: 0x0002A920
		internal static ushort GetTaskForEvent(EventTrace.Event arg)
		{
			if (arg <= EventTrace.Event.WClientParseXamlEnd)
			{
				if (arg <= EventTrace.Event.WClientFontCache)
				{
					switch (arg)
					{
					case EventTrace.Event.WClientCreateVisual:
						return 28;
					case EventTrace.Event.WClientAppCtor:
						return 48;
					case EventTrace.Event.WClientAppRun:
						return 49;
					case EventTrace.Event.WClientString:
					case EventTrace.Event.WClientStringBegin:
					case EventTrace.Event.WClientStringEnd:
						return 51;
					case EventTrace.Event.WClientPropParentCheck:
						return 85;
					case EventTrace.Event.UpdateVisualStateStart:
					case EventTrace.Event.UpdateVisualStateEnd:
						return 129;
					case EventTrace.Event.PerfElementIDName:
					case EventTrace.Event.PerfElementIDAssignment:
						return 143;
					default:
						if (arg == EventTrace.Event.WClientFontCache)
						{
							return 52;
						}
						break;
					}
				}
				else
				{
					switch (arg)
					{
					case EventTrace.Event.WClientInputMessage:
						return 29;
					case EventTrace.Event.StylusEventQueued:
						return 132;
					case EventTrace.Event.TouchDownReported:
						return 133;
					case EventTrace.Event.TouchMoveReported:
						return 134;
					case EventTrace.Event.TouchUpReported:
						return 135;
					case EventTrace.Event.ManipulationReportFrame:
						return 136;
					case EventTrace.Event.ManipulationEventRaised:
						return 137;
					case EventTrace.Event.PenThreadPoolThreadAcquisition:
						return 147;
					default:
						switch (arg)
						{
						case EventTrace.Event.CreateStickyNoteBegin:
						case EventTrace.Event.CreateStickyNoteEnd:
							return 92;
						case EventTrace.Event.DeleteTextNoteBegin:
						case EventTrace.Event.DeleteTextNoteEnd:
							return 93;
						case EventTrace.Event.DeleteInkNoteBegin:
						case EventTrace.Event.DeleteInkNoteEnd:
							return 94;
						case EventTrace.Event.CreateHighlightBegin:
						case EventTrace.Event.CreateHighlightEnd:
							return 95;
						case EventTrace.Event.ClearHighlightBegin:
						case EventTrace.Event.ClearHighlightEnd:
							return 96;
						case EventTrace.Event.LoadAnnotationsBegin:
						case EventTrace.Event.LoadAnnotationsEnd:
							return 97;
						case EventTrace.Event.AddAnnotationBegin:
						case EventTrace.Event.AddAnnotationEnd:
							return 99;
						case EventTrace.Event.DeleteAnnotationBegin:
						case EventTrace.Event.DeleteAnnotationEnd:
							return 100;
						case EventTrace.Event.GetAnnotationByIdBegin:
						case EventTrace.Event.GetAnnotationByIdEnd:
							return 101;
						case EventTrace.Event.GetAnnotationByLocBegin:
						case EventTrace.Event.GetAnnotationByLocEnd:
							return 102;
						case EventTrace.Event.GetAnnotationsBegin:
						case EventTrace.Event.GetAnnotationsEnd:
							return 103;
						case EventTrace.Event.SerializeAnnotationBegin:
						case EventTrace.Event.SerializeAnnotationEnd:
							return 104;
						case EventTrace.Event.DeserializeAnnotationBegin:
						case EventTrace.Event.DeserializeAnnotationEnd:
							return 105;
						case EventTrace.Event.UpdateAnnotationWithSNCBegin:
						case EventTrace.Event.UpdateAnnotationWithSNCEnd:
							return 106;
						case EventTrace.Event.UpdateSNCWithAnnotationBegin:
						case EventTrace.Event.UpdateSNCWithAnnotationEnd:
							return 107;
						case EventTrace.Event.AnnotationTextChangedBegin:
						case EventTrace.Event.AnnotationTextChangedEnd:
							return 108;
						case EventTrace.Event.AnnotationInkChangedBegin:
						case EventTrace.Event.AnnotationInkChangedEnd:
							return 109;
						case EventTrace.Event.AddAttachedSNBegin:
						case EventTrace.Event.AddAttachedSNEnd:
							return 110;
						case EventTrace.Event.RemoveAttachedSNBegin:
						case EventTrace.Event.RemoveAttachedSNEnd:
							return 111;
						case EventTrace.Event.AddAttachedHighlightBegin:
						case EventTrace.Event.AddAttachedHighlightEnd:
							return 112;
						case EventTrace.Event.RemoveAttachedHighlightBegin:
						case EventTrace.Event.RemoveAttachedHighlightEnd:
							return 113;
						case EventTrace.Event.AddAttachedMHBegin:
						case EventTrace.Event.AddAttachedMHEnd:
							return 114;
						case EventTrace.Event.RemoveAttachedMHBegin:
						case EventTrace.Event.RemoveAttachedMHEnd:
							return 115;
						default:
							switch (arg)
							{
							case EventTrace.Event.WClientParseBamlBegin:
							case EventTrace.Event.WClientParseBamlEnd:
								return 41;
							case EventTrace.Event.WClientParseXmlBegin:
							case EventTrace.Event.WClientParseXmlEnd:
								return 43;
							case EventTrace.Event.WClientParseFefCrInstBegin:
							case EventTrace.Event.WClientParseFefCrInstEnd:
								return 44;
							case EventTrace.Event.WClientParseInstVisTreeBegin:
							case EventTrace.Event.WClientParseInstVisTreeEnd:
								return 45;
							case EventTrace.Event.WClientParseRdrCrInstBegin:
							case EventTrace.Event.WClientParseRdrCrInstEnd:
								return 46;
							case EventTrace.Event.WClientParseRdrCrInFTypBegin:
							case EventTrace.Event.WClientParseRdrCrInFTypEnd:
								return 47;
							case EventTrace.Event.WClientResourceFindBegin:
							case EventTrace.Event.WClientResourceFindEnd:
								return 86;
							case EventTrace.Event.WClientResourceCacheValue:
								return 87;
							case EventTrace.Event.WClientResourceCacheNull:
								return 88;
							case EventTrace.Event.WClientResourceCacheMiss:
								return 89;
							case EventTrace.Event.WClientResourceStock:
								return 90;
							case EventTrace.Event.WClientResourceBamlAssembly:
								return 91;
							case EventTrace.Event.WClientParseXamlBegin:
								return 42;
							case EventTrace.Event.WClientParseXamlBamlInfo:
								return 144;
							case EventTrace.Event.WClientParseXamlEnd:
								return 42;
							}
							break;
						}
						break;
					}
				}
			}
			else if (arg <= EventTrace.Event.WClientLayoutInvalidated)
			{
				switch (arg)
				{
				case EventTrace.Event.WClientDRXFlushPageStart:
				case EventTrace.Event.WClientDRXFlushPageStop:
					return 121;
				case EventTrace.Event.WClientDRXSerializeTreeStart:
				case EventTrace.Event.WClientDRXSerializeTreeEnd:
					return 123;
				case EventTrace.Event.WClientDRXGetVisualStart:
				case EventTrace.Event.WClientDRXGetVisualEnd:
					return 122;
				case EventTrace.Event.WClientDRXReleaseWriterStart:
				case EventTrace.Event.WClientDRXReleaseWriterEnd:
					return 124;
				case EventTrace.Event.WClientDRXGetPrintCapStart:
				case EventTrace.Event.WClientDRXGetPrintCapEnd:
					return 125;
				case EventTrace.Event.WClientDRXPTProviderStart:
				case EventTrace.Event.WClientDRXPTProviderEnd:
					return 126;
				case EventTrace.Event.WClientDRXRasterStart:
				case EventTrace.Event.WClientDRXRasterEnd:
					return 127;
				case EventTrace.Event.WClientDRXOpenPackageBegin:
				case EventTrace.Event.WClientDRXOpenPackageEnd:
					return 53;
				case EventTrace.Event.WClientDRXGetStreamBegin:
				case EventTrace.Event.WClientDRXGetStreamEnd:
					return 55;
				case EventTrace.Event.WClientDRXPageVisible:
					return 56;
				case EventTrace.Event.WClientDRXPageLoaded:
					return 57;
				case EventTrace.Event.WClientDRXInvalidateView:
					return 58;
				case EventTrace.Event.WClientDRXStyleCreated:
					return 64;
				case EventTrace.Event.WClientDRXFindBegin:
				case EventTrace.Event.WClientDRXFindEnd:
					return 65;
				case EventTrace.Event.WClientDRXZoom:
					return 66;
				case EventTrace.Event.WClientDRXEnsureOMBegin:
				case EventTrace.Event.WClientDRXEnsureOMEnd:
					return 67;
				case EventTrace.Event.WClientDRXTreeFlattenBegin:
				case EventTrace.Event.WClientDRXTreeFlattenEnd:
					return 69;
				case EventTrace.Event.WClientDRXAlphaFlattenBegin:
				case EventTrace.Event.WClientDRXAlphaFlattenEnd:
					return 70;
				case EventTrace.Event.WClientDRXGetDevModeBegin:
				case EventTrace.Event.WClientDRXGetDevModeEnd:
					return 71;
				case EventTrace.Event.WClientDRXStartDocBegin:
				case EventTrace.Event.WClientDRXStartDocEnd:
					return 72;
				case EventTrace.Event.WClientDRXEndDocBegin:
				case EventTrace.Event.WClientDRXEndDocEnd:
					return 73;
				case EventTrace.Event.WClientDRXStartPageBegin:
				case EventTrace.Event.WClientDRXStartPageEnd:
					return 74;
				case EventTrace.Event.WClientDRXEndPageBegin:
				case EventTrace.Event.WClientDRXEndPageEnd:
					return 75;
				case EventTrace.Event.WClientDRXCommitPageBegin:
				case EventTrace.Event.WClientDRXCommitPageEnd:
					return 76;
				case EventTrace.Event.WClientDRXConvertFontBegin:
				case EventTrace.Event.WClientDRXConvertFontEnd:
					return 77;
				case EventTrace.Event.WClientDRXConvertImageBegin:
				case EventTrace.Event.WClientDRXConvertImageEnd:
					return 78;
				case EventTrace.Event.WClientDRXSaveXpsBegin:
				case EventTrace.Event.WClientDRXSaveXpsEnd:
					return 79;
				case EventTrace.Event.WClientDRXLoadPrimitiveBegin:
				case EventTrace.Event.WClientDRXLoadPrimitiveEnd:
					return 80;
				case EventTrace.Event.WClientDRXSavePageBegin:
				case EventTrace.Event.WClientDRXSavePageEnd:
					return 81;
				case EventTrace.Event.WClientDRXSerializationBegin:
				case EventTrace.Event.WClientDRXSerializationEnd:
					return 82;
				case EventTrace.Event.WClientDRXReadStreamBegin:
				case EventTrace.Event.WClientDRXReadStreamEnd:
					return 54;
				case EventTrace.Event.WClientDRXGetPageBegin:
				case EventTrace.Event.WClientDRXGetPageEnd:
					return 68;
				case EventTrace.Event.WClientDRXLineDown:
					return 59;
				case EventTrace.Event.WClientDRXPageDown:
					return 60;
				case EventTrace.Event.WClientDRXPageJump:
					return 61;
				case EventTrace.Event.WClientDRXLayoutBegin:
				case EventTrace.Event.WClientDRXLayoutEnd:
					return 62;
				case EventTrace.Event.WClientDRXInstantiated:
					return 63;
				default:
					if (arg - EventTrace.Event.WClientTimeManagerTickBegin <= 1)
					{
						return 50;
					}
					switch (arg)
					{
					case EventTrace.Event.WClientLayoutBegin:
					case EventTrace.Event.WClientLayoutEnd:
						return 25;
					case EventTrace.Event.WClientMeasureBegin:
					case EventTrace.Event.WClientMeasureAbort:
					case EventTrace.Event.WClientMeasureEnd:
					case EventTrace.Event.WClientMeasureElementBegin:
					case EventTrace.Event.WClientMeasureElementEnd:
						return 26;
					case EventTrace.Event.WClientArrangeBegin:
					case EventTrace.Event.WClientArrangeAbort:
					case EventTrace.Event.WClientArrangeEnd:
					case EventTrace.Event.WClientArrangeElementBegin:
					case EventTrace.Event.WClientArrangeElementEnd:
						return 27;
					case EventTrace.Event.WClientLayoutAbort:
					case EventTrace.Event.WClientLayoutFireSizeChangedBegin:
					case EventTrace.Event.WClientLayoutFireSizeChangedEnd:
					case EventTrace.Event.WClientLayoutFireLayoutUpdatedBegin:
					case EventTrace.Event.WClientLayoutFireLayoutUpdatedEnd:
					case EventTrace.Event.WClientLayoutFireAutomationEventsBegin:
					case EventTrace.Event.WClientLayoutFireAutomationEventsEnd:
					case EventTrace.Event.WClientLayoutException:
					case EventTrace.Event.WClientLayoutInvalidated:
						return 25;
					}
					break;
				}
			}
			else
			{
				switch (arg)
				{
				case EventTrace.Event.WpfHostUm_WinMainStart:
				case EventTrace.Event.WpfHostUm_WinMainEnd:
				case EventTrace.Event.WpfHostUm_InvokingBrowser:
				case EventTrace.Event.WpfHostUm_LaunchingRestrictedProcess:
				case EventTrace.Event.WpfHostUm_EnteringMessageLoop:
				case EventTrace.Event.WpfHostUm_ClassFactoryCreateInstance:
				case EventTrace.Event.WpfHostUm_ReadingDeplManifestStart:
				case EventTrace.Event.WpfHostUm_ReadingDeplManifestEnd:
				case EventTrace.Event.WpfHostUm_ReadingAppManifestStart:
				case EventTrace.Event.WpfHostUm_ReadingAppManifestEnd:
				case EventTrace.Event.WpfHostUm_ParsingMarkupVersionStart:
				case EventTrace.Event.WpfHostUm_ParsingMarkupVersionEnd:
				case EventTrace.Event.WpfHostUm_IPersistFileLoad:
				case EventTrace.Event.WpfHostUm_IPersistMonikerLoadStart:
				case EventTrace.Event.WpfHostUm_IPersistMonikerLoadEnd:
				case EventTrace.Event.WpfHostUm_BindProgress:
				case EventTrace.Event.WpfHostUm_OnStopBinding:
				case EventTrace.Event.WpfHostUm_VersionAttach:
				case EventTrace.Event.WpfHostUm_VersionActivateStart:
				case EventTrace.Event.WpfHostUm_VersionActivateEnd:
				case EventTrace.Event.WpfHostUm_StartingCLRStart:
				case EventTrace.Event.WpfHostUm_StartingCLREnd:
				case EventTrace.Event.WpfHostUm_IHlinkTargetNavigateStart:
				case EventTrace.Event.WpfHostUm_IHlinkTargetNavigateEnd:
				case EventTrace.Event.WpfHostUm_ReadyStateChanged:
				case EventTrace.Event.WpfHostUm_InitDocHostStart:
				case EventTrace.Event.WpfHostUm_InitDocHostEnd:
				case EventTrace.Event.WpfHostUm_MergingMenusStart:
				case EventTrace.Event.WpfHostUm_MergingMenusEnd:
				case EventTrace.Event.WpfHostUm_UIActivationStart:
				case EventTrace.Event.WpfHostUm_UIActivationEnd:
				case EventTrace.Event.WpfHostUm_LoadingResourceDLLStart:
				case EventTrace.Event.WpfHostUm_LoadingResourceDLLEnd:
				case EventTrace.Event.WpfHostUm_OleCmdQueryStatusStart:
				case EventTrace.Event.WpfHostUm_OleCmdQueryStatusEnd:
				case EventTrace.Event.WpfHostUm_OleCmdExecStart:
				case EventTrace.Event.WpfHostUm_OleCmdExecEnd:
				case EventTrace.Event.WpfHostUm_ProgressPageShown:
				case EventTrace.Event.WpfHostUm_AdHocProfile1Start:
				case EventTrace.Event.WpfHostUm_AdHocProfile1End:
				case EventTrace.Event.WpfHostUm_AdHocProfile2Start:
				case EventTrace.Event.WpfHostUm_AdHocProfile2End:
					return 116;
				case EventTrace.Event.WpfHost_DocObjHostCreated:
				case EventTrace.Event.WpfHost_XappLauncherAppStartup:
				case EventTrace.Event.WpfHost_XappLauncherAppExit:
				case EventTrace.Event.WpfHost_DocObjHostRunApplicationStart:
				case EventTrace.Event.WpfHost_DocObjHostRunApplicationEnd:
				case EventTrace.Event.WpfHost_ClickOnceActivationStart:
				case EventTrace.Event.WpfHost_ClickOnceActivationEnd:
				case EventTrace.Event.WpfHost_InitAppProxyStart:
				case EventTrace.Event.WpfHost_InitAppProxyEnd:
				case EventTrace.Event.WpfHost_AppProxyCtor:
				case EventTrace.Event.WpfHost_RootBrowserWindowSetupStart:
				case EventTrace.Event.WpfHost_RootBrowserWindowSetupEnd:
				case EventTrace.Event.WpfHost_AppProxyRunStart:
				case EventTrace.Event.WpfHost_AppProxyRunEnd:
				case EventTrace.Event.WpfHost_AppDomainManagerCctor:
				case EventTrace.Event.WpfHost_ApplicationActivatorCreateInstanceStart:
				case EventTrace.Event.WpfHost_ApplicationActivatorCreateInstanceEnd:
				case EventTrace.Event.WpfHost_DetermineApplicationTrustStart:
				case EventTrace.Event.WpfHost_DetermineApplicationTrustEnd:
				case EventTrace.Event.WpfHost_FirstTimeActivation:
				case EventTrace.Event.WpfHost_GetDownloadPageStart:
				case EventTrace.Event.WpfHost_GetDownloadPageEnd:
				case EventTrace.Event.WpfHost_DownloadDeplManifestStart:
				case EventTrace.Event.WpfHost_DownloadDeplManifestEnd:
				case EventTrace.Event.WpfHost_AssertAppRequirementsStart:
				case EventTrace.Event.WpfHost_AssertAppRequirementsEnd:
				case EventTrace.Event.WpfHost_DownloadApplicationStart:
				case EventTrace.Event.WpfHost_DownloadApplicationEnd:
				case EventTrace.Event.WpfHost_DownloadProgressUpdate:
				case EventTrace.Event.WpfHost_XappLauncherAppNavigated:
				case EventTrace.Event.WpfHost_UpdateBrowserCommandsStart:
				case EventTrace.Event.WpfHost_UpdateBrowserCommandsEnd:
				case EventTrace.Event.WpfHost_PostShutdown:
				case EventTrace.Event.WpfHost_AbortingActivation:
				case EventTrace.Event.WpfHost_IBHSRunStart:
				case EventTrace.Event.WpfHost_IBHSRunEnd:
					return 117;
				case (EventTrace.Event)9075:
				case (EventTrace.Event)9076:
					break;
				case EventTrace.Event.Wpf_NavigationAsyncWorkItem:
				case EventTrace.Event.Wpf_NavigationWebResponseReceived:
				case EventTrace.Event.Wpf_NavigationEnd:
				case EventTrace.Event.Wpf_NavigationContentRendered:
				case EventTrace.Event.Wpf_NavigationStart:
				case EventTrace.Event.Wpf_NavigationLaunchBrowser:
				case EventTrace.Event.Wpf_NavigationPageFunctionReturn:
					return 118;
				default:
					switch (arg)
					{
					case EventTrace.Event.DrawBitmapInfo:
						return 1;
					case EventTrace.Event.BitmapCopyInfo:
						return 2;
					case EventTrace.Event.SetClipInfo:
						return 3;
					case EventTrace.Event.DWMDraw_ClearStart:
					case EventTrace.Event.DWMDraw_ClearEnd:
						return 5;
					case EventTrace.Event.DWMDraw_BitmapStart:
					case EventTrace.Event.DWMDraw_BitmapEnd:
					case EventTrace.Event.DWMDraw_RectangleStart:
					case EventTrace.Event.DWMDraw_RectangleEnd:
					case EventTrace.Event.DWMDraw_GeometryStart:
					case EventTrace.Event.DWMDraw_GeometryEnd:
					case EventTrace.Event.DWMDraw_ImageStart:
					case EventTrace.Event.DWMDraw_ImageEnd:
					case EventTrace.Event.DWMDraw_GlyphRunStart:
					case EventTrace.Event.DWMDraw_GlyphRunEnd:
					case EventTrace.Event.DWMDraw_BeginLayerStart:
					case EventTrace.Event.DWMDraw_BeginLayerEnd:
					case EventTrace.Event.DWMDraw_EndLayerStart:
					case EventTrace.Event.DWMDraw_EndLayerEnd:
					case EventTrace.Event.DWMDraw_ClippedBitmapStart:
					case EventTrace.Event.DWMDraw_ClippedBitmapEnd:
					case EventTrace.Event.DWMDraw_Info:
						return 8;
					case EventTrace.Event.LayerEventStart:
					case EventTrace.Event.LayerEventEnd:
						return 9;
					case EventTrace.Event.WClientDesktopRTCreateBegin:
					case EventTrace.Event.WClientDesktopRTCreateEnd:
						return 12;
					case EventTrace.Event.WClientUceProcessQueueBegin:
					case EventTrace.Event.WClientUceProcessQueueEnd:
					case EventTrace.Event.WClientUceProcessQueueInfo:
						return 13;
					case EventTrace.Event.WClientUcePrecomputeBegin:
					case EventTrace.Event.WClientUcePrecomputeEnd:
						return 14;
					case EventTrace.Event.WClientUceRenderBegin:
					case EventTrace.Event.WClientUceRenderEnd:
						return 15;
					case EventTrace.Event.WClientUcePresentBegin:
					case EventTrace.Event.WClientUcePresentEnd:
						return 16;
					case EventTrace.Event.WClientUceResponse:
						return 17;
					case EventTrace.Event.WClientUceCheckDeviceStateInfo:
						return 19;
					case EventTrace.Event.VisualCacheAlloc:
						return 130;
					case EventTrace.Event.VisualCacheUpdate:
						return 131;
					case EventTrace.Event.CreateChannel:
						return 141;
					case EventTrace.Event.CreateOrAddResourceOnChannel:
						return 139;
					case EventTrace.Event.CreateWpfGfxResource:
						return 140;
					case EventTrace.Event.ReleaseOnChannel:
						return 142;
					case EventTrace.Event.UnexpectedSoftwareFallback:
						return 128;
					case EventTrace.Event.WClientInterlockedRenderBegin:
					case EventTrace.Event.WClientInterlockedRenderEnd:
						return 138;
					case EventTrace.Event.WClientRenderHandlerBegin:
					case EventTrace.Event.WClientRenderHandlerEnd:
						return 30;
					case EventTrace.Event.WClientAnimRenderHandlerBegin:
					case EventTrace.Event.WClientAnimRenderHandlerEnd:
						return 31;
					case EventTrace.Event.WClientMediaRenderBegin:
					case EventTrace.Event.WClientMediaRenderEnd:
						return 32;
					case EventTrace.Event.WClientPostRender:
						return 33;
					case EventTrace.Event.WClientQPCFrequency:
						return 34;
					case EventTrace.Event.WClientPrecomputeSceneBegin:
					case EventTrace.Event.WClientPrecomputeSceneEnd:
						return 35;
					case EventTrace.Event.WClientCompileSceneBegin:
					case EventTrace.Event.WClientCompileSceneEnd:
						return 36;
					case EventTrace.Event.WClientUIResponse:
						return 37;
					case EventTrace.Event.WClientUICommitChannel:
						return 38;
					case EventTrace.Event.WClientUceNotifyPresent:
						return 39;
					case EventTrace.Event.WClientScheduleRender:
						return 40;
					case EventTrace.Event.WClientOnRenderBegin:
					case EventTrace.Event.WClientOnRenderEnd:
						return 120;
					case EventTrace.Event.WClientCreateIRT:
						return 145;
					case EventTrace.Event.WClientPotentialIRTResource:
						return 146;
					default:
						switch (arg)
						{
						case EventTrace.Event.WClientUIContextDispatchBegin:
						case EventTrace.Event.WClientUIContextDispatchEnd:
							return 20;
						case EventTrace.Event.WClientUIContextPost:
							return 21;
						case EventTrace.Event.WClientUIContextAbort:
							return 22;
						case EventTrace.Event.WClientUIContextPromote:
							return 23;
						case EventTrace.Event.WClientUIContextIdle:
							return 24;
						}
						break;
					}
					break;
				}
			}
			throw new ArgumentException(SR.Get("InvalidEvent"), "arg");
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0002CB04 File Offset: 0x0002B104
		internal static byte GetOpcodeForEvent(EventTrace.Event arg)
		{
			if (arg > EventTrace.Event.WClientDRXInstantiated)
			{
				if (arg > EventTrace.Event.WClientLayoutInvalidated)
				{
					switch (arg)
					{
					case EventTrace.Event.WpfHostUm_WinMainStart:
					case EventTrace.Event.WpfHost_AppProxyCtor:
						return 30;
					case EventTrace.Event.WpfHostUm_WinMainEnd:
					case EventTrace.Event.WpfHost_RootBrowserWindowSetupStart:
						return 31;
					case EventTrace.Event.WpfHostUm_InvokingBrowser:
					case EventTrace.Event.WpfHost_RootBrowserWindowSetupEnd:
						return 32;
					case EventTrace.Event.WpfHostUm_LaunchingRestrictedProcess:
					case EventTrace.Event.WpfHost_AppProxyRunStart:
						return 33;
					case EventTrace.Event.WpfHostUm_EnteringMessageLoop:
					case EventTrace.Event.WpfHost_AppProxyRunEnd:
						return 34;
					case EventTrace.Event.WpfHostUm_ClassFactoryCreateInstance:
						return 35;
					case EventTrace.Event.WpfHostUm_ReadingDeplManifestStart:
					case EventTrace.Event.WpfHost_AppDomainManagerCctor:
						return 40;
					case EventTrace.Event.WpfHostUm_ReadingDeplManifestEnd:
					case EventTrace.Event.WpfHost_ApplicationActivatorCreateInstanceStart:
						return 41;
					case EventTrace.Event.WpfHostUm_ReadingAppManifestStart:
					case EventTrace.Event.WpfHost_ApplicationActivatorCreateInstanceEnd:
						return 42;
					case EventTrace.Event.WpfHostUm_ReadingAppManifestEnd:
					case EventTrace.Event.WpfHost_DetermineApplicationTrustStart:
						return 43;
					case EventTrace.Event.WpfHostUm_ParsingMarkupVersionStart:
					case EventTrace.Event.WpfHost_DetermineApplicationTrustEnd:
						return 44;
					case EventTrace.Event.WpfHostUm_ParsingMarkupVersionEnd:
						return 45;
					case EventTrace.Event.WpfHostUm_IPersistFileLoad:
					case EventTrace.Event.WpfHost_FirstTimeActivation:
						return 50;
					case EventTrace.Event.WpfHostUm_IPersistMonikerLoadStart:
					case EventTrace.Event.WpfHost_GetDownloadPageStart:
						return 51;
					case EventTrace.Event.WpfHostUm_IPersistMonikerLoadEnd:
					case EventTrace.Event.WpfHost_GetDownloadPageEnd:
						return 52;
					case EventTrace.Event.WpfHostUm_BindProgress:
					case EventTrace.Event.WpfHost_DownloadDeplManifestStart:
						return 53;
					case EventTrace.Event.WpfHostUm_OnStopBinding:
					case EventTrace.Event.WpfHost_DownloadDeplManifestEnd:
						return 54;
					case EventTrace.Event.WpfHostUm_VersionAttach:
					case EventTrace.Event.WpfHost_XappLauncherAppNavigated:
						return 60;
					case EventTrace.Event.WpfHostUm_VersionActivateStart:
						return 61;
					case EventTrace.Event.WpfHostUm_VersionActivateEnd:
						return 62;
					case EventTrace.Event.WpfHostUm_StartingCLRStart:
						return 90;
					case EventTrace.Event.WpfHostUm_StartingCLREnd:
						return 91;
					case EventTrace.Event.WpfHostUm_IHlinkTargetNavigateStart:
						return 95;
					case EventTrace.Event.WpfHostUm_IHlinkTargetNavigateEnd:
						return 96;
					case EventTrace.Event.WpfHostUm_ReadyStateChanged:
						return 97;
					case EventTrace.Event.WpfHostUm_InitDocHostStart:
						return 98;
					case EventTrace.Event.WpfHostUm_InitDocHostEnd:
						return 99;
					case EventTrace.Event.WpfHostUm_MergingMenusStart:
						return 100;
					case EventTrace.Event.WpfHostUm_MergingMenusEnd:
						return 101;
					case EventTrace.Event.WpfHostUm_UIActivationStart:
						return 102;
					case EventTrace.Event.WpfHostUm_UIActivationEnd:
						return 103;
					case EventTrace.Event.WpfHostUm_LoadingResourceDLLStart:
						return 104;
					case EventTrace.Event.WpfHostUm_LoadingResourceDLLEnd:
						return 105;
					case EventTrace.Event.WpfHostUm_OleCmdQueryStatusStart:
						return 106;
					case EventTrace.Event.WpfHostUm_OleCmdQueryStatusEnd:
						return 107;
					case EventTrace.Event.WpfHostUm_OleCmdExecStart:
						return 108;
					case EventTrace.Event.WpfHostUm_OleCmdExecEnd:
						return 109;
					case EventTrace.Event.WpfHostUm_ProgressPageShown:
						return 110;
					case EventTrace.Event.WpfHostUm_AdHocProfile1Start:
						return 152;
					case EventTrace.Event.WpfHostUm_AdHocProfile1End:
						return 153;
					case EventTrace.Event.WpfHostUm_AdHocProfile2Start:
						return 154;
					case EventTrace.Event.WpfHostUm_AdHocProfile2End:
						return 155;
					case EventTrace.Event.WpfHost_DocObjHostCreated:
					case EventTrace.Event.Wpf_NavigationStart:
						return 10;
					case EventTrace.Event.WpfHost_XappLauncherAppStartup:
					case EventTrace.Event.Wpf_NavigationLaunchBrowser:
						return 13;
					case EventTrace.Event.WpfHost_XappLauncherAppExit:
					case EventTrace.Event.Wpf_NavigationEnd:
						return 14;
					case EventTrace.Event.WpfHost_DocObjHostRunApplicationStart:
					case EventTrace.Event.Wpf_NavigationContentRendered:
						return 15;
					case EventTrace.Event.WpfHost_DocObjHostRunApplicationEnd:
					case EventTrace.Event.Wpf_NavigationPageFunctionReturn:
						return 16;
					case EventTrace.Event.WpfHost_ClickOnceActivationStart:
						return 17;
					case EventTrace.Event.WpfHost_ClickOnceActivationEnd:
						return 18;
					case EventTrace.Event.WpfHost_InitAppProxyStart:
						return 19;
					case EventTrace.Event.WpfHost_InitAppProxyEnd:
						return 20;
					case EventTrace.Event.WpfHost_AssertAppRequirementsStart:
						return 55;
					case EventTrace.Event.WpfHost_AssertAppRequirementsEnd:
						break;
					case EventTrace.Event.WpfHost_DownloadApplicationStart:
						return 57;
					case EventTrace.Event.WpfHost_DownloadApplicationEnd:
						return 58;
					case EventTrace.Event.WpfHost_DownloadProgressUpdate:
						return 59;
					case (EventTrace.Event)9075:
					case (EventTrace.Event)9076:
						goto IL_6B5;
					case EventTrace.Event.WpfHost_UpdateBrowserCommandsStart:
						return 70;
					case EventTrace.Event.WpfHost_UpdateBrowserCommandsEnd:
						return 71;
					case EventTrace.Event.WpfHost_PostShutdown:
						return 80;
					case EventTrace.Event.WpfHost_AbortingActivation:
						return 81;
					case EventTrace.Event.WpfHost_IBHSRunStart:
					case EventTrace.Event.Wpf_NavigationAsyncWorkItem:
						return 11;
					case EventTrace.Event.WpfHost_IBHSRunEnd:
					case EventTrace.Event.Wpf_NavigationWebResponseReceived:
						return 12;
					default:
						switch (arg)
						{
						case EventTrace.Event.DrawBitmapInfo:
						case EventTrace.Event.BitmapCopyInfo:
						case EventTrace.Event.SetClipInfo:
						case EventTrace.Event.DWMDraw_Info:
						case EventTrace.Event.WClientUceProcessQueueInfo:
						case EventTrace.Event.WClientUceResponse:
						case EventTrace.Event.WClientUceCheckDeviceStateInfo:
						case EventTrace.Event.VisualCacheAlloc:
						case EventTrace.Event.VisualCacheUpdate:
						case EventTrace.Event.CreateChannel:
						case EventTrace.Event.CreateOrAddResourceOnChannel:
						case EventTrace.Event.CreateWpfGfxResource:
						case EventTrace.Event.ReleaseOnChannel:
						case EventTrace.Event.UnexpectedSoftwareFallback:
						case EventTrace.Event.WClientPostRender:
						case EventTrace.Event.WClientQPCFrequency:
						case EventTrace.Event.WClientUIResponse:
						case EventTrace.Event.WClientUICommitChannel:
						case EventTrace.Event.WClientUceNotifyPresent:
						case EventTrace.Event.WClientScheduleRender:
						case EventTrace.Event.WClientCreateIRT:
						case EventTrace.Event.WClientPotentialIRTResource:
							return 0;
						case EventTrace.Event.DWMDraw_ClearStart:
						case EventTrace.Event.LayerEventStart:
						case EventTrace.Event.WClientDesktopRTCreateBegin:
						case EventTrace.Event.WClientUceProcessQueueBegin:
						case EventTrace.Event.WClientUcePrecomputeBegin:
						case EventTrace.Event.WClientUceRenderBegin:
						case EventTrace.Event.WClientUcePresentBegin:
						case EventTrace.Event.WClientInterlockedRenderBegin:
						case EventTrace.Event.WClientRenderHandlerBegin:
						case EventTrace.Event.WClientAnimRenderHandlerBegin:
						case EventTrace.Event.WClientMediaRenderBegin:
						case EventTrace.Event.WClientPrecomputeSceneBegin:
						case EventTrace.Event.WClientCompileSceneBegin:
						case EventTrace.Event.WClientOnRenderBegin:
							return 1;
						case EventTrace.Event.DWMDraw_ClearEnd:
						case EventTrace.Event.LayerEventEnd:
						case EventTrace.Event.WClientDesktopRTCreateEnd:
						case EventTrace.Event.WClientUceProcessQueueEnd:
						case EventTrace.Event.WClientUcePrecomputeEnd:
						case EventTrace.Event.WClientUceRenderEnd:
						case EventTrace.Event.WClientUcePresentEnd:
						case EventTrace.Event.WClientInterlockedRenderEnd:
						case EventTrace.Event.WClientRenderHandlerEnd:
						case EventTrace.Event.WClientAnimRenderHandlerEnd:
						case EventTrace.Event.WClientMediaRenderEnd:
						case EventTrace.Event.WClientPrecomputeSceneEnd:
						case EventTrace.Event.WClientCompileSceneEnd:
						case EventTrace.Event.WClientOnRenderEnd:
							return 2;
						case EventTrace.Event.DWMDraw_BitmapStart:
							break;
						case EventTrace.Event.DWMDraw_BitmapEnd:
							return 57;
						case EventTrace.Event.DWMDraw_RectangleStart:
							return 58;
						case EventTrace.Event.DWMDraw_RectangleEnd:
							return 59;
						case EventTrace.Event.DWMDraw_GeometryStart:
							return 60;
						case EventTrace.Event.DWMDraw_GeometryEnd:
							return 61;
						case EventTrace.Event.DWMDraw_ImageStart:
							return 62;
						case EventTrace.Event.DWMDraw_ImageEnd:
							return 63;
						case EventTrace.Event.DWMDraw_GlyphRunStart:
							return 64;
						case EventTrace.Event.DWMDraw_GlyphRunEnd:
							return 65;
						case EventTrace.Event.DWMDraw_BeginLayerStart:
							return 68;
						case EventTrace.Event.DWMDraw_BeginLayerEnd:
							return 69;
						case EventTrace.Event.DWMDraw_EndLayerStart:
							return 70;
						case EventTrace.Event.DWMDraw_EndLayerEnd:
							return 71;
						case EventTrace.Event.DWMDraw_ClippedBitmapStart:
							return 78;
						case EventTrace.Event.DWMDraw_ClippedBitmapEnd:
							return 79;
						default:
							switch (arg)
							{
							case EventTrace.Event.WClientUIContextDispatchBegin:
								return 1;
							case EventTrace.Event.WClientUIContextDispatchEnd:
								return 2;
							case EventTrace.Event.WClientUIContextPost:
							case EventTrace.Event.WClientUIContextAbort:
							case EventTrace.Event.WClientUIContextPromote:
							case EventTrace.Event.WClientUIContextIdle:
								return 0;
							default:
								goto IL_6B5;
							}
							break;
						}
						break;
					}
					return 56;
				}
				if (arg == EventTrace.Event.WClientTimeManagerTickBegin)
				{
					return 1;
				}
				if (arg == EventTrace.Event.WClientTimeManagerTickEnd)
				{
					return 2;
				}
				switch (arg)
				{
				case EventTrace.Event.WClientLayoutBegin:
				case EventTrace.Event.WClientMeasureBegin:
				case EventTrace.Event.WClientArrangeBegin:
					return 1;
				case EventTrace.Event.WClientLayoutEnd:
				case EventTrace.Event.WClientMeasureEnd:
				case EventTrace.Event.WClientArrangeEnd:
					return 2;
				case (EventTrace.Event)7003:
				case (EventTrace.Event)7004:
					goto IL_6B5;
				case EventTrace.Event.WClientMeasureAbort:
				case EventTrace.Event.WClientArrangeAbort:
				case EventTrace.Event.WClientLayoutAbort:
					return 10;
				case EventTrace.Event.WClientMeasureElementBegin:
				case EventTrace.Event.WClientArrangeElementBegin:
				case EventTrace.Event.WClientLayoutFireSizeChangedBegin:
					break;
				case EventTrace.Event.WClientMeasureElementEnd:
				case EventTrace.Event.WClientArrangeElementEnd:
				case EventTrace.Event.WClientLayoutFireSizeChangedEnd:
					return 12;
				case EventTrace.Event.WClientLayoutFireLayoutUpdatedBegin:
					return 13;
				case EventTrace.Event.WClientLayoutFireLayoutUpdatedEnd:
					return 14;
				case EventTrace.Event.WClientLayoutFireAutomationEventsBegin:
					return 15;
				case EventTrace.Event.WClientLayoutFireAutomationEventsEnd:
					return 16;
				case EventTrace.Event.WClientLayoutException:
					return 17;
				case EventTrace.Event.WClientLayoutInvalidated:
					return 18;
				default:
					goto IL_6B5;
				}
				return 11;
			}
			if (arg <= EventTrace.Event.PenThreadPoolThreadAcquisition)
			{
				switch (arg)
				{
				case EventTrace.Event.WClientCreateVisual:
				case EventTrace.Event.WClientAppCtor:
				case EventTrace.Event.WClientAppRun:
				case EventTrace.Event.WClientString:
				case EventTrace.Event.WClientPropParentCheck:
				case EventTrace.Event.PerfElementIDAssignment:
					break;
				case EventTrace.Event.WClientStringBegin:
				case EventTrace.Event.UpdateVisualStateStart:
					return 1;
				case EventTrace.Event.WClientStringEnd:
				case EventTrace.Event.UpdateVisualStateEnd:
					return 2;
				case EventTrace.Event.PerfElementIDName:
					return 10;
				default:
					if (arg != EventTrace.Event.WClientFontCache && arg - EventTrace.Event.WClientInputMessage > 7)
					{
						goto IL_6B5;
					}
					break;
				}
			}
			else
			{
				switch (arg)
				{
				case EventTrace.Event.CreateStickyNoteBegin:
				case EventTrace.Event.DeleteTextNoteBegin:
				case EventTrace.Event.DeleteInkNoteBegin:
				case EventTrace.Event.CreateHighlightBegin:
				case EventTrace.Event.ClearHighlightBegin:
				case EventTrace.Event.LoadAnnotationsBegin:
				case EventTrace.Event.AddAnnotationBegin:
				case EventTrace.Event.DeleteAnnotationBegin:
				case EventTrace.Event.GetAnnotationByIdBegin:
				case EventTrace.Event.GetAnnotationByLocBegin:
				case EventTrace.Event.GetAnnotationsBegin:
				case EventTrace.Event.SerializeAnnotationBegin:
				case EventTrace.Event.DeserializeAnnotationBegin:
				case EventTrace.Event.UpdateAnnotationWithSNCBegin:
				case EventTrace.Event.UpdateSNCWithAnnotationBegin:
				case EventTrace.Event.AnnotationTextChangedBegin:
				case EventTrace.Event.AnnotationInkChangedBegin:
				case EventTrace.Event.AddAttachedSNBegin:
				case EventTrace.Event.RemoveAttachedSNBegin:
				case EventTrace.Event.AddAttachedHighlightBegin:
				case EventTrace.Event.RemoveAttachedHighlightBegin:
				case EventTrace.Event.AddAttachedMHBegin:
				case EventTrace.Event.RemoveAttachedMHBegin:
					return 1;
				case EventTrace.Event.CreateStickyNoteEnd:
				case EventTrace.Event.DeleteTextNoteEnd:
				case EventTrace.Event.DeleteInkNoteEnd:
				case EventTrace.Event.CreateHighlightEnd:
				case EventTrace.Event.ClearHighlightEnd:
				case EventTrace.Event.LoadAnnotationsEnd:
				case EventTrace.Event.AddAnnotationEnd:
				case EventTrace.Event.DeleteAnnotationEnd:
				case EventTrace.Event.GetAnnotationByIdEnd:
				case EventTrace.Event.GetAnnotationByLocEnd:
				case EventTrace.Event.GetAnnotationsEnd:
				case EventTrace.Event.SerializeAnnotationEnd:
				case EventTrace.Event.DeserializeAnnotationEnd:
				case EventTrace.Event.UpdateAnnotationWithSNCEnd:
				case EventTrace.Event.UpdateSNCWithAnnotationEnd:
				case EventTrace.Event.AnnotationTextChangedEnd:
				case EventTrace.Event.AnnotationInkChangedEnd:
				case EventTrace.Event.AddAttachedSNEnd:
				case EventTrace.Event.RemoveAttachedSNEnd:
				case EventTrace.Event.AddAttachedHighlightEnd:
				case EventTrace.Event.RemoveAttachedHighlightEnd:
				case EventTrace.Event.AddAttachedMHEnd:
				case EventTrace.Event.RemoveAttachedMHEnd:
					return 2;
				default:
					switch (arg)
					{
					case EventTrace.Event.WClientParseBamlBegin:
					case EventTrace.Event.WClientParseXmlBegin:
					case EventTrace.Event.WClientParseFefCrInstBegin:
					case EventTrace.Event.WClientParseInstVisTreeBegin:
					case EventTrace.Event.WClientParseRdrCrInstBegin:
					case EventTrace.Event.WClientParseRdrCrInFTypBegin:
					case EventTrace.Event.WClientResourceFindBegin:
					case EventTrace.Event.WClientParseXamlBegin:
						return 1;
					case EventTrace.Event.WClientParseBamlEnd:
					case EventTrace.Event.WClientParseXmlEnd:
					case EventTrace.Event.WClientParseFefCrInstEnd:
					case EventTrace.Event.WClientParseInstVisTreeEnd:
					case EventTrace.Event.WClientParseRdrCrInstEnd:
					case EventTrace.Event.WClientParseRdrCrInFTypEnd:
					case EventTrace.Event.WClientResourceFindEnd:
					case EventTrace.Event.WClientParseXamlEnd:
						return 2;
					case EventTrace.Event.WClientResourceCacheValue:
					case EventTrace.Event.WClientResourceCacheNull:
					case EventTrace.Event.WClientResourceCacheMiss:
					case EventTrace.Event.WClientResourceStock:
					case EventTrace.Event.WClientResourceBamlAssembly:
					case EventTrace.Event.WClientParseXamlBamlInfo:
						break;
					default:
						switch (arg)
						{
						case EventTrace.Event.WClientDRXFlushPageStart:
						case EventTrace.Event.WClientDRXSerializeTreeStart:
						case EventTrace.Event.WClientDRXGetVisualStart:
						case EventTrace.Event.WClientDRXReleaseWriterStart:
						case EventTrace.Event.WClientDRXGetPrintCapStart:
						case EventTrace.Event.WClientDRXPTProviderStart:
						case EventTrace.Event.WClientDRXRasterStart:
						case EventTrace.Event.WClientDRXOpenPackageBegin:
						case EventTrace.Event.WClientDRXGetStreamBegin:
						case EventTrace.Event.WClientDRXFindBegin:
						case EventTrace.Event.WClientDRXEnsureOMBegin:
						case EventTrace.Event.WClientDRXTreeFlattenBegin:
						case EventTrace.Event.WClientDRXAlphaFlattenBegin:
						case EventTrace.Event.WClientDRXGetDevModeBegin:
						case EventTrace.Event.WClientDRXStartDocBegin:
						case EventTrace.Event.WClientDRXEndDocBegin:
						case EventTrace.Event.WClientDRXStartPageBegin:
						case EventTrace.Event.WClientDRXEndPageBegin:
						case EventTrace.Event.WClientDRXCommitPageBegin:
						case EventTrace.Event.WClientDRXConvertFontBegin:
						case EventTrace.Event.WClientDRXConvertImageBegin:
						case EventTrace.Event.WClientDRXSaveXpsBegin:
						case EventTrace.Event.WClientDRXLoadPrimitiveBegin:
						case EventTrace.Event.WClientDRXSavePageBegin:
						case EventTrace.Event.WClientDRXSerializationBegin:
						case EventTrace.Event.WClientDRXReadStreamBegin:
						case EventTrace.Event.WClientDRXGetPageBegin:
						case EventTrace.Event.WClientDRXLayoutBegin:
							return 1;
						case EventTrace.Event.WClientDRXFlushPageStop:
						case EventTrace.Event.WClientDRXSerializeTreeEnd:
						case EventTrace.Event.WClientDRXGetVisualEnd:
						case EventTrace.Event.WClientDRXReleaseWriterEnd:
						case EventTrace.Event.WClientDRXGetPrintCapEnd:
						case EventTrace.Event.WClientDRXPTProviderEnd:
						case EventTrace.Event.WClientDRXRasterEnd:
						case EventTrace.Event.WClientDRXOpenPackageEnd:
						case EventTrace.Event.WClientDRXGetStreamEnd:
						case EventTrace.Event.WClientDRXFindEnd:
						case EventTrace.Event.WClientDRXEnsureOMEnd:
						case EventTrace.Event.WClientDRXTreeFlattenEnd:
						case EventTrace.Event.WClientDRXAlphaFlattenEnd:
						case EventTrace.Event.WClientDRXGetDevModeEnd:
						case EventTrace.Event.WClientDRXStartDocEnd:
						case EventTrace.Event.WClientDRXEndDocEnd:
						case EventTrace.Event.WClientDRXStartPageEnd:
						case EventTrace.Event.WClientDRXEndPageEnd:
						case EventTrace.Event.WClientDRXCommitPageEnd:
						case EventTrace.Event.WClientDRXConvertFontEnd:
						case EventTrace.Event.WClientDRXConvertImageEnd:
						case EventTrace.Event.WClientDRXSaveXpsEnd:
						case EventTrace.Event.WClientDRXLoadPrimitiveEnd:
						case EventTrace.Event.WClientDRXSavePageEnd:
						case EventTrace.Event.WClientDRXSerializationEnd:
						case EventTrace.Event.WClientDRXReadStreamEnd:
						case EventTrace.Event.WClientDRXGetPageEnd:
						case EventTrace.Event.WClientDRXLayoutEnd:
							return 2;
						case EventTrace.Event.WClientDRXPageVisible:
						case EventTrace.Event.WClientDRXPageLoaded:
						case EventTrace.Event.WClientDRXInvalidateView:
						case EventTrace.Event.WClientDRXStyleCreated:
						case EventTrace.Event.WClientDRXZoom:
						case EventTrace.Event.WClientDRXLineDown:
						case EventTrace.Event.WClientDRXPageDown:
						case EventTrace.Event.WClientDRXPageJump:
						case EventTrace.Event.WClientDRXInstantiated:
							break;
						default:
							goto IL_6B5;
						}
						break;
					}
					break;
				}
			}
			return 0;
			IL_6B5:
			throw new ArgumentException(SR.Get("InvalidEvent"), "arg");
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0002D1DC File Offset: 0x0002B7DC
		internal static byte GetVersionForEvent(EventTrace.Event arg)
		{
			if (arg > EventTrace.Event.WClientParseXamlEnd)
			{
				if (arg <= EventTrace.Event.WClientLayoutInvalidated)
				{
					if (arg <= EventTrace.Event.WClientDRXInstantiated)
					{
						if (arg - EventTrace.Event.WClientDRXFlushPageStart <= 13)
						{
							return 0;
						}
						if (arg - EventTrace.Event.WClientDRXOpenPackageBegin > 50)
						{
							goto IL_2A9;
						}
						return 2;
					}
					else
					{
						if (arg - EventTrace.Event.WClientTimeManagerTickBegin <= 1)
						{
							return 2;
						}
						switch (arg)
						{
						case EventTrace.Event.WClientLayoutBegin:
							break;
						case EventTrace.Event.WClientLayoutEnd:
						case EventTrace.Event.WClientMeasureBegin:
						case EventTrace.Event.WClientMeasureEnd:
						case EventTrace.Event.WClientArrangeBegin:
						case EventTrace.Event.WClientArrangeAbort:
						case EventTrace.Event.WClientArrangeEnd:
							return 2;
						case (EventTrace.Event)7003:
						case (EventTrace.Event)7004:
							goto IL_2A9;
						case EventTrace.Event.WClientMeasureAbort:
						case EventTrace.Event.WClientMeasureElementBegin:
						case EventTrace.Event.WClientMeasureElementEnd:
						case EventTrace.Event.WClientArrangeElementBegin:
						case EventTrace.Event.WClientArrangeElementEnd:
						case EventTrace.Event.WClientLayoutAbort:
						case EventTrace.Event.WClientLayoutFireSizeChangedBegin:
						case EventTrace.Event.WClientLayoutFireSizeChangedEnd:
						case EventTrace.Event.WClientLayoutFireLayoutUpdatedBegin:
						case EventTrace.Event.WClientLayoutFireLayoutUpdatedEnd:
						case EventTrace.Event.WClientLayoutFireAutomationEventsBegin:
						case EventTrace.Event.WClientLayoutFireAutomationEventsEnd:
						case EventTrace.Event.WClientLayoutException:
						case EventTrace.Event.WClientLayoutInvalidated:
							return 0;
						default:
							goto IL_2A9;
						}
					}
				}
				else if (arg <= EventTrace.Event.Wpf_NavigationPageFunctionReturn)
				{
					if (arg - EventTrace.Event.WpfHostUm_WinMainStart > 71 && arg - EventTrace.Event.WpfHost_UpdateBrowserCommandsStart > 12)
					{
						goto IL_2A9;
					}
					return 2;
				}
				else
				{
					switch (arg)
					{
					case EventTrace.Event.DrawBitmapInfo:
					case EventTrace.Event.BitmapCopyInfo:
					case EventTrace.Event.SetClipInfo:
					case EventTrace.Event.DWMDraw_ClearStart:
					case EventTrace.Event.DWMDraw_ClearEnd:
					case EventTrace.Event.DWMDraw_BitmapStart:
					case EventTrace.Event.DWMDraw_BitmapEnd:
					case EventTrace.Event.DWMDraw_RectangleStart:
					case EventTrace.Event.DWMDraw_RectangleEnd:
					case EventTrace.Event.DWMDraw_GeometryStart:
					case EventTrace.Event.DWMDraw_GeometryEnd:
					case EventTrace.Event.DWMDraw_ImageStart:
					case EventTrace.Event.DWMDraw_ImageEnd:
					case EventTrace.Event.DWMDraw_GlyphRunStart:
					case EventTrace.Event.DWMDraw_GlyphRunEnd:
					case EventTrace.Event.DWMDraw_BeginLayerStart:
					case EventTrace.Event.DWMDraw_BeginLayerEnd:
					case EventTrace.Event.DWMDraw_EndLayerStart:
					case EventTrace.Event.DWMDraw_EndLayerEnd:
					case EventTrace.Event.DWMDraw_ClippedBitmapStart:
					case EventTrace.Event.DWMDraw_ClippedBitmapEnd:
					case EventTrace.Event.DWMDraw_Info:
					case EventTrace.Event.VisualCacheAlloc:
					case EventTrace.Event.VisualCacheUpdate:
					case EventTrace.Event.CreateChannel:
					case EventTrace.Event.CreateOrAddResourceOnChannel:
					case EventTrace.Event.CreateWpfGfxResource:
					case EventTrace.Event.ReleaseOnChannel:
					case EventTrace.Event.UnexpectedSoftwareFallback:
					case EventTrace.Event.WClientOnRenderBegin:
					case EventTrace.Event.WClientOnRenderEnd:
					case EventTrace.Event.WClientCreateIRT:
					case EventTrace.Event.WClientPotentialIRTResource:
						return 0;
					case EventTrace.Event.LayerEventStart:
					case EventTrace.Event.LayerEventEnd:
					case EventTrace.Event.WClientDesktopRTCreateBegin:
					case EventTrace.Event.WClientDesktopRTCreateEnd:
					case EventTrace.Event.WClientUceProcessQueueBegin:
					case EventTrace.Event.WClientUceProcessQueueEnd:
					case EventTrace.Event.WClientUceProcessQueueInfo:
					case EventTrace.Event.WClientUcePrecomputeBegin:
					case EventTrace.Event.WClientUcePrecomputeEnd:
					case EventTrace.Event.WClientUceRenderBegin:
					case EventTrace.Event.WClientUceRenderEnd:
					case EventTrace.Event.WClientUcePresentBegin:
					case EventTrace.Event.WClientUcePresentEnd:
					case EventTrace.Event.WClientUceResponse:
					case EventTrace.Event.WClientUceCheckDeviceStateInfo:
					case EventTrace.Event.WClientInterlockedRenderBegin:
					case EventTrace.Event.WClientInterlockedRenderEnd:
					case EventTrace.Event.WClientRenderHandlerBegin:
					case EventTrace.Event.WClientRenderHandlerEnd:
					case EventTrace.Event.WClientAnimRenderHandlerBegin:
					case EventTrace.Event.WClientAnimRenderHandlerEnd:
					case EventTrace.Event.WClientMediaRenderBegin:
					case EventTrace.Event.WClientMediaRenderEnd:
					case EventTrace.Event.WClientPostRender:
					case EventTrace.Event.WClientQPCFrequency:
					case EventTrace.Event.WClientPrecomputeSceneBegin:
					case EventTrace.Event.WClientPrecomputeSceneEnd:
					case EventTrace.Event.WClientCompileSceneBegin:
					case EventTrace.Event.WClientCompileSceneEnd:
					case EventTrace.Event.WClientUIResponse:
					case EventTrace.Event.WClientUICommitChannel:
					case EventTrace.Event.WClientUceNotifyPresent:
					case EventTrace.Event.WClientScheduleRender:
						return 2;
					default:
						switch (arg)
						{
						case EventTrace.Event.WClientUIContextDispatchBegin:
						case EventTrace.Event.WClientUIContextPost:
						case EventTrace.Event.WClientUIContextAbort:
						case EventTrace.Event.WClientUIContextPromote:
							break;
						case EventTrace.Event.WClientUIContextDispatchEnd:
						case EventTrace.Event.WClientUIContextIdle:
							return 2;
						default:
							goto IL_2A9;
						}
						break;
					}
				}
				return 3;
			}
			if (arg <= EventTrace.Event.WClientInputMessage)
			{
				if (arg <= EventTrace.Event.PerfElementIDAssignment)
				{
					if (arg - EventTrace.Event.WClientCreateVisual <= 6)
					{
						return 2;
					}
					if (arg - EventTrace.Event.UpdateVisualStateStart > 3)
					{
						goto IL_2A9;
					}
				}
				else
				{
					if (arg != EventTrace.Event.WClientFontCache && arg != EventTrace.Event.WClientInputMessage)
					{
						goto IL_2A9;
					}
					return 2;
				}
			}
			else if (arg <= EventTrace.Event.RemoveAttachedMHEnd)
			{
				if (arg - EventTrace.Event.StylusEventQueued > 6)
				{
					if (arg - EventTrace.Event.CreateStickyNoteBegin > 45)
					{
						goto IL_2A9;
					}
					return 2;
				}
			}
			else
			{
				if (arg - EventTrace.Event.WClientParseBamlBegin <= 18)
				{
					return 2;
				}
				if (arg - EventTrace.Event.WClientParseXamlBegin > 2)
				{
					goto IL_2A9;
				}
			}
			return 0;
			IL_2A9:
			throw new ArgumentException(SR.Get("InvalidEvent"), "arg");
		}

		// Token: 0x04000807 RID: 2055
		internal static readonly TraceProvider EventProvider;

		// Token: 0x020002C2 RID: 706
		public enum LayoutSource : byte
		{
			// Token: 0x040017E1 RID: 6113
			LayoutManager,
			// Token: 0x040017E2 RID: 6114
			HwndSource_SetLayoutSize,
			// Token: 0x040017E3 RID: 6115
			HwndSource_WMSIZE
		}

		// Token: 0x020002C3 RID: 707
		internal enum Level : byte
		{
			// Token: 0x040017E5 RID: 6117
			LogAlways,
			// Token: 0x040017E6 RID: 6118
			Critical,
			// Token: 0x040017E7 RID: 6119
			Error,
			// Token: 0x040017E8 RID: 6120
			Warning,
			// Token: 0x040017E9 RID: 6121
			Info,
			// Token: 0x040017EA RID: 6122
			Verbose,
			// Token: 0x040017EB RID: 6123
			PERF = 16,
			// Token: 0x040017EC RID: 6124
			PERF_LOW,
			// Token: 0x040017ED RID: 6125
			PERF_MED,
			// Token: 0x040017EE RID: 6126
			PERF_HIGH
		}

		// Token: 0x020002C4 RID: 708
		[Flags]
		internal enum Keyword
		{
			// Token: 0x040017F0 RID: 6128
			KeywordGeneral = 1,
			// Token: 0x040017F1 RID: 6129
			KeywordPerf = 2,
			// Token: 0x040017F2 RID: 6130
			KeywordText = 4,
			// Token: 0x040017F3 RID: 6131
			KeywordInput = 8,
			// Token: 0x040017F4 RID: 6132
			KeywordAnnotation = 16,
			// Token: 0x040017F5 RID: 6133
			KeywordXamlBaml = 32,
			// Token: 0x040017F6 RID: 6134
			KeywordXPS = 64,
			// Token: 0x040017F7 RID: 6135
			KeywordAnimation = 128,
			// Token: 0x040017F8 RID: 6136
			KeywordLayout = 256,
			// Token: 0x040017F9 RID: 6137
			KeywordHosting = 1024,
			// Token: 0x040017FA RID: 6138
			KeywordHeapMeter = 2048,
			// Token: 0x040017FB RID: 6139
			KeywordGraphics = 4096,
			// Token: 0x040017FC RID: 6140
			KeywordDispatcher = 8192
		}

		// Token: 0x020002C5 RID: 709
		internal enum Event : ushort
		{
			// Token: 0x040017FE RID: 6142
			WClientCreateVisual = 1,
			// Token: 0x040017FF RID: 6143
			WClientAppCtor,
			// Token: 0x04001800 RID: 6144
			WClientAppRun,
			// Token: 0x04001801 RID: 6145
			WClientString,
			// Token: 0x04001802 RID: 6146
			WClientStringBegin,
			// Token: 0x04001803 RID: 6147
			WClientStringEnd,
			// Token: 0x04001804 RID: 6148
			WClientPropParentCheck,
			// Token: 0x04001805 RID: 6149
			UpdateVisualStateStart,
			// Token: 0x04001806 RID: 6150
			UpdateVisualStateEnd,
			// Token: 0x04001807 RID: 6151
			PerfElementIDName,
			// Token: 0x04001808 RID: 6152
			PerfElementIDAssignment,
			// Token: 0x04001809 RID: 6153
			WClientFontCache = 1001,
			// Token: 0x0400180A RID: 6154
			WClientInputMessage = 2001,
			// Token: 0x0400180B RID: 6155
			StylusEventQueued,
			// Token: 0x0400180C RID: 6156
			TouchDownReported,
			// Token: 0x0400180D RID: 6157
			TouchMoveReported,
			// Token: 0x0400180E RID: 6158
			TouchUpReported,
			// Token: 0x0400180F RID: 6159
			ManipulationReportFrame,
			// Token: 0x04001810 RID: 6160
			ManipulationEventRaised,
			// Token: 0x04001811 RID: 6161
			PenThreadPoolThreadAcquisition,
			// Token: 0x04001812 RID: 6162
			CreateStickyNoteBegin = 3001,
			// Token: 0x04001813 RID: 6163
			CreateStickyNoteEnd,
			// Token: 0x04001814 RID: 6164
			DeleteTextNoteBegin,
			// Token: 0x04001815 RID: 6165
			DeleteTextNoteEnd,
			// Token: 0x04001816 RID: 6166
			DeleteInkNoteBegin,
			// Token: 0x04001817 RID: 6167
			DeleteInkNoteEnd,
			// Token: 0x04001818 RID: 6168
			CreateHighlightBegin,
			// Token: 0x04001819 RID: 6169
			CreateHighlightEnd,
			// Token: 0x0400181A RID: 6170
			ClearHighlightBegin,
			// Token: 0x0400181B RID: 6171
			ClearHighlightEnd,
			// Token: 0x0400181C RID: 6172
			LoadAnnotationsBegin,
			// Token: 0x0400181D RID: 6173
			LoadAnnotationsEnd,
			// Token: 0x0400181E RID: 6174
			AddAnnotationBegin,
			// Token: 0x0400181F RID: 6175
			AddAnnotationEnd,
			// Token: 0x04001820 RID: 6176
			DeleteAnnotationBegin,
			// Token: 0x04001821 RID: 6177
			DeleteAnnotationEnd,
			// Token: 0x04001822 RID: 6178
			GetAnnotationByIdBegin,
			// Token: 0x04001823 RID: 6179
			GetAnnotationByIdEnd,
			// Token: 0x04001824 RID: 6180
			GetAnnotationByLocBegin,
			// Token: 0x04001825 RID: 6181
			GetAnnotationByLocEnd,
			// Token: 0x04001826 RID: 6182
			GetAnnotationsBegin,
			// Token: 0x04001827 RID: 6183
			GetAnnotationsEnd,
			// Token: 0x04001828 RID: 6184
			SerializeAnnotationBegin,
			// Token: 0x04001829 RID: 6185
			SerializeAnnotationEnd,
			// Token: 0x0400182A RID: 6186
			DeserializeAnnotationBegin,
			// Token: 0x0400182B RID: 6187
			DeserializeAnnotationEnd,
			// Token: 0x0400182C RID: 6188
			UpdateAnnotationWithSNCBegin,
			// Token: 0x0400182D RID: 6189
			UpdateAnnotationWithSNCEnd,
			// Token: 0x0400182E RID: 6190
			UpdateSNCWithAnnotationBegin,
			// Token: 0x0400182F RID: 6191
			UpdateSNCWithAnnotationEnd,
			// Token: 0x04001830 RID: 6192
			AnnotationTextChangedBegin,
			// Token: 0x04001831 RID: 6193
			AnnotationTextChangedEnd,
			// Token: 0x04001832 RID: 6194
			AnnotationInkChangedBegin,
			// Token: 0x04001833 RID: 6195
			AnnotationInkChangedEnd,
			// Token: 0x04001834 RID: 6196
			AddAttachedSNBegin,
			// Token: 0x04001835 RID: 6197
			AddAttachedSNEnd,
			// Token: 0x04001836 RID: 6198
			RemoveAttachedSNBegin,
			// Token: 0x04001837 RID: 6199
			RemoveAttachedSNEnd,
			// Token: 0x04001838 RID: 6200
			AddAttachedHighlightBegin,
			// Token: 0x04001839 RID: 6201
			AddAttachedHighlightEnd,
			// Token: 0x0400183A RID: 6202
			RemoveAttachedHighlightBegin,
			// Token: 0x0400183B RID: 6203
			RemoveAttachedHighlightEnd,
			// Token: 0x0400183C RID: 6204
			AddAttachedMHBegin,
			// Token: 0x0400183D RID: 6205
			AddAttachedMHEnd,
			// Token: 0x0400183E RID: 6206
			RemoveAttachedMHBegin,
			// Token: 0x0400183F RID: 6207
			RemoveAttachedMHEnd,
			// Token: 0x04001840 RID: 6208
			WClientParseBamlBegin = 4001,
			// Token: 0x04001841 RID: 6209
			WClientParseBamlEnd,
			// Token: 0x04001842 RID: 6210
			WClientParseXmlBegin,
			// Token: 0x04001843 RID: 6211
			WClientParseXmlEnd,
			// Token: 0x04001844 RID: 6212
			WClientParseFefCrInstBegin,
			// Token: 0x04001845 RID: 6213
			WClientParseFefCrInstEnd,
			// Token: 0x04001846 RID: 6214
			WClientParseInstVisTreeBegin,
			// Token: 0x04001847 RID: 6215
			WClientParseInstVisTreeEnd,
			// Token: 0x04001848 RID: 6216
			WClientParseRdrCrInstBegin,
			// Token: 0x04001849 RID: 6217
			WClientParseRdrCrInstEnd,
			// Token: 0x0400184A RID: 6218
			WClientParseRdrCrInFTypBegin,
			// Token: 0x0400184B RID: 6219
			WClientParseRdrCrInFTypEnd,
			// Token: 0x0400184C RID: 6220
			WClientResourceFindBegin,
			// Token: 0x0400184D RID: 6221
			WClientResourceFindEnd,
			// Token: 0x0400184E RID: 6222
			WClientResourceCacheValue,
			// Token: 0x0400184F RID: 6223
			WClientResourceCacheNull,
			// Token: 0x04001850 RID: 6224
			WClientResourceCacheMiss,
			// Token: 0x04001851 RID: 6225
			WClientResourceStock,
			// Token: 0x04001852 RID: 6226
			WClientResourceBamlAssembly,
			// Token: 0x04001853 RID: 6227
			WClientParseXamlBegin,
			// Token: 0x04001854 RID: 6228
			WClientParseXamlBamlInfo,
			// Token: 0x04001855 RID: 6229
			WClientParseXamlEnd,
			// Token: 0x04001856 RID: 6230
			WClientDRXFlushPageStart = 5001,
			// Token: 0x04001857 RID: 6231
			WClientDRXFlushPageStop,
			// Token: 0x04001858 RID: 6232
			WClientDRXSerializeTreeStart,
			// Token: 0x04001859 RID: 6233
			WClientDRXSerializeTreeEnd,
			// Token: 0x0400185A RID: 6234
			WClientDRXGetVisualStart,
			// Token: 0x0400185B RID: 6235
			WClientDRXGetVisualEnd,
			// Token: 0x0400185C RID: 6236
			WClientDRXReleaseWriterStart,
			// Token: 0x0400185D RID: 6237
			WClientDRXReleaseWriterEnd,
			// Token: 0x0400185E RID: 6238
			WClientDRXGetPrintCapStart,
			// Token: 0x0400185F RID: 6239
			WClientDRXGetPrintCapEnd,
			// Token: 0x04001860 RID: 6240
			WClientDRXPTProviderStart,
			// Token: 0x04001861 RID: 6241
			WClientDRXPTProviderEnd,
			// Token: 0x04001862 RID: 6242
			WClientDRXRasterStart,
			// Token: 0x04001863 RID: 6243
			WClientDRXRasterEnd,
			// Token: 0x04001864 RID: 6244
			WClientDRXOpenPackageBegin,
			// Token: 0x04001865 RID: 6245
			WClientDRXOpenPackageEnd,
			// Token: 0x04001866 RID: 6246
			WClientDRXGetStreamBegin,
			// Token: 0x04001867 RID: 6247
			WClientDRXGetStreamEnd,
			// Token: 0x04001868 RID: 6248
			WClientDRXPageVisible,
			// Token: 0x04001869 RID: 6249
			WClientDRXPageLoaded,
			// Token: 0x0400186A RID: 6250
			WClientDRXInvalidateView,
			// Token: 0x0400186B RID: 6251
			WClientDRXStyleCreated,
			// Token: 0x0400186C RID: 6252
			WClientDRXFindBegin,
			// Token: 0x0400186D RID: 6253
			WClientDRXFindEnd,
			// Token: 0x0400186E RID: 6254
			WClientDRXZoom,
			// Token: 0x0400186F RID: 6255
			WClientDRXEnsureOMBegin,
			// Token: 0x04001870 RID: 6256
			WClientDRXEnsureOMEnd,
			// Token: 0x04001871 RID: 6257
			WClientDRXTreeFlattenBegin,
			// Token: 0x04001872 RID: 6258
			WClientDRXTreeFlattenEnd,
			// Token: 0x04001873 RID: 6259
			WClientDRXAlphaFlattenBegin,
			// Token: 0x04001874 RID: 6260
			WClientDRXAlphaFlattenEnd,
			// Token: 0x04001875 RID: 6261
			WClientDRXGetDevModeBegin,
			// Token: 0x04001876 RID: 6262
			WClientDRXGetDevModeEnd,
			// Token: 0x04001877 RID: 6263
			WClientDRXStartDocBegin,
			// Token: 0x04001878 RID: 6264
			WClientDRXStartDocEnd,
			// Token: 0x04001879 RID: 6265
			WClientDRXEndDocBegin,
			// Token: 0x0400187A RID: 6266
			WClientDRXEndDocEnd,
			// Token: 0x0400187B RID: 6267
			WClientDRXStartPageBegin,
			// Token: 0x0400187C RID: 6268
			WClientDRXStartPageEnd,
			// Token: 0x0400187D RID: 6269
			WClientDRXEndPageBegin,
			// Token: 0x0400187E RID: 6270
			WClientDRXEndPageEnd,
			// Token: 0x0400187F RID: 6271
			WClientDRXCommitPageBegin,
			// Token: 0x04001880 RID: 6272
			WClientDRXCommitPageEnd,
			// Token: 0x04001881 RID: 6273
			WClientDRXConvertFontBegin,
			// Token: 0x04001882 RID: 6274
			WClientDRXConvertFontEnd,
			// Token: 0x04001883 RID: 6275
			WClientDRXConvertImageBegin,
			// Token: 0x04001884 RID: 6276
			WClientDRXConvertImageEnd,
			// Token: 0x04001885 RID: 6277
			WClientDRXSaveXpsBegin,
			// Token: 0x04001886 RID: 6278
			WClientDRXSaveXpsEnd,
			// Token: 0x04001887 RID: 6279
			WClientDRXLoadPrimitiveBegin,
			// Token: 0x04001888 RID: 6280
			WClientDRXLoadPrimitiveEnd,
			// Token: 0x04001889 RID: 6281
			WClientDRXSavePageBegin,
			// Token: 0x0400188A RID: 6282
			WClientDRXSavePageEnd,
			// Token: 0x0400188B RID: 6283
			WClientDRXSerializationBegin,
			// Token: 0x0400188C RID: 6284
			WClientDRXSerializationEnd,
			// Token: 0x0400188D RID: 6285
			WClientDRXReadStreamBegin,
			// Token: 0x0400188E RID: 6286
			WClientDRXReadStreamEnd,
			// Token: 0x0400188F RID: 6287
			WClientDRXGetPageBegin,
			// Token: 0x04001890 RID: 6288
			WClientDRXGetPageEnd,
			// Token: 0x04001891 RID: 6289
			WClientDRXLineDown,
			// Token: 0x04001892 RID: 6290
			WClientDRXPageDown,
			// Token: 0x04001893 RID: 6291
			WClientDRXPageJump,
			// Token: 0x04001894 RID: 6292
			WClientDRXLayoutBegin,
			// Token: 0x04001895 RID: 6293
			WClientDRXLayoutEnd,
			// Token: 0x04001896 RID: 6294
			WClientDRXInstantiated,
			// Token: 0x04001897 RID: 6295
			WClientTimeManagerTickBegin = 6001,
			// Token: 0x04001898 RID: 6296
			WClientTimeManagerTickEnd,
			// Token: 0x04001899 RID: 6297
			WClientLayoutBegin = 7001,
			// Token: 0x0400189A RID: 6298
			WClientLayoutEnd,
			// Token: 0x0400189B RID: 6299
			WClientMeasureBegin = 7005,
			// Token: 0x0400189C RID: 6300
			WClientMeasureAbort,
			// Token: 0x0400189D RID: 6301
			WClientMeasureEnd,
			// Token: 0x0400189E RID: 6302
			WClientMeasureElementBegin,
			// Token: 0x0400189F RID: 6303
			WClientMeasureElementEnd,
			// Token: 0x040018A0 RID: 6304
			WClientArrangeBegin,
			// Token: 0x040018A1 RID: 6305
			WClientArrangeAbort,
			// Token: 0x040018A2 RID: 6306
			WClientArrangeEnd,
			// Token: 0x040018A3 RID: 6307
			WClientArrangeElementBegin,
			// Token: 0x040018A4 RID: 6308
			WClientArrangeElementEnd,
			// Token: 0x040018A5 RID: 6309
			WClientLayoutAbort,
			// Token: 0x040018A6 RID: 6310
			WClientLayoutFireSizeChangedBegin,
			// Token: 0x040018A7 RID: 6311
			WClientLayoutFireSizeChangedEnd,
			// Token: 0x040018A8 RID: 6312
			WClientLayoutFireLayoutUpdatedBegin,
			// Token: 0x040018A9 RID: 6313
			WClientLayoutFireLayoutUpdatedEnd,
			// Token: 0x040018AA RID: 6314
			WClientLayoutFireAutomationEventsBegin,
			// Token: 0x040018AB RID: 6315
			WClientLayoutFireAutomationEventsEnd,
			// Token: 0x040018AC RID: 6316
			WClientLayoutException,
			// Token: 0x040018AD RID: 6317
			WClientLayoutInvalidated,
			// Token: 0x040018AE RID: 6318
			WpfHostUm_WinMainStart = 9003,
			// Token: 0x040018AF RID: 6319
			WpfHostUm_WinMainEnd,
			// Token: 0x040018B0 RID: 6320
			WpfHostUm_InvokingBrowser,
			// Token: 0x040018B1 RID: 6321
			WpfHostUm_LaunchingRestrictedProcess,
			// Token: 0x040018B2 RID: 6322
			WpfHostUm_EnteringMessageLoop,
			// Token: 0x040018B3 RID: 6323
			WpfHostUm_ClassFactoryCreateInstance,
			// Token: 0x040018B4 RID: 6324
			WpfHostUm_ReadingDeplManifestStart,
			// Token: 0x040018B5 RID: 6325
			WpfHostUm_ReadingDeplManifestEnd,
			// Token: 0x040018B6 RID: 6326
			WpfHostUm_ReadingAppManifestStart,
			// Token: 0x040018B7 RID: 6327
			WpfHostUm_ReadingAppManifestEnd,
			// Token: 0x040018B8 RID: 6328
			WpfHostUm_ParsingMarkupVersionStart,
			// Token: 0x040018B9 RID: 6329
			WpfHostUm_ParsingMarkupVersionEnd,
			// Token: 0x040018BA RID: 6330
			WpfHostUm_IPersistFileLoad,
			// Token: 0x040018BB RID: 6331
			WpfHostUm_IPersistMonikerLoadStart,
			// Token: 0x040018BC RID: 6332
			WpfHostUm_IPersistMonikerLoadEnd,
			// Token: 0x040018BD RID: 6333
			WpfHostUm_BindProgress,
			// Token: 0x040018BE RID: 6334
			WpfHostUm_OnStopBinding,
			// Token: 0x040018BF RID: 6335
			WpfHostUm_VersionAttach,
			// Token: 0x040018C0 RID: 6336
			WpfHostUm_VersionActivateStart,
			// Token: 0x040018C1 RID: 6337
			WpfHostUm_VersionActivateEnd,
			// Token: 0x040018C2 RID: 6338
			WpfHostUm_StartingCLRStart,
			// Token: 0x040018C3 RID: 6339
			WpfHostUm_StartingCLREnd,
			// Token: 0x040018C4 RID: 6340
			WpfHostUm_IHlinkTargetNavigateStart,
			// Token: 0x040018C5 RID: 6341
			WpfHostUm_IHlinkTargetNavigateEnd,
			// Token: 0x040018C6 RID: 6342
			WpfHostUm_ReadyStateChanged,
			// Token: 0x040018C7 RID: 6343
			WpfHostUm_InitDocHostStart,
			// Token: 0x040018C8 RID: 6344
			WpfHostUm_InitDocHostEnd,
			// Token: 0x040018C9 RID: 6345
			WpfHostUm_MergingMenusStart,
			// Token: 0x040018CA RID: 6346
			WpfHostUm_MergingMenusEnd,
			// Token: 0x040018CB RID: 6347
			WpfHostUm_UIActivationStart,
			// Token: 0x040018CC RID: 6348
			WpfHostUm_UIActivationEnd,
			// Token: 0x040018CD RID: 6349
			WpfHostUm_LoadingResourceDLLStart,
			// Token: 0x040018CE RID: 6350
			WpfHostUm_LoadingResourceDLLEnd,
			// Token: 0x040018CF RID: 6351
			WpfHostUm_OleCmdQueryStatusStart,
			// Token: 0x040018D0 RID: 6352
			WpfHostUm_OleCmdQueryStatusEnd,
			// Token: 0x040018D1 RID: 6353
			WpfHostUm_OleCmdExecStart,
			// Token: 0x040018D2 RID: 6354
			WpfHostUm_OleCmdExecEnd,
			// Token: 0x040018D3 RID: 6355
			WpfHostUm_ProgressPageShown,
			// Token: 0x040018D4 RID: 6356
			WpfHostUm_AdHocProfile1Start,
			// Token: 0x040018D5 RID: 6357
			WpfHostUm_AdHocProfile1End,
			// Token: 0x040018D6 RID: 6358
			WpfHostUm_AdHocProfile2Start,
			// Token: 0x040018D7 RID: 6359
			WpfHostUm_AdHocProfile2End,
			// Token: 0x040018D8 RID: 6360
			WpfHost_DocObjHostCreated,
			// Token: 0x040018D9 RID: 6361
			WpfHost_XappLauncherAppStartup,
			// Token: 0x040018DA RID: 6362
			WpfHost_XappLauncherAppExit,
			// Token: 0x040018DB RID: 6363
			WpfHost_DocObjHostRunApplicationStart,
			// Token: 0x040018DC RID: 6364
			WpfHost_DocObjHostRunApplicationEnd,
			// Token: 0x040018DD RID: 6365
			WpfHost_ClickOnceActivationStart,
			// Token: 0x040018DE RID: 6366
			WpfHost_ClickOnceActivationEnd,
			// Token: 0x040018DF RID: 6367
			WpfHost_InitAppProxyStart,
			// Token: 0x040018E0 RID: 6368
			WpfHost_InitAppProxyEnd,
			// Token: 0x040018E1 RID: 6369
			WpfHost_AppProxyCtor,
			// Token: 0x040018E2 RID: 6370
			WpfHost_RootBrowserWindowSetupStart,
			// Token: 0x040018E3 RID: 6371
			WpfHost_RootBrowserWindowSetupEnd,
			// Token: 0x040018E4 RID: 6372
			WpfHost_AppProxyRunStart,
			// Token: 0x040018E5 RID: 6373
			WpfHost_AppProxyRunEnd,
			// Token: 0x040018E6 RID: 6374
			WpfHost_AppDomainManagerCctor,
			// Token: 0x040018E7 RID: 6375
			WpfHost_ApplicationActivatorCreateInstanceStart,
			// Token: 0x040018E8 RID: 6376
			WpfHost_ApplicationActivatorCreateInstanceEnd,
			// Token: 0x040018E9 RID: 6377
			WpfHost_DetermineApplicationTrustStart,
			// Token: 0x040018EA RID: 6378
			WpfHost_DetermineApplicationTrustEnd,
			// Token: 0x040018EB RID: 6379
			WpfHost_FirstTimeActivation,
			// Token: 0x040018EC RID: 6380
			WpfHost_GetDownloadPageStart,
			// Token: 0x040018ED RID: 6381
			WpfHost_GetDownloadPageEnd,
			// Token: 0x040018EE RID: 6382
			WpfHost_DownloadDeplManifestStart,
			// Token: 0x040018EF RID: 6383
			WpfHost_DownloadDeplManifestEnd,
			// Token: 0x040018F0 RID: 6384
			WpfHost_AssertAppRequirementsStart,
			// Token: 0x040018F1 RID: 6385
			WpfHost_AssertAppRequirementsEnd,
			// Token: 0x040018F2 RID: 6386
			WpfHost_DownloadApplicationStart,
			// Token: 0x040018F3 RID: 6387
			WpfHost_DownloadApplicationEnd,
			// Token: 0x040018F4 RID: 6388
			WpfHost_DownloadProgressUpdate,
			// Token: 0x040018F5 RID: 6389
			WpfHost_XappLauncherAppNavigated,
			// Token: 0x040018F6 RID: 6390
			WpfHost_UpdateBrowserCommandsStart = 9077,
			// Token: 0x040018F7 RID: 6391
			WpfHost_UpdateBrowserCommandsEnd,
			// Token: 0x040018F8 RID: 6392
			WpfHost_PostShutdown,
			// Token: 0x040018F9 RID: 6393
			WpfHost_AbortingActivation,
			// Token: 0x040018FA RID: 6394
			WpfHost_IBHSRunStart,
			// Token: 0x040018FB RID: 6395
			WpfHost_IBHSRunEnd,
			// Token: 0x040018FC RID: 6396
			Wpf_NavigationAsyncWorkItem,
			// Token: 0x040018FD RID: 6397
			Wpf_NavigationWebResponseReceived,
			// Token: 0x040018FE RID: 6398
			Wpf_NavigationEnd,
			// Token: 0x040018FF RID: 6399
			Wpf_NavigationContentRendered,
			// Token: 0x04001900 RID: 6400
			Wpf_NavigationStart,
			// Token: 0x04001901 RID: 6401
			Wpf_NavigationLaunchBrowser,
			// Token: 0x04001902 RID: 6402
			Wpf_NavigationPageFunctionReturn,
			// Token: 0x04001903 RID: 6403
			DrawBitmapInfo = 11001,
			// Token: 0x04001904 RID: 6404
			BitmapCopyInfo,
			// Token: 0x04001905 RID: 6405
			SetClipInfo,
			// Token: 0x04001906 RID: 6406
			DWMDraw_ClearStart,
			// Token: 0x04001907 RID: 6407
			DWMDraw_ClearEnd,
			// Token: 0x04001908 RID: 6408
			DWMDraw_BitmapStart,
			// Token: 0x04001909 RID: 6409
			DWMDraw_BitmapEnd,
			// Token: 0x0400190A RID: 6410
			DWMDraw_RectangleStart,
			// Token: 0x0400190B RID: 6411
			DWMDraw_RectangleEnd,
			// Token: 0x0400190C RID: 6412
			DWMDraw_GeometryStart,
			// Token: 0x0400190D RID: 6413
			DWMDraw_GeometryEnd,
			// Token: 0x0400190E RID: 6414
			DWMDraw_ImageStart,
			// Token: 0x0400190F RID: 6415
			DWMDraw_ImageEnd,
			// Token: 0x04001910 RID: 6416
			DWMDraw_GlyphRunStart,
			// Token: 0x04001911 RID: 6417
			DWMDraw_GlyphRunEnd,
			// Token: 0x04001912 RID: 6418
			DWMDraw_BeginLayerStart,
			// Token: 0x04001913 RID: 6419
			DWMDraw_BeginLayerEnd,
			// Token: 0x04001914 RID: 6420
			DWMDraw_EndLayerStart,
			// Token: 0x04001915 RID: 6421
			DWMDraw_EndLayerEnd,
			// Token: 0x04001916 RID: 6422
			DWMDraw_ClippedBitmapStart,
			// Token: 0x04001917 RID: 6423
			DWMDraw_ClippedBitmapEnd,
			// Token: 0x04001918 RID: 6424
			DWMDraw_Info,
			// Token: 0x04001919 RID: 6425
			LayerEventStart,
			// Token: 0x0400191A RID: 6426
			LayerEventEnd,
			// Token: 0x0400191B RID: 6427
			WClientDesktopRTCreateBegin,
			// Token: 0x0400191C RID: 6428
			WClientDesktopRTCreateEnd,
			// Token: 0x0400191D RID: 6429
			WClientUceProcessQueueBegin,
			// Token: 0x0400191E RID: 6430
			WClientUceProcessQueueEnd,
			// Token: 0x0400191F RID: 6431
			WClientUceProcessQueueInfo,
			// Token: 0x04001920 RID: 6432
			WClientUcePrecomputeBegin,
			// Token: 0x04001921 RID: 6433
			WClientUcePrecomputeEnd,
			// Token: 0x04001922 RID: 6434
			WClientUceRenderBegin,
			// Token: 0x04001923 RID: 6435
			WClientUceRenderEnd,
			// Token: 0x04001924 RID: 6436
			WClientUcePresentBegin,
			// Token: 0x04001925 RID: 6437
			WClientUcePresentEnd,
			// Token: 0x04001926 RID: 6438
			WClientUceResponse,
			// Token: 0x04001927 RID: 6439
			WClientUceCheckDeviceStateInfo,
			// Token: 0x04001928 RID: 6440
			VisualCacheAlloc,
			// Token: 0x04001929 RID: 6441
			VisualCacheUpdate,
			// Token: 0x0400192A RID: 6442
			CreateChannel,
			// Token: 0x0400192B RID: 6443
			CreateOrAddResourceOnChannel,
			// Token: 0x0400192C RID: 6444
			CreateWpfGfxResource,
			// Token: 0x0400192D RID: 6445
			ReleaseOnChannel,
			// Token: 0x0400192E RID: 6446
			UnexpectedSoftwareFallback,
			// Token: 0x0400192F RID: 6447
			WClientInterlockedRenderBegin,
			// Token: 0x04001930 RID: 6448
			WClientInterlockedRenderEnd,
			// Token: 0x04001931 RID: 6449
			WClientRenderHandlerBegin,
			// Token: 0x04001932 RID: 6450
			WClientRenderHandlerEnd,
			// Token: 0x04001933 RID: 6451
			WClientAnimRenderHandlerBegin,
			// Token: 0x04001934 RID: 6452
			WClientAnimRenderHandlerEnd,
			// Token: 0x04001935 RID: 6453
			WClientMediaRenderBegin,
			// Token: 0x04001936 RID: 6454
			WClientMediaRenderEnd,
			// Token: 0x04001937 RID: 6455
			WClientPostRender,
			// Token: 0x04001938 RID: 6456
			WClientQPCFrequency,
			// Token: 0x04001939 RID: 6457
			WClientPrecomputeSceneBegin,
			// Token: 0x0400193A RID: 6458
			WClientPrecomputeSceneEnd,
			// Token: 0x0400193B RID: 6459
			WClientCompileSceneBegin,
			// Token: 0x0400193C RID: 6460
			WClientCompileSceneEnd,
			// Token: 0x0400193D RID: 6461
			WClientUIResponse,
			// Token: 0x0400193E RID: 6462
			WClientUICommitChannel,
			// Token: 0x0400193F RID: 6463
			WClientUceNotifyPresent,
			// Token: 0x04001940 RID: 6464
			WClientScheduleRender,
			// Token: 0x04001941 RID: 6465
			WClientOnRenderBegin,
			// Token: 0x04001942 RID: 6466
			WClientOnRenderEnd,
			// Token: 0x04001943 RID: 6467
			WClientCreateIRT,
			// Token: 0x04001944 RID: 6468
			WClientPotentialIRTResource,
			// Token: 0x04001945 RID: 6469
			WClientUIContextDispatchBegin = 12001,
			// Token: 0x04001946 RID: 6470
			WClientUIContextDispatchEnd,
			// Token: 0x04001947 RID: 6471
			WClientUIContextPost,
			// Token: 0x04001948 RID: 6472
			WClientUIContextAbort,
			// Token: 0x04001949 RID: 6473
			WClientUIContextPromote,
			// Token: 0x0400194A RID: 6474
			WClientUIContextIdle
		}
	}
}

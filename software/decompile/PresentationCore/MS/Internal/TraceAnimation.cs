using System;
using System.Diagnostics;

namespace MS.Internal
{
	// Token: 0x02000114 RID: 276
	internal static class TraceAnimation
	{
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x000A540D File Offset: 0x000A3A0D
		public static AvTraceDetails StoryboardBegin
		{
			get
			{
				if (TraceAnimation._StoryboardBegin == null)
				{
					TraceAnimation._StoryboardBegin = new AvTraceDetails(1, new string[]
					{
						"Storyboard has begun"
					});
				}
				return TraceAnimation._StoryboardBegin;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x000A5434 File Offset: 0x000A3A34
		public static AvTraceDetails StoryboardPause
		{
			get
			{
				if (TraceAnimation._StoryboardPause == null)
				{
					TraceAnimation._StoryboardPause = new AvTraceDetails(2, new string[]
					{
						"Storyboard has been paused"
					});
				}
				return TraceAnimation._StoryboardPause;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x000A545B File Offset: 0x000A3A5B
		public static AvTraceDetails StoryboardRemove
		{
			get
			{
				if (TraceAnimation._StoryboardRemove == null)
				{
					TraceAnimation._StoryboardRemove = new AvTraceDetails(3, new string[]
					{
						"Storyboard has been removed"
					});
				}
				return TraceAnimation._StoryboardRemove;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x000A5482 File Offset: 0x000A3A82
		public static AvTraceDetails StoryboardResume
		{
			get
			{
				if (TraceAnimation._StoryboardResume == null)
				{
					TraceAnimation._StoryboardResume = new AvTraceDetails(4, new string[]
					{
						"Storyboard has been resumed"
					});
				}
				return TraceAnimation._StoryboardResume;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x000A54A9 File Offset: 0x000A3AA9
		public static AvTraceDetails StoryboardStop
		{
			get
			{
				if (TraceAnimation._StoryboardStop == null)
				{
					TraceAnimation._StoryboardStop = new AvTraceDetails(5, new string[]
					{
						"Storyboard has been stopped"
					});
				}
				return TraceAnimation._StoryboardStop;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x000A54D0 File Offset: 0x000A3AD0
		public static AvTraceDetails StoryboardNotApplied
		{
			get
			{
				if (TraceAnimation._StoryboardNotApplied == null)
				{
					TraceAnimation._StoryboardNotApplied = new AvTraceDetails(6, new string[]
					{
						"Unable to perform action because the specified Storyboard was never applied to this object for interactive control."
					});
				}
				return TraceAnimation._StoryboardNotApplied;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x000A54F7 File Offset: 0x000A3AF7
		public static AvTraceDetails AnimateStorageValidationFailed
		{
			get
			{
				if (TraceAnimation._AnimateStorageValidationFailed == null)
				{
					TraceAnimation._AnimateStorageValidationFailed = new AvTraceDetails(7, new string[]
					{
						"Animated property failed validation. Animated value not set."
					});
				}
				return TraceAnimation._AnimateStorageValidationFailed;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x000A551E File Offset: 0x000A3B1E
		public static AvTraceDetails AnimateStorageValidationNoLongerFailing
		{
			get
			{
				if (TraceAnimation._AnimateStorageValidationNoLongerFailing == null)
				{
					TraceAnimation._AnimateStorageValidationNoLongerFailing = new AvTraceDetails(8, new string[]
					{
						"Animated property no longer failing validation."
					});
				}
				return TraceAnimation._AnimateStorageValidationNoLongerFailing;
			}
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x000A5545 File Offset: 0x000A3B45
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, params object[] parameters)
		{
			TraceAnimation._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, parameters);
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x000A5566 File Offset: 0x000A3B66
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails)
		{
			TraceAnimation._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[0]);
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x000A558C File Offset: 0x000A3B8C
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1)
		{
			TraceAnimation._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1
			});
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x000A55C4 File Offset: 0x000A3BC4
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1, object p2)
		{
			TraceAnimation._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2
			});
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x000A5600 File Offset: 0x000A3C00
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1, object p2, object p3)
		{
			TraceAnimation._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2,
				p3
			});
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x000A563E File Offset: 0x000A3C3E
		public static void TraceActivityItem(AvTraceDetails traceDetails, params object[] parameters)
		{
			TraceAnimation._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, parameters);
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x000A565D File Offset: 0x000A3C5D
		public static void TraceActivityItem(AvTraceDetails traceDetails)
		{
			TraceAnimation._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[0]);
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x000A5681 File Offset: 0x000A3C81
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1)
		{
			TraceAnimation._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1
			});
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x000A56A9 File Offset: 0x000A3CA9
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1, object p2)
		{
			TraceAnimation._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2
			});
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x000A56D5 File Offset: 0x000A3CD5
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1, object p2, object p3)
		{
			TraceAnimation._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2,
				p3
			});
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x000A5705 File Offset: 0x000A3D05
		public static bool IsEnabled
		{
			get
			{
				return TraceAnimation._avTrace != null && TraceAnimation._avTrace.IsEnabled;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x000A571A File Offset: 0x000A3D1A
		public static bool IsEnabledOverride
		{
			get
			{
				return TraceAnimation._avTrace.IsEnabledOverride;
			}
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x000A5726 File Offset: 0x000A3D26
		public static void Refresh()
		{
			TraceAnimation._avTrace.Refresh();
		}

		// Token: 0x04000A40 RID: 2624
		private static AvTrace _avTrace = new AvTrace(() => PresentationTraceSources.AnimationSource, delegate()
		{
			PresentationTraceSources._AnimationSource = null;
		});

		// Token: 0x04000A41 RID: 2625
		private static AvTraceDetails _StoryboardBegin;

		// Token: 0x04000A42 RID: 2626
		private static AvTraceDetails _StoryboardPause;

		// Token: 0x04000A43 RID: 2627
		private static AvTraceDetails _StoryboardRemove;

		// Token: 0x04000A44 RID: 2628
		private static AvTraceDetails _StoryboardResume;

		// Token: 0x04000A45 RID: 2629
		private static AvTraceDetails _StoryboardStop;

		// Token: 0x04000A46 RID: 2630
		private static AvTraceDetails _StoryboardNotApplied;

		// Token: 0x04000A47 RID: 2631
		private static AvTraceDetails _AnimateStorageValidationFailed;

		// Token: 0x04000A48 RID: 2632
		private static AvTraceDetails _AnimateStorageValidationNoLongerFailing;
	}
}

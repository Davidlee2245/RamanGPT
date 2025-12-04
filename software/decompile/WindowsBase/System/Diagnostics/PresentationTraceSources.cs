using System;
using System.Windows;
using MS.Internal;

namespace System.Diagnostics
{
	// Token: 0x02000121 RID: 289
	public static class PresentationTraceSources
	{
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x00048659 File Offset: 0x00046C59
		public static TraceSource DependencyPropertySource
		{
			get
			{
				if (PresentationTraceSources._DependencyPropertySource == null)
				{
					PresentationTraceSources._DependencyPropertySource = PresentationTraceSources.CreateTraceSource("System.Windows.DependencyProperty");
				}
				return PresentationTraceSources._DependencyPropertySource;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x00048676 File Offset: 0x00046C76
		public static TraceSource FreezableSource
		{
			get
			{
				if (PresentationTraceSources._FreezableSource == null)
				{
					PresentationTraceSources._FreezableSource = PresentationTraceSources.CreateTraceSource("System.Windows.Freezable");
				}
				return PresentationTraceSources._FreezableSource;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x00048693 File Offset: 0x00046C93
		public static TraceSource NameScopeSource
		{
			get
			{
				if (PresentationTraceSources._NameScopeSource == null)
				{
					PresentationTraceSources._NameScopeSource = PresentationTraceSources.CreateTraceSource("System.Windows.NameScope");
				}
				return PresentationTraceSources._NameScopeSource;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x000486B0 File Offset: 0x00046CB0
		public static TraceSource RoutedEventSource
		{
			get
			{
				if (PresentationTraceSources._RoutedEventSource == null)
				{
					PresentationTraceSources._RoutedEventSource = PresentationTraceSources.CreateTraceSource("System.Windows.RoutedEvent");
				}
				return PresentationTraceSources._RoutedEventSource;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x000486CD File Offset: 0x00046CCD
		public static TraceSource AnimationSource
		{
			get
			{
				if (PresentationTraceSources._AnimationSource == null)
				{
					PresentationTraceSources._AnimationSource = PresentationTraceSources.CreateTraceSource("System.Windows.Media.Animation");
				}
				return PresentationTraceSources._AnimationSource;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x000486EA File Offset: 0x00046CEA
		public static TraceSource DataBindingSource
		{
			get
			{
				if (PresentationTraceSources._DataBindingSource == null)
				{
					PresentationTraceSources._DataBindingSource = PresentationTraceSources.CreateTraceSource("System.Windows.Data");
				}
				return PresentationTraceSources._DataBindingSource;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x00048707 File Offset: 0x00046D07
		public static TraceSource DocumentsSource
		{
			get
			{
				if (PresentationTraceSources._DocumentsSource == null)
				{
					PresentationTraceSources._DocumentsSource = PresentationTraceSources.CreateTraceSource("System.Windows.Documents");
				}
				return PresentationTraceSources._DocumentsSource;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x00048724 File Offset: 0x00046D24
		public static TraceSource ResourceDictionarySource
		{
			get
			{
				if (PresentationTraceSources._ResourceDictionarySource == null)
				{
					PresentationTraceSources._ResourceDictionarySource = PresentationTraceSources.CreateTraceSource("System.Windows.ResourceDictionary");
				}
				return PresentationTraceSources._ResourceDictionarySource;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x00048741 File Offset: 0x00046D41
		public static TraceSource MarkupSource
		{
			get
			{
				if (PresentationTraceSources._MarkupSource == null)
				{
					PresentationTraceSources._MarkupSource = PresentationTraceSources.CreateTraceSource("System.Windows.Markup");
				}
				return PresentationTraceSources._MarkupSource;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x0004875E File Offset: 0x00046D5E
		public static TraceSource HwndHostSource
		{
			get
			{
				if (PresentationTraceSources._HwndHostSource == null)
				{
					PresentationTraceSources._HwndHostSource = PresentationTraceSources.CreateTraceSource("System.Windows.Interop.HwndHost");
				}
				return PresentationTraceSources._HwndHostSource;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x0004877B File Offset: 0x00046D7B
		public static TraceSource ShellSource
		{
			get
			{
				if (PresentationTraceSources._ShellSource == null)
				{
					PresentationTraceSources._ShellSource = PresentationTraceSources.CreateTraceSource("System.Windows.Shell");
				}
				return PresentationTraceSources._ShellSource;
			}
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00048798 File Offset: 0x00046D98
		public static PresentationTraceLevel GetTraceLevel(object element)
		{
			return TraceLevelStore.GetTraceLevel(element);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x000487A0 File Offset: 0x00046DA0
		public static void SetTraceLevel(object element, PresentationTraceLevel traceLevel)
		{
			TraceLevelStore.SetTraceLevel(element, traceLevel);
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x000487A9 File Offset: 0x00046DA9
		public static void Refresh()
		{
			AvTrace.OnRefresh();
			Trace.Refresh();
			if (PresentationTraceSources.TraceRefresh != null)
			{
				PresentationTraceSources.TraceRefresh();
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060009FE RID: 2558 RVA: 0x000487C8 File Offset: 0x00046DC8
		// (remove) Token: 0x060009FF RID: 2559 RVA: 0x000487FC File Offset: 0x00046DFC
		internal static event TraceRefreshEventHandler TraceRefresh;

		// Token: 0x06000A00 RID: 2560 RVA: 0x00048830 File Offset: 0x00046E30
		private static TraceSource CreateTraceSource(string sourceName)
		{
			TraceSource traceSource = new TraceSource(sourceName);
			if (traceSource.Switch.Level == SourceLevels.Off && AvTrace.IsDebuggerAttached())
			{
				traceSource.Switch.Level = SourceLevels.Warning;
			}
			return traceSource;
		}

		// Token: 0x04001126 RID: 4390
		internal static TraceSource _DependencyPropertySource;

		// Token: 0x04001127 RID: 4391
		internal static TraceSource _FreezableSource;

		// Token: 0x04001128 RID: 4392
		internal static TraceSource _NameScopeSource;

		// Token: 0x04001129 RID: 4393
		internal static TraceSource _RoutedEventSource;

		// Token: 0x0400112A RID: 4394
		internal static TraceSource _AnimationSource;

		// Token: 0x0400112B RID: 4395
		internal static TraceSource _DataBindingSource;

		// Token: 0x0400112C RID: 4396
		internal static TraceSource _DocumentsSource;

		// Token: 0x0400112D RID: 4397
		internal static TraceSource _ResourceDictionarySource;

		// Token: 0x0400112E RID: 4398
		internal static TraceSource _MarkupSource;

		// Token: 0x0400112F RID: 4399
		internal static TraceSource _HwndHostSource;

		// Token: 0x04001130 RID: 4400
		internal static TraceSource _ShellSource;

		// Token: 0x04001131 RID: 4401
		public static readonly DependencyProperty TraceLevelProperty = DependencyProperty.RegisterAttached("TraceLevel", typeof(PresentationTraceLevel), typeof(PresentationTraceSources));
	}
}

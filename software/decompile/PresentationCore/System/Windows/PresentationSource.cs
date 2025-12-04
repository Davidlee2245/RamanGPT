using System;
using System.Collections;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x020000B4 RID: 180
	public abstract class PresentationSource : DispatcherObject
	{
		// Token: 0x0600022B RID: 555 RVA: 0x000884F9 File Offset: 0x00086AF9
		internal virtual IInputProvider GetInputProvider(Type inputDevice)
		{
			return null;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x000884FC File Offset: 0x00086AFC
		public static PresentationSource FromVisual(Visual visual)
		{
			return PresentationSource.CriticalFromVisual(visual);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x000884FC File Offset: 0x00086AFC
		public static PresentationSource FromDependencyObject(DependencyObject dependencyObject)
		{
			return PresentationSource.CriticalFromVisual(dependencyObject);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00088504 File Offset: 0x00086B04
		public static void AddSourceChangedHandler(IInputElement element, SourceChangedEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (!InputElement.IsValid(element))
			{
				throw new ArgumentException(SR.Get("Invalid_IInputElement"), "element");
			}
			DependencyObject dependencyObject = (DependencyObject)element;
			if (handler != null)
			{
				if (InputElement.IsUIElement(dependencyObject))
				{
					UIElement uielement = dependencyObject as UIElement;
					uielement.AddHandler(PresentationSource.SourceChangedEvent, handler);
					FrugalObjectList<RoutedEventHandlerInfo> frugalObjectList = uielement.EventHandlersStore[PresentationSource.SourceChangedEvent];
					if (1 == frugalObjectList.Count)
					{
						uielement.VisualAncestorChanged += uielement.OnVisualAncestorChanged;
						PresentationSource.AddElementToWatchList(uielement);
						return;
					}
				}
				else if (InputElement.IsUIElement3D(dependencyObject))
				{
					UIElement3D uielement3D = dependencyObject as UIElement3D;
					uielement3D.AddHandler(PresentationSource.SourceChangedEvent, handler);
					FrugalObjectList<RoutedEventHandlerInfo> frugalObjectList = uielement3D.EventHandlersStore[PresentationSource.SourceChangedEvent];
					if (1 == frugalObjectList.Count)
					{
						uielement3D.VisualAncestorChanged += uielement3D.OnVisualAncestorChanged;
						PresentationSource.AddElementToWatchList(uielement3D);
						return;
					}
				}
				else
				{
					ContentElement contentElement = dependencyObject as ContentElement;
					contentElement.AddHandler(PresentationSource.SourceChangedEvent, handler);
					FrugalObjectList<RoutedEventHandlerInfo> frugalObjectList = contentElement.EventHandlersStore[PresentationSource.SourceChangedEvent];
					if (1 == frugalObjectList.Count)
					{
						PresentationSource.AddElementToWatchList(contentElement);
					}
				}
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00088620 File Offset: 0x00086C20
		public static void RemoveSourceChangedHandler(IInputElement e, SourceChangedEventHandler handler)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			if (!InputElement.IsValid(e))
			{
				throw new ArgumentException(SR.Get("Invalid_IInputElement"), "e");
			}
			DependencyObject dependencyObject = (DependencyObject)e;
			if (handler != null)
			{
				FrugalObjectList<RoutedEventHandlerInfo> frugalObjectList = null;
				if (InputElement.IsUIElement(dependencyObject))
				{
					UIElement uielement = dependencyObject as UIElement;
					uielement.RemoveHandler(PresentationSource.SourceChangedEvent, handler);
					EventHandlersStore eventHandlersStore = uielement.EventHandlersStore;
					if (eventHandlersStore != null)
					{
						frugalObjectList = eventHandlersStore[PresentationSource.SourceChangedEvent];
					}
					if (frugalObjectList == null || frugalObjectList.Count == 0)
					{
						uielement.VisualAncestorChanged -= uielement.OnVisualAncestorChanged;
						PresentationSource.RemoveElementFromWatchList(uielement);
						return;
					}
				}
				else if (InputElement.IsUIElement3D(dependencyObject))
				{
					UIElement3D uielement3D = dependencyObject as UIElement3D;
					uielement3D.RemoveHandler(PresentationSource.SourceChangedEvent, handler);
					EventHandlersStore eventHandlersStore = uielement3D.EventHandlersStore;
					if (eventHandlersStore != null)
					{
						frugalObjectList = eventHandlersStore[PresentationSource.SourceChangedEvent];
					}
					if (frugalObjectList == null || frugalObjectList.Count == 0)
					{
						uielement3D.VisualAncestorChanged -= uielement3D.OnVisualAncestorChanged;
						PresentationSource.RemoveElementFromWatchList(uielement3D);
						return;
					}
				}
				else
				{
					ContentElement contentElement = dependencyObject as ContentElement;
					contentElement.RemoveHandler(PresentationSource.SourceChangedEvent, handler);
					EventHandlersStore eventHandlersStore = contentElement.EventHandlersStore;
					if (eventHandlersStore != null)
					{
						frugalObjectList = eventHandlersStore[PresentationSource.SourceChangedEvent];
					}
					if (frugalObjectList == null || frugalObjectList.Count == 0)
					{
						PresentationSource.RemoveElementFromWatchList(contentElement);
					}
				}
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00088758 File Offset: 0x00086D58
		[FriendAccessAllowed]
		internal static void OnAncestorChanged(ContentElement ce)
		{
			if (ce == null)
			{
				throw new ArgumentNullException("ce");
			}
			if ((bool)ce.GetValue(PresentationSource.GetsSourceChangedEventProperty))
			{
				PresentationSource.UpdateSourceOfElement(ce, null, null);
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00088783 File Offset: 0x00086D83
		public CompositionTarget CompositionTarget
		{
			get
			{
				return this.GetCompositionTargetCore();
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000232 RID: 562
		// (set) Token: 0x06000233 RID: 563
		public abstract Visual RootVisual { get; set; }

		// Token: 0x06000234 RID: 564 RVA: 0x0008878B File Offset: 0x00086D8B
		internal void PushMenuMode()
		{
			this._menuModeCount++;
			if (1 == this._menuModeCount)
			{
				this.OnEnterMenuMode();
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000887AA File Offset: 0x00086DAA
		internal void PopMenuMode()
		{
			if (this._menuModeCount <= 0)
			{
				throw new InvalidOperationException();
			}
			this._menuModeCount--;
			if (this._menuModeCount == 0)
			{
				this.OnLeaveMenuMode();
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void OnEnterMenuMode()
		{
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void OnLeaveMenuMode()
		{
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000238 RID: 568
		public abstract bool IsDisposed { get; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000239 RID: 569 RVA: 0x000887D7 File Offset: 0x00086DD7
		public static IEnumerable CurrentSources
		{
			get
			{
				return PresentationSource.CriticalCurrentSources;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600023A RID: 570 RVA: 0x000887E0 File Offset: 0x00086DE0
		// (remove) Token: 0x0600023B RID: 571 RVA: 0x00088818 File Offset: 0x00086E18
		public event EventHandler ContentRendered;

		// Token: 0x0600023C RID: 572
		protected abstract CompositionTarget GetCompositionTargetCore();

		// Token: 0x0600023D RID: 573 RVA: 0x00088850 File Offset: 0x00086E50
		protected void RootChanged(Visual oldRoot, Visual newRoot)
		{
			PresentationSource presentationSource = null;
			if (oldRoot == newRoot)
			{
				return;
			}
			if (oldRoot != null)
			{
				presentationSource = PresentationSource.CriticalGetPresentationSourceFromElement(oldRoot, PresentationSource.RootSourceProperty);
				oldRoot.ClearValue(PresentationSource.RootSourceProperty);
			}
			if (newRoot != null)
			{
				newRoot.SetValue(PresentationSource.RootSourceProperty, new SecurityCriticalDataForMultipleGetAndSet<PresentationSource>(this));
			}
			UIElement uielement = oldRoot as UIElement;
			UIElement uielement2 = newRoot as UIElement;
			if (uielement != null)
			{
				uielement.UpdateIsVisibleCache();
			}
			if (uielement2 != null)
			{
				uielement2.UpdateIsVisibleCache();
			}
			if (uielement != null)
			{
				uielement.OnPresentationSourceChanged(false);
			}
			if (uielement2 != null)
			{
				uielement2.OnPresentationSourceChanged(true);
			}
			foreach (object obj in PresentationSource._watchers)
			{
				DependencyObject dependencyObject = (DependencyObject)obj;
				if (dependencyObject.Dispatcher == base.Dispatcher)
				{
					PresentationSource presentationSource2 = PresentationSource.CriticalGetPresentationSourceFromElement(dependencyObject, PresentationSource.CachedSourceProperty);
					if (presentationSource == presentationSource2 || presentationSource2 == null)
					{
						PresentationSource.UpdateSourceOfElement(dependencyObject, null, null);
					}
				}
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0008891A File Offset: 0x00086F1A
		protected void AddSource()
		{
			PresentationSource._sources.Add(this);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00088928 File Offset: 0x00086F28
		protected void RemoveSource()
		{
			PresentationSource._sources.Remove(this);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00088936 File Offset: 0x00086F36
		protected void ClearContentRenderedListeners()
		{
			this.ContentRendered = null;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0008893F File Offset: 0x00086F3F
		internal static void OnVisualAncestorChanged(DependencyObject uie, AncestorChangedEventArgs e)
		{
			if ((bool)uie.GetValue(PresentationSource.GetsSourceChangedEventProperty))
			{
				PresentationSource.UpdateSourceOfElement(uie, e.Ancestor, e.OldParent);
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00088966 File Offset: 0x00086F66
		[FriendAccessAllowed]
		internal static PresentationSource CriticalFromVisual(DependencyObject v)
		{
			return PresentationSource.CriticalFromVisual(v, true);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00088970 File Offset: 0x00086F70
		[FriendAccessAllowed]
		internal static PresentationSource CriticalFromVisual(DependencyObject v, bool enable2DTo3DTransition)
		{
			if (v == null)
			{
				throw new ArgumentNullException("v");
			}
			PresentationSource presentationSource = PresentationSource.FindSource(v, enable2DTo3DTransition);
			if (presentationSource != null && presentationSource.IsDisposed)
			{
				presentationSource = null;
			}
			return presentationSource;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000889A4 File Offset: 0x00086FA4
		internal static object FireContentRendered(object arg)
		{
			PresentationSource presentationSource = (PresentationSource)arg;
			if (presentationSource.ContentRendered != null)
			{
				presentationSource.ContentRendered(arg, EventArgs.Empty);
			}
			return null;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x000889D4 File Offset: 0x00086FD4
		[FriendAccessAllowed]
		internal static bool UnderSamePresentationSource(params DependencyObject[] visuals)
		{
			if (visuals == null || visuals.Length == 0)
			{
				return true;
			}
			PresentationSource presentationSource = PresentationSource.CriticalFromVisual(visuals[0]);
			int num = visuals.Length;
			for (int i = 1; i < num; i++)
			{
				if (PresentationSource.CriticalFromVisual(visuals[i]) != presentationSource)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00088A11 File Offset: 0x00087011
		internal static IEnumerable CriticalCurrentSources
		{
			get
			{
				return PresentationSource._sources;
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00088A18 File Offset: 0x00087018
		private static PresentationSource CriticalGetPresentationSourceFromElement(DependencyObject dObject, DependencyProperty dp)
		{
			SecurityCriticalDataForMultipleGetAndSet<PresentationSource> securityCriticalDataForMultipleGetAndSet = (SecurityCriticalDataForMultipleGetAndSet<PresentationSource>)dObject.GetValue(dp);
			PresentationSource result;
			if (securityCriticalDataForMultipleGetAndSet == null || securityCriticalDataForMultipleGetAndSet.Value == null)
			{
				result = null;
			}
			else
			{
				result = securityCriticalDataForMultipleGetAndSet.Value;
			}
			return result;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00088A49 File Offset: 0x00087049
		private static void AddElementToWatchList(DependencyObject element)
		{
			if (PresentationSource._watchers.Add(element))
			{
				element.SetValue(PresentationSource.CachedSourceProperty, new SecurityCriticalDataForMultipleGetAndSet<PresentationSource>(PresentationSource.FindSource(element)));
				element.SetValue(PresentationSource.GetsSourceChangedEventProperty, true);
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00088A7A File Offset: 0x0008707A
		private static void RemoveElementFromWatchList(DependencyObject element)
		{
			if (PresentationSource._watchers.Remove(element))
			{
				element.ClearValue(PresentationSource.CachedSourceProperty);
				element.ClearValue(PresentationSource.GetsSourceChangedEventProperty);
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00088A9F File Offset: 0x0008709F
		private static PresentationSource FindSource(DependencyObject o)
		{
			return PresentationSource.FindSource(o, true);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00088AA8 File Offset: 0x000870A8
		private static PresentationSource FindSource(DependencyObject o, bool enable2DTo3DTransition)
		{
			PresentationSource result = null;
			DependencyObject rootVisual = InputElement.GetRootVisual(o, enable2DTo3DTransition);
			if (rootVisual != null)
			{
				result = PresentationSource.CriticalGetPresentationSourceFromElement(rootVisual, PresentationSource.RootSourceProperty);
			}
			return result;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00088AD0 File Offset: 0x000870D0
		private static bool UpdateSourceOfElement(DependencyObject doTarget, DependencyObject doAncestor, DependencyObject doOldParent)
		{
			bool result = false;
			PresentationSource presentationSource = PresentationSource.FindSource(doTarget);
			PresentationSource presentationSource2 = PresentationSource.CriticalGetPresentationSourceFromElement(doTarget, PresentationSource.CachedSourceProperty);
			if (presentationSource2 != presentationSource)
			{
				doTarget.SetValue(PresentationSource.CachedSourceProperty, new SecurityCriticalDataForMultipleGetAndSet<PresentationSource>(presentationSource));
				SourceChangedEventArgs sourceChangedEventArgs = new SourceChangedEventArgs(presentationSource2, presentationSource);
				sourceChangedEventArgs.RoutedEvent = PresentationSource.SourceChangedEvent;
				if (InputElement.IsUIElement(doTarget))
				{
					((UIElement)doTarget).RaiseEvent(sourceChangedEventArgs);
				}
				else if (InputElement.IsContentElement(doTarget))
				{
					((ContentElement)doTarget).RaiseEvent(sourceChangedEventArgs);
				}
				else
				{
					((UIElement3D)doTarget).RaiseEvent(sourceChangedEventArgs);
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0400043A RID: 1082
		private int _menuModeCount;

		// Token: 0x0400043C RID: 1084
		private static readonly DependencyProperty RootSourceProperty = DependencyProperty.RegisterAttached("RootSource", typeof(SecurityCriticalDataForMultipleGetAndSet<PresentationSource>), typeof(PresentationSource), new PropertyMetadata(null));

		// Token: 0x0400043D RID: 1085
		private static readonly DependencyProperty CachedSourceProperty = DependencyProperty.RegisterAttached("CachedSource", typeof(SecurityCriticalDataForMultipleGetAndSet<PresentationSource>), typeof(PresentationSource), new PropertyMetadata(null));

		// Token: 0x0400043E RID: 1086
		private static readonly DependencyProperty GetsSourceChangedEventProperty = DependencyProperty.RegisterAttached("IsBeingWatched", typeof(bool), typeof(PresentationSource), new PropertyMetadata(false));

		// Token: 0x0400043F RID: 1087
		private static readonly RoutedEvent SourceChangedEvent = EventManager.RegisterRoutedEvent("SourceChanged", RoutingStrategy.Direct, typeof(SourceChangedEventHandler), typeof(PresentationSource));

		// Token: 0x04000440 RID: 1088
		private static object _globalLock = new object();

		// Token: 0x04000441 RID: 1089
		private static WeakReferenceList _sources = new WeakReferenceList(PresentationSource._globalLock);

		// Token: 0x04000442 RID: 1090
		private static WeakReferenceList _watchers = new WeakReferenceList(PresentationSource._globalLock);
	}
}

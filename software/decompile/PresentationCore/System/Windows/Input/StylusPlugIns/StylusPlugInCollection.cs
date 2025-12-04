using System;
using System.Collections.ObjectModel;
using System.Windows.Media;
using MS.Internal.PresentationCore;

namespace System.Windows.Input.StylusPlugIns
{
	// Token: 0x020003D5 RID: 981
	public sealed class StylusPlugInCollection : Collection<StylusPlugIn>
	{
		// Token: 0x06002922 RID: 10530 RVA: 0x00114CB8 File Offset: 0x001132B8
		protected override void InsertItem(int index, StylusPlugIn plugIn)
		{
			this._element.VerifyAccess();
			if (plugIn == null)
			{
				throw new ArgumentNullException("plugIn", SR.Get("Stylus_PlugInIsNull"));
			}
			if (base.IndexOf(plugIn) != -1)
			{
				throw new ArgumentException(SR.Get("Stylus_PlugInIsDuplicated"), "plugIn");
			}
			Action <>9__1;
			this.ExecuteWithPotentialDispatcherDisable(delegate
			{
				if (this._stylusPlugInCollectionImpl.IsActiveForInput)
				{
					StylusPlugInCollection <>4__this = this;
					Action action;
					if ((action = <>9__1) == null)
					{
						action = (<>9__1 = delegate()
						{
							this.<>n__0(index, plugIn);
							plugIn.Added(this);
						});
					}
					<>4__this.ExecuteWithPotentialLock(action);
					return;
				}
				this.EnsureEventsHooked();
				this.<>n__0(index, plugIn);
				try
				{
					plugIn.Added(this);
				}
				finally
				{
					this._stylusPlugInCollectionImpl.UpdateState(this._element);
				}
			});
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x00114D3E File Offset: 0x0011333E
		protected override void ClearItems()
		{
			this._element.VerifyAccess();
			if (base.Count != 0)
			{
				this.ExecuteWithPotentialDispatcherDisable(delegate
				{
					if (this._stylusPlugInCollectionImpl.IsActiveForInput)
					{
						this.ExecuteWithPotentialLock(delegate
						{
							while (base.Count > 0)
							{
								this.RemoveItem(0);
							}
						});
						return;
					}
					while (base.Count > 0)
					{
						this.RemoveItem(0);
					}
				});
			}
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x00114D68 File Offset: 0x00113368
		protected override void RemoveItem(int index)
		{
			this._element.VerifyAccess();
			Action <>9__1;
			this.ExecuteWithPotentialDispatcherDisable(delegate
			{
				if (this._stylusPlugInCollectionImpl.IsActiveForInput)
				{
					StylusPlugInCollection <>4__this = this;
					Action action;
					if ((action = <>9__1) == null)
					{
						action = (<>9__1 = delegate()
						{
							StylusPlugIn stylusPlugIn2 = this.<>n__1(index);
							this.<>n__2(index);
							try
							{
								this.EnsureEventsUnhooked();
							}
							finally
							{
								stylusPlugIn2.Removed();
							}
						});
					}
					<>4__this.ExecuteWithPotentialLock(action);
					return;
				}
				StylusPlugIn stylusPlugIn = this.<>n__1(index);
				this.<>n__2(index);
				try
				{
					this.EnsureEventsUnhooked();
				}
				finally
				{
					stylusPlugIn.Removed();
				}
			});
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x00114DA8 File Offset: 0x001133A8
		protected override void SetItem(int index, StylusPlugIn plugIn)
		{
			this._element.VerifyAccess();
			if (plugIn == null)
			{
				throw new ArgumentNullException("plugIn", SR.Get("Stylus_PlugInIsNull"));
			}
			if (base.IndexOf(plugIn) != -1)
			{
				throw new ArgumentException(SR.Get("Stylus_PlugInIsDuplicated"), "plugIn");
			}
			Action <>9__1;
			this.ExecuteWithPotentialDispatcherDisable(delegate
			{
				if (this._stylusPlugInCollectionImpl.IsActiveForInput)
				{
					StylusPlugInCollection <>4__this = this;
					Action action;
					if ((action = <>9__1) == null)
					{
						action = (<>9__1 = delegate()
						{
							StylusPlugIn stylusPlugIn2 = this.<>n__1(index);
							this.<>n__3(index, plugIn);
							try
							{
								stylusPlugIn2.Removed();
							}
							finally
							{
								plugIn.Added(this);
							}
						});
					}
					<>4__this.ExecuteWithPotentialLock(action);
					return;
				}
				StylusPlugIn stylusPlugIn = this.<>n__1(index);
				this.<>n__3(index, plugIn);
				try
				{
					stylusPlugIn.Removed();
				}
				finally
				{
					plugIn.Added(this);
				}
			});
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x00114E30 File Offset: 0x00113430
		internal StylusPlugInCollection(UIElement element)
		{
			this._stylusPlugInCollectionImpl = StylusPlugInCollectionBase.Create(this);
			this._element = element;
			this._isEnabledChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnIsEnabledChanged);
			this._isVisibleChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnIsVisibleChanged);
			this._isHitTestVisibleChangedEventHandler = new DependencyPropertyChangedEventHandler(this.OnIsHitTestVisibleChanged);
			this._sourceChangedEventHandler = new SourceChangedEventHandler(this.OnSourceChanged);
			this._layoutChangedEventHandler = new EventHandler(this.OnLayoutUpdated);
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06002927 RID: 10535 RVA: 0x00114EB0 File Offset: 0x001134B0
		internal UIElement Element
		{
			get
			{
				return this._element;
			}
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x00114EB8 File Offset: 0x001134B8
		internal void UpdateRect()
		{
			if (this._element.IsArrangeValid && this._element.IsEnabled && this._element.IsVisible && this._element.IsHitTestVisible)
			{
				this._rc = new Rect(default(Point), this._element.RenderSize);
				Visual containingVisual2D = VisualTreeHelper.GetContainingVisual2D(InputElement.GetRootVisual(this._element));
				try
				{
					this._viewToElement = containingVisual2D.TransformToDescendant(this._element);
					goto IL_A1;
				}
				catch (InvalidOperationException)
				{
					this._rc = default(Rect);
					this._viewToElement = Transform.Identity;
					goto IL_A1;
				}
			}
			this._rc = default(Rect);
			IL_A1:
			if (this._viewToElement == null)
			{
				this._viewToElement = Transform.Identity;
			}
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x00114F8C File Offset: 0x0011358C
		internal bool IsHit(Point pt)
		{
			Point point = pt;
			this._viewToElement.TryTransform(point, out point);
			return this._rc.Contains(point);
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x0600292A RID: 10538 RVA: 0x00114FB6 File Offset: 0x001135B6
		internal GeneralTransform ViewToElement
		{
			get
			{
				return this._viewToElement;
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x0600292B RID: 10539 RVA: 0x00114FBE File Offset: 0x001135BE
		internal Rect Rect
		{
			get
			{
				return this._rc;
			}
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x00114FC8 File Offset: 0x001135C8
		internal void FireEnterLeave(bool isEnter, RawStylusInput rawStylusInput, bool confirmed)
		{
			if (this._stylusPlugInCollectionImpl.IsActiveForInput)
			{
				this.ExecuteWithPotentialLock(delegate
				{
					for (int j = 0; j < this.Count; j++)
					{
						this.<>n__1(j).StylusEnterLeave(isEnter, rawStylusInput, confirmed);
					}
				});
				return;
			}
			for (int i = 0; i < base.Count; i++)
			{
				base[i].StylusEnterLeave(isEnter, rawStylusInput, confirmed);
			}
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x00115048 File Offset: 0x00113648
		internal void FireRawStylusInput(RawStylusInput args)
		{
			try
			{
				if (this._stylusPlugInCollectionImpl.IsActiveForInput)
				{
					this.ExecuteWithPotentialLock(delegate
					{
						for (int j = 0; j < this.Count; j++)
						{
							StylusPlugIn stylusPlugIn2 = this.<>n__1(j);
							args.CurrentNotifyPlugIn = stylusPlugIn2;
							stylusPlugIn2.RawStylusInput(args);
						}
					});
				}
				else
				{
					for (int i = 0; i < base.Count; i++)
					{
						StylusPlugIn stylusPlugIn = base[i];
						args.CurrentNotifyPlugIn = stylusPlugIn;
						stylusPlugIn.RawStylusInput(args);
					}
				}
			}
			finally
			{
				args.CurrentNotifyPlugIn = null;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x0600292E RID: 10542 RVA: 0x001150DC File Offset: 0x001136DC
		internal bool IsActiveForInput
		{
			get
			{
				return this._stylusPlugInCollectionImpl.IsActiveForInput;
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x0600292F RID: 10543 RVA: 0x001150E9 File Offset: 0x001136E9
		internal object SyncRoot
		{
			get
			{
				return this._stylusPlugInCollectionImpl.SyncRoot;
			}
		}

		// Token: 0x06002930 RID: 10544 RVA: 0x001150F8 File Offset: 0x001136F8
		internal void OnLayoutUpdated(object sender, EventArgs e)
		{
			if (this._stylusPlugInCollectionImpl.IsActiveForInput)
			{
				this.ExecuteWithPotentialDispatcherDisable(delegate
				{
					this.ExecuteWithPotentialLock(delegate
					{
						this.UpdateRect();
					});
				});
			}
			else
			{
				this.UpdateRect();
			}
			if (this._lastRenderTransform != this._element.RenderTransform)
			{
				if (this._renderTransformChangedEventHandler != null)
				{
					this._lastRenderTransform.Changed -= this._renderTransformChangedEventHandler;
					this._renderTransformChangedEventHandler = null;
				}
				this._lastRenderTransform = this._element.RenderTransform;
			}
			if (this._lastRenderTransform != null)
			{
				if (this._lastRenderTransform.IsFrozen)
				{
					if (this._renderTransformChangedEventHandler != null)
					{
						this._renderTransformChangedEventHandler = null;
						return;
					}
				}
				else if (this._renderTransformChangedEventHandler == null)
				{
					this._renderTransformChangedEventHandler = new EventHandler(this.OnRenderTransformChanged);
					this._lastRenderTransform.Changed += this._renderTransformChangedEventHandler;
				}
			}
		}

		// Token: 0x06002931 RID: 10545 RVA: 0x001151C0 File Offset: 0x001137C0
		internal void ExecuteWithPotentialLock(Action action)
		{
			if (this._stylusPlugInCollectionImpl.SyncRoot != null)
			{
				object syncRoot = this._stylusPlugInCollectionImpl.SyncRoot;
				lock (syncRoot)
				{
					action();
					return;
				}
			}
			action();
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x00115218 File Offset: 0x00113818
		internal void ExecuteWithPotentialDispatcherDisable(Action action)
		{
			if (this._stylusPlugInCollectionImpl.SyncRoot != null)
			{
				using (this._element.Dispatcher.DisableProcessing())
				{
					action();
					return;
				}
			}
			action();
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x00115270 File Offset: 0x00113870
		private void EnsureEventsHooked()
		{
			if (base.Count == 0)
			{
				this.UpdateRect();
				this._element.IsEnabledChanged += this._isEnabledChangedEventHandler;
				this._element.IsVisibleChanged += this._isVisibleChangedEventHandler;
				this._element.IsHitTestVisibleChanged += this._isHitTestVisibleChangedEventHandler;
				PresentationSource.AddSourceChangedHandler(this._element, this._sourceChangedEventHandler);
				this._element.LayoutUpdated += this._layoutChangedEventHandler;
				if (this._element.RenderTransform != null && !this._element.RenderTransform.IsFrozen && this._renderTransformChangedEventHandler == null)
				{
					this._renderTransformChangedEventHandler = new EventHandler(this.OnRenderTransformChanged);
					this._element.RenderTransform.Changed += this._renderTransformChangedEventHandler;
				}
			}
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x00115334 File Offset: 0x00113934
		private void EnsureEventsUnhooked()
		{
			if (base.Count == 0)
			{
				this._element.IsEnabledChanged -= this._isEnabledChangedEventHandler;
				this._element.IsVisibleChanged -= this._isVisibleChangedEventHandler;
				this._element.IsHitTestVisibleChanged -= this._isHitTestVisibleChangedEventHandler;
				if (this._renderTransformChangedEventHandler != null)
				{
					this._element.RenderTransform.Changed -= this._renderTransformChangedEventHandler;
				}
				PresentationSource.RemoveSourceChangedHandler(this._element, this._sourceChangedEventHandler);
				this._element.LayoutUpdated -= this._layoutChangedEventHandler;
				this.ExecuteWithPotentialDispatcherDisable(delegate
				{
					this._stylusPlugInCollectionImpl.Unhook();
				});
			}
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x001153D1 File Offset: 0x001139D1
		private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this._stylusPlugInCollectionImpl.UpdateState(this._element);
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x001153D1 File Offset: 0x001139D1
		private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this._stylusPlugInCollectionImpl.UpdateState(this._element);
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x001153D1 File Offset: 0x001139D1
		private void OnIsHitTestVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			this._stylusPlugInCollectionImpl.UpdateState(this._element);
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x001153E4 File Offset: 0x001139E4
		private void OnRenderTransformChanged(object sender, EventArgs e)
		{
			this.OnLayoutUpdated(sender, e);
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x001153D1 File Offset: 0x001139D1
		private void OnSourceChanged(object sender, SourceChangedEventArgs e)
		{
			this._stylusPlugInCollectionImpl.UpdateState(this._element);
		}

		// Token: 0x04001D0D RID: 7437
		private StylusPlugInCollectionBase _stylusPlugInCollectionImpl;

		// Token: 0x04001D0E RID: 7438
		private UIElement _element;

		// Token: 0x04001D0F RID: 7439
		private Rect _rc;

		// Token: 0x04001D10 RID: 7440
		private GeneralTransform _viewToElement;

		// Token: 0x04001D11 RID: 7441
		private Transform _lastRenderTransform;

		// Token: 0x04001D12 RID: 7442
		private DependencyPropertyChangedEventHandler _isEnabledChangedEventHandler;

		// Token: 0x04001D13 RID: 7443
		private DependencyPropertyChangedEventHandler _isVisibleChangedEventHandler;

		// Token: 0x04001D14 RID: 7444
		private DependencyPropertyChangedEventHandler _isHitTestVisibleChangedEventHandler;

		// Token: 0x04001D15 RID: 7445
		private EventHandler _renderTransformChangedEventHandler;

		// Token: 0x04001D16 RID: 7446
		private SourceChangedEventHandler _sourceChangedEventHandler;

		// Token: 0x04001D17 RID: 7447
		private EventHandler _layoutChangedEventHandler;
	}
}

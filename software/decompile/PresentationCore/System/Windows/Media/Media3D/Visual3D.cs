using System;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Diagnostics;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.Media;
using MS.Internal.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020000DB RID: 219
	public abstract class Visual3D : DependencyObject, DUCE.IResource, IVisual3DContainer, IAnimatable
	{
		// Token: 0x0600061C RID: 1564 RVA: 0x00092B90 File Offset: 0x00091190
		internal Visual3D()
		{
			this._internalIsVisible = true;
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00092BB1 File Offset: 0x000911B1
		internal bool IsOnChannel(DUCE.Channel channel)
		{
			return this._proxy.IsOnChannel(channel);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00092BBF File Offset: 0x000911BF
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			return this._proxy.GetHandle(channel);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00092BBF File Offset: 0x000911BF
		DUCE.ResourceHandle DUCE.IResource.Get3DHandle(DUCE.Channel channel)
		{
			return this._proxy.GetHandle(channel);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00092BCD File Offset: 0x000911CD
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			this._proxy.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_VISUAL3D);
			return this._proxy.GetHandle(channel);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00092BEB File Offset: 0x000911EB
		void DUCE.IResource.RemoveChildFromParent(DUCE.IResource parent, DUCE.Channel channel)
		{
			DUCE.Visual3DNode.RemoveChild(parent.Get3DHandle(channel), this._proxy.GetHandle(channel), channel);
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00092C06 File Offset: 0x00091206
		int DUCE.IResource.GetChannelCount()
		{
			return this._proxy.Count;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00092C13 File Offset: 0x00091213
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this._proxy.GetChannel(index);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00092C24 File Offset: 0x00091224
		private static void TransformPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Visual3D visual3D = (Visual3D)d;
			if (!e.IsASubPropertyChange)
			{
				if (e.OldValue != null)
				{
					visual3D.DisconnectAttachedResource(VisualProxyFlags.IsTransformDirty, (DUCE.IResource)e.OldValue);
				}
				visual3D.SetFlagsOnAllChannels(true, VisualProxyFlags.IsTransformDirty);
			}
			visual3D.RenderChanged(visual3D, EventArgs.Empty);
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00092C71 File Offset: 0x00091271
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x00092C83 File Offset: 0x00091283
		public Transform3D Transform
		{
			get
			{
				return (Transform3D)base.GetValue(Visual3D.TransformProperty);
			}
			set
			{
				base.SetValue(Visual3D.TransformProperty, value);
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00092C94 File Offset: 0x00091294
		protected void AddVisual3DChild(Visual3D child)
		{
			if (this.IsVisualChildrenIterationInProgress)
			{
				throw new InvalidOperationException(SR.Get("CannotModifyVisualChildrenDuringTreeWalk"));
			}
			VisualDiagnostics.VerifyVisualTreeChange(this);
			child.SetParent(this);
			base.ProvideSelfAsInheritanceContext(child, null);
			Visual3D.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
			Visual3D.PropagateFlags(child, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
			this.OnVisualChildrenChanged(child, null);
			child.FireOnVisualParentChanged(null);
			VisualDiagnostics.OnVisualChildChanged(this, child, true);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00092CF8 File Offset: 0x000912F8
		protected void RemoveVisual3DChild(Visual3D child)
		{
			if (this.IsVisualChildrenIterationInProgress)
			{
				throw new InvalidOperationException(SR.Get("CannotModifyVisualChildrenDuringTreeWalk"));
			}
			VisualDiagnostics.VerifyVisualTreeChange(this);
			VisualDiagnostics.OnVisualChildChanged(this, child, false);
			child.SetParent(null);
			base.RemoveSelfAsInheritanceContext(child, null);
			int i = 0;
			int count = this._proxy.Count;
			while (i < count)
			{
				DUCE.Channel channel = this._proxy.GetChannel(i);
				if (child.CheckFlagsAnd(channel, VisualProxyFlags.IsConnectedToParent))
				{
					child.SetFlags(channel, false, VisualProxyFlags.IsConnectedToParent);
					((DUCE.IResource)child).RemoveChildFromParent(this, channel);
					((DUCE.IResource)child).ReleaseOnChannel(channel);
				}
				i++;
			}
			Visual3D.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
			child.FireOnVisualParentChanged(this);
			this.OnVisualChildrenChanged(null, child);
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x00092DA1 File Offset: 0x000913A1
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x00092DAC File Offset: 0x000913AC
		internal bool InternalIsVisible
		{
			get
			{
				return this._internalIsVisible;
			}
			set
			{
				if (this._internalIsVisible != value)
				{
					if (value)
					{
						this.DisconnectAttachedResource(VisualProxyFlags.IsTransformDirty, Visual3D._zeroScale);
					}
					else
					{
						Transform3D transform = this.Transform;
						if (transform != null)
						{
							this.DisconnectAttachedResource(VisualProxyFlags.IsTransformDirty, transform);
						}
					}
					this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsTransformDirty);
					this.RenderChanged(this, EventArgs.Empty);
					this._internalIsVisible = value;
				}
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x00092E00 File Offset: 0x00091400
		private void Visual3DModelPropertyChanged(Model3D oldValue, bool isSubpropertyChange)
		{
			if (!isSubpropertyChange)
			{
				if (oldValue != null)
				{
					this.DisconnectAttachedResource(VisualProxyFlags.IsContentDirty, oldValue);
				}
				this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsContentDirty);
			}
			this.SetFlags(false, VisualFlags.Are3DContentBoundsValid);
			this.RenderChanged(this, EventArgs.Empty);
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00092E2D File Offset: 0x0009142D
		private void Visual3DModelPropertyChanged(object o, EventArgs e)
		{
			this.Visual3DModelPropertyChanged(null, true);
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x00092E37 File Offset: 0x00091437
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x00092E48 File Offset: 0x00091448
		protected Model3D Visual3DModel
		{
			get
			{
				this.VerifyAPIReadOnly();
				return this._visual3DModel;
			}
			set
			{
				this.VerifyAPIReadWrite();
				if (value != this._visual3DModel)
				{
					if (this._visual3DModel != null && !this._visual3DModel.IsFrozenInternal)
					{
						this._visual3DModel.ChangedInternal -= this.Visual3DModelPropertyChanged;
					}
					this.Visual3DModelPropertyChanged(this._visual3DModel, false);
					this._visual3DModel = value;
					if (this._visual3DModel != null && !this._visual3DModel.IsFrozenInternal)
					{
						this._visual3DModel.ChangedInternal += this.Visual3DModelPropertyChanged;
					}
				}
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00092ED0 File Offset: 0x000914D0
		internal virtual void FireOnVisualParentChanged(DependencyObject oldParent)
		{
			this.OnVisualParentChanged(oldParent);
			if (oldParent == null)
			{
				if (this.CheckFlagsAnd(VisualFlags.SubTreeHoldsAncestorChanged))
				{
					Visual.SetTreeBits(VisualTreeHelper.GetParent(this), VisualFlags.SubTreeHoldsAncestorChanged, VisualFlags.RegisteredForAncestorChanged);
				}
			}
			else if (this.CheckFlagsAnd(VisualFlags.SubTreeHoldsAncestorChanged))
			{
				Visual.ClearTreeBits(oldParent, VisualFlags.SubTreeHoldsAncestorChanged, VisualFlags.RegisteredForAncestorChanged);
			}
			AncestorChangedEventArgs args = new AncestorChangedEventArgs(this, oldParent);
			Visual3D.ProcessAncestorChangedNotificationRecursive(this, args);
		}

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x06000630 RID: 1584 RVA: 0x00092F38 File Offset: 0x00091538
		// (remove) Token: 0x06000631 RID: 1585 RVA: 0x00092F84 File Offset: 0x00091584
		internal event Visual.AncestorChangedEventHandler VisualAncestorChanged
		{
			add
			{
				Visual.AncestorChangedEventHandler ancestorChangedEventHandler = Visual3D.AncestorChangedEventField.GetValue(this);
				if (ancestorChangedEventHandler == null)
				{
					ancestorChangedEventHandler = value;
				}
				else
				{
					ancestorChangedEventHandler = (Visual.AncestorChangedEventHandler)Delegate.Combine(ancestorChangedEventHandler, value);
				}
				Visual3D.AncestorChangedEventField.SetValue(this, ancestorChangedEventHandler);
				Visual.SetTreeBits(this, VisualFlags.SubTreeHoldsAncestorChanged, VisualFlags.RegisteredForAncestorChanged);
			}
			remove
			{
				if (this.CheckFlagsAnd(VisualFlags.SubTreeHoldsAncestorChanged))
				{
					Visual.ClearTreeBits(this, VisualFlags.SubTreeHoldsAncestorChanged, VisualFlags.RegisteredForAncestorChanged);
				}
				Visual.AncestorChangedEventHandler ancestorChangedEventHandler = Visual3D.AncestorChangedEventField.GetValue(this);
				if (ancestorChangedEventHandler != null)
				{
					ancestorChangedEventHandler = (Visual.AncestorChangedEventHandler)Delegate.Remove(ancestorChangedEventHandler, value);
					if (ancestorChangedEventHandler == null)
					{
						Visual3D.AncestorChangedEventField.ClearValue(this);
						return;
					}
					Visual3D.AncestorChangedEventField.SetValue(this, ancestorChangedEventHandler);
				}
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00092FE8 File Offset: 0x000915E8
		internal static void ProcessAncestorChangedNotificationRecursive(DependencyObject e, AncestorChangedEventArgs args)
		{
			if (e is Visual)
			{
				Visual.ProcessAncestorChangedNotificationRecursive(e, args);
				return;
			}
			Visual3D visual3D = e as Visual3D;
			if (!visual3D.CheckFlagsAnd(VisualFlags.SubTreeHoldsAncestorChanged))
			{
				return;
			}
			Visual.AncestorChangedEventHandler value = Visual3D.AncestorChangedEventField.GetValue(visual3D);
			if (value != null)
			{
				value(visual3D, args);
			}
			int internalVisual2DOr3DChildrenCount = visual3D.InternalVisual2DOr3DChildrenCount;
			for (int i = 0; i < internalVisual2DOr3DChildrenCount; i++)
			{
				DependencyObject dependencyObject = visual3D.InternalGet2DOr3DVisualChild(i);
				if (dependencyObject != null)
				{
					Visual3D.ProcessAncestorChangedNotificationRecursive(dependencyObject, args);
				}
			}
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnVisualParentChanged(DependencyObject oldParent)
		{
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
		{
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0009305C File Offset: 0x0009165C
		internal bool DoesRayHitSubgraphBounds(RayHitTestParameters rayParams)
		{
			Point3D point3D;
			Vector3D vector3D;
			rayParams.GetLocalLine(out point3D, out vector3D);
			Rect3D visualDescendantBounds = this.VisualDescendantBounds;
			return LineUtil.ComputeLineBoxIntersection(ref point3D, ref vector3D, ref visualDescendantBounds, rayParams.IsRay);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0009308C File Offset: 0x0009168C
		internal void HitTest(HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback, HitTestParameters3D hitTestParameters)
		{
			if (resultCallback == null)
			{
				throw new ArgumentNullException("resultCallback");
			}
			if (hitTestParameters == null)
			{
				throw new ArgumentNullException("hitTestParameters");
			}
			this.VerifyAPIReadWrite();
			RayHitTestParameters rayHitTestParameters = hitTestParameters as RayHitTestParameters;
			if (rayHitTestParameters != null)
			{
				rayHitTestParameters.ClearResults();
				HitTestResultBehavior lastResult = this.RayHitTest(filterCallback, rayHitTestParameters);
				rayHitTestParameters.RaiseCallback(resultCallback, filterCallback, lastResult);
				return;
			}
			Invariant.Assert(false, string.Format(CultureInfo.InvariantCulture, "'{0}' HitTestParameters3D are not supported on {1}.", hitTestParameters.GetType().Name, base.GetType().Name));
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0009310C File Offset: 0x0009170C
		internal HitTestResultBehavior RayHitTest(HitTestFilterCallback filterCallback, RayHitTestParameters rayParams)
		{
			if (this.DoesRayHitSubgraphBounds(rayParams))
			{
				HitTestFilterBehavior behavior = HitTestFilterBehavior.Continue;
				if (filterCallback != null)
				{
					behavior = filterCallback(this);
					if (HTFBInterpreter.SkipSubgraph(behavior))
					{
						return HitTestResultBehavior.Continue;
					}
					if (HTFBInterpreter.Stop(behavior))
					{
						return HitTestResultBehavior.Stop;
					}
				}
				if (HTFBInterpreter.IncludeChildren(behavior) && this.HitTestChildren(filterCallback, rayParams) == HitTestResultBehavior.Stop)
				{
					return HitTestResultBehavior.Stop;
				}
				if (HTFBInterpreter.DoHitTest(behavior))
				{
					this.RayHitTestInternal(filterCallback, rayParams);
				}
			}
			return HitTestResultBehavior.Continue;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00093168 File Offset: 0x00091768
		internal HitTestResultBehavior HitTestChildren(HitTestFilterCallback filterCallback, RayHitTestParameters rayParams)
		{
			return Visual3D.HitTestChildren(filterCallback, rayParams, this);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00093174 File Offset: 0x00091774
		internal static HitTestResultBehavior HitTestChildren(HitTestFilterCallback filterCallback, RayHitTestParameters rayParams, IVisual3DContainer container)
		{
			if (container != null)
			{
				for (int i = container.GetChildrenCount() - 1; i >= 0; i--)
				{
					Visual3D child = container.GetChild(i);
					Transform3D transform = child.Transform;
					rayParams.PushVisualTransform(transform);
					bool flag = child.RayHitTest(filterCallback, rayParams) != HitTestResultBehavior.Stop;
					rayParams.PopTransform(transform);
					if (!flag)
					{
						return HitTestResultBehavior.Stop;
					}
				}
			}
			return HitTestResultBehavior.Continue;
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x000931C0 File Offset: 0x000917C0
		internal void RayHitTestInternal(HitTestFilterCallback filterCallback, RayHitTestParameters rayParams)
		{
			Model3D visual3DModel = this._visual3DModel;
			if (visual3DModel != null)
			{
				rayParams.CurrentVisual = this;
				visual3DModel.RayHitTest(rayParams);
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x000931E5 File Offset: 0x000917E5
		internal void RenderChanged(object sender, EventArgs e)
		{
			Visual3D.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x000931EF File Offset: 0x000917EF
		internal Rect3D VisualContentBounds
		{
			get
			{
				this.VerifyAPIReadWrite();
				return this.GetContentBounds();
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x00093200 File Offset: 0x00091800
		[FriendAccessAllowed]
		internal Rect Visual2DContentBounds
		{
			get
			{
				this.VerifyAPIReadWrite();
				Rect result = Rect.Empty;
				Viewport3DVisual viewport3DVisual = (Viewport3DVisual)VisualTreeHelper.GetContainingVisual2D(this);
				if (viewport3DVisual != null)
				{
					result = this.TransformToAncestor(viewport3DVisual).TransformBounds(this.VisualContentBounds);
				}
				return result;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x0009323C File Offset: 0x0009183C
		internal Rect3D BBoxSubgraph
		{
			get
			{
				if (this.CheckFlagsAnd(VisualFlags.IsSubtreeDirtyForPrecompute))
				{
					Rect3D rect3D;
					this.PrecomputeRecursive(out rect3D);
				}
				return this._bboxSubgraph;
			}
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00093260 File Offset: 0x00091860
		internal Rect3D GetContentBounds()
		{
			Model3D visual3DModel = this._visual3DModel;
			if (visual3DModel == null)
			{
				return Rect3D.Empty;
			}
			if (!this.CheckFlagsAnd(VisualFlags.Are3DContentBoundsValid))
			{
				this._bboxContent = visual3DModel.CalculateSubgraphBoundsOuterSpace();
				this.SetFlags(true, VisualFlags.Are3DContentBoundsValid);
			}
			return this._bboxContent;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x000932A4 File Offset: 0x000918A4
		internal Rect3D CalculateSubgraphBoundsOuterSpace()
		{
			Rect3D rect3D = this.CalculateSubgraphBoundsInnerSpace();
			return M3DUtil.ComputeTransformedAxisAlignedBoundingBox(ref rect3D, this.Transform);
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000932C5 File Offset: 0x000918C5
		internal Rect3D CalculateSubgraphBoundsInnerSpace()
		{
			return this.BBoxSubgraph;
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x000932CD File Offset: 0x000918CD
		internal Rect3D VisualDescendantBounds
		{
			get
			{
				this.VerifyAPIReadWrite();
				return this.CalculateSubgraphBoundsInnerSpace();
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000932DB File Offset: 0x000918DB
		void IVisual3DContainer.VerifyAPIReadOnly()
		{
			this.VerifyAPIReadOnly();
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x000932E3 File Offset: 0x000918E3
		void IVisual3DContainer.VerifyAPIReadOnly(DependencyObject other)
		{
			this.VerifyAPIReadOnly(other);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x000932EC File Offset: 0x000918EC
		void IVisual3DContainer.VerifyAPIReadWrite()
		{
			this.VerifyAPIReadWrite();
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000932F4 File Offset: 0x000918F4
		void IVisual3DContainer.VerifyAPIReadWrite(DependencyObject other)
		{
			this.VerifyAPIReadWrite(other);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0008966F File Offset: 0x00087C6F
		internal void VerifyAPIReadOnly()
		{
			base.VerifyAccess();
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x000932FD File Offset: 0x000918FD
		internal void VerifyAPIReadOnly(DependencyObject other)
		{
			this.VerifyAPIReadOnly();
			if (other != null)
			{
				MediaSystem.AssertSameContext(this, other);
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0009330F File Offset: 0x0009190F
		internal void VerifyAPIReadWrite()
		{
			this.VerifyAPIReadOnly();
			MediaContext.From(base.Dispatcher).VerifyWriteAccess();
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00093327 File Offset: 0x00091927
		internal void VerifyAPIReadWrite(DependencyObject other)
		{
			this.VerifyAPIReadWrite();
			if (other != null)
			{
				MediaSystem.AssertSameContext(this, other);
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00093339 File Offset: 0x00091939
		internal void SetParent(Visual newParent)
		{
			Visual3D._2DParent.SetValue(this, newParent);
			this._3DParent = null;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0009334E File Offset: 0x0009194E
		internal void SetParent(Visual3D newParent)
		{
			Visual3D._2DParent.ClearValue(this);
			this._3DParent = newParent;
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected virtual int Visual3DChildrenCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0008A5A4 File Offset: 0x00088BA4
		protected virtual Visual3D GetVisual3DChild(int index)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Get("Visual_ArgumentOutOfRange"));
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00093362 File Offset: 0x00091962
		void IVisual3DContainer.AddChild(Visual3D child)
		{
			this.AddVisual3DChild(child);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0009336B File Offset: 0x0009196B
		void IVisual3DContainer.RemoveChild(Visual3D child)
		{
			this.RemoveVisual3DChild(child);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00093374 File Offset: 0x00091974
		int IVisual3DContainer.GetChildrenCount()
		{
			return this.Visual3DChildrenCount;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0009337C File Offset: 0x0009197C
		Visual3D IVisual3DContainer.GetChild(int index)
		{
			return this.GetVisual3DChild(index);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00093385 File Offset: 0x00091985
		internal virtual void InvalidateForceInheritPropertyOnChildren(DependencyProperty property)
		{
			UIElement3D.InvalidateForceInheritPropertyOnChildren(this, property);
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00093390 File Offset: 0x00091990
		[Conditional("DEBUG")]
		internal void Debug_VerifyBoundsEqual(Rect3D bounds1, Rect3D bounds2, string errorString)
		{
			if (bounds1.X >= bounds2.X && bounds1.X <= bounds2.X && bounds1.Y >= bounds2.Y && bounds1.Y <= bounds2.Y && bounds1.Z >= bounds2.Z && bounds1.Z <= bounds2.Z && bounds1.SizeX >= bounds2.SizeX && bounds1.SizeX <= bounds2.SizeX && bounds1.SizeY >= bounds2.SizeY && bounds1.SizeY <= bounds2.SizeY)
			{
				if (bounds1.SizeZ >= bounds2.SizeZ)
				{
					bool flag = bounds1.SizeZ <= bounds2.SizeZ;
				}
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00093473 File Offset: 0x00091A73
		[Conditional("DEBUG")]
		internal void Debug_VerifyCachedSubgraphBounds()
		{
			Rect3D empty = Rect3D.Empty;
			M3DUtil.ComputeTransformedAxisAlignedBoundingBox(ref this._bboxSubgraph, this.Transform);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0009348D File Offset: 0x00091A8D
		[Conditional("DEBUG")]
		internal void Debug_VerifyCachedContentBounds()
		{
			Model3D visual3DModel = this._visual3DModel;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00093498 File Offset: 0x00091A98
		internal void PrecomputeRecursive(out Rect3D bboxSubgraph)
		{
			if (this.CheckFlagsAnd(VisualFlags.IsSubtreeDirtyForPrecompute))
			{
				this._bboxSubgraph = this.GetContentBounds();
				int i = 0;
				int visual3DChildrenCount = this.Visual3DChildrenCount;
				while (i < visual3DChildrenCount)
				{
					Rect3D rect;
					this.GetVisual3DChild(i).PrecomputeRecursive(out rect);
					this._bboxSubgraph.Union(rect);
					i++;
				}
				this.SetFlags(false, VisualFlags.IsSubtreeDirtyForPrecompute);
			}
			bboxSubgraph = M3DUtil.ComputeTransformedAxisAlignedBoundingBox(ref this._bboxSubgraph, this.Transform);
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00093508 File Offset: 0x00091B08
		internal void RenderRecursive(RenderContext ctx)
		{
			DUCE.Channel channel = ctx.Channel;
			DUCE.ResourceHandle hCompositionNode = DUCE.ResourceHandle.Null;
			VisualProxyFlags visualProxyFlags = VisualProxyFlags.IsSubtreeDirtyForRender | VisualProxyFlags.IsTransformDirty | VisualProxyFlags.IsContentDirty;
			bool flag = this.IsOnChannel(channel);
			if (flag)
			{
				hCompositionNode = this._proxy.GetHandle(channel);
				visualProxyFlags = this._proxy.GetFlags(channel);
			}
			else
			{
				hCompositionNode = ((DUCE.IResource)this).AddRefOnChannel(channel);
			}
			if ((visualProxyFlags & VisualProxyFlags.IsContentDirty) != VisualProxyFlags.None)
			{
				this.RenderContent(ctx, flag);
			}
			if ((visualProxyFlags & VisualProxyFlags.IsTransformDirty) != VisualProxyFlags.None)
			{
				Transform3D transform = this.Transform;
				if (transform != null && this.InternalIsVisible)
				{
					DUCE.Visual3DNode.SetTransform(hCompositionNode, ((DUCE.IResource)transform).AddRefOnChannel(channel), channel);
				}
				else if (!this.InternalIsVisible)
				{
					DUCE.Visual3DNode.SetTransform(hCompositionNode, ((DUCE.IResource)Visual3D._zeroScale).AddRefOnChannel(channel), channel);
				}
				else if (!flag)
				{
					DUCE.Visual3DNode.SetTransform(hCompositionNode, DUCE.ResourceHandle.Null, channel);
				}
			}
			for (int i = 0; i < this.Visual3DChildrenCount; i++)
			{
				Visual3D visual3DChild = this.GetVisual3DChild(i);
				if (visual3DChild != null)
				{
					if (visual3DChild.CheckFlagsAnd(channel, VisualProxyFlags.IsSubtreeDirtyForRender) || !visual3DChild.IsOnChannel(channel))
					{
						visual3DChild.RenderRecursive(ctx);
					}
					if (visual3DChild.IsOnChannel(ctx.Channel) && !visual3DChild.CheckFlagsAnd(channel, VisualProxyFlags.IsConnectedToParent))
					{
						DUCE.Visual3DNode.InsertChildAt(hCompositionNode, ((DUCE.IResource)visual3DChild).GetHandle(channel), (uint)i, ctx.Channel);
						visual3DChild.SetFlags(channel, true, VisualProxyFlags.IsConnectedToParent);
					}
				}
			}
			this.SetFlags(channel, false, VisualProxyFlags.IsSubtreeDirtyForRender | VisualProxyFlags.IsTransformDirty | VisualProxyFlags.IsContentDirty);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00093644 File Offset: 0x00091C44
		internal void RenderContent(RenderContext ctx, bool isOnChannel)
		{
			DUCE.Channel channel = ctx.Channel;
			if (this._visual3DModel != null)
			{
				DUCE.Visual3DNode.SetContent(((DUCE.IResource)this).GetHandle(channel), ((DUCE.IResource)this._visual3DModel).AddRefOnChannel(channel), channel);
				this.SetFlags(channel, true, VisualProxyFlags.IsContentConnected);
				return;
			}
			if (isOnChannel)
			{
				DUCE.Visual3DNode.SetContent(((DUCE.IResource)this).GetHandle(channel), DUCE.ResourceHandle.Null, channel);
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0009369C File Offset: 0x00091C9C
		public bool IsAncestorOf(DependencyObject descendant)
		{
			Visual visual;
			Visual3D visual3D;
			VisualTreeUtils.AsNonNullVisual(descendant, out visual, out visual3D);
			if (visual != null)
			{
				return visual.IsDescendantOf(this);
			}
			return visual3D.IsDescendantOf(this);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x000936C8 File Offset: 0x00091CC8
		public bool IsDescendantOf(DependencyObject ancestor)
		{
			if (ancestor == null)
			{
				throw new ArgumentNullException("ancestor");
			}
			VisualTreeUtils.EnsureVisual(ancestor);
			Visual3D visual3D = this;
			while (visual3D != null && visual3D != ancestor)
			{
				if (visual3D._3DParent == null)
				{
					DependencyObject internalVisualParent = visual3D.InternalVisualParent;
					if (internalVisualParent != null)
					{
						return ((Visual)internalVisualParent).IsDescendantOf(ancestor);
					}
				}
				visual3D = visual3D._3DParent;
			}
			return visual3D == ancestor;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00093720 File Offset: 0x00091D20
		internal void SetFlagsToRoot(bool value, VisualFlags flag)
		{
			Visual3D visual3D = this;
			for (;;)
			{
				visual3D.SetFlags(value, flag);
				if (visual3D._3DParent == null)
				{
					break;
				}
				visual3D = visual3D._3DParent;
				if (visual3D == null)
				{
					return;
				}
			}
			VisualTreeUtils.SetFlagsToRoot(this.InternalVisualParent, value, flag);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00093758 File Offset: 0x00091D58
		internal DependencyObject FindFirstAncestorWithFlagsAnd(VisualFlags flag)
		{
			Visual3D visual3D = this;
			while (!visual3D.CheckFlagsAnd(flag))
			{
				if (visual3D._3DParent == null)
				{
					return VisualTreeUtils.FindFirstAncestorWithFlagsAnd(this.InternalVisualParent, flag);
				}
				visual3D = visual3D._3DParent;
				if (visual3D == null)
				{
					return null;
				}
			}
			return visual3D;
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00093792 File Offset: 0x00091D92
		public DependencyObject FindCommonVisualAncestor(DependencyObject otherVisual)
		{
			this.VerifyAPIReadOnly(otherVisual);
			if (otherVisual == null)
			{
				throw new ArgumentNullException("otherVisual");
			}
			this.SetFlagsToRoot(false, VisualFlags.FindCommonAncestor);
			VisualTreeUtils.SetFlagsToRoot(otherVisual, true, VisualFlags.FindCommonAncestor);
			return this.FindFirstAncestorWithFlagsAnd(VisualFlags.FindCommonAncestor);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x000937C4 File Offset: 0x00091DC4
		internal void FreeDUCEResources(DUCE.Channel channel)
		{
			Transform3D transform = this.Transform;
			if (!this.CheckFlagsAnd(channel, VisualProxyFlags.IsTransformDirty))
			{
				if (this.InternalIsVisible)
				{
					if (transform != null)
					{
						((DUCE.IResource)transform).ReleaseOnChannel(channel);
					}
				}
				else
				{
					((DUCE.IResource)Visual3D._zeroScale).ReleaseOnChannel(channel);
				}
			}
			Model3D visual3DModel = this._visual3DModel;
			if (visual3DModel != null && !this.CheckFlagsAnd(channel, VisualProxyFlags.IsContentDirty))
			{
				((DUCE.IResource)visual3DModel).ReleaseOnChannel(channel);
			}
			this._proxy.ReleaseOnChannel(channel);
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00093829 File Offset: 0x00091E29
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			this.ReleaseOnChannelCore(channel);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00093834 File Offset: 0x00091E34
		internal void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (!this.IsOnChannel(channel))
			{
				return;
			}
			this.SetFlags(channel, false, VisualProxyFlags.IsConnectedToParent);
			this.FreeDUCEResources(channel);
			for (int i = 0; i < this.Visual3DChildrenCount; i++)
			{
				((DUCE.IResource)this.GetVisual3DChild(i)).ReleaseOnChannel(channel);
			}
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00093880 File Offset: 0x00091E80
		internal void DisconnectAttachedResource(VisualProxyFlags correspondingFlag, DUCE.IResource attachedResource)
		{
			for (int i = 0; i < this._proxy.Count; i++)
			{
				if ((this._proxy.GetFlags(i) & correspondingFlag) == VisualProxyFlags.None)
				{
					DUCE.Channel channel = this._proxy.GetChannel(i);
					this.SetFlags(channel, true, correspondingFlag);
					if (correspondingFlag == VisualProxyFlags.IsContentDirty)
					{
						this._proxy.SetFlags(i, false, VisualProxyFlags.IsContentConnected);
					}
					attachedResource.ReleaseOnChannel(channel);
				}
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x000938E8 File Offset: 0x00091EE8
		internal override DependencyObject InheritanceContext
		{
			get
			{
				DependencyObject value = Visual3D._inheritanceContext.GetValue(this);
				if (value == Visual3D.UseParentAsContext)
				{
					return this.InternalVisualParent;
				}
				return value;
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00093911 File Offset: 0x00091F11
		internal override void AddInheritanceContext(DependencyObject context, DependencyProperty property)
		{
			base.AddInheritanceContext(context, property);
			this.AddOrRemoveInheritanceContext(context);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00093922 File Offset: 0x00091F22
		internal override void RemoveInheritanceContext(DependencyObject context, DependencyProperty property)
		{
			base.RemoveInheritanceContext(context, property);
			this.AddOrRemoveInheritanceContext(null);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00093933 File Offset: 0x00091F33
		private void AddOrRemoveInheritanceContext(DependencyObject newInheritanceContext)
		{
			if (this.InheritanceContext != newInheritanceContext || (Visual3D._inheritanceContext.GetValue(this) == Visual3D.UseParentAsContext && newInheritanceContext == this.InternalVisualParent))
			{
				this.SetInheritanceContext(newInheritanceContext);
				base.OnInheritanceContextChanged(EventArgs.Empty);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00093973 File Offset: 0x00091F73
		internal override bool HasMultipleInheritanceContexts
		{
			get
			{
				return base.HasMultipleInheritanceContexts;
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0009397C File Offset: 0x00091F7C
		internal override void OnInheritanceContextChangedCore(EventArgs args)
		{
			base.OnInheritanceContextChangedCore(args);
			for (int i = 0; i < this.Visual3DChildrenCount; i++)
			{
				this.GetVisual3DChild(i).OnInheritanceContextChanged(args);
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x000939AE File Offset: 0x00091FAE
		public GeneralTransform3D TransformToAncestor(Visual3D ancestor)
		{
			if (ancestor == null)
			{
				throw new ArgumentNullException("ancestor");
			}
			this.VerifyAPIReadOnly(ancestor);
			return this.InternalTransformToAncestor(ancestor, false);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x000939CD File Offset: 0x00091FCD
		public GeneralTransform3D TransformToDescendant(Visual3D descendant)
		{
			if (descendant == null)
			{
				throw new ArgumentNullException("descendant");
			}
			this.VerifyAPIReadOnly(descendant);
			return descendant.InternalTransformToAncestor(this, true);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x000939EC File Offset: 0x00091FEC
		private GeneralTransform3D InternalTransformToAncestor(Visual3D ancestor, bool inverse)
		{
			bool flag = true;
			DependencyObject dependencyObject = this;
			Visual3D visual3D = null;
			Matrix3D identity = Matrix3D.Identity;
			GeneralTransform3DGroup generalTransform3DGroup = null;
			while (VisualTreeHelper.GetParent(dependencyObject) != null && dependencyObject != ancestor)
			{
				Visual3D visual3D2 = dependencyObject as Visual3D;
				if (visual3D2 != null)
				{
					Transform3D transform = visual3D2.Transform;
					if (transform != null)
					{
						transform.Append(ref identity);
					}
					visual3D = visual3D2;
					dependencyObject = VisualTreeHelper.GetParent(visual3D2);
				}
				else
				{
					if (generalTransform3DGroup == null)
					{
						generalTransform3DGroup = new GeneralTransform3DGroup();
					}
					generalTransform3DGroup.Children.Add(new MatrixTransform3D(identity));
					identity = Matrix3D.Identity;
					Visual visual = dependencyObject as Visual;
					GeneralTransform3DTo2D generalTransform3DTo2D = visual3D.TransformToAncestor(visual);
					Visual3D containingVisual3D = VisualTreeHelper.GetContainingVisual3D(visual);
					if (containingVisual3D == null)
					{
						break;
					}
					GeneralTransform2DTo3D generalTransform2DTo3D = visual.TransformToAncestor(containingVisual3D);
					if (generalTransform3DTo2D == null || generalTransform2DTo3D == null)
					{
						flag = false;
					}
					else
					{
						generalTransform3DGroup.Children.Add(new GeneralTransform3DTo2DTo3D(generalTransform3DTo2D, generalTransform2DTo3D));
					}
					dependencyObject = containingVisual3D;
				}
			}
			if (dependencyObject != ancestor)
			{
				throw new InvalidOperationException(SR.Get(inverse ? "Visual_NotADescendant" : "Visual_NotAnAncestor"));
			}
			GeneralTransform3D generalTransform3D = null;
			if (flag)
			{
				if (generalTransform3DGroup != null)
				{
					generalTransform3D = generalTransform3DGroup;
				}
				else
				{
					generalTransform3D = new MatrixTransform3D(identity);
				}
				if (inverse)
				{
					generalTransform3D = generalTransform3D.Inverse;
				}
			}
			if (generalTransform3D != null)
			{
				generalTransform3D.Freeze();
			}
			return generalTransform3D;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00093B0B File Offset: 0x0009210B
		public GeneralTransform3DTo2D TransformToAncestor(Visual ancestor)
		{
			if (ancestor == null)
			{
				throw new ArgumentNullException("ancestor");
			}
			this.VerifyAPIReadOnly(ancestor);
			return this.InternalTransformToAncestor(ancestor);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00093B2C File Offset: 0x0009212C
		internal GeneralTransform3DTo2D InternalTransformToAncestor(Visual ancestor)
		{
			Viewport3DVisual viewport3DVisual;
			Matrix3D projectionTransform;
			if (!M3DUtil.TryTransformToViewport3DVisual(this, out viewport3DVisual, out projectionTransform))
			{
				return null;
			}
			GeneralTransform transformBetween2D = viewport3DVisual.TransformToAncestor(ancestor);
			GeneralTransform3DTo2D generalTransform3DTo2D = new GeneralTransform3DTo2D(projectionTransform, transformBetween2D);
			generalTransform3DTo2D.Freeze();
			return generalTransform3DTo2D;
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x00093B5C File Offset: 0x0009215C
		internal DependencyObject InternalVisualParent
		{
			get
			{
				if (this._3DParent != null)
				{
					return this._3DParent;
				}
				return Visual3D._2DParent.GetValue(this);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x00093B78 File Offset: 0x00092178
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x00093B80 File Offset: 0x00092180
		internal int ParentIndex
		{
			get
			{
				return this._parentIndex;
			}
			set
			{
				this._parentIndex = value;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00093B89 File Offset: 0x00092189
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x00093B93 File Offset: 0x00092193
		internal bool IsVisualChildrenIterationInProgress
		{
			[FriendAccessAllowed]
			get
			{
				return this.CheckFlagsAnd(VisualFlags.IsVisualChildrenIterationInProgress);
			}
			[FriendAccessAllowed]
			set
			{
				this.SetFlags(value, VisualFlags.IsVisualChildrenIterationInProgress);
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00093B9E File Offset: 0x0009219E
		internal void SetFlagsOnAllChannels(bool value, VisualProxyFlags flagsToChange)
		{
			this._proxy.SetFlagsOnAllChannels(value, flagsToChange);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00093BAD File Offset: 0x000921AD
		internal void SetFlags(DUCE.Channel channel, bool value, VisualProxyFlags flagsToChange)
		{
			this._proxy.SetFlags(channel, value, flagsToChange);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00093BBD File Offset: 0x000921BD
		internal void SetFlags(bool value, VisualFlags Flags)
		{
			this._flags = (value ? (this._flags | Flags) : (this._flags & ~Flags));
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00093BDB File Offset: 0x000921DB
		internal bool CheckFlagsOnAllChannels(VisualProxyFlags flagsToCheck)
		{
			return this._proxy.CheckFlagsOnAllChannels(flagsToCheck);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00093BE9 File Offset: 0x000921E9
		internal bool CheckFlagsAnd(DUCE.Channel channel, VisualProxyFlags flagsToCheck)
		{
			return (this._proxy.GetFlags(channel) & flagsToCheck) == flagsToCheck;
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00093BFC File Offset: 0x000921FC
		internal bool CheckFlagsAnd(VisualFlags flags)
		{
			return (this._flags & flags) == flags;
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0009337C File Offset: 0x0009197C
		internal virtual DependencyObject InternalGet2DOr3DVisualChild(int index)
		{
			return this.GetVisual3DChild(index);
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x00093374 File Offset: 0x00091974
		internal virtual int InternalVisual2DOr3DChildrenCount
		{
			get
			{
				return this.Visual3DChildrenCount;
			}
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00093C09 File Offset: 0x00092209
		internal bool CheckFlagsOr(DUCE.Channel channel, VisualProxyFlags flagsToCheck)
		{
			return (this._proxy.GetFlags(channel) & flagsToCheck) > VisualProxyFlags.None;
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00093C1C File Offset: 0x0009221C
		internal bool CheckFlagsOr(VisualFlags flags)
		{
			return flags == VisualFlags.None || (this._flags & flags) > VisualFlags.None;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00093C30 File Offset: 0x00092230
		internal static bool DoAnyChildrenHaveABitSet(Visual3D pe, VisualFlags flag)
		{
			int internalVisual2DOr3DChildrenCount = pe.InternalVisual2DOr3DChildrenCount;
			for (int i = 0; i < internalVisual2DOr3DChildrenCount; i++)
			{
				DependencyObject element = pe.InternalGet2DOr3DVisualChild(i);
				Visual visual = null;
				Visual3D visual3D = null;
				VisualTreeUtils.AsNonNullVisual(element, out visual, out visual3D);
				if (visual != null && visual.CheckFlagsAnd(flag))
				{
					return true;
				}
				if (visual3D != null && visual3D.CheckFlagsAnd(flag))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00093C84 File Offset: 0x00092284
		internal static void PropagateFlags(Visual3D e, VisualFlags flags, VisualProxyFlags proxyFlags)
		{
			while (e != null && (!e.CheckFlagsAnd(flags) || !e.CheckFlagsOnAllChannels(proxyFlags)))
			{
				e.SetFlags(true, flags);
				e.SetFlagsOnAllChannels(true, proxyFlags);
				if (e._3DParent == null)
				{
					Viewport3DVisual viewport3DVisual = e.InternalVisualParent as Viewport3DVisual;
					if (viewport3DVisual != null)
					{
						viewport3DVisual.Visual3DTreeChanged();
						Visual.PropagateFlags(viewport3DVisual, flags, proxyFlags);
					}
					return;
				}
				e = e._3DParent;
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00093CE6 File Offset: 0x000922E6
		private void SetInheritanceContext(DependencyObject newInheritanceContext)
		{
			if (newInheritanceContext == this.InternalVisualParent)
			{
				Visual3D._inheritanceContext.ClearValue(this);
				return;
			}
			Visual3D._inheritanceContext.SetValue(this, newInheritanceContext);
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00093D09 File Offset: 0x00092309
		public void ApplyAnimationClock(DependencyProperty dp, AnimationClock clock)
		{
			this.ApplyAnimationClock(dp, clock, HandoffBehavior.SnapshotAndReplace);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00090B0C File Offset: 0x0008F10C
		public void ApplyAnimationClock(DependencyProperty dp, AnimationClock clock, HandoffBehavior handoffBehavior)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			if (!AnimationStorage.IsPropertyAnimatable(this, dp))
			{
				throw new ArgumentException(SR.Get("Animation_DependencyPropertyIsNotAnimatable", new object[]
				{
					dp.Name,
					base.GetType()
				}), "dp");
			}
			if (clock != null && !AnimationStorage.IsAnimationValid(dp, clock.Timeline))
			{
				throw new ArgumentException(SR.Get("Animation_AnimationTimelineTypeMismatch", new object[]
				{
					clock.Timeline.GetType(),
					dp.Name,
					dp.PropertyType
				}), "clock");
			}
			if (!HandoffBehaviorEnum.IsDefined(handoffBehavior))
			{
				throw new ArgumentException(SR.Get("Animation_UnrecognizedHandoffBehavior"));
			}
			if (base.IsSealed)
			{
				throw new InvalidOperationException(SR.Get("IAnimatable_CantAnimateSealedDO", new object[]
				{
					dp,
					base.GetType()
				}));
			}
			AnimationStorage.ApplyAnimationClock(this, dp, clock, handoffBehavior);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00093D14 File Offset: 0x00092314
		public void BeginAnimation(DependencyProperty dp, AnimationTimeline animation)
		{
			this.BeginAnimation(dp, animation, HandoffBehavior.SnapshotAndReplace);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00090C00 File Offset: 0x0008F200
		public void BeginAnimation(DependencyProperty dp, AnimationTimeline animation, HandoffBehavior handoffBehavior)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			if (!AnimationStorage.IsPropertyAnimatable(this, dp))
			{
				throw new ArgumentException(SR.Get("Animation_DependencyPropertyIsNotAnimatable", new object[]
				{
					dp.Name,
					base.GetType()
				}), "dp");
			}
			if (animation != null && !AnimationStorage.IsAnimationValid(dp, animation))
			{
				throw new ArgumentException(SR.Get("Animation_AnimationTimelineTypeMismatch", new object[]
				{
					animation.GetType(),
					dp.Name,
					dp.PropertyType
				}), "animation");
			}
			if (!HandoffBehaviorEnum.IsDefined(handoffBehavior))
			{
				throw new ArgumentException(SR.Get("Animation_UnrecognizedHandoffBehavior"));
			}
			if (base.IsSealed)
			{
				throw new InvalidOperationException(SR.Get("IAnimatable_CantAnimateSealedDO", new object[]
				{
					dp,
					base.GetType()
				}));
			}
			AnimationStorage.BeginAnimation(this, dp, animation, handoffBehavior);
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x00090CDF File Offset: 0x0008F2DF
		public bool HasAnimatedProperties
		{
			get
			{
				base.VerifyAccess();
				return base.IAnimatable_HasAnimatedProperties;
			}
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00090CF0 File Offset: 0x0008F2F0
		public object GetAnimationBaseValue(DependencyProperty dp)
		{
			if (dp == null)
			{
				throw new ArgumentNullException("dp");
			}
			return base.GetValueEntry(base.LookupEntry(dp.GlobalIndex), dp, null, RequestFlags.AnimationBaseValue).Value;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00090D28 File Offset: 0x0008F328
		internal sealed override void EvaluateAnimatedValueCore(DependencyProperty dp, PropertyMetadata metadata, ref EffectiveValueEntry entry)
		{
			if (base.IAnimatable_HasAnimatedProperties)
			{
				AnimationStorage storage = AnimationStorage.GetStorage(this, dp);
				if (storage != null)
				{
					storage.EvaluateAnimatedValue(metadata, ref entry);
				}
			}
		}

		// Token: 0x040005BE RID: 1470
		private const VisualProxyFlags c_Model3DVisualProxyFlagsDirtyMask = VisualProxyFlags.IsSubtreeDirtyForRender | VisualProxyFlags.IsTransformDirty | VisualProxyFlags.IsContentDirty;

		// Token: 0x040005BF RID: 1471
		public static readonly DependencyProperty TransformProperty = DependencyProperty.Register("Transform", typeof(Transform3D), typeof(Visual3D), new PropertyMetadata(Transform3D.Identity, new PropertyChangedCallback(Visual3D.TransformPropertyChanged)), (object <p0>) => MediaContext.CurrentMediaContext.WriteAccessEnabled);

		// Token: 0x040005C0 RID: 1472
		internal VisualProxy _proxy;

		// Token: 0x040005C1 RID: 1473
		private static readonly UncommonField<Visual> _2DParent = new UncommonField<Visual>(null);

		// Token: 0x040005C2 RID: 1474
		private static readonly DependencyObject UseParentAsContext = new DependencyObject();

		// Token: 0x040005C3 RID: 1475
		private static readonly UncommonField<DependencyObject> _inheritanceContext = new UncommonField<DependencyObject>(Visual3D.UseParentAsContext);

		// Token: 0x040005C4 RID: 1476
		private static readonly UncommonField<Visual.AncestorChangedEventHandler> AncestorChangedEventField = new UncommonField<Visual.AncestorChangedEventHandler>();

		// Token: 0x040005C5 RID: 1477
		private Visual3D _3DParent;

		// Token: 0x040005C6 RID: 1478
		private int _parentIndex = -1;

		// Token: 0x040005C7 RID: 1479
		private VisualFlags _flags;

		// Token: 0x040005C8 RID: 1480
		private Rect3D _bboxContent;

		// Token: 0x040005C9 RID: 1481
		private Rect3D _bboxSubgraph = Rect3D.Empty;

		// Token: 0x040005CA RID: 1482
		private bool _internalIsVisible;

		// Token: 0x040005CB RID: 1483
		private static readonly ScaleTransform3D _zeroScale = new ScaleTransform3D(0.0, 0.0, 0.0);

		// Token: 0x040005CC RID: 1484
		private Model3D _visual3DModel;
	}
}

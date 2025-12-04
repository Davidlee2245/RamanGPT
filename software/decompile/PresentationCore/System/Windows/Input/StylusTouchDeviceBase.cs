using System;
using System.Windows.Media;

namespace System.Windows.Input
{
	// Token: 0x020004DB RID: 1243
	internal abstract class StylusTouchDeviceBase : TouchDevice
	{
		// Token: 0x060032C9 RID: 13001 RVA: 0x001342D4 File Offset: 0x001328D4
		internal StylusTouchDeviceBase(StylusDeviceBase stylusDevice) : base(stylusDevice.Id)
		{
			this.StylusDevice = stylusDevice;
			StylusDeviceBase stylusDevice2 = this.StylusDevice;
			StylusPointDescription stylusPointDescription;
			if (stylusDevice2 == null)
			{
				stylusPointDescription = null;
			}
			else
			{
				TabletDevice tabletDevice = stylusDevice2.TabletDevice;
				if (tabletDevice == null)
				{
					stylusPointDescription = null;
				}
				else
				{
					TabletDeviceBase tabletDeviceImpl = tabletDevice.TabletDeviceImpl;
					stylusPointDescription = ((tabletDeviceImpl != null) ? tabletDeviceImpl.StylusPointDescription : null);
				}
			}
			this._stylusPointDescription = (stylusPointDescription ?? this._stylusPointDescription);
			this.PromotingToOther = true;
		}

		// Token: 0x060032CA RID: 13002 RVA: 0x00134378 File Offset: 0x00132978
		public override TouchPoint GetTouchPoint(IInputElement relativeTo)
		{
			Point position = this.StylusDevice.GetPosition(relativeTo);
			Rect bounds = this.GetBounds(this.StylusDevice.RawStylusPoint, position, relativeTo);
			return new TouchPoint(this, position, bounds, this._lastAction);
		}

		// Token: 0x060032CB RID: 13003 RVA: 0x001343B4 File Offset: 0x001329B4
		private Rect GetBounds(StylusPoint stylusPoint, Point position, IInputElement relativeTo)
		{
			GeneralTransform elementToRoot;
			GeneralTransform rootToElement;
			this.GetRootTransforms(relativeTo, out elementToRoot, out rootToElement);
			return this.GetBounds(stylusPoint, position, relativeTo, elementToRoot, rootToElement);
		}

		// Token: 0x060032CC RID: 13004 RVA: 0x001343D8 File Offset: 0x001329D8
		private Rect GetBounds(StylusPoint stylusPoint, Point position, IInputElement relativeTo, GeneralTransform elementToRoot, GeneralTransform rootToElement)
		{
			double stylusPointWidthOrHeight = this.GetStylusPointWidthOrHeight(stylusPoint, true);
			double stylusPointWidthOrHeight2 = this.GetStylusPointWidthOrHeight(stylusPoint, false);
			Point point;
			if (elementToRoot == null || !elementToRoot.TryTransform(position, out point))
			{
				point = position;
			}
			Rect rect = new Rect(point.X - stylusPointWidthOrHeight * 0.5, point.Y - stylusPointWidthOrHeight2 * 0.5, stylusPointWidthOrHeight, stylusPointWidthOrHeight2);
			if (rootToElement != null)
			{
				rect = rootToElement.TransformBounds(rect);
			}
			return rect;
		}

		// Token: 0x060032CD RID: 13005
		protected abstract double GetStylusPointWidthOrHeight(StylusPoint stylusPoint, bool isWidth);

		// Token: 0x060032CE RID: 13006 RVA: 0x00134448 File Offset: 0x00132A48
		public override TouchPointCollection GetIntermediateTouchPoints(IInputElement relativeTo)
		{
			StylusPointCollection stylusPoints = this.StylusDevice.GetStylusPoints(relativeTo, this._stylusPointDescription);
			int count = stylusPoints.Count;
			TouchPointCollection touchPointCollection = new TouchPointCollection();
			GeneralTransform elementToRoot;
			GeneralTransform rootToElement;
			this.GetRootTransforms(relativeTo, out elementToRoot, out rootToElement);
			for (int i = 0; i < count; i++)
			{
				StylusPoint stylusPoint = stylusPoints[i];
				Point position = new Point(stylusPoint.X, stylusPoint.Y);
				Rect bounds = this.GetBounds(stylusPoint, position, relativeTo, elementToRoot, rootToElement);
				TouchPoint item = new TouchPoint(this, position, bounds, this._lastAction);
				touchPointCollection.Add(item);
			}
			return touchPointCollection;
		}

		// Token: 0x060032CF RID: 13007 RVA: 0x001344DC File Offset: 0x00132ADC
		private void GetRootTransforms(IInputElement relativeTo, out GeneralTransform elementToRoot, out GeneralTransform rootToElement)
		{
			GeneralTransform generalTransform;
			rootToElement = (generalTransform = null);
			elementToRoot = generalTransform;
			DependencyObject containingVisual = InputElement.GetContainingVisual(relativeTo as DependencyObject);
			if (containingVisual != null)
			{
				PresentationSource presentationSource = PresentationSource.CriticalFromVisual(containingVisual);
				Visual visual = (presentationSource != null) ? presentationSource.RootVisual : null;
				Visual containingVisual2D = VisualTreeHelper.GetContainingVisual2D(containingVisual);
				if (visual != null && containingVisual2D != null)
				{
					elementToRoot = containingVisual2D.TransformToAncestor(visual);
					rootToElement = visual.TransformToDescendant(containingVisual2D);
				}
			}
		}

		// Token: 0x060032D0 RID: 13008 RVA: 0x00134537 File Offset: 0x00132B37
		internal void ChangeActiveSource(PresentationSource activeSource)
		{
			base.SetActiveSource(activeSource);
		}

		// Token: 0x060032D1 RID: 13009 RVA: 0x00134540 File Offset: 0x00132B40
		internal void OnActivate()
		{
			base.Activate();
			StylusTouchDeviceBase._activeDeviceCount++;
			if (StylusTouchDeviceBase._activeDeviceCount == 1)
			{
				this.IsPrimary = true;
				this.OnActivateImpl();
			}
			this.PromotingToOther = true;
		}

		// Token: 0x060032D2 RID: 13010
		protected abstract void OnActivateImpl();

		// Token: 0x060032D3 RID: 13011 RVA: 0x00134570 File Offset: 0x00132B70
		internal void OnDeactivate()
		{
			base.Deactivate();
			this.PromotingToOther = true;
			this.DownHandled = false;
			StylusTouchDeviceBase._activeDeviceCount--;
			this.OnDeactivateImpl();
			this.IsPrimary = false;
		}

		// Token: 0x060032D4 RID: 13012
		protected abstract void OnDeactivateImpl();

		// Token: 0x060032D5 RID: 13013 RVA: 0x0013459F File Offset: 0x00132B9F
		internal bool OnDown()
		{
			this._lastAction = TouchAction.Down;
			this.DownHandled = base.ReportDown();
			return this.DownHandled;
		}

		// Token: 0x060032D6 RID: 13014 RVA: 0x001345BA File Offset: 0x00132BBA
		internal bool OnMove()
		{
			this._lastAction = TouchAction.Move;
			return base.ReportMove();
		}

		// Token: 0x060032D7 RID: 13015 RVA: 0x001345C9 File Offset: 0x00132BC9
		internal bool OnUp()
		{
			this._lastAction = TouchAction.Up;
			return base.ReportUp();
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x060032D8 RID: 13016 RVA: 0x001345D8 File Offset: 0x00132BD8
		// (set) Token: 0x060032D9 RID: 13017 RVA: 0x001345E0 File Offset: 0x00132BE0
		public bool PromotingToOther { get; protected set; }

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x060032DA RID: 13018 RVA: 0x001345E9 File Offset: 0x00132BE9
		// (set) Token: 0x060032DB RID: 13019 RVA: 0x001345F1 File Offset: 0x00132BF1
		internal bool DownHandled { get; private set; }

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x060032DC RID: 13020 RVA: 0x001345FA File Offset: 0x00132BFA
		// (set) Token: 0x060032DD RID: 13021 RVA: 0x00134602 File Offset: 0x00132C02
		internal StylusDeviceBase StylusDevice { get; private set; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x060032DE RID: 13022 RVA: 0x0013460B File Offset: 0x00132C0B
		// (set) Token: 0x060032DF RID: 13023 RVA: 0x00134613 File Offset: 0x00132C13
		internal bool IsPrimary { get; private set; }

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x060032E0 RID: 13024 RVA: 0x0013461C File Offset: 0x00132C1C
		internal static int ActiveDeviceCount
		{
			get
			{
				return StylusTouchDeviceBase._activeDeviceCount;
			}
		}

		// Token: 0x04002112 RID: 8466
		[ThreadStatic]
		private static int _activeDeviceCount;

		// Token: 0x04002113 RID: 8467
		private TouchAction _lastAction = TouchAction.Move;

		// Token: 0x04002114 RID: 8468
		private StylusPointDescription _stylusPointDescription = new StylusPointDescription(new StylusPointPropertyInfo[]
		{
			StylusPointPropertyInfoDefaults.X,
			StylusPointPropertyInfoDefaults.Y,
			StylusPointPropertyInfoDefaults.NormalPressure,
			StylusPointPropertyInfoDefaults.Width,
			StylusPointPropertyInfoDefaults.Height
		});

		// Token: 0x04002115 RID: 8469
		internal const double CentimetersPerInch = 2.54;
	}
}

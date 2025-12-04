using System;
using System.Windows.Media;
using MS.Internal.PresentationCore;

namespace System.Windows.Input.StylusPlugIns
{
	// Token: 0x02000508 RID: 1288
	public class RawStylusInput
	{
		// Token: 0x0600346F RID: 13423 RVA: 0x001392F0 File Offset: 0x001378F0
		internal RawStylusInput(RawStylusInputReport report, GeneralTransform tabletToElementTransform, StylusPlugInCollection targetPlugInCollection)
		{
			if (report == null)
			{
				throw new ArgumentNullException("report");
			}
			if (tabletToElementTransform.Inverse == null)
			{
				throw new ArgumentException(SR.Get("Stylus_MatrixNotInvertable"), "tabletToElementTransform");
			}
			if (targetPlugInCollection == null)
			{
				throw new ArgumentNullException("targetPlugInCollection");
			}
			this._report = report;
			this._tabletToElementTransform = tabletToElementTransform;
			this._targetPlugInCollection = targetPlugInCollection;
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06003470 RID: 13424 RVA: 0x00139351 File Offset: 0x00137951
		public int StylusDeviceId
		{
			get
			{
				return this._report.StylusDeviceId;
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06003471 RID: 13425 RVA: 0x0013935E File Offset: 0x0013795E
		public int TabletDeviceId
		{
			get
			{
				return this._report.TabletDeviceId;
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06003472 RID: 13426 RVA: 0x0013936B File Offset: 0x0013796B
		public int Timestamp
		{
			get
			{
				return this._report.Timestamp;
			}
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x00139378 File Offset: 0x00137978
		public StylusPointCollection GetStylusPoints()
		{
			return this.GetStylusPoints(Transform.Identity);
		}

		// Token: 0x06003474 RID: 13428 RVA: 0x00139388 File Offset: 0x00137988
		internal StylusPointCollection GetStylusPoints(GeneralTransform transform)
		{
			if (this._stylusPoints == null)
			{
				GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
				if (this.StylusDeviceId == 0)
				{
					generalTransformGroup.Children.Add(new MatrixTransform(this._report.InputSource.CompositionTarget.TransformFromDevice));
				}
				generalTransformGroup.Children.Add(this._tabletToElementTransform);
				generalTransformGroup.Children.Add(transform);
				return new StylusPointCollection(this._report.StylusPointDescription, this._report.GetRawPacketData(), generalTransformGroup, Matrix.Identity);
			}
			return this._stylusPoints.Clone(transform, this._stylusPoints.Description);
		}

		// Token: 0x06003475 RID: 13429 RVA: 0x00139428 File Offset: 0x00137A28
		public void SetStylusPoints(StylusPointCollection stylusPoints)
		{
			if (stylusPoints == null)
			{
				throw new ArgumentNullException("stylusPoints");
			}
			if (!StylusPointDescription.AreCompatible(stylusPoints.Description, this._report.StylusPointDescription))
			{
				throw new ArgumentException(SR.Get("IncompatibleStylusPointDescriptions"), "stylusPoints");
			}
			if (stylusPoints.Count == 0)
			{
				throw new ArgumentException(SR.Get("Stylus_StylusPointsCantBeEmpty"), "stylusPoints");
			}
			this._stylusPoints = stylusPoints.Clone();
		}

		// Token: 0x06003476 RID: 13430 RVA: 0x0013949C File Offset: 0x00137A9C
		public void NotifyWhenProcessed(object callbackData)
		{
			if (this._currentNotifyPlugIn == null)
			{
				throw new InvalidOperationException(SR.Get("Stylus_CanOnlyCallForDownMoveOrUp"));
			}
			if (this._customData == null)
			{
				this._customData = new RawStylusInputCustomDataList();
			}
			this._customData.Add(new RawStylusInputCustomData(this._currentNotifyPlugIn, callbackData));
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06003477 RID: 13431 RVA: 0x001394EB File Offset: 0x00137AEB
		internal bool StylusPointsModified
		{
			get
			{
				return this._stylusPoints != null;
			}
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06003478 RID: 13432 RVA: 0x001394F6 File Offset: 0x00137AF6
		internal StylusPlugInCollection Target
		{
			get
			{
				return this._targetPlugInCollection;
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06003479 RID: 13433 RVA: 0x001394FE File Offset: 0x00137AFE
		internal RawStylusInputReport Report
		{
			get
			{
				return this._report;
			}
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x0600347A RID: 13434 RVA: 0x00139506 File Offset: 0x00137B06
		internal GeneralTransform ElementTransform
		{
			get
			{
				return this._tabletToElementTransform;
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x0600347B RID: 13435 RVA: 0x0013950E File Offset: 0x00137B0E
		internal RawStylusInputCustomDataList CustomDataList
		{
			get
			{
				if (this._customData == null)
				{
					this._customData = new RawStylusInputCustomDataList();
				}
				return this._customData;
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x0600347C RID: 13436 RVA: 0x00139529 File Offset: 0x00137B29
		// (set) Token: 0x0600347D RID: 13437 RVA: 0x00139531 File Offset: 0x00137B31
		internal StylusPlugIn CurrentNotifyPlugIn
		{
			get
			{
				return this._currentNotifyPlugIn;
			}
			set
			{
				this._currentNotifyPlugIn = value;
			}
		}

		// Token: 0x0400223B RID: 8763
		private RawStylusInputReport _report;

		// Token: 0x0400223C RID: 8764
		private GeneralTransform _tabletToElementTransform;

		// Token: 0x0400223D RID: 8765
		private StylusPlugInCollection _targetPlugInCollection;

		// Token: 0x0400223E RID: 8766
		private StylusPointCollection _stylusPoints;

		// Token: 0x0400223F RID: 8767
		private StylusPlugIn _currentNotifyPlugIn;

		// Token: 0x04002240 RID: 8768
		private RawStylusInputCustomDataList _customData;
	}
}

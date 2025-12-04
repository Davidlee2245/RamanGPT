using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Media;
using MS.Internal.Ink.InkSerializedFormat;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x02000329 RID: 809
	public class StylusPointCollection : Collection<StylusPoint>
	{
		// Token: 0x14000158 RID: 344
		// (add) Token: 0x060021D1 RID: 8657 RVA: 0x000EEC94 File Offset: 0x000ED294
		// (remove) Token: 0x060021D2 RID: 8658 RVA: 0x000EECCC File Offset: 0x000ED2CC
		public event EventHandler Changed;

		// Token: 0x14000159 RID: 345
		// (add) Token: 0x060021D3 RID: 8659 RVA: 0x000EED04 File Offset: 0x000ED304
		// (remove) Token: 0x060021D4 RID: 8660 RVA: 0x000EED3C File Offset: 0x000ED33C
		internal event CancelEventHandler CountGoingToZero;

		// Token: 0x060021D5 RID: 8661 RVA: 0x000EED71 File Offset: 0x000ED371
		public StylusPointCollection()
		{
			this._stylusPointDescription = new StylusPointDescription();
		}

		// Token: 0x060021D6 RID: 8662 RVA: 0x000EED84 File Offset: 0x000ED384
		public StylusPointCollection(int initialCapacity) : this()
		{
			if (initialCapacity < 0)
			{
				throw new ArgumentException(SR.Get("InvalidStylusPointConstructionZeroLengthCollection"), "initialCapacity");
			}
			((List<StylusPoint>)base.Items).Capacity = initialCapacity;
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x000EEDB6 File Offset: 0x000ED3B6
		public StylusPointCollection(StylusPointDescription stylusPointDescription)
		{
			if (stylusPointDescription == null)
			{
				throw new ArgumentNullException();
			}
			this._stylusPointDescription = stylusPointDescription;
		}

		// Token: 0x060021D8 RID: 8664 RVA: 0x000EEDCE File Offset: 0x000ED3CE
		public StylusPointCollection(StylusPointDescription stylusPointDescription, int initialCapacity) : this(stylusPointDescription)
		{
			if (initialCapacity < 0)
			{
				throw new ArgumentException(SR.Get("InvalidStylusPointConstructionZeroLengthCollection"), "initialCapacity");
			}
			((List<StylusPoint>)base.Items).Capacity = initialCapacity;
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x000EEE04 File Offset: 0x000ED404
		public StylusPointCollection(IEnumerable<StylusPoint> stylusPoints)
		{
			if (stylusPoints == null)
			{
				throw new ArgumentNullException("stylusPoints");
			}
			List<StylusPoint> list = new List<StylusPoint>(stylusPoints);
			if (list.Count == 0)
			{
				throw new ArgumentException(SR.Get("InvalidStylusPointConstructionZeroLengthCollection"), "stylusPoints");
			}
			this._stylusPointDescription = list[0].Description;
			((List<StylusPoint>)base.Items).Capacity = list.Count;
			for (int i = 0; i < list.Count; i++)
			{
				base.Add(list[i]);
			}
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x000EEE94 File Offset: 0x000ED494
		public StylusPointCollection(IEnumerable<Point> points) : this()
		{
			if (points == null)
			{
				throw new ArgumentNullException("points");
			}
			List<StylusPoint> list = new List<StylusPoint>();
			foreach (Point point in points)
			{
				list.Add(new StylusPoint(point.X, point.Y));
			}
			if (list.Count == 0)
			{
				throw new ArgumentException(SR.Get("InvalidStylusPointConstructionZeroLengthCollection"), "points");
			}
			((List<StylusPoint>)base.Items).Capacity = list.Count;
			((List<StylusPoint>)base.Items).AddRange(list);
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x000EEF4C File Offset: 0x000ED54C
		internal StylusPointCollection(StylusPointDescription stylusPointDescription, int[] rawPacketData, GeneralTransform tabletToView, Matrix tabletToViewMatrix)
		{
			if (stylusPointDescription == null)
			{
				throw new ArgumentNullException("stylusPointDescription");
			}
			this._stylusPointDescription = stylusPointDescription;
			int inputArrayLengthPerPoint = stylusPointDescription.GetInputArrayLengthPerPoint();
			int num = rawPacketData.Length / inputArrayLengthPerPoint;
			((List<StylusPoint>)base.Items).Capacity = num;
			int i = 0;
			int num2 = 0;
			while (i < num)
			{
				Point point = new Point((double)rawPacketData[num2], (double)rawPacketData[num2 + 1]);
				if (tabletToView != null)
				{
					tabletToView.TryTransform(point, out point);
				}
				else
				{
					point = tabletToViewMatrix.Transform(point);
				}
				int num3 = 2;
				bool containsTruePressure = stylusPointDescription.ContainsTruePressure;
				if (containsTruePressure)
				{
					num3++;
				}
				int[] array = null;
				int num4 = inputArrayLengthPerPoint - num3;
				if (num4 > 0)
				{
					array = new int[num4];
					int j = 0;
					int num5 = num2 + num3;
					while (j < array.Length)
					{
						array[j] = rawPacketData[num5];
						j++;
						num5++;
					}
				}
				StylusPoint item = new StylusPoint(point.X, point.Y, StylusPoint.DefaultPressure, this._stylusPointDescription, array, false, false);
				if (containsTruePressure)
				{
					int value = rawPacketData[num2 + 2];
					item.SetPropertyValue(StylusPointProperties.NormalPressure, value);
				}
				((List<StylusPoint>)base.Items).Add(item);
				i++;
				num2 += inputArrayLengthPerPoint;
			}
		}

		// Token: 0x060021DC RID: 8668 RVA: 0x000EF07C File Offset: 0x000ED67C
		public void Add(StylusPointCollection stylusPoints)
		{
			if (stylusPoints == null)
			{
				throw new ArgumentNullException("stylusPoints");
			}
			if (!StylusPointDescription.AreCompatible(stylusPoints.Description, this._stylusPointDescription))
			{
				throw new ArgumentException(SR.Get("IncompatibleStylusPointDescriptions"), "stylusPoints");
			}
			int count = stylusPoints.Count;
			for (int i = 0; i < count; i++)
			{
				StylusPoint item = stylusPoints[i];
				item.Description = this._stylusPointDescription;
				((List<StylusPoint>)base.Items).Add(item);
			}
			if (stylusPoints.Count > 0)
			{
				this.OnChanged(EventArgs.Empty);
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060021DD RID: 8669 RVA: 0x000EF10C File Offset: 0x000ED70C
		public StylusPointDescription Description
		{
			get
			{
				if (this._stylusPointDescription == null)
				{
					this._stylusPointDescription = new StylusPointDescription();
				}
				return this._stylusPointDescription;
			}
		}

		// Token: 0x060021DE RID: 8670 RVA: 0x000EF127 File Offset: 0x000ED727
		protected sealed override void ClearItems()
		{
			if (this.CanGoToZero())
			{
				base.ClearItems();
				this.OnChanged(EventArgs.Empty);
				return;
			}
			throw new InvalidOperationException(SR.Get("InvalidStylusPointCollectionZeroCount"));
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x000EF152 File Offset: 0x000ED752
		protected sealed override void RemoveItem(int index)
		{
			if (base.Count > 1 || this.CanGoToZero())
			{
				base.RemoveItem(index);
				this.OnChanged(EventArgs.Empty);
				return;
			}
			throw new InvalidOperationException(SR.Get("InvalidStylusPointCollectionZeroCount"));
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x000EF188 File Offset: 0x000ED788
		protected sealed override void InsertItem(int index, StylusPoint stylusPoint)
		{
			if (!StylusPointDescription.AreCompatible(stylusPoint.Description, this._stylusPointDescription))
			{
				throw new ArgumentException(SR.Get("IncompatibleStylusPointDescriptions"), "stylusPoint");
			}
			stylusPoint.Description = this._stylusPointDescription;
			base.InsertItem(index, stylusPoint);
			this.OnChanged(EventArgs.Empty);
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x000EF1E0 File Offset: 0x000ED7E0
		protected sealed override void SetItem(int index, StylusPoint stylusPoint)
		{
			if (!StylusPointDescription.AreCompatible(stylusPoint.Description, this._stylusPointDescription))
			{
				throw new ArgumentException(SR.Get("IncompatibleStylusPointDescriptions"), "stylusPoint");
			}
			stylusPoint.Description = this._stylusPointDescription;
			base.SetItem(index, stylusPoint);
			this.OnChanged(EventArgs.Empty);
		}

		// Token: 0x060021E2 RID: 8674 RVA: 0x000EF236 File Offset: 0x000ED836
		public StylusPointCollection Clone()
		{
			return this.Clone(System.Windows.Media.Transform.Identity, this.Description, base.Count);
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x000EF250 File Offset: 0x000ED850
		public static explicit operator Point[](StylusPointCollection stylusPoints)
		{
			if (stylusPoints == null)
			{
				return null;
			}
			Point[] array = new Point[stylusPoints.Count];
			for (int i = 0; i < stylusPoints.Count; i++)
			{
				array[i] = new Point(stylusPoints[i].X, stylusPoints[i].Y);
			}
			return array;
		}

		// Token: 0x060021E4 RID: 8676 RVA: 0x000EF2AA File Offset: 0x000ED8AA
		internal StylusPointCollection Clone(int count)
		{
			if (count > base.Count || count < 1)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			return this.Clone(System.Windows.Media.Transform.Identity, this.Description, count);
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x000EF2D6 File Offset: 0x000ED8D6
		internal StylusPointCollection Clone(GeneralTransform transform, StylusPointDescription descriptionToUse)
		{
			return this.Clone(transform, descriptionToUse, base.Count);
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x000EF2E8 File Offset: 0x000ED8E8
		private StylusPointCollection Clone(GeneralTransform transform, StylusPointDescription descriptionToUse, int count)
		{
			StylusPointCollection stylusPointCollection = new StylusPointCollection(descriptionToUse, count);
			bool flag = transform is Transform && ((Transform)transform).IsIdentity;
			for (int i = 0; i < count; i++)
			{
				if (flag)
				{
					((List<StylusPoint>)stylusPointCollection.Items).Add(base[i]);
				}
				else
				{
					Point inPoint = default(Point);
					StylusPoint item = base[i];
					inPoint.X = item.X;
					inPoint.Y = item.Y;
					transform.TryTransform(inPoint, out inPoint);
					item.X = inPoint.X;
					item.Y = inPoint.Y;
					((List<StylusPoint>)stylusPointCollection.Items).Add(item);
				}
			}
			return stylusPointCollection;
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x000EF3A8 File Offset: 0x000ED9A8
		protected virtual void OnChanged(EventArgs e)
		{
			if (e == null)
			{
				throw new ArgumentNullException("e");
			}
			if (this.Changed != null)
			{
				this.Changed(this, e);
			}
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x000EF3D0 File Offset: 0x000ED9D0
		internal void Transform(GeneralTransform transform)
		{
			Point inPoint = default(Point);
			for (int i = 0; i < base.Count; i++)
			{
				StylusPoint value = base[i];
				inPoint.X = value.X;
				inPoint.Y = value.Y;
				transform.TryTransform(inPoint, out inPoint);
				value.X = inPoint.X;
				value.Y = inPoint.Y;
				((List<StylusPoint>)base.Items)[i] = value;
			}
			if (base.Count > 0)
			{
				this.OnChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x000EF466 File Offset: 0x000EDA66
		public StylusPointCollection Reformat(StylusPointDescription subsetToReformatTo)
		{
			return this.Reformat(subsetToReformatTo, System.Windows.Media.Transform.Identity);
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x000EF474 File Offset: 0x000EDA74
		internal StylusPointCollection Reformat(StylusPointDescription subsetToReformatTo, GeneralTransform transform)
		{
			if (!subsetToReformatTo.IsSubsetOf(this.Description))
			{
				throw new ArgumentException(SR.Get("InvalidStylusPointDescriptionSubset"), "subsetToReformatTo");
			}
			StylusPointDescription commonDescription = StylusPointDescription.GetCommonDescription(subsetToReformatTo, this.Description);
			if (StylusPointDescription.AreCompatible(this.Description, commonDescription) && transform is Transform && ((Transform)transform).IsIdentity)
			{
				return this.Clone(transform, commonDescription);
			}
			StylusPointCollection stylusPointCollection = new StylusPointCollection(commonDescription, base.Count);
			int expectedAdditionalDataCount = commonDescription.GetExpectedAdditionalDataCount();
			ReadOnlyCollection<StylusPointPropertyInfo> stylusPointProperties = commonDescription.GetStylusPointProperties();
			bool flag = transform is Transform && ((Transform)transform).IsIdentity;
			for (int i = 0; i < base.Count; i++)
			{
				StylusPoint stylusPoint = base[i];
				double x = stylusPoint.X;
				double y = stylusPoint.Y;
				float untruncatedPressureFactor = stylusPoint.GetUntruncatedPressureFactor();
				if (!flag)
				{
					Point inPoint = new Point(x, y);
					transform.TryTransform(inPoint, out inPoint);
					x = inPoint.X;
					y = inPoint.Y;
				}
				int[] additionalValues = null;
				if (expectedAdditionalDataCount > 0)
				{
					additionalValues = new int[expectedAdditionalDataCount];
				}
				StylusPoint item = new StylusPoint(x, y, untruncatedPressureFactor, commonDescription, additionalValues, false, false);
				for (int j = StylusPointDescription.RequiredCountOfProperties; j < stylusPointProperties.Count; j++)
				{
					int propertyValue = stylusPoint.GetPropertyValue(stylusPointProperties[j]);
					item.SetPropertyValue(stylusPointProperties[j], propertyValue, false);
				}
				((List<StylusPoint>)stylusPointCollection.Items).Add(item);
			}
			return stylusPointCollection;
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x000EF5EC File Offset: 0x000EDBEC
		public int[] ToHiMetricArray()
		{
			int outputArrayLengthPerPoint = this.Description.GetOutputArrayLengthPerPoint();
			int[] array = new int[outputArrayLengthPerPoint * base.Count];
			int i = 0;
			int num = 0;
			while (i < base.Count)
			{
				StylusPoint stylusPoint = base[i];
				array[num] = (int)Math.Round(stylusPoint.X * StrokeCollectionSerializer.AvalonToHimetricMultiplier);
				array[num + 1] = (int)Math.Round(stylusPoint.Y * StrokeCollectionSerializer.AvalonToHimetricMultiplier);
				array[num + 2] = stylusPoint.GetPropertyValue(StylusPointProperties.NormalPressure);
				if (outputArrayLengthPerPoint > StylusPointDescription.RequiredCountOfProperties)
				{
					int[] additionalData = stylusPoint.GetAdditionalData();
					int num2 = outputArrayLengthPerPoint - StylusPointDescription.RequiredCountOfProperties;
					for (int j = 0; j < num2; j++)
					{
						array[num + j + 3] = additionalData[j];
					}
				}
				i++;
				num += outputArrayLengthPerPoint;
			}
			return array;
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x000EF6B4 File Offset: 0x000EDCB4
		internal void ToISFReadyArrays(out int[][] output, out bool shouldPersistPressure)
		{
			int num = this.Description.GetOutputArrayLengthPerPoint();
			if (this.Description.ButtonCount > 0)
			{
				num--;
			}
			output = new int[num][];
			for (int i = 0; i < num; i++)
			{
				output[i] = new int[base.Count];
			}
			StylusPointPropertyInfo propertyInfo = this.Description.GetPropertyInfo(StylusPointPropertyIds.NormalPressure);
			shouldPersistPressure = !StylusPointPropertyInfo.AreCompatible(propertyInfo, StylusPointPropertyInfoDefaults.NormalPressure);
			for (int j = 0; j < base.Count; j++)
			{
				StylusPoint stylusPoint = base[j];
				output[0][j] = (int)Math.Round(stylusPoint.X * StrokeCollectionSerializer.AvalonToHimetricMultiplier);
				output[1][j] = (int)Math.Round(stylusPoint.Y * StrokeCollectionSerializer.AvalonToHimetricMultiplier);
				output[2][j] = stylusPoint.GetPropertyValue(StylusPointProperties.NormalPressure);
				if (!shouldPersistPressure && !stylusPoint.HasDefaultPressure)
				{
					shouldPersistPressure = true;
				}
				if (num > StylusPointDescription.RequiredCountOfProperties)
				{
					int[] additionalData = stylusPoint.GetAdditionalData();
					int num2 = num - StylusPointDescription.RequiredCountOfProperties;
					for (int k = 0; k < num2; k++)
					{
						output[k + 3][j] = additionalData[k];
					}
				}
			}
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x000EF7D0 File Offset: 0x000EDDD0
		private bool CanGoToZero()
		{
			if (this.CountGoingToZero == null)
			{
				return true;
			}
			CancelEventArgs cancelEventArgs = new CancelEventArgs();
			cancelEventArgs.Cancel = false;
			this.CountGoingToZero(this, cancelEventArgs);
			return !cancelEventArgs.Cancel;
		}

		// Token: 0x04001614 RID: 5652
		private StylusPointDescription _stylusPointDescription;
	}
}

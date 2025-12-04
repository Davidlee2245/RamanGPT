using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000814 RID: 2068
	public class Point3DKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06005059 RID: 20569 RVA: 0x0018EA8E File Offset: 0x0018D08E
		public Point3DKeyFrameCollection()
		{
			this._keyFrames = new List<Point3DKeyFrame>(2);
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x0600505A RID: 20570 RVA: 0x0018EAA2 File Offset: 0x0018D0A2
		public static Point3DKeyFrameCollection Empty
		{
			get
			{
				if (Point3DKeyFrameCollection.s_emptyCollection == null)
				{
					Point3DKeyFrameCollection point3DKeyFrameCollection = new Point3DKeyFrameCollection();
					point3DKeyFrameCollection._keyFrames = new List<Point3DKeyFrame>(0);
					point3DKeyFrameCollection.Freeze();
					Point3DKeyFrameCollection.s_emptyCollection = point3DKeyFrameCollection;
				}
				return Point3DKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x0600505B RID: 20571 RVA: 0x0018EACC File Offset: 0x0018D0CC
		public new Point3DKeyFrameCollection Clone()
		{
			return (Point3DKeyFrameCollection)base.Clone();
		}

		// Token: 0x0600505C RID: 20572 RVA: 0x0018EAD9 File Offset: 0x0018D0D9
		protected override Freezable CreateInstanceCore()
		{
			return new Point3DKeyFrameCollection();
		}

		// Token: 0x0600505D RID: 20573 RVA: 0x0018EAE0 File Offset: 0x0018D0E0
		protected override void CloneCore(Freezable sourceFreezable)
		{
			Point3DKeyFrameCollection point3DKeyFrameCollection = (Point3DKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = point3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Point3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Point3DKeyFrame point3DKeyFrame = (Point3DKeyFrame)point3DKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(point3DKeyFrame);
				base.OnFreezablePropertyChanged(null, point3DKeyFrame);
			}
		}

		// Token: 0x0600505E RID: 20574 RVA: 0x0018EB4C File Offset: 0x0018D14C
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			Point3DKeyFrameCollection point3DKeyFrameCollection = (Point3DKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = point3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Point3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Point3DKeyFrame point3DKeyFrame = (Point3DKeyFrame)point3DKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(point3DKeyFrame);
				base.OnFreezablePropertyChanged(null, point3DKeyFrame);
			}
		}

		// Token: 0x0600505F RID: 20575 RVA: 0x0018EBB8 File Offset: 0x0018D1B8
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			Point3DKeyFrameCollection point3DKeyFrameCollection = (Point3DKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = point3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Point3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Point3DKeyFrame point3DKeyFrame = (Point3DKeyFrame)point3DKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(point3DKeyFrame);
				base.OnFreezablePropertyChanged(null, point3DKeyFrame);
			}
		}

		// Token: 0x06005060 RID: 20576 RVA: 0x0018EC24 File Offset: 0x0018D224
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			Point3DKeyFrameCollection point3DKeyFrameCollection = (Point3DKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = point3DKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Point3DKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Point3DKeyFrame point3DKeyFrame = (Point3DKeyFrame)point3DKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(point3DKeyFrame);
				base.OnFreezablePropertyChanged(null, point3DKeyFrame);
			}
		}

		// Token: 0x06005061 RID: 20577 RVA: 0x0018EC90 File Offset: 0x0018D290
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking);
			int num = 0;
			while (num < this._keyFrames.Count && flag)
			{
				flag &= Freezable.Freeze(this._keyFrames[num], isChecking);
				num++;
			}
			return flag;
		}

		// Token: 0x06005062 RID: 20578 RVA: 0x0018ECD5 File Offset: 0x0018D2D5
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x06005063 RID: 20579 RVA: 0x0018ECED File Offset: 0x0018D2ED
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x06005064 RID: 20580 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x06005065 RID: 20581 RVA: 0x0018ED00 File Offset: 0x0018D300
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06005066 RID: 20582 RVA: 0x0018ED13 File Offset: 0x0018D313
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06005067 RID: 20583 RVA: 0x0018ED28 File Offset: 0x0018D328
		public void CopyTo(Point3DKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06005068 RID: 20584 RVA: 0x0018ED3D File Offset: 0x0018D33D
		int IList.Add(object keyFrame)
		{
			return this.Add((Point3DKeyFrame)keyFrame);
		}

		// Token: 0x06005069 RID: 20585 RVA: 0x0018ED4B File Offset: 0x0018D34B
		public int Add(Point3DKeyFrame keyFrame)
		{
			if (keyFrame == null)
			{
				throw new ArgumentNullException("keyFrame");
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, keyFrame);
			this._keyFrames.Add(keyFrame);
			base.WritePostscript();
			return this._keyFrames.Count - 1;
		}

		// Token: 0x0600506A RID: 20586 RVA: 0x0018ED88 File Offset: 0x0018D388
		public void Clear()
		{
			base.WritePreamble();
			if (this._keyFrames.Count > 0)
			{
				for (int i = 0; i < this._keyFrames.Count; i++)
				{
					base.OnFreezablePropertyChanged(this._keyFrames[i], null);
				}
				this._keyFrames.Clear();
				base.WritePostscript();
			}
		}

		// Token: 0x0600506B RID: 20587 RVA: 0x0018EDE3 File Offset: 0x0018D3E3
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((Point3DKeyFrame)keyFrame);
		}

		// Token: 0x0600506C RID: 20588 RVA: 0x0018EDF1 File Offset: 0x0018D3F1
		public bool Contains(Point3DKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x0600506D RID: 20589 RVA: 0x0018EE05 File Offset: 0x0018D405
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((Point3DKeyFrame)keyFrame);
		}

		// Token: 0x0600506E RID: 20590 RVA: 0x0018EE13 File Offset: 0x0018D413
		public int IndexOf(Point3DKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x0600506F RID: 20591 RVA: 0x0018EE27 File Offset: 0x0018D427
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (Point3DKeyFrame)keyFrame);
		}

		// Token: 0x06005070 RID: 20592 RVA: 0x0018EE36 File Offset: 0x0018D436
		public void Insert(int index, Point3DKeyFrame keyFrame)
		{
			if (keyFrame == null)
			{
				throw new ArgumentNullException("keyFrame");
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, keyFrame);
			this._keyFrames.Insert(index, keyFrame);
			base.WritePostscript();
		}

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x06005071 RID: 20593 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x06005072 RID: 20594 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06005073 RID: 20595 RVA: 0x0018EE67 File Offset: 0x0018D467
		void IList.Remove(object keyFrame)
		{
			this.Remove((Point3DKeyFrame)keyFrame);
		}

		// Token: 0x06005074 RID: 20596 RVA: 0x0018EE75 File Offset: 0x0018D475
		public void Remove(Point3DKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06005075 RID: 20597 RVA: 0x0018EEA6 File Offset: 0x0018D4A6
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x170010F8 RID: 4344
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (Point3DKeyFrame)value;
			}
		}

		// Token: 0x170010F9 RID: 4345
		public Point3DKeyFrame this[int index]
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames[index];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "Point3DKeyFrameCollection[{0}]", index));
				}
				base.WritePreamble();
				if (value != this._keyFrames[index])
				{
					base.OnFreezablePropertyChanged(this._keyFrames[index], value);
					this._keyFrames[index] = value;
					base.WritePostscript();
				}
			}
		}

		// Token: 0x04002E96 RID: 11926
		private List<Point3DKeyFrame> _keyFrames;

		// Token: 0x04002E97 RID: 11927
		private static Point3DKeyFrameCollection s_emptyCollection;
	}
}

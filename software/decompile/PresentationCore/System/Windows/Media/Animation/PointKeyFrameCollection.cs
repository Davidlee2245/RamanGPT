using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200081A RID: 2074
	public class PointKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x060050B1 RID: 20657 RVA: 0x0018FF02 File Offset: 0x0018E502
		public PointKeyFrameCollection()
		{
			this._keyFrames = new List<PointKeyFrame>(2);
		}

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x060050B2 RID: 20658 RVA: 0x0018FF16 File Offset: 0x0018E516
		public static PointKeyFrameCollection Empty
		{
			get
			{
				if (PointKeyFrameCollection.s_emptyCollection == null)
				{
					PointKeyFrameCollection pointKeyFrameCollection = new PointKeyFrameCollection();
					pointKeyFrameCollection._keyFrames = new List<PointKeyFrame>(0);
					pointKeyFrameCollection.Freeze();
					PointKeyFrameCollection.s_emptyCollection = pointKeyFrameCollection;
				}
				return PointKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x060050B3 RID: 20659 RVA: 0x0018FF40 File Offset: 0x0018E540
		public new PointKeyFrameCollection Clone()
		{
			return (PointKeyFrameCollection)base.Clone();
		}

		// Token: 0x060050B4 RID: 20660 RVA: 0x0018FF4D File Offset: 0x0018E54D
		protected override Freezable CreateInstanceCore()
		{
			return new PointKeyFrameCollection();
		}

		// Token: 0x060050B5 RID: 20661 RVA: 0x0018FF54 File Offset: 0x0018E554
		protected override void CloneCore(Freezable sourceFreezable)
		{
			PointKeyFrameCollection pointKeyFrameCollection = (PointKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = pointKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<PointKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				PointKeyFrame pointKeyFrame = (PointKeyFrame)pointKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(pointKeyFrame);
				base.OnFreezablePropertyChanged(null, pointKeyFrame);
			}
		}

		// Token: 0x060050B6 RID: 20662 RVA: 0x0018FFC0 File Offset: 0x0018E5C0
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			PointKeyFrameCollection pointKeyFrameCollection = (PointKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = pointKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<PointKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				PointKeyFrame pointKeyFrame = (PointKeyFrame)pointKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(pointKeyFrame);
				base.OnFreezablePropertyChanged(null, pointKeyFrame);
			}
		}

		// Token: 0x060050B7 RID: 20663 RVA: 0x0019002C File Offset: 0x0018E62C
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			PointKeyFrameCollection pointKeyFrameCollection = (PointKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = pointKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<PointKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				PointKeyFrame pointKeyFrame = (PointKeyFrame)pointKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(pointKeyFrame);
				base.OnFreezablePropertyChanged(null, pointKeyFrame);
			}
		}

		// Token: 0x060050B8 RID: 20664 RVA: 0x00190098 File Offset: 0x0018E698
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			PointKeyFrameCollection pointKeyFrameCollection = (PointKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = pointKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<PointKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				PointKeyFrame pointKeyFrame = (PointKeyFrame)pointKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(pointKeyFrame);
				base.OnFreezablePropertyChanged(null, pointKeyFrame);
			}
		}

		// Token: 0x060050B9 RID: 20665 RVA: 0x00190104 File Offset: 0x0018E704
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

		// Token: 0x060050BA RID: 20666 RVA: 0x00190149 File Offset: 0x0018E749
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x060050BB RID: 20667 RVA: 0x00190161 File Offset: 0x0018E761
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x060050BC RID: 20668 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x060050BD RID: 20669 RVA: 0x00190174 File Offset: 0x0018E774
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x060050BE RID: 20670 RVA: 0x00190187 File Offset: 0x0018E787
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x060050BF RID: 20671 RVA: 0x0019019C File Offset: 0x0018E79C
		public void CopyTo(PointKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x060050C0 RID: 20672 RVA: 0x001901B1 File Offset: 0x0018E7B1
		int IList.Add(object keyFrame)
		{
			return this.Add((PointKeyFrame)keyFrame);
		}

		// Token: 0x060050C1 RID: 20673 RVA: 0x001901BF File Offset: 0x0018E7BF
		public int Add(PointKeyFrame keyFrame)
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

		// Token: 0x060050C2 RID: 20674 RVA: 0x001901FC File Offset: 0x0018E7FC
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

		// Token: 0x060050C3 RID: 20675 RVA: 0x00190257 File Offset: 0x0018E857
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((PointKeyFrame)keyFrame);
		}

		// Token: 0x060050C4 RID: 20676 RVA: 0x00190265 File Offset: 0x0018E865
		public bool Contains(PointKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x060050C5 RID: 20677 RVA: 0x00190279 File Offset: 0x0018E879
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((PointKeyFrame)keyFrame);
		}

		// Token: 0x060050C6 RID: 20678 RVA: 0x00190287 File Offset: 0x0018E887
		public int IndexOf(PointKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x060050C7 RID: 20679 RVA: 0x0019029B File Offset: 0x0018E89B
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (PointKeyFrame)keyFrame);
		}

		// Token: 0x060050C8 RID: 20680 RVA: 0x001902AA File Offset: 0x0018E8AA
		public void Insert(int index, PointKeyFrame keyFrame)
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

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x060050C9 RID: 20681 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x060050CA RID: 20682 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x060050CB RID: 20683 RVA: 0x001902DB File Offset: 0x0018E8DB
		void IList.Remove(object keyFrame)
		{
			this.Remove((PointKeyFrame)keyFrame);
		}

		// Token: 0x060050CC RID: 20684 RVA: 0x001902E9 File Offset: 0x0018E8E9
		public void Remove(PointKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x060050CD RID: 20685 RVA: 0x0019031A File Offset: 0x0018E91A
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x1700110B RID: 4363
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (PointKeyFrame)value;
			}
		}

		// Token: 0x1700110C RID: 4364
		public PointKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "PointKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002EAA RID: 11946
		private List<PointKeyFrame> _keyFrames;

		// Token: 0x04002EAB RID: 11947
		private static PointKeyFrameCollection s_emptyCollection;
	}
}

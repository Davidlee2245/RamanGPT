using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007DA RID: 2010
	public class DoubleKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06004D92 RID: 19858 RVA: 0x00186B32 File Offset: 0x00185132
		public DoubleKeyFrameCollection()
		{
			this._keyFrames = new List<DoubleKeyFrame>(2);
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06004D93 RID: 19859 RVA: 0x00186B46 File Offset: 0x00185146
		public static DoubleKeyFrameCollection Empty
		{
			get
			{
				if (DoubleKeyFrameCollection.s_emptyCollection == null)
				{
					DoubleKeyFrameCollection doubleKeyFrameCollection = new DoubleKeyFrameCollection();
					doubleKeyFrameCollection._keyFrames = new List<DoubleKeyFrame>(0);
					doubleKeyFrameCollection.Freeze();
					DoubleKeyFrameCollection.s_emptyCollection = doubleKeyFrameCollection;
				}
				return DoubleKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06004D94 RID: 19860 RVA: 0x00186B70 File Offset: 0x00185170
		public new DoubleKeyFrameCollection Clone()
		{
			return (DoubleKeyFrameCollection)base.Clone();
		}

		// Token: 0x06004D95 RID: 19861 RVA: 0x00186B7D File Offset: 0x0018517D
		protected override Freezable CreateInstanceCore()
		{
			return new DoubleKeyFrameCollection();
		}

		// Token: 0x06004D96 RID: 19862 RVA: 0x00186B84 File Offset: 0x00185184
		protected override void CloneCore(Freezable sourceFreezable)
		{
			DoubleKeyFrameCollection doubleKeyFrameCollection = (DoubleKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = doubleKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<DoubleKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				DoubleKeyFrame doubleKeyFrame = (DoubleKeyFrame)doubleKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(doubleKeyFrame);
				base.OnFreezablePropertyChanged(null, doubleKeyFrame);
			}
		}

		// Token: 0x06004D97 RID: 19863 RVA: 0x00186BF0 File Offset: 0x001851F0
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			DoubleKeyFrameCollection doubleKeyFrameCollection = (DoubleKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = doubleKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<DoubleKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				DoubleKeyFrame doubleKeyFrame = (DoubleKeyFrame)doubleKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(doubleKeyFrame);
				base.OnFreezablePropertyChanged(null, doubleKeyFrame);
			}
		}

		// Token: 0x06004D98 RID: 19864 RVA: 0x00186C5C File Offset: 0x0018525C
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			DoubleKeyFrameCollection doubleKeyFrameCollection = (DoubleKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = doubleKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<DoubleKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				DoubleKeyFrame doubleKeyFrame = (DoubleKeyFrame)doubleKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(doubleKeyFrame);
				base.OnFreezablePropertyChanged(null, doubleKeyFrame);
			}
		}

		// Token: 0x06004D99 RID: 19865 RVA: 0x00186CC8 File Offset: 0x001852C8
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			DoubleKeyFrameCollection doubleKeyFrameCollection = (DoubleKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = doubleKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<DoubleKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				DoubleKeyFrame doubleKeyFrame = (DoubleKeyFrame)doubleKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(doubleKeyFrame);
				base.OnFreezablePropertyChanged(null, doubleKeyFrame);
			}
		}

		// Token: 0x06004D9A RID: 19866 RVA: 0x00186D34 File Offset: 0x00185334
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

		// Token: 0x06004D9B RID: 19867 RVA: 0x00186D79 File Offset: 0x00185379
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06004D9C RID: 19868 RVA: 0x00186D91 File Offset: 0x00185391
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06004D9D RID: 19869 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06004D9E RID: 19870 RVA: 0x00186DA4 File Offset: 0x001853A4
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06004D9F RID: 19871 RVA: 0x00186DB7 File Offset: 0x001853B7
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06004DA0 RID: 19872 RVA: 0x00186DCC File Offset: 0x001853CC
		public void CopyTo(DoubleKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06004DA1 RID: 19873 RVA: 0x00186DE1 File Offset: 0x001853E1
		int IList.Add(object keyFrame)
		{
			return this.Add((DoubleKeyFrame)keyFrame);
		}

		// Token: 0x06004DA2 RID: 19874 RVA: 0x00186DEF File Offset: 0x001853EF
		public int Add(DoubleKeyFrame keyFrame)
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

		// Token: 0x06004DA3 RID: 19875 RVA: 0x00186E2C File Offset: 0x0018542C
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

		// Token: 0x06004DA4 RID: 19876 RVA: 0x00186E87 File Offset: 0x00185487
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((DoubleKeyFrame)keyFrame);
		}

		// Token: 0x06004DA5 RID: 19877 RVA: 0x00186E95 File Offset: 0x00185495
		public bool Contains(DoubleKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06004DA6 RID: 19878 RVA: 0x00186EA9 File Offset: 0x001854A9
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((DoubleKeyFrame)keyFrame);
		}

		// Token: 0x06004DA7 RID: 19879 RVA: 0x00186EB7 File Offset: 0x001854B7
		public int IndexOf(DoubleKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06004DA8 RID: 19880 RVA: 0x00186ECB File Offset: 0x001854CB
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (DoubleKeyFrame)keyFrame);
		}

		// Token: 0x06004DA9 RID: 19881 RVA: 0x00186EDA File Offset: 0x001854DA
		public void Insert(int index, DoubleKeyFrame keyFrame)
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

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06004DAA RID: 19882 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06004DAB RID: 19883 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004DAC RID: 19884 RVA: 0x00186F0B File Offset: 0x0018550B
		void IList.Remove(object keyFrame)
		{
			this.Remove((DoubleKeyFrame)keyFrame);
		}

		// Token: 0x06004DAD RID: 19885 RVA: 0x00186F19 File Offset: 0x00185519
		public void Remove(DoubleKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06004DAE RID: 19886 RVA: 0x00186F4A File Offset: 0x0018554A
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x17001082 RID: 4226
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (DoubleKeyFrame)value;
			}
		}

		// Token: 0x17001083 RID: 4227
		public DoubleKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "DoubleKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002E3E RID: 11838
		private List<DoubleKeyFrame> _keyFrames;

		// Token: 0x04002E3F RID: 11839
		private static DoubleKeyFrameCollection s_emptyCollection;
	}
}

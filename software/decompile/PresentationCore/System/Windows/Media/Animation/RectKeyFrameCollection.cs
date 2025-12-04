using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000824 RID: 2084
	public class RectKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x0600514F RID: 20815 RVA: 0x0019227E File Offset: 0x0019087E
		public RectKeyFrameCollection()
		{
			this._keyFrames = new List<RectKeyFrame>(2);
		}

		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x06005150 RID: 20816 RVA: 0x00192292 File Offset: 0x00190892
		public static RectKeyFrameCollection Empty
		{
			get
			{
				if (RectKeyFrameCollection.s_emptyCollection == null)
				{
					RectKeyFrameCollection rectKeyFrameCollection = new RectKeyFrameCollection();
					rectKeyFrameCollection._keyFrames = new List<RectKeyFrame>(0);
					rectKeyFrameCollection.Freeze();
					RectKeyFrameCollection.s_emptyCollection = rectKeyFrameCollection;
				}
				return RectKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06005151 RID: 20817 RVA: 0x001922BC File Offset: 0x001908BC
		public new RectKeyFrameCollection Clone()
		{
			return (RectKeyFrameCollection)base.Clone();
		}

		// Token: 0x06005152 RID: 20818 RVA: 0x001922C9 File Offset: 0x001908C9
		protected override Freezable CreateInstanceCore()
		{
			return new RectKeyFrameCollection();
		}

		// Token: 0x06005153 RID: 20819 RVA: 0x001922D0 File Offset: 0x001908D0
		protected override void CloneCore(Freezable sourceFreezable)
		{
			RectKeyFrameCollection rectKeyFrameCollection = (RectKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = rectKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<RectKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				RectKeyFrame rectKeyFrame = (RectKeyFrame)rectKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(rectKeyFrame);
				base.OnFreezablePropertyChanged(null, rectKeyFrame);
			}
		}

		// Token: 0x06005154 RID: 20820 RVA: 0x0019233C File Offset: 0x0019093C
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			RectKeyFrameCollection rectKeyFrameCollection = (RectKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = rectKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<RectKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				RectKeyFrame rectKeyFrame = (RectKeyFrame)rectKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(rectKeyFrame);
				base.OnFreezablePropertyChanged(null, rectKeyFrame);
			}
		}

		// Token: 0x06005155 RID: 20821 RVA: 0x001923A8 File Offset: 0x001909A8
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			RectKeyFrameCollection rectKeyFrameCollection = (RectKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = rectKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<RectKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				RectKeyFrame rectKeyFrame = (RectKeyFrame)rectKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(rectKeyFrame);
				base.OnFreezablePropertyChanged(null, rectKeyFrame);
			}
		}

		// Token: 0x06005156 RID: 20822 RVA: 0x00192414 File Offset: 0x00190A14
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			RectKeyFrameCollection rectKeyFrameCollection = (RectKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = rectKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<RectKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				RectKeyFrame rectKeyFrame = (RectKeyFrame)rectKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(rectKeyFrame);
				base.OnFreezablePropertyChanged(null, rectKeyFrame);
			}
		}

		// Token: 0x06005157 RID: 20823 RVA: 0x00192480 File Offset: 0x00190A80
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

		// Token: 0x06005158 RID: 20824 RVA: 0x001924C5 File Offset: 0x00190AC5
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06005159 RID: 20825 RVA: 0x001924DD File Offset: 0x00190ADD
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x0600515A RID: 20826 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x0600515B RID: 20827 RVA: 0x001924F0 File Offset: 0x00190AF0
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x0600515C RID: 20828 RVA: 0x00192503 File Offset: 0x00190B03
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x0600515D RID: 20829 RVA: 0x00192518 File Offset: 0x00190B18
		public void CopyTo(RectKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x0600515E RID: 20830 RVA: 0x0019252D File Offset: 0x00190B2D
		int IList.Add(object keyFrame)
		{
			return this.Add((RectKeyFrame)keyFrame);
		}

		// Token: 0x0600515F RID: 20831 RVA: 0x0019253B File Offset: 0x00190B3B
		public int Add(RectKeyFrame keyFrame)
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

		// Token: 0x06005160 RID: 20832 RVA: 0x00192578 File Offset: 0x00190B78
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

		// Token: 0x06005161 RID: 20833 RVA: 0x001925D3 File Offset: 0x00190BD3
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((RectKeyFrame)keyFrame);
		}

		// Token: 0x06005162 RID: 20834 RVA: 0x001925E1 File Offset: 0x00190BE1
		public bool Contains(RectKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06005163 RID: 20835 RVA: 0x001925F5 File Offset: 0x00190BF5
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((RectKeyFrame)keyFrame);
		}

		// Token: 0x06005164 RID: 20836 RVA: 0x00192603 File Offset: 0x00190C03
		public int IndexOf(RectKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06005165 RID: 20837 RVA: 0x00192617 File Offset: 0x00190C17
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (RectKeyFrame)keyFrame);
		}

		// Token: 0x06005166 RID: 20838 RVA: 0x00192626 File Offset: 0x00190C26
		public void Insert(int index, RectKeyFrame keyFrame)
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

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x06005167 RID: 20839 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x06005168 RID: 20840 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06005169 RID: 20841 RVA: 0x00192657 File Offset: 0x00190C57
		void IList.Remove(object keyFrame)
		{
			this.Remove((RectKeyFrame)keyFrame);
		}

		// Token: 0x0600516A RID: 20842 RVA: 0x00192665 File Offset: 0x00190C65
		public void Remove(RectKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x0600516B RID: 20843 RVA: 0x00192696 File Offset: 0x00190C96
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x1700112C RID: 4396
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (RectKeyFrame)value;
			}
		}

		// Token: 0x1700112D RID: 4397
		public RectKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "RectKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002EC5 RID: 11973
		private List<RectKeyFrame> _keyFrames;

		// Token: 0x04002EC6 RID: 11974
		private static RectKeyFrameCollection s_emptyCollection;
	}
}

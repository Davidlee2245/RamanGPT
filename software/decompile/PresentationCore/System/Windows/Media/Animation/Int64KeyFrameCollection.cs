using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007F8 RID: 2040
	public class Int64KeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06004F33 RID: 20275 RVA: 0x0018B612 File Offset: 0x00189C12
		public Int64KeyFrameCollection()
		{
			this._keyFrames = new List<Int64KeyFrame>(2);
		}

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x06004F34 RID: 20276 RVA: 0x0018B626 File Offset: 0x00189C26
		public static Int64KeyFrameCollection Empty
		{
			get
			{
				if (Int64KeyFrameCollection.s_emptyCollection == null)
				{
					Int64KeyFrameCollection int64KeyFrameCollection = new Int64KeyFrameCollection();
					int64KeyFrameCollection._keyFrames = new List<Int64KeyFrame>(0);
					int64KeyFrameCollection.Freeze();
					Int64KeyFrameCollection.s_emptyCollection = int64KeyFrameCollection;
				}
				return Int64KeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06004F35 RID: 20277 RVA: 0x0018B650 File Offset: 0x00189C50
		public new Int64KeyFrameCollection Clone()
		{
			return (Int64KeyFrameCollection)base.Clone();
		}

		// Token: 0x06004F36 RID: 20278 RVA: 0x0018B65D File Offset: 0x00189C5D
		protected override Freezable CreateInstanceCore()
		{
			return new Int64KeyFrameCollection();
		}

		// Token: 0x06004F37 RID: 20279 RVA: 0x0018B664 File Offset: 0x00189C64
		protected override void CloneCore(Freezable sourceFreezable)
		{
			Int64KeyFrameCollection int64KeyFrameCollection = (Int64KeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = int64KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int64KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int64KeyFrame int64KeyFrame = (Int64KeyFrame)int64KeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(int64KeyFrame);
				base.OnFreezablePropertyChanged(null, int64KeyFrame);
			}
		}

		// Token: 0x06004F38 RID: 20280 RVA: 0x0018B6D0 File Offset: 0x00189CD0
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			Int64KeyFrameCollection int64KeyFrameCollection = (Int64KeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = int64KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int64KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int64KeyFrame int64KeyFrame = (Int64KeyFrame)int64KeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(int64KeyFrame);
				base.OnFreezablePropertyChanged(null, int64KeyFrame);
			}
		}

		// Token: 0x06004F39 RID: 20281 RVA: 0x0018B73C File Offset: 0x00189D3C
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			Int64KeyFrameCollection int64KeyFrameCollection = (Int64KeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = int64KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int64KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int64KeyFrame int64KeyFrame = (Int64KeyFrame)int64KeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(int64KeyFrame);
				base.OnFreezablePropertyChanged(null, int64KeyFrame);
			}
		}

		// Token: 0x06004F3A RID: 20282 RVA: 0x0018B7A8 File Offset: 0x00189DA8
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			Int64KeyFrameCollection int64KeyFrameCollection = (Int64KeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = int64KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int64KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int64KeyFrame int64KeyFrame = (Int64KeyFrame)int64KeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(int64KeyFrame);
				base.OnFreezablePropertyChanged(null, int64KeyFrame);
			}
		}

		// Token: 0x06004F3B RID: 20283 RVA: 0x0018B814 File Offset: 0x00189E14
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

		// Token: 0x06004F3C RID: 20284 RVA: 0x0018B859 File Offset: 0x00189E59
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x06004F3D RID: 20285 RVA: 0x0018B871 File Offset: 0x00189E71
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x170010C9 RID: 4297
		// (get) Token: 0x06004F3E RID: 20286 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170010CA RID: 4298
		// (get) Token: 0x06004F3F RID: 20287 RVA: 0x0018B884 File Offset: 0x00189E84
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06004F40 RID: 20288 RVA: 0x0018B897 File Offset: 0x00189E97
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06004F41 RID: 20289 RVA: 0x0018B8AC File Offset: 0x00189EAC
		public void CopyTo(Int64KeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06004F42 RID: 20290 RVA: 0x0018B8C1 File Offset: 0x00189EC1
		int IList.Add(object keyFrame)
		{
			return this.Add((Int64KeyFrame)keyFrame);
		}

		// Token: 0x06004F43 RID: 20291 RVA: 0x0018B8CF File Offset: 0x00189ECF
		public int Add(Int64KeyFrame keyFrame)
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

		// Token: 0x06004F44 RID: 20292 RVA: 0x0018B90C File Offset: 0x00189F0C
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

		// Token: 0x06004F45 RID: 20293 RVA: 0x0018B967 File Offset: 0x00189F67
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((Int64KeyFrame)keyFrame);
		}

		// Token: 0x06004F46 RID: 20294 RVA: 0x0018B975 File Offset: 0x00189F75
		public bool Contains(Int64KeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06004F47 RID: 20295 RVA: 0x0018B989 File Offset: 0x00189F89
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((Int64KeyFrame)keyFrame);
		}

		// Token: 0x06004F48 RID: 20296 RVA: 0x0018B997 File Offset: 0x00189F97
		public int IndexOf(Int64KeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06004F49 RID: 20297 RVA: 0x0018B9AB File Offset: 0x00189FAB
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (Int64KeyFrame)keyFrame);
		}

		// Token: 0x06004F4A RID: 20298 RVA: 0x0018B9BA File Offset: 0x00189FBA
		public void Insert(int index, Int64KeyFrame keyFrame)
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

		// Token: 0x170010CB RID: 4299
		// (get) Token: 0x06004F4B RID: 20299 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x06004F4C RID: 20300 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004F4D RID: 20301 RVA: 0x0018B9EB File Offset: 0x00189FEB
		void IList.Remove(object keyFrame)
		{
			this.Remove((Int64KeyFrame)keyFrame);
		}

		// Token: 0x06004F4E RID: 20302 RVA: 0x0018B9F9 File Offset: 0x00189FF9
		public void Remove(Int64KeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06004F4F RID: 20303 RVA: 0x0018BA2A File Offset: 0x0018A02A
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x170010CD RID: 4301
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (Int64KeyFrame)value;
			}
		}

		// Token: 0x170010CE RID: 4302
		public Int64KeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "Int64KeyFrameCollection[{0}]", index));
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

		// Token: 0x04002E77 RID: 11895
		private List<Int64KeyFrame> _keyFrames;

		// Token: 0x04002E78 RID: 11896
		private static Int64KeyFrameCollection s_emptyCollection;
	}
}

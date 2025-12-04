using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007F3 RID: 2035
	public class Int32KeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06004ED5 RID: 20181 RVA: 0x0018A166 File Offset: 0x00188766
		public Int32KeyFrameCollection()
		{
			this._keyFrames = new List<Int32KeyFrame>(2);
		}

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x06004ED6 RID: 20182 RVA: 0x0018A17A File Offset: 0x0018877A
		public static Int32KeyFrameCollection Empty
		{
			get
			{
				if (Int32KeyFrameCollection.s_emptyCollection == null)
				{
					Int32KeyFrameCollection int32KeyFrameCollection = new Int32KeyFrameCollection();
					int32KeyFrameCollection._keyFrames = new List<Int32KeyFrame>(0);
					int32KeyFrameCollection.Freeze();
					Int32KeyFrameCollection.s_emptyCollection = int32KeyFrameCollection;
				}
				return Int32KeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06004ED7 RID: 20183 RVA: 0x0018A1A4 File Offset: 0x001887A4
		public new Int32KeyFrameCollection Clone()
		{
			return (Int32KeyFrameCollection)base.Clone();
		}

		// Token: 0x06004ED8 RID: 20184 RVA: 0x0018A1B1 File Offset: 0x001887B1
		protected override Freezable CreateInstanceCore()
		{
			return new Int32KeyFrameCollection();
		}

		// Token: 0x06004ED9 RID: 20185 RVA: 0x0018A1B8 File Offset: 0x001887B8
		protected override void CloneCore(Freezable sourceFreezable)
		{
			Int32KeyFrameCollection int32KeyFrameCollection = (Int32KeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = int32KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int32KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int32KeyFrame int32KeyFrame = (Int32KeyFrame)int32KeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(int32KeyFrame);
				base.OnFreezablePropertyChanged(null, int32KeyFrame);
			}
		}

		// Token: 0x06004EDA RID: 20186 RVA: 0x0018A224 File Offset: 0x00188824
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			Int32KeyFrameCollection int32KeyFrameCollection = (Int32KeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = int32KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int32KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int32KeyFrame int32KeyFrame = (Int32KeyFrame)int32KeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(int32KeyFrame);
				base.OnFreezablePropertyChanged(null, int32KeyFrame);
			}
		}

		// Token: 0x06004EDB RID: 20187 RVA: 0x0018A290 File Offset: 0x00188890
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			Int32KeyFrameCollection int32KeyFrameCollection = (Int32KeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = int32KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int32KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int32KeyFrame int32KeyFrame = (Int32KeyFrame)int32KeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(int32KeyFrame);
				base.OnFreezablePropertyChanged(null, int32KeyFrame);
			}
		}

		// Token: 0x06004EDC RID: 20188 RVA: 0x0018A2FC File Offset: 0x001888FC
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			Int32KeyFrameCollection int32KeyFrameCollection = (Int32KeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = int32KeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<Int32KeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				Int32KeyFrame int32KeyFrame = (Int32KeyFrame)int32KeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(int32KeyFrame);
				base.OnFreezablePropertyChanged(null, int32KeyFrame);
			}
		}

		// Token: 0x06004EDD RID: 20189 RVA: 0x0018A368 File Offset: 0x00188968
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

		// Token: 0x06004EDE RID: 20190 RVA: 0x0018A3AD File Offset: 0x001889AD
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x06004EDF RID: 20191 RVA: 0x0018A3C5 File Offset: 0x001889C5
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x06004EE0 RID: 20192 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06004EE1 RID: 20193 RVA: 0x0018A3D8 File Offset: 0x001889D8
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06004EE2 RID: 20194 RVA: 0x0018A3EB File Offset: 0x001889EB
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06004EE3 RID: 20195 RVA: 0x0018A400 File Offset: 0x00188A00
		public void CopyTo(Int32KeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06004EE4 RID: 20196 RVA: 0x0018A415 File Offset: 0x00188A15
		int IList.Add(object keyFrame)
		{
			return this.Add((Int32KeyFrame)keyFrame);
		}

		// Token: 0x06004EE5 RID: 20197 RVA: 0x0018A423 File Offset: 0x00188A23
		public int Add(Int32KeyFrame keyFrame)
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

		// Token: 0x06004EE6 RID: 20198 RVA: 0x0018A460 File Offset: 0x00188A60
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

		// Token: 0x06004EE7 RID: 20199 RVA: 0x0018A4BB File Offset: 0x00188ABB
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((Int32KeyFrame)keyFrame);
		}

		// Token: 0x06004EE8 RID: 20200 RVA: 0x0018A4C9 File Offset: 0x00188AC9
		public bool Contains(Int32KeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06004EE9 RID: 20201 RVA: 0x0018A4DD File Offset: 0x00188ADD
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((Int32KeyFrame)keyFrame);
		}

		// Token: 0x06004EEA RID: 20202 RVA: 0x0018A4EB File Offset: 0x00188AEB
		public int IndexOf(Int32KeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06004EEB RID: 20203 RVA: 0x0018A4FF File Offset: 0x00188AFF
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (Int32KeyFrame)keyFrame);
		}

		// Token: 0x06004EEC RID: 20204 RVA: 0x0018A50E File Offset: 0x00188B0E
		public void Insert(int index, Int32KeyFrame keyFrame)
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

		// Token: 0x170010B7 RID: 4279
		// (get) Token: 0x06004EED RID: 20205 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06004EEE RID: 20206 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004EEF RID: 20207 RVA: 0x0018A53F File Offset: 0x00188B3F
		void IList.Remove(object keyFrame)
		{
			this.Remove((Int32KeyFrame)keyFrame);
		}

		// Token: 0x06004EF0 RID: 20208 RVA: 0x0018A54D File Offset: 0x00188B4D
		public void Remove(Int32KeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06004EF1 RID: 20209 RVA: 0x0018A57E File Offset: 0x00188B7E
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x170010B9 RID: 4281
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (Int32KeyFrame)value;
			}
		}

		// Token: 0x170010BA RID: 4282
		public Int32KeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "Int32KeyFrameCollection[{0}]", index));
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

		// Token: 0x04002E69 RID: 11881
		private List<Int32KeyFrame> _keyFrames;

		// Token: 0x04002E6A RID: 11882
		private static Int32KeyFrameCollection s_emptyCollection;
	}
}

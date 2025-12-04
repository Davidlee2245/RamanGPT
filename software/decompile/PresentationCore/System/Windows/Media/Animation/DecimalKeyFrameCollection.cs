using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x020007B0 RID: 1968
	public class DecimalKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06004C11 RID: 19473 RVA: 0x0018409E File Offset: 0x0018269E
		public DecimalKeyFrameCollection()
		{
			this._keyFrames = new List<DecimalKeyFrame>(2);
		}

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x06004C12 RID: 19474 RVA: 0x001840B2 File Offset: 0x001826B2
		public static DecimalKeyFrameCollection Empty
		{
			get
			{
				if (DecimalKeyFrameCollection.s_emptyCollection == null)
				{
					DecimalKeyFrameCollection decimalKeyFrameCollection = new DecimalKeyFrameCollection();
					decimalKeyFrameCollection._keyFrames = new List<DecimalKeyFrame>(0);
					decimalKeyFrameCollection.Freeze();
					DecimalKeyFrameCollection.s_emptyCollection = decimalKeyFrameCollection;
				}
				return DecimalKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06004C13 RID: 19475 RVA: 0x001840DC File Offset: 0x001826DC
		public new DecimalKeyFrameCollection Clone()
		{
			return (DecimalKeyFrameCollection)base.Clone();
		}

		// Token: 0x06004C14 RID: 19476 RVA: 0x001840E9 File Offset: 0x001826E9
		protected override Freezable CreateInstanceCore()
		{
			return new DecimalKeyFrameCollection();
		}

		// Token: 0x06004C15 RID: 19477 RVA: 0x001840F0 File Offset: 0x001826F0
		protected override void CloneCore(Freezable sourceFreezable)
		{
			DecimalKeyFrameCollection decimalKeyFrameCollection = (DecimalKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = decimalKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<DecimalKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				DecimalKeyFrame decimalKeyFrame = (DecimalKeyFrame)decimalKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(decimalKeyFrame);
				base.OnFreezablePropertyChanged(null, decimalKeyFrame);
			}
		}

		// Token: 0x06004C16 RID: 19478 RVA: 0x0018415C File Offset: 0x0018275C
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			DecimalKeyFrameCollection decimalKeyFrameCollection = (DecimalKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = decimalKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<DecimalKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				DecimalKeyFrame decimalKeyFrame = (DecimalKeyFrame)decimalKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(decimalKeyFrame);
				base.OnFreezablePropertyChanged(null, decimalKeyFrame);
			}
		}

		// Token: 0x06004C17 RID: 19479 RVA: 0x001841C8 File Offset: 0x001827C8
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			DecimalKeyFrameCollection decimalKeyFrameCollection = (DecimalKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = decimalKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<DecimalKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				DecimalKeyFrame decimalKeyFrame = (DecimalKeyFrame)decimalKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(decimalKeyFrame);
				base.OnFreezablePropertyChanged(null, decimalKeyFrame);
			}
		}

		// Token: 0x06004C18 RID: 19480 RVA: 0x00184234 File Offset: 0x00182834
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			DecimalKeyFrameCollection decimalKeyFrameCollection = (DecimalKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = decimalKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<DecimalKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				DecimalKeyFrame decimalKeyFrame = (DecimalKeyFrame)decimalKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(decimalKeyFrame);
				base.OnFreezablePropertyChanged(null, decimalKeyFrame);
			}
		}

		// Token: 0x06004C19 RID: 19481 RVA: 0x001842A0 File Offset: 0x001828A0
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

		// Token: 0x06004C1A RID: 19482 RVA: 0x001842E5 File Offset: 0x001828E5
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x06004C1B RID: 19483 RVA: 0x001842FD File Offset: 0x001828FD
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x06004C1C RID: 19484 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x06004C1D RID: 19485 RVA: 0x00184310 File Offset: 0x00182910
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06004C1E RID: 19486 RVA: 0x00184323 File Offset: 0x00182923
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06004C1F RID: 19487 RVA: 0x00184338 File Offset: 0x00182938
		public void CopyTo(DecimalKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06004C20 RID: 19488 RVA: 0x0018434D File Offset: 0x0018294D
		int IList.Add(object keyFrame)
		{
			return this.Add((DecimalKeyFrame)keyFrame);
		}

		// Token: 0x06004C21 RID: 19489 RVA: 0x0018435B File Offset: 0x0018295B
		public int Add(DecimalKeyFrame keyFrame)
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

		// Token: 0x06004C22 RID: 19490 RVA: 0x00184398 File Offset: 0x00182998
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

		// Token: 0x06004C23 RID: 19491 RVA: 0x001843F3 File Offset: 0x001829F3
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((DecimalKeyFrame)keyFrame);
		}

		// Token: 0x06004C24 RID: 19492 RVA: 0x00184401 File Offset: 0x00182A01
		public bool Contains(DecimalKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06004C25 RID: 19493 RVA: 0x00184415 File Offset: 0x00182A15
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((DecimalKeyFrame)keyFrame);
		}

		// Token: 0x06004C26 RID: 19494 RVA: 0x00184423 File Offset: 0x00182A23
		public int IndexOf(DecimalKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06004C27 RID: 19495 RVA: 0x00184437 File Offset: 0x00182A37
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (DecimalKeyFrame)keyFrame);
		}

		// Token: 0x06004C28 RID: 19496 RVA: 0x00184446 File Offset: 0x00182A46
		public void Insert(int index, DecimalKeyFrame keyFrame)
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

		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x06004C29 RID: 19497 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06004C2A RID: 19498 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004C2B RID: 19499 RVA: 0x00184477 File Offset: 0x00182A77
		void IList.Remove(object keyFrame)
		{
			this.Remove((DecimalKeyFrame)keyFrame);
		}

		// Token: 0x06004C2C RID: 19500 RVA: 0x00184485 File Offset: 0x00182A85
		public void Remove(DecimalKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06004C2D RID: 19501 RVA: 0x001844B6 File Offset: 0x00182AB6
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x1700103F RID: 4159
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (DecimalKeyFrame)value;
			}
		}

		// Token: 0x17001040 RID: 4160
		public DecimalKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "DecimalKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002E0D RID: 11789
		private List<DecimalKeyFrame> _keyFrames;

		// Token: 0x04002E0E RID: 11790
		private static DecimalKeyFrameCollection s_emptyCollection;
	}
}

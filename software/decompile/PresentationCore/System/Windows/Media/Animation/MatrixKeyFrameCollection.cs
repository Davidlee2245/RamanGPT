using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200080A RID: 2058
	public class MatrixKeyFrameCollection : Freezable, IList, ICollection, IEnumerable
	{
		// Token: 0x06004FBA RID: 20410 RVA: 0x0018C74A File Offset: 0x0018AD4A
		public MatrixKeyFrameCollection()
		{
			this._keyFrames = new List<MatrixKeyFrame>(2);
		}

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x06004FBB RID: 20411 RVA: 0x0018C75E File Offset: 0x0018AD5E
		public static MatrixKeyFrameCollection Empty
		{
			get
			{
				if (MatrixKeyFrameCollection.s_emptyCollection == null)
				{
					MatrixKeyFrameCollection matrixKeyFrameCollection = new MatrixKeyFrameCollection();
					matrixKeyFrameCollection._keyFrames = new List<MatrixKeyFrame>(0);
					matrixKeyFrameCollection.Freeze();
					MatrixKeyFrameCollection.s_emptyCollection = matrixKeyFrameCollection;
				}
				return MatrixKeyFrameCollection.s_emptyCollection;
			}
		}

		// Token: 0x06004FBC RID: 20412 RVA: 0x0018C788 File Offset: 0x0018AD88
		public new MatrixKeyFrameCollection Clone()
		{
			return (MatrixKeyFrameCollection)base.Clone();
		}

		// Token: 0x06004FBD RID: 20413 RVA: 0x0018C795 File Offset: 0x0018AD95
		protected override Freezable CreateInstanceCore()
		{
			return new MatrixKeyFrameCollection();
		}

		// Token: 0x06004FBE RID: 20414 RVA: 0x0018C79C File Offset: 0x0018AD9C
		protected override void CloneCore(Freezable sourceFreezable)
		{
			MatrixKeyFrameCollection matrixKeyFrameCollection = (MatrixKeyFrameCollection)sourceFreezable;
			base.CloneCore(sourceFreezable);
			int count = matrixKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<MatrixKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				MatrixKeyFrame matrixKeyFrame = (MatrixKeyFrame)matrixKeyFrameCollection._keyFrames[i].Clone();
				this._keyFrames.Add(matrixKeyFrame);
				base.OnFreezablePropertyChanged(null, matrixKeyFrame);
			}
		}

		// Token: 0x06004FBF RID: 20415 RVA: 0x0018C808 File Offset: 0x0018AE08
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			MatrixKeyFrameCollection matrixKeyFrameCollection = (MatrixKeyFrameCollection)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			int count = matrixKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<MatrixKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				MatrixKeyFrame matrixKeyFrame = (MatrixKeyFrame)matrixKeyFrameCollection._keyFrames[i].CloneCurrentValue();
				this._keyFrames.Add(matrixKeyFrame);
				base.OnFreezablePropertyChanged(null, matrixKeyFrame);
			}
		}

		// Token: 0x06004FC0 RID: 20416 RVA: 0x0018C874 File Offset: 0x0018AE74
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			MatrixKeyFrameCollection matrixKeyFrameCollection = (MatrixKeyFrameCollection)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			int count = matrixKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<MatrixKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				MatrixKeyFrame matrixKeyFrame = (MatrixKeyFrame)matrixKeyFrameCollection._keyFrames[i].GetAsFrozen();
				this._keyFrames.Add(matrixKeyFrame);
				base.OnFreezablePropertyChanged(null, matrixKeyFrame);
			}
		}

		// Token: 0x06004FC1 RID: 20417 RVA: 0x0018C8E0 File Offset: 0x0018AEE0
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			MatrixKeyFrameCollection matrixKeyFrameCollection = (MatrixKeyFrameCollection)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			int count = matrixKeyFrameCollection._keyFrames.Count;
			this._keyFrames = new List<MatrixKeyFrame>(count);
			for (int i = 0; i < count; i++)
			{
				MatrixKeyFrame matrixKeyFrame = (MatrixKeyFrame)matrixKeyFrameCollection._keyFrames[i].GetCurrentValueAsFrozen();
				this._keyFrames.Add(matrixKeyFrame);
				base.OnFreezablePropertyChanged(null, matrixKeyFrame);
			}
		}

		// Token: 0x06004FC2 RID: 20418 RVA: 0x0018C94C File Offset: 0x0018AF4C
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

		// Token: 0x06004FC3 RID: 20419 RVA: 0x0018C991 File Offset: 0x0018AF91
		public IEnumerator GetEnumerator()
		{
			base.ReadPreamble();
			return this._keyFrames.GetEnumerator();
		}

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x06004FC4 RID: 20420 RVA: 0x0018C9A9 File Offset: 0x0018AFA9
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._keyFrames.Count;
			}
		}

		// Token: 0x170010D4 RID: 4308
		// (get) Token: 0x06004FC5 RID: 20421 RVA: 0x000AA610 File Offset: 0x000A8C10
		public bool IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170010D5 RID: 4309
		// (get) Token: 0x06004FC6 RID: 20422 RVA: 0x0018C9BC File Offset: 0x0018AFBC
		public object SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return ((ICollection)this._keyFrames).SyncRoot;
			}
		}

		// Token: 0x06004FC7 RID: 20423 RVA: 0x0018C9CF File Offset: 0x0018AFCF
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			((ICollection)this._keyFrames).CopyTo(array, index);
		}

		// Token: 0x06004FC8 RID: 20424 RVA: 0x0018C9E4 File Offset: 0x0018AFE4
		public void CopyTo(MatrixKeyFrame[] array, int index)
		{
			base.ReadPreamble();
			this._keyFrames.CopyTo(array, index);
		}

		// Token: 0x06004FC9 RID: 20425 RVA: 0x0018C9F9 File Offset: 0x0018AFF9
		int IList.Add(object keyFrame)
		{
			return this.Add((MatrixKeyFrame)keyFrame);
		}

		// Token: 0x06004FCA RID: 20426 RVA: 0x0018CA07 File Offset: 0x0018B007
		public int Add(MatrixKeyFrame keyFrame)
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

		// Token: 0x06004FCB RID: 20427 RVA: 0x0018CA44 File Offset: 0x0018B044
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

		// Token: 0x06004FCC RID: 20428 RVA: 0x0018CA9F File Offset: 0x0018B09F
		bool IList.Contains(object keyFrame)
		{
			return this.Contains((MatrixKeyFrame)keyFrame);
		}

		// Token: 0x06004FCD RID: 20429 RVA: 0x0018CAAD File Offset: 0x0018B0AD
		public bool Contains(MatrixKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.Contains(keyFrame);
		}

		// Token: 0x06004FCE RID: 20430 RVA: 0x0018CAC1 File Offset: 0x0018B0C1
		int IList.IndexOf(object keyFrame)
		{
			return this.IndexOf((MatrixKeyFrame)keyFrame);
		}

		// Token: 0x06004FCF RID: 20431 RVA: 0x0018CACF File Offset: 0x0018B0CF
		public int IndexOf(MatrixKeyFrame keyFrame)
		{
			base.ReadPreamble();
			return this._keyFrames.IndexOf(keyFrame);
		}

		// Token: 0x06004FD0 RID: 20432 RVA: 0x0018CAE3 File Offset: 0x0018B0E3
		void IList.Insert(int index, object keyFrame)
		{
			this.Insert(index, (MatrixKeyFrame)keyFrame);
		}

		// Token: 0x06004FD1 RID: 20433 RVA: 0x0018CAF2 File Offset: 0x0018B0F2
		public void Insert(int index, MatrixKeyFrame keyFrame)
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

		// Token: 0x170010D6 RID: 4310
		// (get) Token: 0x06004FD2 RID: 20434 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x06004FD3 RID: 20435 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		public bool IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06004FD4 RID: 20436 RVA: 0x0018CB23 File Offset: 0x0018B123
		void IList.Remove(object keyFrame)
		{
			this.Remove((MatrixKeyFrame)keyFrame);
		}

		// Token: 0x06004FD5 RID: 20437 RVA: 0x0018CB31 File Offset: 0x0018B131
		public void Remove(MatrixKeyFrame keyFrame)
		{
			base.WritePreamble();
			if (this._keyFrames.Contains(keyFrame))
			{
				base.OnFreezablePropertyChanged(keyFrame, null);
				this._keyFrames.Remove(keyFrame);
				base.WritePostscript();
			}
		}

		// Token: 0x06004FD6 RID: 20438 RVA: 0x0018CB62 File Offset: 0x0018B162
		public void RemoveAt(int index)
		{
			base.WritePreamble();
			base.OnFreezablePropertyChanged(this._keyFrames[index], null);
			this._keyFrames.RemoveAt(index);
			base.WritePostscript();
		}

		// Token: 0x170010D8 RID: 4312
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (MatrixKeyFrame)value;
			}
		}

		// Token: 0x170010D9 RID: 4313
		public MatrixKeyFrame this[int index]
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
					throw new ArgumentNullException(string.Format(CultureInfo.InvariantCulture, "MatrixKeyFrameCollection[{0}]", index));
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

		// Token: 0x04002E7E RID: 11902
		private List<MatrixKeyFrame> _keyFrames;

		// Token: 0x04002E7F RID: 11903
		private static MatrixKeyFrameCollection s_emptyCollection;
	}
}

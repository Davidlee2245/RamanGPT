using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001D0 RID: 464
	[Serializable]
	internal sealed class Rope<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ICloneable
	{
		// Token: 0x06000F68 RID: 3944 RVA: 0x000458FC File Offset: 0x00043AFC
		internal Rope(RopeNode<T> root)
		{
			this.root = root;
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x0004590C File Offset: 0x00043B0C
		public Rope(IEnumerable<T> input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			Rope<T> inputRope = input as Rope<T>;
			if (inputRope != null)
			{
				inputRope.root.Publish();
				this.root = inputRope.root;
				return;
			}
			string text = input as string;
			if (text != null)
			{
				((Rope<char>)this).root = CharRope.InitFromString(text);
				return;
			}
			T[] arr = Rope<T>.ToArray(input);
			this.root = RopeNode<T>.CreateFromArray(arr, 0, arr.Length);
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x00045982 File Offset: 0x00043B82
		private static T[] ToArray(IEnumerable<T> input)
		{
			return (input as T[]) ?? input.ToArray<T>();
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00045994 File Offset: 0x00043B94
		public Rope<T> Clone()
		{
			this.root.Publish();
			return new Rope<T>(this.root);
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x000459AC File Offset: 0x00043BAC
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x000459B4 File Offset: 0x00043BB4
		public void Clear()
		{
			this.root = RopeNode<T>.emptyRopeNode;
			this.OnChanged();
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000F6E RID: 3950 RVA: 0x000459C7 File Offset: 0x00043BC7
		public int Length
		{
			get
			{
				return this.root.length;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x000459D4 File Offset: 0x00043BD4
		public int Count
		{
			get
			{
				return this.root.length;
			}
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x000459E4 File Offset: 0x00043BE4
		public void InsertRange(int index, Rope<T> newElements)
		{
			if (index < 0 || index > this.Length)
			{
				throw new ArgumentOutOfRangeException("index", index, "0 <= index <= " + this.Length.ToString(CultureInfo.InvariantCulture));
			}
			if (newElements == null)
			{
				throw new ArgumentNullException("newElements");
			}
			newElements.root.Publish();
			this.root = this.root.Insert(index, newElements.root);
			this.OnChanged();
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x00045A64 File Offset: 0x00043C64
		public void InsertRange(int index, T[] array, int arrayIndex, int count)
		{
			if (index < 0 || index > this.Length)
			{
				throw new ArgumentOutOfRangeException("index", index, "0 <= index <= " + this.Length.ToString(CultureInfo.InvariantCulture));
			}
			Rope<T>.VerifyArrayWithRange(array, arrayIndex, count);
			if (count > 0)
			{
				this.root = this.root.Insert(index, array, arrayIndex, count);
				this.OnChanged();
			}
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x00045AD6 File Offset: 0x00043CD6
		public void RemoveRange(int index, int count)
		{
			this.VerifyRange(index, count);
			if (count > 0)
			{
				this.root = this.root.RemoveRange(index, count);
				this.OnChanged();
			}
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00045B00 File Offset: 0x00043D00
		public Rope<T> GetRange(int index, int count)
		{
			this.VerifyRange(index, count);
			Rope<T> newRope = this.Clone();
			int endIndex = index + count;
			newRope.RemoveRange(endIndex, newRope.Length - endIndex);
			newRope.RemoveRange(0, index);
			return newRope;
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x00045B38 File Offset: 0x00043D38
		internal void OnChanged()
		{
			this.lastUsedNodeStack = null;
		}

		// Token: 0x170003B2 RID: 946
		public T this[int index]
		{
			get
			{
				if (index >= this.Length)
				{
					throw new ArgumentOutOfRangeException("index", index, "0 <= index < " + this.Length.ToString(CultureInfo.InvariantCulture));
				}
				Rope<T>.RopeCacheEntry entry = this.FindNodeUsingCache(index).PeekOrDefault();
				return entry.node.contents[index - entry.nodeStartIndex];
			}
			set
			{
				if (index < 0 || index >= this.Length)
				{
					throw new ArgumentOutOfRangeException("index", index, "0 <= index < " + this.Length.ToString(CultureInfo.InvariantCulture));
				}
				this.root = this.root.SetElement(index, value);
				this.OnChanged();
			}
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x00045C14 File Offset: 0x00043E14
		internal ImmutableStack<Rope<T>.RopeCacheEntry> FindNodeUsingCache(int index)
		{
			ImmutableStack<Rope<T>.RopeCacheEntry> stack = this.lastUsedNodeStack;
			ImmutableStack<Rope<T>.RopeCacheEntry> oldStack = stack;
			if (stack == null)
			{
				stack = ImmutableStack<Rope<T>.RopeCacheEntry>.Empty.Push(new Rope<T>.RopeCacheEntry(this.root, 0));
			}
			while (!stack.PeekOrDefault().IsInside(index))
			{
				stack = stack.Pop();
			}
			for (;;)
			{
				Rope<T>.RopeCacheEntry entry = stack.PeekOrDefault();
				if (entry.node.height == 0)
				{
					if (entry.node.contents == null)
					{
						entry = new Rope<T>.RopeCacheEntry(entry.node.GetContentNode(), entry.nodeStartIndex);
					}
					if (entry.node.contents != null)
					{
						break;
					}
				}
				if (index - entry.nodeStartIndex >= entry.node.left.length)
				{
					stack = stack.Push(new Rope<T>.RopeCacheEntry(entry.node.right, entry.nodeStartIndex + entry.node.left.length));
				}
				else
				{
					stack = stack.Push(new Rope<T>.RopeCacheEntry(entry.node.left, entry.nodeStartIndex));
				}
			}
			if (oldStack != stack)
			{
				this.lastUsedNodeStack = stack;
			}
			return stack;
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x00045D24 File Offset: 0x00043F24
		internal void VerifyRange(int startIndex, int length)
		{
			if (startIndex < 0 || startIndex > this.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex", startIndex, "0 <= startIndex <= " + this.Length.ToString(CultureInfo.InvariantCulture));
			}
			if (length < 0 || startIndex + length > this.Length)
			{
				throw new ArgumentOutOfRangeException("length", length, "0 <= length, startIndex(" + startIndex.ToString() + ")+length <= " + this.Length.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x00045DB8 File Offset: 0x00043FB8
		internal static void VerifyArrayWithRange(T[] array, int arrayIndex, int count)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex", arrayIndex, "0 <= arrayIndex <= " + array.Length.ToString(CultureInfo.InvariantCulture));
			}
			if (count < 0 || arrayIndex + count > array.Length)
			{
				throw new ArgumentOutOfRangeException("count", count, "0 <= length, arrayIndex(" + arrayIndex.ToString() + ")+count <= " + array.Length.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x00045E4C File Offset: 0x0004404C
		public override string ToString()
		{
			Rope<char> charRope = this as Rope<char>;
			if (charRope != null)
			{
				return charRope.ToString(0, this.Length);
			}
			StringBuilder b = new StringBuilder();
			foreach (T element in this)
			{
				if (b.Length == 0)
				{
					b.Append('{');
				}
				else
				{
					b.Append(", ");
				}
				b.Append(element.ToString());
			}
			b.Append('}');
			return b.ToString();
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x00045EF0 File Offset: 0x000440F0
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00045EF3 File Offset: 0x000440F3
		public int IndexOf(T item)
		{
			return this.IndexOf(item, 0, this.Length);
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00045F04 File Offset: 0x00044104
		public int IndexOf(T item, int startIndex, int count)
		{
			this.VerifyRange(startIndex, count);
			while (count > 0)
			{
				Rope<T>.RopeCacheEntry entry = this.FindNodeUsingCache(startIndex).PeekOrDefault();
				T[] contents = entry.node.contents;
				int startWithinNode = startIndex - entry.nodeStartIndex;
				int nodeLength = Math.Min(entry.node.length, startWithinNode + count);
				int r = Array.IndexOf<T>(contents, item, startWithinNode, nodeLength - startWithinNode);
				if (r >= 0)
				{
					return entry.nodeStartIndex + r;
				}
				count -= nodeLength - startWithinNode;
				startIndex = entry.nodeStartIndex + nodeLength;
			}
			return -1;
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00045F7E File Offset: 0x0004417E
		public int LastIndexOf(T item)
		{
			return this.LastIndexOf(item, 0, this.Length);
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00045F90 File Offset: 0x00044190
		public int LastIndexOf(T item, int startIndex, int count)
		{
			this.VerifyRange(startIndex, count);
			EqualityComparer<T> comparer = EqualityComparer<T>.Default;
			for (int i = startIndex + count - 1; i >= startIndex; i--)
			{
				if (comparer.Equals(this[i], item))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x00045FCE File Offset: 0x000441CE
		public void Insert(int index, T item)
		{
			this.InsertRange(index, new T[]
			{
				item
			}, 0, 1);
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00045FE7 File Offset: 0x000441E7
		public void RemoveAt(int index)
		{
			this.RemoveRange(index, 1);
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00045FF1 File Offset: 0x000441F1
		public void Add(T item)
		{
			this.InsertRange(this.Length, new T[]
			{
				item
			}, 0, 1);
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x0004600F File Offset: 0x0004420F
		public bool Contains(T item)
		{
			return this.IndexOf(item) >= 0;
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x0004601E File Offset: 0x0004421E
		public void CopyTo(T[] array, int arrayIndex)
		{
			this.CopyTo(0, array, arrayIndex, this.Length);
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x0004602F File Offset: 0x0004422F
		public void CopyTo(int index, T[] array, int arrayIndex, int count)
		{
			this.VerifyRange(index, count);
			Rope<T>.VerifyArrayWithRange(array, arrayIndex, count);
			this.root.CopyTo(index, array, arrayIndex, count);
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00046054 File Offset: 0x00044254
		public bool Remove(T item)
		{
			int index = this.IndexOf(item);
			if (index >= 0)
			{
				this.RemoveAt(index);
				return true;
			}
			return false;
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00046077 File Offset: 0x00044277
		public IEnumerator<T> GetEnumerator()
		{
			this.root.Publish();
			return Rope<T>.Enumerate(this.root);
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00046090 File Offset: 0x00044290
		public T[] ToArray()
		{
			T[] arr = new T[this.Length];
			this.root.CopyTo(0, arr, 0, arr.Length);
			return arr;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x000460BC File Offset: 0x000442BC
		public T[] ToArray(int startIndex, int count)
		{
			this.VerifyRange(startIndex, count);
			T[] arr = new T[count];
			this.CopyTo(startIndex, arr, 0, count);
			return arr;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x000460E3 File Offset: 0x000442E3
		private static IEnumerator<T> Enumerate(RopeNode<T> node)
		{
			Stack<RopeNode<T>> stack = new Stack<RopeNode<T>>();
			while (node != null)
			{
				while (node.contents == null)
				{
					if (node.height == 0)
					{
						node = node.GetContentNode();
					}
					else
					{
						stack.Push(node.right);
						node = node.left;
					}
				}
				int num;
				for (int i = 0; i < node.length; i = num + 1)
				{
					yield return node.contents[i];
					num = i;
				}
				if (stack.Count > 0)
				{
					node = stack.Pop();
				}
				else
				{
					node = null;
				}
			}
			yield break;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x000460F2 File Offset: 0x000442F2
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040006A5 RID: 1701
		internal RopeNode<T> root;

		// Token: 0x040006A6 RID: 1702
		[NonSerialized]
		private volatile ImmutableStack<Rope<T>.RopeCacheEntry> lastUsedNodeStack;

		// Token: 0x02000991 RID: 2449
		internal struct RopeCacheEntry
		{
			// Token: 0x06003F39 RID: 16185 RVA: 0x000EEE60 File Offset: 0x000ED060
			internal RopeCacheEntry(RopeNode<T> node, int nodeStartOffset)
			{
				this.node = node;
				this.nodeStartIndex = nodeStartOffset;
			}

			// Token: 0x06003F3A RID: 16186 RVA: 0x000EEE70 File Offset: 0x000ED070
			internal bool IsInside(int offset)
			{
				return offset >= this.nodeStartIndex && offset < this.nodeStartIndex + this.node.length;
			}

			// Token: 0x04001A16 RID: 6678
			internal readonly RopeNode<T> node;

			// Token: 0x04001A17 RID: 6679
			internal readonly int nodeStartIndex;
		}
	}
}

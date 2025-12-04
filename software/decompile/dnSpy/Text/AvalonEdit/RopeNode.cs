using System;
using System.Diagnostics;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001D1 RID: 465
	[Serializable]
	internal class RopeNode<T>
	{
		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000F8C RID: 3980 RVA: 0x000460FA File Offset: 0x000442FA
		internal int Balance
		{
			get
			{
				return (int)(this.right.height - this.left.height);
			}
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x00046113 File Offset: 0x00044313
		[Conditional("DATACONSISTENCYTEST")]
		internal void CheckInvariants()
		{
			if (this.height == 0)
			{
				T[] array = this.contents;
				return;
			}
			bool flag = this.isShared;
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x00046130 File Offset: 0x00044330
		internal RopeNode<T> Clone()
		{
			if (this.height != 0)
			{
				return new RopeNode<T>
				{
					left = this.left,
					right = this.right,
					length = this.length,
					height = this.height
				};
			}
			if (this.contents == null)
			{
				return this.GetContentNode().Clone();
			}
			T[] newContents = new T[256];
			this.contents.CopyTo(newContents, 0);
			return new RopeNode<T>
			{
				length = this.length,
				contents = newContents
			};
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x000461BF File Offset: 0x000443BF
		internal RopeNode<T> CloneIfShared()
		{
			if (this.isShared)
			{
				return this.Clone();
			}
			return this;
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x000461D3 File Offset: 0x000443D3
		internal void Publish()
		{
			if (!this.isShared)
			{
				if (this.left != null)
				{
					this.left.Publish();
				}
				if (this.right != null)
				{
					this.right.Publish();
				}
				this.isShared = true;
			}
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x0004620E File Offset: 0x0004440E
		internal static RopeNode<T> CreateFromArray(T[] arr, int index, int length)
		{
			if (length == 0)
			{
				return RopeNode<T>.emptyRopeNode;
			}
			return RopeNode<T>.CreateNodes(length).StoreElements(0, arr, index, length);
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x00046228 File Offset: 0x00044428
		internal static RopeNode<T> CreateNodes(int totalLength)
		{
			return RopeNode<T>.CreateNodes((totalLength + 256 - 1) / 256, totalLength);
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x00046240 File Offset: 0x00044440
		private static RopeNode<T> CreateNodes(int leafCount, int totalLength)
		{
			RopeNode<T> result = new RopeNode<T>();
			result.length = totalLength;
			if (leafCount == 1)
			{
				result.contents = new T[256];
			}
			else
			{
				int rightSide = leafCount / 2;
				int leftSide = leafCount - rightSide;
				int leftLength = leftSide * 256;
				result.left = RopeNode<T>.CreateNodes(leftSide, leftLength);
				result.right = RopeNode<T>.CreateNodes(rightSide, totalLength - leftLength);
				result.height = 1 + Math.Max(result.left.height, result.right.height);
			}
			return result;
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x000462C4 File Offset: 0x000444C4
		internal void Rebalance()
		{
			if (this.left == null)
			{
				return;
			}
			while (Math.Abs(this.Balance) > 1)
			{
				if (this.Balance > 1)
				{
					if (this.right.Balance < 0)
					{
						this.right = this.right.CloneIfShared();
						this.right.RotateRight();
					}
					this.RotateLeft();
					this.left.Rebalance();
				}
				else if (this.Balance < -1)
				{
					if (this.left.Balance > 0)
					{
						this.left = this.left.CloneIfShared();
						this.left.RotateLeft();
					}
					this.RotateRight();
					this.right.Rebalance();
				}
			}
			this.height = 1 + Math.Max(this.left.height, this.right.height);
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x0004639C File Offset: 0x0004459C
		private void RotateLeft()
		{
			RopeNode<T> a = this.left;
			RopeNode<T> b = this.right.left;
			RopeNode<T> c = this.right.right;
			this.left = (this.right.isShared ? new RopeNode<T>() : this.right);
			this.left.left = a;
			this.left.right = b;
			this.left.length = a.length + b.length;
			this.left.height = 1 + Math.Max(a.height, b.height);
			this.right = c;
			this.left.MergeIfPossible();
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x0004644C File Offset: 0x0004464C
		private void RotateRight()
		{
			RopeNode<T> a = this.left.left;
			RopeNode<T> b = this.left.right;
			RopeNode<T> c = this.right;
			this.right = (this.left.isShared ? new RopeNode<T>() : this.left);
			this.right.left = b;
			this.right.right = c;
			this.right.length = b.length + c.length;
			this.right.height = 1 + Math.Max(b.height, c.height);
			this.left = a;
			this.right.MergeIfPossible();
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x000464FC File Offset: 0x000446FC
		private void MergeIfPossible()
		{
			if (this.length <= 256)
			{
				this.height = 0;
				int lengthOnLeftSide = this.left.length;
				if (this.left.isShared)
				{
					this.contents = new T[256];
					this.left.CopyTo(0, this.contents, 0, lengthOnLeftSide);
				}
				else
				{
					this.contents = this.left.contents;
				}
				this.left = null;
				this.right.CopyTo(0, this.contents, lengthOnLeftSide, this.right.length);
				this.right = null;
			}
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x000465A0 File Offset: 0x000447A0
		internal RopeNode<T> StoreElements(int index, T[] array, int arrayIndex, int count)
		{
			RopeNode<T> result = this.CloneIfShared();
			if (result.height == 0)
			{
				Array.Copy(array, arrayIndex, result.contents, index, count);
			}
			else
			{
				if (index + count <= result.left.length)
				{
					result.left = result.left.StoreElements(index, array, arrayIndex, count);
				}
				else if (index >= this.left.length)
				{
					result.right = result.right.StoreElements(index - result.left.length, array, arrayIndex, count);
				}
				else
				{
					int amountInLeft = result.left.length - index;
					result.left = result.left.StoreElements(index, array, arrayIndex, amountInLeft);
					result.right = result.right.StoreElements(0, array, arrayIndex + amountInLeft, count - amountInLeft);
				}
				result.Rebalance();
			}
			return result;
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x00046670 File Offset: 0x00044870
		internal void CopyTo(int index, T[] array, int arrayIndex, int count)
		{
			if (this.height == 0)
			{
				if (this.contents == null)
				{
					this.GetContentNode().CopyTo(index, array, arrayIndex, count);
					return;
				}
				Array.Copy(this.contents, index, array, arrayIndex, count);
				return;
			}
			else
			{
				if (index + count <= this.left.length)
				{
					this.left.CopyTo(index, array, arrayIndex, count);
					return;
				}
				if (index >= this.left.length)
				{
					this.right.CopyTo(index - this.left.length, array, arrayIndex, count);
					return;
				}
				int amountInLeft = this.left.length - index;
				this.left.CopyTo(index, array, arrayIndex, amountInLeft);
				this.right.CopyTo(0, array, arrayIndex + amountInLeft, count - amountInLeft);
				return;
			}
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00046730 File Offset: 0x00044930
		internal RopeNode<T> SetElement(int offset, T value)
		{
			RopeNode<T> result = this.CloneIfShared();
			if (result.height == 0)
			{
				result.contents[offset] = value;
			}
			else
			{
				if (offset < result.left.length)
				{
					result.left = result.left.SetElement(offset, value);
				}
				else
				{
					result.right = result.right.SetElement(offset - result.left.length, value);
				}
				result.Rebalance();
			}
			return result;
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x000467A4 File Offset: 0x000449A4
		internal static RopeNode<T> Concat(RopeNode<T> left, RopeNode<T> right)
		{
			if (left.length == 0)
			{
				return right;
			}
			if (right.length == 0)
			{
				return left;
			}
			if (left.length + right.length <= 256)
			{
				left = left.CloneIfShared();
				right.CopyTo(0, left.contents, left.length, right.length);
				left.length += right.length;
				return left;
			}
			RopeNode<T> ropeNode = new RopeNode<T>();
			ropeNode.left = left;
			ropeNode.right = right;
			ropeNode.length = left.length + right.length;
			ropeNode.Rebalance();
			return ropeNode;
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x0004683C File Offset: 0x00044A3C
		private RopeNode<T> SplitAfter(int offset)
		{
			RopeNode<T> newPart = new RopeNode<T>();
			newPart.contents = new T[256];
			newPart.length = this.length - offset;
			Array.Copy(this.contents, offset, newPart.contents, 0, newPart.length);
			this.length = offset;
			return newPart;
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x00046890 File Offset: 0x00044A90
		internal RopeNode<T> Insert(int offset, RopeNode<T> newElements)
		{
			if (offset == 0)
			{
				return RopeNode<T>.Concat(newElements, this);
			}
			if (offset == this.length)
			{
				return RopeNode<T>.Concat(this, newElements);
			}
			RopeNode<T> result = this.CloneIfShared();
			if (result.height == 0)
			{
				RopeNode<T> ropeNode = result;
				RopeNode<T> right = ropeNode.SplitAfter(offset);
				return RopeNode<T>.Concat(RopeNode<T>.Concat(ropeNode, newElements), right);
			}
			if (offset < result.left.length)
			{
				result.left = result.left.Insert(offset, newElements);
			}
			else
			{
				result.right = result.right.Insert(offset - result.left.length, newElements);
			}
			result.length += newElements.length;
			result.Rebalance();
			return result;
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x0004693C File Offset: 0x00044B3C
		internal RopeNode<T> Insert(int offset, T[] array, int arrayIndex, int count)
		{
			if (this.length + count < 256)
			{
				RopeNode<T> result = this.CloneIfShared();
				int lengthAfterOffset = result.length - offset;
				T[] resultContents = result.contents;
				for (int i = lengthAfterOffset; i >= 0; i--)
				{
					resultContents[i + offset + count] = resultContents[i + offset];
				}
				Array.Copy(array, arrayIndex, resultContents, offset, count);
				result.length += count;
				return result;
			}
			if (this.height == 0)
			{
				return this.Insert(offset, RopeNode<T>.CreateFromArray(array, arrayIndex, count));
			}
			RopeNode<T> result2 = this.CloneIfShared();
			if (offset < result2.left.length)
			{
				result2.left = result2.left.Insert(offset, array, arrayIndex, count);
			}
			else
			{
				result2.right = result2.right.Insert(offset - result2.left.length, array, arrayIndex, count);
			}
			result2.length += count;
			result2.Rebalance();
			return result2;
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x00046A38 File Offset: 0x00044C38
		internal RopeNode<T> RemoveRange(int index, int count)
		{
			if (index == 0 && count == this.length)
			{
				return RopeNode<T>.emptyRopeNode;
			}
			int endIndex = index + count;
			RopeNode<T> result = this.CloneIfShared();
			if (result.height == 0)
			{
				int remainingAfterEnd = result.length - endIndex;
				for (int i = 0; i < remainingAfterEnd; i++)
				{
					result.contents[index + i] = result.contents[endIndex + i];
				}
				result.length -= count;
			}
			else
			{
				if (endIndex <= result.left.length)
				{
					result.left = result.left.RemoveRange(index, count);
				}
				else if (index >= result.left.length)
				{
					result.right = result.right.RemoveRange(index - result.left.length, count);
				}
				else
				{
					int deletionAmountOnLeftSide = result.left.length - index;
					result.left = result.left.RemoveRange(index, deletionAmountOnLeftSide);
					result.right = result.right.RemoveRange(0, count - deletionAmountOnLeftSide);
				}
				if (result.left.length == 0)
				{
					return result.right;
				}
				if (result.right.length == 0)
				{
					return result.left;
				}
				result.length -= count;
				result.MergeIfPossible();
				result.Rebalance();
			}
			return result;
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x00046B7C File Offset: 0x00044D7C
		internal virtual RopeNode<T> GetContentNode()
		{
			throw new InvalidOperationException("Called GetContentNode() on non-FunctionNode.");
		}

		// Token: 0x040006A7 RID: 1703
		internal const int NodeSize = 256;

		// Token: 0x040006A8 RID: 1704
		internal static readonly RopeNode<T> emptyRopeNode = new RopeNode<T>
		{
			isShared = true,
			contents = new T[256]
		};

		// Token: 0x040006A9 RID: 1705
		internal RopeNode<T> left;

		// Token: 0x040006AA RID: 1706
		internal RopeNode<T> right;

		// Token: 0x040006AB RID: 1707
		internal volatile bool isShared;

		// Token: 0x040006AC RID: 1708
		internal int length;

		// Token: 0x040006AD RID: 1709
		internal byte height;

		// Token: 0x040006AE RID: 1710
		internal T[] contents;
	}
}

using System;
using System.IO;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001C8 RID: 456
	internal static class CharRope
	{
		// Token: 0x06000EFB RID: 3835 RVA: 0x00044390 File Offset: 0x00042590
		public static string ToString(this Rope<char> rope, int startIndex, int length)
		{
			if (rope == null)
			{
				throw new ArgumentNullException("rope");
			}
			if (length == 0)
			{
				return string.Empty;
			}
			char[] buffer = new char[length];
			rope.CopyTo(startIndex, buffer, 0, length);
			return new string(buffer);
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x000443CB File Offset: 0x000425CB
		public static void WriteTo(this Rope<char> rope, TextWriter output, int startIndex, int length)
		{
			if (rope == null)
			{
				throw new ArgumentNullException("rope");
			}
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			rope.VerifyRange(startIndex, length);
			rope.root.WriteTo(startIndex, output, length);
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x000443FF File Offset: 0x000425FF
		public static void InsertText(this Rope<char> rope, int index, string text)
		{
			if (rope == null)
			{
				throw new ArgumentNullException("rope");
			}
			rope.InsertRange(index, text.ToCharArray(), 0, text.Length);
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00044423 File Offset: 0x00042623
		internal static RopeNode<char> InitFromString(string text)
		{
			if (text.Length == 0)
			{
				return RopeNode<char>.emptyRopeNode;
			}
			RopeNode<char> ropeNode = RopeNode<char>.CreateNodes(text.Length);
			CharRope.FillNode(ropeNode, text, 0);
			return ropeNode;
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00044448 File Offset: 0x00042648
		private static void FillNode(RopeNode<char> node, string text, int start)
		{
			if (node.contents != null)
			{
				text.CopyTo(start, node.contents, 0, node.length);
				return;
			}
			CharRope.FillNode(node.left, text, start);
			CharRope.FillNode(node.right, text, start + node.left.length);
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00044498 File Offset: 0x00042698
		internal static void WriteTo(this RopeNode<char> node, int index, TextWriter output, int count)
		{
			if (node.height == 0)
			{
				if (node.contents == null)
				{
					node.GetContentNode().WriteTo(index, output, count);
					return;
				}
				output.Write(node.contents, index, count);
				return;
			}
			else
			{
				if (index + count <= node.left.length)
				{
					node.left.WriteTo(index, output, count);
					return;
				}
				if (index >= node.left.length)
				{
					node.right.WriteTo(index - node.left.length, output, count);
					return;
				}
				int amountInLeft = node.left.length - index;
				node.left.WriteTo(index, output, amountInLeft);
				node.right.WriteTo(0, output, count - amountInLeft);
				return;
			}
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00044548 File Offset: 0x00042748
		public static int IndexOfAny(this Rope<char> rope, char[] anyOf, int startIndex, int length)
		{
			if (rope == null)
			{
				throw new ArgumentNullException("rope");
			}
			if (anyOf == null)
			{
				throw new ArgumentNullException("anyOf");
			}
			rope.VerifyRange(startIndex, length);
			while (length > 0)
			{
				Rope<char>.RopeCacheEntry entry = rope.FindNodeUsingCache(startIndex).PeekOrDefault();
				char[] contents = entry.node.contents;
				int startWithinNode = startIndex - entry.nodeStartIndex;
				int nodeLength = Math.Min(entry.node.length, startWithinNode + length);
				for (int i = startIndex - entry.nodeStartIndex; i < nodeLength; i++)
				{
					char element = contents[i];
					foreach (char needle in anyOf)
					{
						if (element == needle)
						{
							return entry.nodeStartIndex + i;
						}
					}
				}
				length -= nodeLength - startWithinNode;
				startIndex = entry.nodeStartIndex + nodeLength;
			}
			return -1;
		}
	}
}

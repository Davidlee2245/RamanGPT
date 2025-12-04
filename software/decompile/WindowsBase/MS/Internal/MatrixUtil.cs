using System;
using System.Windows;
using System.Windows.Media;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000032 RID: 50
	[FriendAccessAllowed]
	internal static class MatrixUtil
	{
		// Token: 0x060002FA RID: 762 RVA: 0x0002E414 File Offset: 0x0002CA14
		internal static void TransformRect(ref Rect rect, ref Matrix matrix)
		{
			if (rect.IsEmpty)
			{
				return;
			}
			MatrixTypes type = matrix._type;
			if (type == MatrixTypes.TRANSFORM_IS_IDENTITY)
			{
				return;
			}
			if ((type & MatrixTypes.TRANSFORM_IS_SCALING) != MatrixTypes.TRANSFORM_IS_IDENTITY)
			{
				rect._x *= matrix._m11;
				rect._y *= matrix._m22;
				rect._width *= matrix._m11;
				rect._height *= matrix._m22;
				if (rect._width < 0.0)
				{
					rect._x += rect._width;
					rect._width = -rect._width;
				}
				if (rect._height < 0.0)
				{
					rect._y += rect._height;
					rect._height = -rect._height;
				}
			}
			if ((type & MatrixTypes.TRANSFORM_IS_TRANSLATION) != MatrixTypes.TRANSFORM_IS_IDENTITY)
			{
				rect._x += matrix._offsetX;
				rect._y += matrix._offsetY;
			}
			if (type == MatrixTypes.TRANSFORM_IS_UNKNOWN)
			{
				Point point = matrix.Transform(rect.TopLeft);
				Point point2 = matrix.Transform(rect.TopRight);
				Point point3 = matrix.Transform(rect.BottomRight);
				Point point4 = matrix.Transform(rect.BottomLeft);
				rect._x = Math.Min(Math.Min(point.X, point2.X), Math.Min(point3.X, point4.X));
				rect._y = Math.Min(Math.Min(point.Y, point2.Y), Math.Min(point3.Y, point4.Y));
				rect._width = Math.Max(Math.Max(point.X, point2.X), Math.Max(point3.X, point4.X)) - rect._x;
				rect._height = Math.Max(Math.Max(point.Y, point2.Y), Math.Max(point3.Y, point4.Y)) - rect._y;
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0002E60C File Offset: 0x0002CC0C
		internal static void MultiplyMatrix(ref Matrix matrix1, ref Matrix matrix2)
		{
			MatrixTypes type = matrix1._type;
			MatrixTypes type2 = matrix2._type;
			if (type2 == MatrixTypes.TRANSFORM_IS_IDENTITY)
			{
				return;
			}
			if (type == MatrixTypes.TRANSFORM_IS_IDENTITY)
			{
				matrix1 = matrix2;
				return;
			}
			if (type2 == MatrixTypes.TRANSFORM_IS_TRANSLATION)
			{
				matrix1._offsetX += matrix2._offsetX;
				matrix1._offsetY += matrix2._offsetY;
				if (type != MatrixTypes.TRANSFORM_IS_UNKNOWN)
				{
					matrix1._type |= MatrixTypes.TRANSFORM_IS_TRANSLATION;
				}
				return;
			}
			if (type != MatrixTypes.TRANSFORM_IS_TRANSLATION)
			{
				int num = (int)((int)type << 4 | type2);
				switch (num)
				{
				case 34:
					matrix1._m11 *= matrix2._m11;
					matrix1._m22 *= matrix2._m22;
					return;
				case 35:
					matrix1._m11 *= matrix2._m11;
					matrix1._m22 *= matrix2._m22;
					matrix1._offsetX = matrix2._offsetX;
					matrix1._offsetY = matrix2._offsetY;
					matrix1._type = (MatrixTypes.TRANSFORM_IS_TRANSLATION | MatrixTypes.TRANSFORM_IS_SCALING);
					return;
				case 36:
					break;
				default:
					switch (num)
					{
					case 50:
						matrix1._m11 *= matrix2._m11;
						matrix1._m22 *= matrix2._m22;
						matrix1._offsetX *= matrix2._m11;
						matrix1._offsetY *= matrix2._m22;
						return;
					case 51:
						matrix1._m11 *= matrix2._m11;
						matrix1._m22 *= matrix2._m22;
						matrix1._offsetX = matrix2._m11 * matrix1._offsetX + matrix2._offsetX;
						matrix1._offsetY = matrix2._m22 * matrix1._offsetY + matrix2._offsetY;
						return;
					case 52:
						break;
					default:
						if (num - 66 > 2)
						{
							return;
						}
						break;
					}
					break;
				}
				matrix1 = new Matrix(matrix1._m11 * matrix2._m11 + matrix1._m12 * matrix2._m21, matrix1._m11 * matrix2._m12 + matrix1._m12 * matrix2._m22, matrix1._m21 * matrix2._m11 + matrix1._m22 * matrix2._m21, matrix1._m21 * matrix2._m12 + matrix1._m22 * matrix2._m22, matrix1._offsetX * matrix2._m11 + matrix1._offsetY * matrix2._m21 + matrix2._offsetX, matrix1._offsetX * matrix2._m12 + matrix1._offsetY * matrix2._m22 + matrix2._offsetY);
				return;
			}
			double offsetX = matrix1._offsetX;
			double offsetY = matrix1._offsetY;
			matrix1 = matrix2;
			matrix1._offsetX = offsetX * matrix2._m11 + offsetY * matrix2._m21 + matrix2._offsetX;
			matrix1._offsetY = offsetX * matrix2._m12 + offsetY * matrix2._m22 + matrix2._offsetY;
			if (type2 == MatrixTypes.TRANSFORM_IS_UNKNOWN)
			{
				matrix1._type = MatrixTypes.TRANSFORM_IS_UNKNOWN;
				return;
			}
			matrix1._type = (MatrixTypes.TRANSFORM_IS_TRANSLATION | MatrixTypes.TRANSFORM_IS_SCALING);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0002E8D0 File Offset: 0x0002CED0
		internal static void PrependOffset(ref Matrix matrix, double offsetX, double offsetY)
		{
			if (matrix._type == MatrixTypes.TRANSFORM_IS_IDENTITY)
			{
				matrix = new Matrix(1.0, 0.0, 0.0, 1.0, offsetX, offsetY);
				matrix._type = MatrixTypes.TRANSFORM_IS_TRANSLATION;
				return;
			}
			matrix._offsetX += matrix._m11 * offsetX + matrix._m21 * offsetY;
			matrix._offsetY += matrix._m12 * offsetX + matrix._m22 * offsetY;
			if (matrix._type != MatrixTypes.TRANSFORM_IS_UNKNOWN)
			{
				matrix._type |= MatrixTypes.TRANSFORM_IS_TRANSLATION;
			}
		}
	}
}

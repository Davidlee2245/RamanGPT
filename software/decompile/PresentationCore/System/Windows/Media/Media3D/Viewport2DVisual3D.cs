using System;
using System.Collections.Generic;
using System.Windows.Markup;
using MS.Internal;
using MS.Internal.KnownBoxes;
using MS.Internal.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001C1 RID: 449
	[ContentProperty("Visual")]
	public sealed class Viewport2DVisual3D : Visual3D
	{
		// Token: 0x060014BE RID: 5310 RVA: 0x000BF8E0 File Offset: 0x000BDEE0
		public Viewport2DVisual3D()
		{
			this._visualBrush = this.CreateVisualBrush();
			this._bitmapCacheBrush = this.CreateBitmapCacheBrush();
			base.Visual3DModel = new GeometryModel3D
			{
				CanBeInheritanceContext = false
			};
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x000BF920 File Offset: 0x000BDF20
		internal static bool Get3DPointFor2DCoordinate(Point point, out Point3D point3D, Point3DCollection positions, PointCollection textureCoords, Int32Collection triIndices)
		{
			point3D = default(Point3D);
			Point3D[] array = new Point3D[3];
			Point[] array2 = new Point[3];
			if (positions != null && textureCoords != null)
			{
				if (triIndices == null || triIndices.Count == 0)
				{
					int count = textureCoords.Count;
					int num = positions.Count;
					num -= num % 3;
					for (int i = 0; i < num; i += 3)
					{
						for (int j = 0; j < 3; j++)
						{
							array[j] = positions[i + j];
							if (i + j < count)
							{
								array2[j] = textureCoords[i + j];
							}
							else
							{
								array2[j] = new Point(0.0, 0.0);
							}
						}
						if (M3DUtil.IsPointInTriangle(point, array2, array, out point3D))
						{
							return true;
						}
					}
				}
				else
				{
					int count2 = positions.Count;
					int count3 = textureCoords.Count;
					int k = 2;
					int count4 = triIndices.Count;
					while (k < count4)
					{
						bool flag = true;
						for (int l = 0; l < 3; l++)
						{
							int num2 = triIndices[k - 2 + l];
							if (num2 < 0 || num2 >= count2)
							{
								return false;
							}
							if (num2 < 0 || num2 >= count3)
							{
								flag = false;
								break;
							}
							array[l] = positions[num2];
							array2[l] = textureCoords[num2];
						}
						if (flag && M3DUtil.IsPointInTriangle(point, array2, array, out point3D))
						{
							return true;
						}
						k += 3;
					}
				}
			}
			return false;
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x000BFA8F File Offset: 0x000BE08F
		internal static Point TextureCoordsToVisualCoords(Point uv, Visual visual)
		{
			return Viewport2DVisual3D.TextureCoordsToVisualCoords(uv, visual.CalculateSubgraphRenderBoundsOuterSpace());
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x000BFA9D File Offset: 0x000BE09D
		internal static Point TextureCoordsToVisualCoords(Point uv, Rect descBounds)
		{
			return new Point(uv.X * descBounds.Width + descBounds.Left, uv.Y * descBounds.Height + descBounds.Top);
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x000BFAD4 File Offset: 0x000BE0D4
		internal static bool GetIntersectionInfo(RayHitTestResult rayHitResult, out Point outputPoint)
		{
			bool result = false;
			outputPoint = default(Point);
			RayMeshGeometry3DHitTestResult rayMeshGeometry3DHitTestResult = rayHitResult as RayMeshGeometry3DHitTestResult;
			if (rayMeshGeometry3DHitTestResult != null)
			{
				MeshGeometry3D meshHit = rayMeshGeometry3DHitTestResult.MeshHit;
				double vertexWeight = rayMeshGeometry3DHitTestResult.VertexWeight1;
				double vertexWeight2 = rayMeshGeometry3DHitTestResult.VertexWeight2;
				double vertexWeight3 = rayMeshGeometry3DHitTestResult.VertexWeight3;
				int vertexIndex = rayMeshGeometry3DHitTestResult.VertexIndex1;
				int vertexIndex2 = rayMeshGeometry3DHitTestResult.VertexIndex2;
				int vertexIndex3 = rayMeshGeometry3DHitTestResult.VertexIndex3;
				PointCollection textureCoordinates = meshHit.TextureCoordinates;
				if (textureCoordinates != null && vertexIndex < textureCoordinates.Count && vertexIndex2 < textureCoordinates.Count && vertexIndex3 < textureCoordinates.Count)
				{
					Point point = textureCoordinates[vertexIndex];
					Point point2 = textureCoordinates[vertexIndex2];
					Point point3 = textureCoordinates[vertexIndex3];
					outputPoint = new Point(point.X * vertexWeight + point2.X * vertexWeight2 + point3.X * vertexWeight3, point.Y * vertexWeight + point2.Y * vertexWeight2 + point3.Y * vertexWeight3);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x000BFBCD File Offset: 0x000BE1CD
		internal static Point VisualCoordsToTextureCoords(Point pt, Visual visual)
		{
			return Viewport2DVisual3D.VisualCoordsToTextureCoords(pt, visual.CalculateSubgraphRenderBoundsOuterSpace());
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x000BFBDC File Offset: 0x000BE1DC
		internal static Point VisualCoordsToTextureCoords(Point pt, Rect descBounds)
		{
			return new Point((pt.X - descBounds.Left) / (descBounds.Right - descBounds.Left), (pt.Y - descBounds.Top) / (descBounds.Bottom - descBounds.Top));
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x000BFC2C File Offset: 0x000BE22C
		private void GenerateMaterial()
		{
			Material material = this.Material;
			if (material != null)
			{
				material = material.CloneCurrentValue();
			}
			((GeometryModel3D)base.Visual3DModel).Material = material;
			if (material != null)
			{
				this.SwapInCyclicBrush(material);
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x000BFC65 File Offset: 0x000BE265
		// (set) Token: 0x060014C7 RID: 5319 RVA: 0x000BFC77 File Offset: 0x000BE277
		public Visual Visual
		{
			get
			{
				return (Visual)base.GetValue(Viewport2DVisual3D.VisualProperty);
			}
			set
			{
				base.SetValue(Viewport2DVisual3D.VisualProperty, value);
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x000BFC85 File Offset: 0x000BE285
		// (set) Token: 0x060014C9 RID: 5321 RVA: 0x000BFC8D File Offset: 0x000BE28D
		private VisualBrush InternalVisualBrush
		{
			get
			{
				return this._visualBrush;
			}
			set
			{
				this._visualBrush = value;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x000BFC96 File Offset: 0x000BE296
		// (set) Token: 0x060014CB RID: 5323 RVA: 0x000BFC9E File Offset: 0x000BE29E
		private BitmapCacheBrush InternalBitmapCacheBrush
		{
			get
			{
				return this._bitmapCacheBrush;
			}
			set
			{
				this._bitmapCacheBrush = value;
			}
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x000BFCA8 File Offset: 0x000BE2A8
		internal static void OnVisualChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			Viewport2DVisual3D viewport2DVisual3D = (Viewport2DVisual3D)sender;
			Visual visual = (Visual)e.OldValue;
			Visual visual2 = (Visual)e.NewValue;
			if (visual != visual2)
			{
				if (viewport2DVisual3D.CacheMode is BitmapCache)
				{
					viewport2DVisual3D.InternalBitmapCacheBrush.Target = visual2;
					return;
				}
				viewport2DVisual3D.RemoveVisualChild(visual);
				viewport2DVisual3D.AddVisualChild(visual2);
				viewport2DVisual3D.InternalVisualBrush.Visual = visual2;
			}
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x000BFD0E File Offset: 0x000BE30E
		private void AddVisualChild(Visual child)
		{
			if (child == null)
			{
				return;
			}
			if (child._parent != null)
			{
				throw new ArgumentException(SR.Get("Visual_HasParent"));
			}
			child._parent = this;
			this.OnVisualChildrenChanged(child, null);
			child.FireOnVisualParentChanged(null);
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x000BFD42 File Offset: 0x000BE342
		private void RemoveVisualChild(Visual child)
		{
			if (child == null || child._parent == null)
			{
				return;
			}
			if (child._parent != this)
			{
				throw new ArgumentException(SR.Get("Visual_NotChild"));
			}
			child._parent = null;
			child.FireOnVisualParentChanged(this);
			this.OnVisualChildrenChanged(null, child);
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x000BFD80 File Offset: 0x000BE380
		private VisualBrush CreateVisualBrush()
		{
			VisualBrush visualBrush = new VisualBrush();
			visualBrush.CanBeInheritanceContext = false;
			visualBrush.ViewportUnits = BrushMappingMode.Absolute;
			visualBrush.TileMode = TileMode.None;
			RenderOptions.SetCachingHint(visualBrush, (CachingHint)base.GetValue(Viewport2DVisual3D.CachingHintProperty));
			RenderOptions.SetCacheInvalidationThresholdMinimum(visualBrush, (double)base.GetValue(Viewport2DVisual3D.CacheInvalidationThresholdMinimumProperty));
			RenderOptions.SetCacheInvalidationThresholdMaximum(visualBrush, (double)base.GetValue(Viewport2DVisual3D.CacheInvalidationThresholdMaximumProperty));
			return visualBrush;
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x000BFDE9 File Offset: 0x000BE3E9
		private BitmapCacheBrush CreateBitmapCacheBrush()
		{
			return new BitmapCacheBrush
			{
				CanBeInheritanceContext = false,
				AutoWrapTarget = true,
				BitmapCache = (this.CacheMode as BitmapCache)
			};
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x000BFE10 File Offset: 0x000BE410
		private void SwapInCyclicBrush(Material material)
		{
			int num = 0;
			Stack<Material> stack = new Stack<Material>();
			stack.Push(material);
			Brush brush = (this.CacheMode is BitmapCache) ? this.InternalBitmapCacheBrush : this.InternalVisualBrush;
			while (stack.Count > 0)
			{
				Material material2 = stack.Pop();
				if (material2 is DiffuseMaterial)
				{
					DiffuseMaterial diffuseMaterial = (DiffuseMaterial)material2;
					if ((bool)diffuseMaterial.GetValue(Viewport2DVisual3D.IsVisualHostMaterialProperty))
					{
						diffuseMaterial.Brush = brush;
						num++;
					}
				}
				else if (material2 is EmissiveMaterial)
				{
					EmissiveMaterial emissiveMaterial = (EmissiveMaterial)material2;
					if ((bool)emissiveMaterial.GetValue(Viewport2DVisual3D.IsVisualHostMaterialProperty))
					{
						emissiveMaterial.Brush = brush;
						num++;
					}
				}
				else if (material2 is SpecularMaterial)
				{
					SpecularMaterial specularMaterial = (SpecularMaterial)material2;
					if ((bool)specularMaterial.GetValue(Viewport2DVisual3D.IsVisualHostMaterialProperty))
					{
						specularMaterial.Brush = brush;
						num++;
					}
				}
				else if (material2 is MaterialGroup)
				{
					MaterialGroup materialGroup = (MaterialGroup)material2;
					if ((bool)materialGroup.GetValue(Viewport2DVisual3D.IsVisualHostMaterialProperty))
					{
						throw new ArgumentException(SR.Get("Viewport2DVisual3D_MaterialGroupIsInteractiveMaterial"), "material");
					}
					MaterialCollection children = materialGroup.Children;
					if (children != null)
					{
						int i = 0;
						int count = children.Count;
						while (i < count)
						{
							Material item = children[i];
							stack.Push(item);
							i++;
						}
					}
				}
				else
				{
					Invariant.Assert(true, "Unexpected Material type encountered.  V2DV3D handles DiffuseMaterial, EmissiveMaterial, SpecularMaterial, and MaterialGroup.");
				}
			}
			if (num > 1)
			{
				throw new ArgumentException(SR.Get("Viewport2DVisual3D_MultipleInteractiveMaterials"), "material");
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x000BFF95 File Offset: 0x000BE595
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x000BFFA7 File Offset: 0x000BE5A7
		public Geometry3D Geometry
		{
			get
			{
				return (Geometry3D)base.GetValue(Viewport2DVisual3D.GeometryProperty);
			}
			set
			{
				base.SetValue(Viewport2DVisual3D.GeometryProperty, value);
			}
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x000BFFB8 File Offset: 0x000BE5B8
		internal static void OnGeometryChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			Viewport2DVisual3D viewport2DVisual3D = (Viewport2DVisual3D)sender;
			viewport2DVisual3D.InvalidateAllCachedValues();
			if (!e.IsASubPropertyChange)
			{
				((GeometryModel3D)viewport2DVisual3D.Visual3DModel).Geometry = viewport2DVisual3D.Geometry;
			}
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x000BFFF1 File Offset: 0x000BE5F1
		private void InvalidateAllCachedValues()
		{
			this.InternalPositionsCache = null;
			this.InternalTextureCoordinatesCache = null;
			this.InternalTriangleIndicesCache = null;
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x000C0008 File Offset: 0x000BE608
		// (set) Token: 0x060014D7 RID: 5335 RVA: 0x000C005C File Offset: 0x000BE65C
		internal Point3DCollection InternalPositionsCache
		{
			get
			{
				if (this._positionsCache == null)
				{
					MeshGeometry3D meshGeometry3D = this.Geometry as MeshGeometry3D;
					if (meshGeometry3D != null)
					{
						this._positionsCache = meshGeometry3D.Positions;
						if (this._positionsCache != null)
						{
							this._positionsCache = (Point3DCollection)this._positionsCache.GetCurrentValueAsFrozen();
						}
					}
				}
				return this._positionsCache;
			}
			set
			{
				this._positionsCache = value;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x000C0068 File Offset: 0x000BE668
		// (set) Token: 0x060014D9 RID: 5337 RVA: 0x000C00BC File Offset: 0x000BE6BC
		internal PointCollection InternalTextureCoordinatesCache
		{
			get
			{
				if (this._textureCoordinatesCache == null)
				{
					MeshGeometry3D meshGeometry3D = this.Geometry as MeshGeometry3D;
					if (meshGeometry3D != null)
					{
						this._textureCoordinatesCache = meshGeometry3D.TextureCoordinates;
						if (this._textureCoordinatesCache != null)
						{
							this._textureCoordinatesCache = (PointCollection)this._textureCoordinatesCache.GetCurrentValueAsFrozen();
						}
					}
				}
				return this._textureCoordinatesCache;
			}
			set
			{
				this._textureCoordinatesCache = value;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x000C00C8 File Offset: 0x000BE6C8
		// (set) Token: 0x060014DB RID: 5339 RVA: 0x000C011C File Offset: 0x000BE71C
		internal Int32Collection InternalTriangleIndicesCache
		{
			get
			{
				if (this._triangleIndicesCache == null)
				{
					MeshGeometry3D meshGeometry3D = this.Geometry as MeshGeometry3D;
					if (meshGeometry3D != null)
					{
						this._triangleIndicesCache = meshGeometry3D.TriangleIndices;
						if (this._triangleIndicesCache != null)
						{
							this._triangleIndicesCache = (Int32Collection)this._triangleIndicesCache.GetCurrentValueAsFrozen();
						}
					}
				}
				return this._triangleIndicesCache;
			}
			set
			{
				this._triangleIndicesCache = value;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060014DC RID: 5340 RVA: 0x000C0125 File Offset: 0x000BE725
		// (set) Token: 0x060014DD RID: 5341 RVA: 0x000C0137 File Offset: 0x000BE737
		public Material Material
		{
			get
			{
				return (Material)base.GetValue(Viewport2DVisual3D.MaterialProperty);
			}
			set
			{
				base.SetValue(Viewport2DVisual3D.MaterialProperty, value);
			}
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x000C0145 File Offset: 0x000BE745
		internal static void OnMaterialPropertyChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			((Viewport2DVisual3D)sender).GenerateMaterial();
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x000C0152 File Offset: 0x000BE752
		public static void SetIsVisualHostMaterial(Material element, bool value)
		{
			element.SetValue(Viewport2DVisual3D.IsVisualHostMaterialProperty, BooleanBoxes.Box(value));
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x000C0165 File Offset: 0x000BE765
		public static bool GetIsVisualHostMaterial(Material element)
		{
			return (bool)element.GetValue(Viewport2DVisual3D.IsVisualHostMaterialProperty);
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x000C0177 File Offset: 0x000BE777
		// (set) Token: 0x060014E2 RID: 5346 RVA: 0x000C0189 File Offset: 0x000BE789
		public CacheMode CacheMode
		{
			get
			{
				return (CacheMode)base.GetValue(Viewport2DVisual3D.CacheModeProperty);
			}
			set
			{
				base.SetValue(Viewport2DVisual3D.CacheModeProperty, value);
			}
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x000C0198 File Offset: 0x000BE798
		internal static void OnCacheModeChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			Viewport2DVisual3D viewport2DVisual3D = (Viewport2DVisual3D)sender;
			BitmapCache bitmapCache = ((CacheMode)e.OldValue) as BitmapCache;
			BitmapCache bitmapCache2 = ((CacheMode)e.NewValue) as BitmapCache;
			if (bitmapCache != bitmapCache2)
			{
				viewport2DVisual3D.InternalBitmapCacheBrush.BitmapCache = bitmapCache2;
				if (bitmapCache == null)
				{
					viewport2DVisual3D.RemoveVisualChild(viewport2DVisual3D.Visual);
					viewport2DVisual3D.AddVisualChild(viewport2DVisual3D.InternalBitmapCacheBrush.InternalTarget);
					viewport2DVisual3D.InternalVisualBrush.Visual = null;
					viewport2DVisual3D.InternalBitmapCacheBrush.Target = viewport2DVisual3D.Visual;
				}
				if (bitmapCache2 == null)
				{
					viewport2DVisual3D.InternalBitmapCacheBrush.Target = null;
					viewport2DVisual3D.InternalVisualBrush.Visual = viewport2DVisual3D.Visual;
					viewport2DVisual3D.RemoveVisualChild(viewport2DVisual3D.InternalBitmapCacheBrush.InternalTarget);
					viewport2DVisual3D.AddVisualChild(viewport2DVisual3D.Visual);
				}
				if (bitmapCache == null || bitmapCache2 == null)
				{
					viewport2DVisual3D.GenerateMaterial();
				}
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected override int Visual3DChildrenCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x0008A5A4 File Offset: 0x00088BA4
		protected override Visual3D GetVisual3DChild(int index)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Get("Visual_ArgumentOutOfRange"));
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x000C0269 File Offset: 0x000BE869
		internal override int InternalVisual2DOr3DChildrenCount
		{
			get
			{
				if (this.Visual == null)
				{
					return 0;
				}
				return 1;
			}
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x000C0278 File Offset: 0x000BE878
		internal override DependencyObject InternalGet2DOr3DVisualChild(int index)
		{
			Visual visual = this.Visual;
			if (index != 0 || visual == null)
			{
				throw new ArgumentOutOfRangeException("index", index, SR.Get("Visual_ArgumentOutOfRange"));
			}
			return visual;
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x000C02AE File Offset: 0x000BE8AE
		private static void OnCachingHintChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			RenderOptions.SetCachingHint(((Viewport2DVisual3D)d)._visualBrush, (CachingHint)e.NewValue);
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x000C02CC File Offset: 0x000BE8CC
		private static void OnCacheInvalidationThresholdMinimumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			RenderOptions.SetCacheInvalidationThresholdMinimum(((Viewport2DVisual3D)d)._visualBrush, (double)e.NewValue);
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x000C02EA File Offset: 0x000BE8EA
		private static void OnCacheInvalidationThresholdMaximumChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			RenderOptions.SetCacheInvalidationThresholdMaximum(((Viewport2DVisual3D)d)._visualBrush, (double)e.NewValue);
		}

		// Token: 0x04000DF9 RID: 3577
		public static readonly DependencyProperty VisualProperty = VisualBrush.VisualProperty.AddOwner(typeof(Viewport2DVisual3D), new PropertyMetadata(null, new PropertyChangedCallback(Viewport2DVisual3D.OnVisualChanged)));

		// Token: 0x04000DFA RID: 3578
		public static readonly DependencyProperty GeometryProperty = DependencyProperty.Register("Geometry", typeof(Geometry3D), typeof(Viewport2DVisual3D), new PropertyMetadata(null, new PropertyChangedCallback(Viewport2DVisual3D.OnGeometryChanged)));

		// Token: 0x04000DFB RID: 3579
		public static readonly DependencyProperty MaterialProperty = DependencyProperty.Register("Material", typeof(Material), typeof(Viewport2DVisual3D), new PropertyMetadata(null, new PropertyChangedCallback(Viewport2DVisual3D.OnMaterialPropertyChanged)));

		// Token: 0x04000DFC RID: 3580
		public static readonly DependencyProperty IsVisualHostMaterialProperty = DependencyProperty.RegisterAttached("IsVisualHostMaterial", typeof(bool), typeof(Viewport2DVisual3D), new PropertyMetadata(BooleanBoxes.FalseBox));

		// Token: 0x04000DFD RID: 3581
		public static readonly DependencyProperty CacheModeProperty = DependencyProperty.Register("CacheMode", typeof(CacheMode), typeof(Viewport2DVisual3D), new PropertyMetadata(null, new PropertyChangedCallback(Viewport2DVisual3D.OnCacheModeChanged)));

		// Token: 0x04000DFE RID: 3582
		private static readonly DependencyProperty CachingHintProperty = RenderOptions.CachingHintProperty.AddOwner(typeof(Viewport2DVisual3D), new UIPropertyMetadata(new PropertyChangedCallback(Viewport2DVisual3D.OnCachingHintChanged)));

		// Token: 0x04000DFF RID: 3583
		private static readonly DependencyProperty CacheInvalidationThresholdMinimumProperty = RenderOptions.CacheInvalidationThresholdMinimumProperty.AddOwner(typeof(Viewport2DVisual3D), new UIPropertyMetadata(new PropertyChangedCallback(Viewport2DVisual3D.OnCacheInvalidationThresholdMinimumChanged)));

		// Token: 0x04000E00 RID: 3584
		private static readonly DependencyProperty CacheInvalidationThresholdMaximumProperty = RenderOptions.CacheInvalidationThresholdMaximumProperty.AddOwner(typeof(Viewport2DVisual3D), new UIPropertyMetadata(new PropertyChangedCallback(Viewport2DVisual3D.OnCacheInvalidationThresholdMaximumChanged)));

		// Token: 0x04000E01 RID: 3585
		private VisualBrush _visualBrush;

		// Token: 0x04000E02 RID: 3586
		private BitmapCacheBrush _bitmapCacheBrush;

		// Token: 0x04000E03 RID: 3587
		private Point3DCollection _positionsCache;

		// Token: 0x04000E04 RID: 3588
		private PointCollection _textureCoordinatesCache;

		// Token: 0x04000E05 RID: 3589
		private Int32Collection _triangleIndicesCache;
	}
}

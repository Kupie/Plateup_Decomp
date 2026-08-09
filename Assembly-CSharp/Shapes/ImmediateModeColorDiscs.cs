using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Shapes
{
	// Token: 0x0200001F RID: 31
	[ExecuteAlways]
	public class ImmediateModeColorDiscs : ImmediateModeShapeDrawer
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x00005C80 File Offset: 0x00003E80
		public override void DrawShapes(Camera cam)
		{
			using (Draw.Command(cam, RenderPassEvent.BeforeRenderingPostProcessing))
			{
				Draw.ResetAllDrawStates();
				Draw.Matrix = base.transform.localToWorldMatrix;
				for (int i = 0; i < this.discCount; i++)
				{
					float num = (float)i / (float)this.discCount;
					Color color = Color.HSVToRGB(num, 1f, 1f);
					Draw.Disc(this.GetDiscPosition(num), this.discRadius, color);
				}
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00005D10 File Offset: 0x00003F10
		private Vector2 GetDiscPosition(float t)
		{
			float num = t * 6.2831855f + 6.2831855f * Time.time * 0.25f;
			return ShapesMath.AngToDir(num + Mathf.Cos(num * 2f + Time.time * 6.2831855f * 0.5f) * 0.16f);
		}

		// Token: 0x04000113 RID: 275
		[Range(3f, 32f)]
		public int discCount = 24;

		// Token: 0x04000114 RID: 276
		[Range(0f, 1f)]
		public float discRadius = 0.1f;
	}
}

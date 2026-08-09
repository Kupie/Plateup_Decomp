using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Shapes
{
	// Token: 0x0200001C RID: 28
	public class Crosshair : MonoBehaviour
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x00005472 File Offset: 0x00003672
		public void Fire()
		{
			this.fireDecayer.SetT(1f);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005484 File Offset: 0x00003684
		public void FireHit()
		{
			this.hitDecayer.SetT(1f);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00005496 File Offset: 0x00003696
		public void UpdateCrosshairDecay()
		{
			this.fireDecayer.Update();
			this.hitDecayer.Update();
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000054B0 File Offset: 0x000036B0
		public void DrawCrosshair()
		{
			Vector2[] array = new Vector2[]
			{
				Vector2.up,
				Vector2.right,
				Vector2.down,
				Vector2.left
			};
			Vector2[] array2 = new Vector2[]
			{
				(Vector2.up + Vector2.right).normalized,
				(Vector2.right + Vector2.down).normalized,
				(Vector2.down + Vector2.left).normalized,
				(Vector2.left + Vector2.up).normalized
			};
			float num = this.crosshairCrossThickness * Mathf.Lerp(1f, this.scaleFire, this.fireDecayer.t);
			Crosshair.<DrawCrosshair>g__DrawCross|12_0(array, this.crosshairCrossInnerRad, this.crosshairCrossOuterRad, num, this.fireDecayer.value, Color.white);
			Crosshair.<DrawCrosshair>g__DrawCross|12_0(array2, this.crosshairHitCrossInnerRad, this.crosshairHitCrossOuterRad, this.crosshairHitCrossThickness, this.hitDecayer.valueInv, new Color(1f, 0f, 0f, this.hitDecayer.t));
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005674 File Offset: 0x00003874
		[CompilerGenerated]
		internal static void <DrawCrosshair>g__DrawCross|12_0(Vector2[] dirs, float radInner, float radOuter, float thickness, float radialOffset, Color color)
		{
			foreach (Vector2 vector in dirs)
			{
				Vector2 vector2 = vector * (radInner + radialOffset);
				Vector2 vector3 = vector * (radOuter + radialOffset);
				Draw.Line(vector2, vector3, thickness, LineEndCap.Round, color);
			}
		}

		// Token: 0x040000EF RID: 239
		[Header("Style")]
		[Range(0f, 0.05f)]
		public float crosshairCrossInnerRad = 0.1f;

		// Token: 0x040000F0 RID: 240
		[Range(0f, 0.05f)]
		public float crosshairCrossOuterRad = 0.3f;

		// Token: 0x040000F1 RID: 241
		[Range(0f, 0.05f)]
		public float crosshairCrossThickness = 0.2f;

		// Token: 0x040000F2 RID: 242
		[Range(0f, 0.05f)]
		public float crosshairHitCrossInnerRad = 0.1f;

		// Token: 0x040000F3 RID: 243
		[Range(0f, 0.05f)]
		public float crosshairHitCrossOuterRad = 0.3f;

		// Token: 0x040000F4 RID: 244
		[Range(0f, 0.05f)]
		public float crosshairHitCrossThickness = 0.2f;

		// Token: 0x040000F5 RID: 245
		[Header("Animation")]
		[Range(0f, 1f)]
		public float scaleFire = 0.1f;

		// Token: 0x040000F6 RID: 246
		public Decayer fireDecayer = new Decayer();

		// Token: 0x040000F7 RID: 247
		public Decayer hitDecayer = new Decayer();
	}
}

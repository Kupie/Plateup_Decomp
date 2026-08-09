using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Shapes
{
	// Token: 0x0200001E RID: 30
	[ExecuteAlways]
	public class FpsController : ImmediateModeShapeDrawer
	{
		// Token: 0x060000BD RID: 189 RVA: 0x00005754 File Offset: 0x00003954
		private void Awake()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.InputFocus = true;
			base.StartCoroutine(this.FixedSteps());
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005774 File Offset: 0x00003974
		public override void DrawShapes(Camera cam)
		{
			if (cam != this.cam)
			{
				return;
			}
			using (Draw.Command(cam, RenderPassEvent.BeforeRenderingPostProcessing))
			{
				Draw.ZTest = CompareFunction.Always;
				Draw.Matrix = this.crosshairTransform.localToWorldMatrix;
				Draw.BlendMode = ShapesBlendMode.Transparent;
				Draw.LineGeometry = LineGeometry.Flat2D;
				this.crosshair.DrawCrosshair();
				float num = this.ammoBarRadius + this.fireSidebarRadiusPunchAmount * this.crosshair.fireDecayer.value;
				this.ammoBar.DrawBar(this, num);
				this.chargeBar.DrawBar(this, num);
				this.compass.DrawCompass(this.head.transform.forward);
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000583C File Offset: 0x00003A3C
		private IEnumerator FixedSteps()
		{
			for (;;)
			{
				this.FixedUpdateManual();
				yield return new WaitForSeconds(0.01f);
			}
			yield break;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000584C File Offset: 0x00003A4C
		public static void DrawRoundedArcOutline(Vector2 origin, float radius, float thickness, float outlineThickness, float angStart, float angEnd)
		{
			float num = radius - thickness / 2f;
			float num2 = radius + thickness / 2f;
			Draw.Arc(origin, num, outlineThickness, angStart - 0.01f, angEnd + 0.01f);
			Draw.Arc(origin, num2, outlineThickness, angStart - 0.01f, angEnd + 0.01f);
			Vector2 vector = origin + ShapesMath.AngToDir(angStart) * radius;
			Vector2 vector2 = origin + ShapesMath.AngToDir(angEnd) * radius;
			Draw.Arc(vector, thickness / 2f, outlineThickness, angStart, angStart - 3.1415927f);
			Draw.Arc(vector2, thickness / 2f, outlineThickness, angEnd, angEnd + 3.1415927f);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00005908 File Offset: 0x00003B08
		public Vector2 GetShake(float speed, float amp)
		{
			float num = ShapesMath.Frac(Time.time * speed);
			float num2 = this.shakeAnimX.Evaluate(num);
			float num3 = this.shakeAnimY.Evaluate(num);
			return new Vector2(num2, num3) * amp;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00005947 File Offset: 0x00003B47
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00005951 File Offset: 0x00003B51
		private bool InputFocus
		{
			get
			{
				return !Cursor.visible;
			}
			set
			{
				Cursor.lockState = (value ? CursorLockMode.Locked : CursorLockMode.None);
				Cursor.visible = !value;
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00005968 File Offset: 0x00003B68
		private void FixedUpdateManual()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			if (this.InputFocus)
			{
				Vector3 right = this.head.right;
				Vector3 forward = this.head.forward;
				forward.y = 0f;
				this.moveVel += (this.moveInput.y * forward + this.moveInput.x * right) * (Time.fixedDeltaTime * this.moveSpeed);
			}
			base.transform.position += this.moveVel * Time.deltaTime;
			this.moveVel *= this.smoof;
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005A30 File Offset: 0x00003C30
		private void Update()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			this.crosshair.UpdateCrosshairDecay();
			this.chargeBar.UpdateCharge();
			if (this.InputFocus)
			{
				this.yaw += Input.GetAxis("Mouse X") * this.lookSensitivity;
				this.pitch -= Input.GetAxis("Mouse Y") * this.lookSensitivity;
				this.pitch = Mathf.Clamp(this.pitch, -90f, 90f);
				this.head.localRotation = Quaternion.Euler(this.pitch, this.yaw, 0f);
				this.chargeBar.isCharging = Input.GetMouseButton(1);
				if (Input.GetKey(KeyCode.R))
				{
					this.ammoBar.Reload();
				}
				if (Input.GetMouseButtonDown(0) && this.ammoBar.HasBulletsLeft)
				{
					this.ammoBar.Fire();
					this.crosshair.Fire();
					if (Physics.Raycast(new Ray(this.head.transform.position, this.head.transform.forward), float.PositiveInfinity, 512))
					{
						this.crosshair.FireHit();
					}
				}
				this.moveInput = Vector2.zero;
				this.<Update>g__DoInput|30_0(KeyCode.W, Vector2.up);
				this.<Update>g__DoInput|30_0(KeyCode.S, Vector2.down);
				this.<Update>g__DoInput|30_0(KeyCode.D, Vector2.right);
				this.<Update>g__DoInput|30_0(KeyCode.A, Vector2.left);
				if (Input.GetKeyDown(KeyCode.Escape))
				{
					this.InputFocus = false;
					return;
				}
			}
			else if (Input.GetMouseButtonDown(0))
			{
				this.InputFocus = true;
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005C64 File Offset: 0x00003E64
		[CompilerGenerated]
		private void <Update>g__DoInput|30_0(KeyCode key, Vector2 dir)
		{
			if (Input.GetKey(key))
			{
				this.moveInput += dir;
			}
		}

		// Token: 0x040000FE RID: 254
		public Transform head;

		// Token: 0x040000FF RID: 255
		public Camera cam;

		// Token: 0x04000100 RID: 256
		public Crosshair crosshair;

		// Token: 0x04000101 RID: 257
		public ChargeBar chargeBar;

		// Token: 0x04000102 RID: 258
		public AmmoBar ammoBar;

		// Token: 0x04000103 RID: 259
		public Compass compass;

		// Token: 0x04000104 RID: 260
		public Transform crosshairTransform;

		// Token: 0x04000105 RID: 261
		[Header("Player Movement")]
		[Range(0.8f, 1f)]
		public float smoof = 0.99f;

		// Token: 0x04000106 RID: 262
		public float moveSpeed = 1f;

		// Token: 0x04000107 RID: 263
		public float lookSensitivity = 1f;

		// Token: 0x04000108 RID: 264
		private float yaw;

		// Token: 0x04000109 RID: 265
		private float pitch;

		// Token: 0x0400010A RID: 266
		private Vector2 moveInput = Vector2.zero;

		// Token: 0x0400010B RID: 267
		private Vector3 moveVel = Vector3.zero;

		// Token: 0x0400010C RID: 268
		[Header("Sidebar Style")]
		[Range(0f, 3.1415927f)]
		public float ammoBarAngularSpanRad;

		// Token: 0x0400010D RID: 269
		[Range(0f, 0.05f)]
		public float ammoBarOutlineThickness = 0.1f;

		// Token: 0x0400010E RID: 270
		[Range(0f, 0.2f)]
		public float ammoBarThickness;

		// Token: 0x0400010F RID: 271
		[Range(0f, 0.2f)]
		public float ammoBarRadius;

		// Token: 0x04000110 RID: 272
		[Header("Animation")]
		[Range(0f, 0.3f)]
		public float fireSidebarRadiusPunchAmount = 0.1f;

		// Token: 0x04000111 RID: 273
		public AnimationCurve shakeAnimX = AnimationCurve.Constant(0f, 1f, 0f);

		// Token: 0x04000112 RID: 274
		public AnimationCurve shakeAnimY = AnimationCurve.Constant(0f, 1f, 0f);
	}
}

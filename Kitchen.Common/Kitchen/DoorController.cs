using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200050E RID: 1294
	public class DoorController : MonoBehaviour
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000F30 RID: 3888 RVA: 0x00012988 File Offset: 0x00010B88
		private MemoryManagerHandle Handle
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x000405C8 File Offset: 0x0003E7C8
		private void Start()
		{
			this.SetPositions();
			foreach (Renderer renderer in this.ReplaceRenderersDuringPhasing)
			{
				this.MaterialsReplaced.Add(renderer.material);
				this.Handle.Register<Material>(renderer.material);
			}
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00040640 File Offset: 0x0003E840
		private void OnDestroy()
		{
			this.Handle.Dispose();
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0004065B File Offset: 0x0003E85B
		private void SetPositions()
		{
			this.DoorDefaultPosition = this.Door.transform.localPosition;
			this.DoorDefaultRotation = this.Door.transform.localRotation;
			this.HasSetPositions = true;
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00040690 File Offset: 0x0003E890
		private void SetClosed()
		{
			JointSpring spring = this.Hinge.spring;
			spring.spring = 1f;
			spring.damper = 1f;
			spring.targetPosition = 0f;
			this.Hinge.spring = spring;
			this.Hinge.useSpring = true;
			if (this.IsExternal)
			{
				this.Collider.enabled = true;
			}
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x000406FC File Offset: 0x0003E8FC
		private void SetOpen()
		{
			JointSpring spring = this.Hinge.spring;
			spring.spring = 10f;
			spring.damper = 3f;
			spring.targetPosition = this.TargetPosition;
			this.Hinge.spring = spring;
			this.Hinge.useSpring = true;
			if (this.IsExternal)
			{
				this.Collider.enabled = false;
			}
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x00040766 File Offset: 0x0003E966
		public void ResetAngle()
		{
			if (!this.HasSetPositions)
			{
				this.SetPositions();
			}
			this.Door.transform.localPosition = this.DoorDefaultPosition;
			this.Door.transform.localRotation = this.DoorDefaultRotation;
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x000407A2 File Offset: 0x0003E9A2
		public void SetSpring(bool active)
		{
			if (active)
			{
				this.SetOpen();
				return;
			}
			this.SetClosed();
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x000407B4 File Offset: 0x0003E9B4
		public void SetCollision(bool enabled)
		{
			if (!this.IsExternal)
			{
				this.Collider.enabled = enabled;
			}
		}

		// Token: 0x04000CDE RID: 3294
		public HingeJoint Hinge;

		// Token: 0x04000CDF RID: 3295
		public float TargetPosition = 70f;

		// Token: 0x04000CE0 RID: 3296
		public GameObject Door;

		// Token: 0x04000CE1 RID: 3297
		private Vector3 DoorDefaultPosition;

		// Token: 0x04000CE2 RID: 3298
		private Quaternion DoorDefaultRotation;

		// Token: 0x04000CE3 RID: 3299
		private bool HasSetPositions;

		// Token: 0x04000CE4 RID: 3300
		public Collider Collider;

		// Token: 0x04000CE5 RID: 3301
		public bool IsExternal;

		// Token: 0x04000CE6 RID: 3302
		public List<Renderer> ReplaceRenderersDuringPhasing = new List<Renderer>();

		// Token: 0x04000CE7 RID: 3303
		private List<Material> MaterialsReplaced = new List<Material>();
	}
}

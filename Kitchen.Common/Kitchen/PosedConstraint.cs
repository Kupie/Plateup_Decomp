using System;
using System.Collections.Generic;
using KitchenData;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003FE RID: 1022
	public class PosedConstraint : SerializedMonoBehaviour
	{
		// Token: 0x06000B78 RID: 2936 RVA: 0x00033848 File Offset: 0x00031A48
		public void SetPose(ToolAttachPoint pose)
		{
			Transform transform;
			if (!this.Transforms.TryGetValue(pose, out transform))
			{
				transform = this.Transforms[ToolAttachPoint.Generic];
			}
			if (this.ParentMode)
			{
				this.ConstraintTarget.parent = transform;
				this.ConstraintTarget.Reset();
				return;
			}
			this.ConstraintTarget.localPosition = transform.localPosition;
			this.ConstraintTarget.localRotation = transform.localRotation;
		}

		// Token: 0x04000A81 RID: 2689
		public Transform ConstraintTarget;

		// Token: 0x04000A82 RID: 2690
		public Dictionary<ToolAttachPoint, Transform> Transforms;

		// Token: 0x04000A83 RID: 2691
		public bool ParentMode;
	}
}

using System;
using Controllers;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000643 RID: 1603
	public abstract class MouseElement : Element, IMouseUIElement
	{
		// Token: 0x0600140F RID: 5135 RVA: 0x000518A0 File Offset: 0x0004FAA0
		public override void Initialise()
		{
			base.Initialise();
			MouseUI.Main.Register(this);
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x000518B3 File Offset: 0x0004FAB3
		public override void Destroy()
		{
			MouseUI.Main.Deregister(this);
			base.Destroy();
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x000518C6 File Offset: 0x0004FAC6
		public override void UpdateFocus()
		{
			base.UpdateFocus();
			base.SetAnimBool("HasMouseFocus", this.HasMouseFocus);
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void OnMouseUIDown()
		{
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void OnMouseUIUp(Vector3 position)
		{
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x000518DF File Offset: 0x0004FADF
		public virtual void OnMouseUIRollOver()
		{
			if (!this.IsSelectable)
			{
				return;
			}
			this.HasMouseFocus = true;
			this.UpdateFocus();
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x000518F7 File Offset: 0x0004FAF7
		public virtual void OnMouseUIRollOut()
		{
			if (!this.IsSelectable)
			{
				return;
			}
			this.HasMouseFocus = false;
			this.UpdateFocus();
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x00051910 File Offset: 0x0004FB10
		protected Vector3 RelativePosition(Vector3 world_point)
		{
			Transform transform = base.transform;
			if (transform.parent != null)
			{
				transform = transform.parent;
			}
			return transform.InverseTransformPoint(world_point);
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x00051940 File Offset: 0x0004FB40
		public bool IntersectsPoint(Vector3 world_point)
		{
			Vector3 vector = this.RelativePosition(world_point);
			Bounds boundingBox = this.BoundingBox;
			vector.z = boundingBox.center.z;
			return boundingBox.Contains(vector);
		}

		// Token: 0x040010AC RID: 4268
		protected bool HasMouseFocus;
	}
}

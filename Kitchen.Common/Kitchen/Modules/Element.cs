using System;
using System.Collections.Generic;
using Controllers;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005E4 RID: 1508
	public abstract class Element : MonoBehaviour, IModule
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06001211 RID: 4625 RVA: 0x00012988 File Offset: 0x00010B88
		protected MemoryManagerHandle MemoryManagerHandle
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x0004A9FB File Offset: 0x00048BFB
		private void Start()
		{
			this.UpdateParameters(false);
			this.SetAnimBool("HasFocus", this.HasFocus);
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x0004AA18 File Offset: 0x00048C18
		private void OnDestroy()
		{
			this.MemoryManagerHandle.Dispose();
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x000034D0 File Offset: 0x000016D0
		public virtual void Initialise()
		{
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x0004AA33 File Offset: 0x00048C33
		protected void SetAnimBool(string name, bool value)
		{
			this.UpdateParameters(true);
			if (this.HasParameter(name))
			{
				this.GenericAnimator.SetBool(name, value);
			}
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x0004AA52 File Offset: 0x00048C52
		protected void SetAnimInt(string name, int value)
		{
			this.UpdateParameters(true);
			if (this.HasParameter(name))
			{
				this.GenericAnimator.SetInteger(name, value);
			}
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x0004AA71 File Offset: 0x00048C71
		protected void SetAnimFloat(string name, float value)
		{
			this.UpdateParameters(true);
			if (this.HasParameter(name))
			{
				this.GenericAnimator.SetFloat(name, value);
			}
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x0004AA90 File Offset: 0x00048C90
		protected bool HasParameter(string p_name)
		{
			return !(this.GenericAnimator == null) && this.AnimationParameters.Contains(p_name);
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x0004AAB0 File Offset: 0x00048CB0
		private void UpdateParameters(bool force = false)
		{
			this.AnimationParameters.Clear();
			if (this.GenericAnimator == null || !this.GenericAnimator.isInitialized)
			{
				return;
			}
			foreach (AnimatorControllerParameter animatorControllerParameter in this.GenericAnimator.parameters)
			{
				this.AnimationParameters.Add(animatorControllerParameter.name);
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x0004AB14 File Offset: 0x00048D14
		// (set) Token: 0x0600121B RID: 4635 RVA: 0x0004AB26 File Offset: 0x00048D26
		public Vector2 Position
		{
			get
			{
				return base.transform.localPosition;
			}
			set
			{
				base.transform.localPosition = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600121C RID: 4636
		public abstract Bounds BoundingBox { get; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x0004AB39 File Offset: 0x00048D39
		public virtual bool IsSelectable
		{
			get
			{
				return this._IsSelectable && base.gameObject.activeInHierarchy;
			}
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x0004AB50 File Offset: 0x00048D50
		public virtual void SetSelectable(bool selectable, bool keep_full_alpha = false)
		{
			this._IsSelectable = selectable;
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0004AB59 File Offset: 0x00048D59
		public virtual void GainFocus()
		{
			this.HasFocus = true;
			this.UpdateFocus();
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x0004AB68 File Offset: 0x00048D68
		public virtual void LoseFocus()
		{
			this.HasFocus = false;
			this.UpdateFocus();
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x0004AB77 File Offset: 0x00048D77
		public virtual void UpdateFocus()
		{
			this.SetAnimBool("HasFocus", this.HasFocus);
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x00002676 File Offset: 0x00000876
		public virtual bool HandleInteraction(InputState state)
		{
			return false;
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x0004AB8C File Offset: 0x00048D8C
		public virtual void Destroy()
		{
			try
			{
				if (base.gameObject != null)
				{
					global::UnityEngine.Object.Destroy(base.gameObject);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x0004ABC8 File Offset: 0x00048DC8
		public void SetVisible(bool visible)
		{
			base.gameObject.SetActive(visible);
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x0004ABD8 File Offset: 0x00048DD8
		protected T Add<T>() where T : Element
		{
			return ModuleDirectory.Add<T>(base.transform, default(Vector2));
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x0004ABFC File Offset: 0x00048DFC
		private void OnDrawGizmosSelected()
		{
			try
			{
				Transform transform = ((base.transform.parent != null) ? base.transform.parent : base.transform);
				Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
				Gizmos.DrawWireCube(transform.TransformPoint(this.BoundingBox.center), transform.TransformVector(this.BoundingBox.size));
			}
			catch (Exception)
			{
				Gizmos.DrawIcon(base.transform.position, "Gizmo Error.png", true);
			}
		}

		// Token: 0x04000F66 RID: 3942
		[SerializeField]
		[Header("References")]
		private Animator GenericAnimator;

		// Token: 0x04000F67 RID: 3943
		[Header("State")]
		protected bool HasFocus;

		// Token: 0x04000F68 RID: 3944
		private HashSet<string> AnimationParameters = new HashSet<string>();

		// Token: 0x04000F69 RID: 3945
		protected bool _IsSelectable = true;

		// Token: 0x04000F6A RID: 3946
		protected static Dictionary<Element.ThemeColour, Color> Colours = new Dictionary<Element.ThemeColour, Color>
		{
			{
				Element.ThemeColour.Default,
				new Color(0.37f, 0.56f, 0.91f)
			},
			{
				Element.ThemeColour.Cancel,
				new Color(0.5f, 0.11f, 0.1f)
			}
		};

		// Token: 0x020005E5 RID: 1509
		public enum ThemeColour
		{
			// Token: 0x04000F6C RID: 3948
			Default,
			// Token: 0x04000F6D RID: 3949
			Cancel
		}
	}
}

using System;
using System.Collections.Generic;
using Controllers;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000616 RID: 1558
	public class SeedInputElement : Element
	{
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x0004EA08 File Offset: 0x0004CC08
		public override Bounds BoundingBox
		{
			get
			{
				Bounds bounds = default(Bounds);
				foreach (CharacterInputElement characterInputElement in this.Inputs)
				{
					bounds.Encapsulate(characterInputElement.BoundingBox);
				}
				return bounds;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x000031ED File Offset: 0x000013ED
		public override bool IsSelectable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x0004EA6C File Offset: 0x0004CC6C
		public void StartUsage(bool wipe_value = false)
		{
			foreach (CharacterInputElement characterInputElement in this.Inputs)
			{
				characterInputElement.LoseFocus();
				if (wipe_value)
				{
					characterInputElement.Clear();
				}
				characterInputElement.RefreshDisplay();
			}
			this.CurrentIndex = 0;
			if (this.Inputs.Count > 0)
			{
				this.Inputs[0].GainFocus();
			}
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x0004EAF4 File Offset: 0x0004CCF4
		public string GetResult()
		{
			string text = "";
			foreach (CharacterInputElement characterInputElement in this.Inputs)
			{
				if (characterInputElement.Current != ' ')
				{
					string text2 = text;
					char c = characterInputElement.Current;
					text = text2 + c.ToString();
				}
			}
			return text;
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x0004EB68 File Offset: 0x0004CD68
		private CharacterInputElement CurrentInput()
		{
			if (this.CurrentIndex < 0)
			{
				this.CurrentIndex = 0;
			}
			if (this.CurrentIndex >= this.Inputs.Count)
			{
				this.CurrentIndex = this.Inputs.Count - 1;
			}
			return this.Inputs[this.CurrentIndex];
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x0004EBBC File Offset: 0x0004CDBC
		private void SetIndex(int i)
		{
			this.CurrentInput().LoseFocus();
			if (i < 0)
			{
				i = 0;
			}
			if (i >= this.Inputs.Count)
			{
				i = this.Inputs.Count - 1;
			}
			this.CurrentIndex = i;
			this.Inputs[this.CurrentIndex].GainFocus();
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x0004EC18 File Offset: 0x0004CE18
		public override bool HandleInteraction(InputState state)
		{
			CharacterInputElement characterInputElement = this.CurrentInput();
			if (characterInputElement == null)
			{
				return false;
			}
			if (state.MenuUp == ButtonState.Pressed)
			{
				characterInputElement.Move(true, false);
				return true;
			}
			if (state.MenuDown == ButtonState.Pressed)
			{
				characterInputElement.Move(false, false);
				return true;
			}
			if (state.MenuLeft == ButtonState.Pressed)
			{
				this.SetIndex(this.CurrentIndex - 1);
			}
			if (state.MenuRight == ButtonState.Pressed)
			{
				this.SetIndex(this.CurrentIndex + 1);
			}
			return false;
		}

		// Token: 0x0400103C RID: 4156
		public List<CharacterInputElement> Inputs = new List<CharacterInputElement>();

		// Token: 0x0400103D RID: 4157
		private int CurrentIndex;
	}
}

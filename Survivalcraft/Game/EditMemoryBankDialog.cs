using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x020002B1 RID: 689
	public class EditMemoryBankDialog : Dialog
	{
		// Token: 0x0600185A RID: 6234 RVA: 0x000E3760 File Offset: 0x000E1960
		public EditMemoryBankDialog(MemoryBankData memoryBankData, Action handler)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/EditMemoryBankDialog", null);
			base.LoadContents(this, node);
			this.m_linearPanel = this.Children.Find<Widget>("EditMemoryBankDialog.LinearPanel", true);
			this.m_gridPanel = this.Children.Find<Widget>("EditMemoryBankDialog.GridPanel", true);
			this.m_okButton = this.Children.Find<ButtonWidget>("EditMemoryBankDialog.OK", true);
			this.m_cancelButton = this.Children.Find<ButtonWidget>("EditMemoryBankDialog.Cancel", true);
			this.m_switchViewButton = this.Children.Find<ButtonWidget>("EditMemoryBankDialog.SwitchViewButton", true);
			this.m_linearTextBox = this.Children.Find<TextBoxWidget>("EditMemoryBankDialog.LinearText", true);
			for (int i = 0; i < 16; i++)
			{
				this.m_lineTextBoxes[i] = this.Children.Find<TextBoxWidget>("EditMemoryBankDialog.Line" + i.ToString(), true);
			}
			this.m_handler = handler;
			this.m_memoryBankData = memoryBankData;
			this.m_tmpMemoryBankData = (MemoryBankData)this.m_memoryBankData.Copy();
			this.m_linearPanel.IsVisible = false;
			for (int j = 0; j < 16; j++)
			{
				this.m_lineTextBoxes[j].TextChanged += this.TextBox_TextChanged;
			}
			this.m_linearTextBox.TextChanged += this.TextBox_TextChanged;
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x000E38C0 File Offset: 0x000E1AC0
		public void TextBox_TextChanged(TextBoxWidget textBox)
		{
			if (this.m_ignoreTextChanges)
			{
				return;
			}
			if (textBox == this.m_linearTextBox)
			{
				this.m_tmpMemoryBankData = new MemoryBankData();
				this.m_tmpMemoryBankData.LoadString(this.m_linearTextBox.Text);
				return;
			}
			string text = string.Empty;
			for (int i = 0; i < 16; i++)
			{
				text += this.m_lineTextBoxes[i].Text;
			}
			this.m_tmpMemoryBankData = new MemoryBankData();
			this.m_tmpMemoryBankData.LoadString(text);
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x000E3940 File Offset: 0x000E1B40
		public override void Update()
		{
			this.m_ignoreTextChanges = true;
			try
			{
				string text = this.m_tmpMemoryBankData.SaveString(false);
				if (text.Length < 256)
				{
					text += new string('0', 256 - text.Length);
				}
				for (int i = 0; i < 16; i++)
				{
					this.m_lineTextBoxes[i].Text = text.Substring(i * 16, 16);
				}
				this.m_linearTextBox.Text = this.m_tmpMemoryBankData.SaveString(false);
			}
			finally
			{
				this.m_ignoreTextChanges = false;
			}
			if (this.m_linearPanel.IsVisible)
			{
				this.m_switchViewButton.Text = "Grid";
				if (this.m_switchViewButton.IsClicked)
				{
					this.m_linearPanel.IsVisible = false;
					this.m_gridPanel.IsVisible = true;
				}
			}
			else
			{
				this.m_switchViewButton.Text = "Linear";
				if (this.m_switchViewButton.IsClicked)
				{
					this.m_linearPanel.IsVisible = true;
					this.m_gridPanel.IsVisible = false;
				}
			}
			if (this.m_okButton.IsClicked)
			{
				this.m_memoryBankData.Data = this.m_tmpMemoryBankData.Data;
				this.Dismiss(true);
			}
			if (base.Input.Cancel || this.m_cancelButton.IsClicked)
			{
				this.Dismiss(false);
			}
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x000E3AA4 File Offset: 0x000E1CA4
		public void Dismiss(bool result)
		{
			DialogsManager.HideDialog(this);
			if (this.m_handler != null && result)
			{
				this.m_handler();
			}
		}

		// Token: 0x04001041 RID: 4161
		public Action m_handler;

		// Token: 0x04001042 RID: 4162
		public Widget m_linearPanel;

		// Token: 0x04001043 RID: 4163
		public Widget m_gridPanel;

		// Token: 0x04001044 RID: 4164
		public ButtonWidget m_okButton;

		// Token: 0x04001045 RID: 4165
		public ButtonWidget m_cancelButton;

		// Token: 0x04001046 RID: 4166
		public ButtonWidget m_switchViewButton;

		// Token: 0x04001047 RID: 4167
		public TextBoxWidget[] m_lineTextBoxes = new TextBoxWidget[16];

		// Token: 0x04001048 RID: 4168
		public TextBoxWidget m_linearTextBox;

		// Token: 0x04001049 RID: 4169
		public MemoryBankData m_memoryBankData;

		// Token: 0x0400104A RID: 4170
		public MemoryBankData m_tmpMemoryBankData;

		// Token: 0x0400104B RID: 4171
		public bool m_ignoreTextChanges;
	}
}

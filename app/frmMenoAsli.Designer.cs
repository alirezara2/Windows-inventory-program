namespace app
{
    partial class frmMenoAsli
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnKarkon = new System.Windows.Forms.ToolStripButton();
            this.btnAnbar = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.btnSettings = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnKarkon,
            this.btnAnbar,
            this.toolStripButton4,
            this.btnSettings});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(651, 72);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnKarkon
            // 
            this.btnKarkon.Image = global::app.Properties.Resources.icons8_add_administrator_501;
            this.btnKarkon.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnKarkon.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnKarkon.Name = "btnKarkon";
            this.btnKarkon.Size = new System.Drawing.Size(54, 69);
            this.btnKarkon.Text = "کارکنان";
            this.btnKarkon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnKarkon.Visible = false;
            this.btnKarkon.Click += new System.EventHandler(this.btnKarkon_Click);
            // 
            // btnAnbar
            // 
            this.btnAnbar.Image = global::app.Properties.Resources.icons8_add_properties_50;
            this.btnAnbar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnAnbar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAnbar.Name = "btnAnbar";
            this.btnAnbar.Size = new System.Drawing.Size(54, 69);
            this.btnAnbar.Text = "انبار";
            this.btnAnbar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnAnbar.Click += new System.EventHandler(this.btnAnbar_Click);
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.Image = global::app.Properties.Resources.icons8_truck1;
            this.toolStripButton4.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripButton4.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.Size = new System.Drawing.Size(67, 69);
            this.toolStripButton4.Text = "خروجی انبار";
            this.toolStripButton4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // btnSettings
            // 
            this.btnSettings.Image = global::app.Properties.Resources.icons8_tools_50;
            this.btnSettings.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.btnSettings.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(54, 69);
            this.btnSettings.Text = "تنظیمات";
            this.btnSettings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnSettings.Visible = false;
            // 
            // frmMenoAsli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(651, 350);
            this.Controls.Add(this.toolStrip1);
            this.Font = new System.Drawing.Font("Titr", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmMenoAsli";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmMenoAsli_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnKarkon;
        private System.Windows.Forms.ToolStripButton btnSettings;
        private System.Windows.Forms.ToolStripButton btnAnbar;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
    }
}
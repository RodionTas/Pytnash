namespace Piatnashki
{
    partial class EndingForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EndingForm));
            label1 = new Label();
            continuePlayingButton = new Button();
            closeButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(140, 61);
            label1.Name = "label1";
            label1.Size = new Size(195, 37);
            label1.TabIndex = 0;
            label1.Text = "Вы победили";
            // 
            // continuePlayingButton
            // 
            continuePlayingButton.Font = new Font("Segoe UI", 14.25F);
            continuePlayingButton.Location = new Point(12, 153);
            continuePlayingButton.Name = "continuePlayingButton";
            continuePlayingButton.Size = new Size(193, 112);
            continuePlayingButton.TabIndex = 1;
            continuePlayingButton.Text = "Продолжить";
            continuePlayingButton.UseVisualStyleBackColor = true;
            continuePlayingButton.Click += button1_Click;
            // 
            // closeButton
            // 
            closeButton.Font = new Font("Segoe UI", 14.25F);
            closeButton.Location = new Point(247, 153);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(193, 112);
            closeButton.TabIndex = 2;
            closeButton.Text = "Закрыть";
            closeButton.UseVisualStyleBackColor = true;
            closeButton.Click += closeButton_Click;
            // 
            // EndingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(468, 283);
            Controls.Add(closeButton);
            Controls.Add(continuePlayingButton);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "EndingForm";
            Text = "Пятнашки";
            Load += EndingForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button continuePlayingButton;
        private Button closeButton;
    }
}
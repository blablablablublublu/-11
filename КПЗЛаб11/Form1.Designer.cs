namespace КПЗЛаб11
{
    partial class Form1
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
            this.pbCanvas = new System.Windows.Forms.PictureBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lbChain = new System.Windows.Forms.ListBox();
            this.btnAddBackground = new System.Windows.Forms.Button();
            this.btnAddPaint = new System.Windows.Forms.Button();
            this.btnAddEffect = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbCanvas)).BeginInit();
            this.SuspendLayout();
            // 
            // pbCanvas
            // 
            this.pbCanvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbCanvas.Location = new System.Drawing.Point(307, 112);
            this.pbCanvas.Name = "pbCanvas";
            this.pbCanvas.Size = new System.Drawing.Size(500, 407);
            this.pbCanvas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCanvas.TabIndex = 0;
            this.pbCanvas.TabStop = false;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(959, 233);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(106, 23);
            this.btnApply.TabIndex = 2;
            this.btnApply.Text = "Нанести шари";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(959, 262);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(106, 23);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Очистити";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lbChain
            // 
            this.lbChain.FormattingEnabled = true;
            this.lbChain.Location = new System.Drawing.Point(813, 112);
            this.lbChain.Name = "lbChain";
            this.lbChain.Size = new System.Drawing.Size(120, 407);
            this.lbChain.TabIndex = 4;
            // 
            // btnAddBackground
            // 
            this.btnAddBackground.Location = new System.Drawing.Point(959, 112);
            this.btnAddBackground.Name = "btnAddBackground";
            this.btnAddBackground.Size = new System.Drawing.Size(106, 23);
            this.btnAddBackground.TabIndex = 5;
            this.btnAddBackground.Text = "Додати Фон";
            this.btnAddBackground.UseVisualStyleBackColor = true;
            this.btnAddBackground.Click += new System.EventHandler(this.btnAddBackground_Click);
            // 
            // btnAddPaint
            // 
            this.btnAddPaint.Location = new System.Drawing.Point(959, 141);
            this.btnAddPaint.Name = "btnAddPaint";
            this.btnAddPaint.Size = new System.Drawing.Size(106, 23);
            this.btnAddPaint.TabIndex = 6;
            this.btnAddPaint.Text = "Додати Малюнок";
            this.btnAddPaint.UseVisualStyleBackColor = true;
            this.btnAddPaint.Click += new System.EventHandler(this.btnAddPaint_Click);
            // 
            // btnAddEffect
            // 
            this.btnAddEffect.Location = new System.Drawing.Point(959, 170);
            this.btnAddEffect.Name = "btnAddEffect";
            this.btnAddEffect.Size = new System.Drawing.Size(106, 23);
            this.btnAddEffect.TabIndex = 7;
            this.btnAddEffect.Text = "Додати Ефект";
            this.btnAddEffect.UseVisualStyleBackColor = true;
            this.btnAddEffect.Click += new System.EventHandler(this.btnAddEffect_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1478, 678);
            this.Controls.Add(this.btnAddEffect);
            this.Controls.Add(this.btnAddPaint);
            this.Controls.Add(this.btnAddBackground);
            this.Controls.Add(this.lbChain);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.pbCanvas);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pbCanvas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbCanvas;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.ListBox lbChain;
        private System.Windows.Forms.Button btnAddBackground;
        private System.Windows.Forms.Button btnAddPaint;
        private System.Windows.Forms.Button btnAddEffect;
    }
}


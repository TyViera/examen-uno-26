namespace WinFormsApp1
{
    partial class Form2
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
            components = new System.ComponentModel.Container();
            nombreLbl = new Label();
            velocidadLbl = new Label();
            acelerarBtn = new Button();
            pararBtn = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // nombreLbl
            // 
            nombreLbl.AutoSize = true;
            nombreLbl.Location = new Point(74, 63);
            nombreLbl.Name = "nombreLbl";
            nombreLbl.Size = new Size(78, 25);
            nombreLbl.TabIndex = 0;
            nombreLbl.Text = "Nombre";
            // 
            // velocidadLbl
            // 
            velocidadLbl.AutoSize = true;
            velocidadLbl.Location = new Point(74, 105);
            velocidadLbl.Name = "velocidadLbl";
            velocidadLbl.Size = new Size(89, 25);
            velocidadLbl.TabIndex = 1;
            velocidadLbl.Text = "Velocidad";
            // 
            // acelerarBtn
            // 
            acelerarBtn.Location = new Point(104, 183);
            acelerarBtn.Name = "acelerarBtn";
            acelerarBtn.Size = new Size(112, 34);
            acelerarBtn.TabIndex = 2;
            acelerarBtn.Text = "Acelerar";
            acelerarBtn.UseVisualStyleBackColor = true;
            acelerarBtn.Click += acelerarBtn_Click;
            // 
            // pararBtn
            // 
            pararBtn.Location = new Point(255, 183);
            pararBtn.Name = "pararBtn";
            pararBtn.Size = new Size(112, 34);
            pararBtn.TabIndex = 3;
            pararBtn.Text = "Parar";
            pararBtn.UseVisualStyleBackColor = true;
            pararBtn.Click += pararBtn_Click;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(528, 278);
            Controls.Add(pararBtn);
            Controls.Add(acelerarBtn);
            Controls.Add(velocidadLbl);
            Controls.Add(nombreLbl);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nombreLbl;
        private Label velocidadLbl;
        private Button acelerarBtn;
        private Button pararBtn;
        private System.Windows.Forms.Timer timer1;
    }
}
namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            nombreBox = new TextBox();
            velocidadBox = new TextBox();
            posicionBox = new TextBox();
            btnMostar = new Button();
            anadirBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 59);
            label1.Name = "label1";
            label1.Size = new Size(78, 25);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 100);
            label2.Name = "label2";
            label2.Size = new Size(89, 25);
            label2.TabIndex = 1;
            label2.Text = "Velocidad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(55, 221);
            label3.Name = "label3";
            label3.Size = new Size(77, 25);
            label3.TabIndex = 2;
            label3.Text = "Posicion";
            // 
            // nombreBox
            // 
            nombreBox.Location = new Point(139, 59);
            nombreBox.Name = "nombreBox";
            nombreBox.Size = new Size(150, 31);
            nombreBox.TabIndex = 3;
            // 
            // velocidadBox
            // 
            velocidadBox.Location = new Point(139, 100);
            velocidadBox.Name = "velocidadBox";
            velocidadBox.Size = new Size(150, 31);
            velocidadBox.TabIndex = 4;
            // 
            // posicionBox
            // 
            posicionBox.Location = new Point(147, 214);
            posicionBox.Name = "posicionBox";
            posicionBox.Size = new Size(150, 31);
            posicionBox.TabIndex = 5;
            // 
            // btnMostar
            // 
            btnMostar.Location = new Point(373, 216);
            btnMostar.Name = "btnMostar";
            btnMostar.Size = new Size(112, 34);
            btnMostar.TabIndex = 6;
            btnMostar.Text = "Mostar";
            btnMostar.UseVisualStyleBackColor = true;
            btnMostar.Click += btnMostar_Click;
            // 
            // anadirBtn
            // 
            anadirBtn.Location = new Point(347, 70);
            anadirBtn.Name = "anadirBtn";
            anadirBtn.Size = new Size(112, 34);
            anadirBtn.TabIndex = 7;
            anadirBtn.Text = "Añadir";
            anadirBtn.UseVisualStyleBackColor = true;
            anadirBtn.Click += anadirBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(anadirBtn);
            Controls.Add(btnMostar);
            Controls.Add(posicionBox);
            Controls.Add(velocidadBox);
            Controls.Add(nombreBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox nombreBox;
        private TextBox velocidadBox;
        private TextBox posicionBox;
        private Button btnMostar;
        private Button anadirBtn;
    }
}

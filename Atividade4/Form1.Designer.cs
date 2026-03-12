namespace Atividade4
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
            numero = new Label();
            textNumero = new TextBox();
            btnGerar = new Button();
            Multiplicador = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 0;
            // 
            // numero
            // 
            numero.AutoSize = true;
            numero.Location = new Point(258, 167);
            numero.Name = "numero";
            numero.Size = new Size(51, 15);
            numero.TabIndex = 1;
            numero.Text = "Número";
            // 
            // textNumero
            // 
            textNumero.Location = new Point(324, 164);
            textNumero.Name = "textNumero";
            textNumero.Size = new Size(100, 23);
            textNumero.TabIndex = 2;
            // 
            // btnGerar
            // 
            btnGerar.Location = new Point(338, 193);
            btnGerar.Name = "btnGerar";
            btnGerar.Size = new Size(75, 23);
            btnGerar.TabIndex = 3;
            btnGerar.Text = "Multiplicar";
            btnGerar.UseVisualStyleBackColor = true;
            btnGerar.Click += btnGerar_Click;
            // 
            // Multiplicador
            // 
            Multiplicador.FormattingEnabled = true;
            Multiplicador.ItemHeight = 15;
            Multiplicador.Location = new Point(313, 222);
            Multiplicador.Name = "Multiplicador";
            Multiplicador.Size = new Size(120, 94);
            Multiplicador.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(Multiplicador);
            Controls.Add(btnGerar);
            Controls.Add(textNumero);
            Controls.Add(numero);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label numero;
        private TextBox textNumero;
        private Button btnGerar;
        private ListBox Multiplicador;
    }
}

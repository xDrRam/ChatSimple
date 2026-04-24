namespace backend
{
    partial class FormServidor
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
            btnIniciar = new Button();
            txtIp = new TextBox();
            txtPuerto = new TextBox();
            rtbHistorial = new RichTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 34);
            label1.Name = "label1";
            label1.Size = new Size(21, 20);
            label1.TabIndex = 0;
            label1.Text = "IP";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(303, 34);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 1;
            label2.Text = "Puerto";
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(517, 34);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(149, 29);
            btnIniciar.TabIndex = 3;
            btnIniciar.Text = "Iniciar Sesion";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // txtIp
            // 
            txtIp.Location = new Point(52, 73);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(125, 27);
            txtIp.TabIndex = 4;
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(303, 73);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(125, 27);
            txtPuerto.TabIndex = 5;
            // 
            // rtbHistorial
            // 
            rtbHistorial.Location = new Point(52, 141);
            rtbHistorial.Name = "rtbHistorial";
            rtbHistorial.Size = new Size(447, 244);
            rtbHistorial.TabIndex = 6;
            rtbHistorial.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(703, 450);
            Controls.Add(rtbHistorial);
            Controls.Add(txtPuerto);
            Controls.Add(txtIp);
            Controls.Add(btnIniciar);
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
        private Button btnIniciar;
        private TextBox txtIp;
        private TextBox txtPuerto;
        private RichTextBox rtbHistorial;
    }
}

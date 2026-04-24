namespace backend
{
    partial class FormCliente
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
            rtbHistorial = new RichTextBox();
            txtMensaje = new TextBox();
            txtNombre = new TextBox();
            txtPuerto = new TextBox();
            txtIp = new TextBox();
            btnIniciar = new Button();
            btnEnviar = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // rtbHistorial
            // 
            rtbHistorial.Location = new Point(42, 105);
            rtbHistorial.Margin = new Padding(3, 2, 3, 2);
            rtbHistorial.Name = "rtbHistorial";
            rtbHistorial.Size = new Size(420, 161);
            rtbHistorial.TabIndex = 21;
            rtbHistorial.Text = "";
            // 
            // txtMensaje
            // 
            txtMensaje.Location = new Point(61, 317);
            txtMensaje.Margin = new Padding(3, 2, 3, 2);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(110, 23);
            txtMensaje.TabIndex = 20;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(215, 317);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(110, 23);
            txtNombre.TabIndex = 19;
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(215, 73);
            txtPuerto.Margin = new Padding(3, 2, 3, 2);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(110, 23);
            txtPuerto.TabIndex = 18;
            // 
            // txtIp
            // 
            txtIp.Location = new Point(53, 73);
            txtIp.Margin = new Padding(3, 2, 3, 2);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(110, 23);
            txtIp.TabIndex = 17;
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(467, 72);
            btnIniciar.Margin = new Padding(3, 2, 3, 2);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(82, 22);
            btnIniciar.TabIndex = 16;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnEnviar
            // 
            btnEnviar.Location = new Point(380, 315);
            btnEnviar.Margin = new Padding(3, 2, 3, 2);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(82, 22);
            btnEnviar.TabIndex = 15;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = true;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(215, 49);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 14;
            label4.Text = "Puerto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(69, 288);
            label3.Name = "label3";
            label3.Size = new Size(51, 15);
            label3.TabIndex = 13;
            label3.Text = "Mensaje";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(215, 288);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 12;
            label2.Text = "Nombre";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 46);
            label1.Name = "label1";
            label1.Size = new Size(17, 15);
            label1.TabIndex = 11;
            label1.Text = "IP";
            // 
            // FormCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(604, 377);
            Controls.Add(rtbHistorial);
            Controls.Add(txtMensaje);
            Controls.Add(txtNombre);
            Controls.Add(txtPuerto);
            Controls.Add(txtIp);
            Controls.Add(btnIniciar);
            Controls.Add(btnEnviar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormCliente";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbHistorial;
        private TextBox txtMensaje;
        private TextBox txtNombre;
        private TextBox txtPuerto;
        private TextBox txtIp;
        private Button btnIniciar;
        private Button btnEnviar;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}
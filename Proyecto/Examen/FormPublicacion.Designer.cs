namespace Examen
{
    partial class FormPublicacion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPublicacion));
            this.textBoxPublicacion = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonCrearPublicacion = new System.Windows.Forms.Button();
            this.buttonRegresar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBoxPublicacion
            // 
            resources.ApplyResources(this.textBoxPublicacion, "textBoxPublicacion");
            this.textBoxPublicacion.Name = "textBoxPublicacion";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
            // 
            // buttonCrearPublicacion
            // 
            this.buttonCrearPublicacion.BackColor = System.Drawing.Color.Plum;
            this.buttonCrearPublicacion.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.buttonCrearPublicacion, "buttonCrearPublicacion");
            this.buttonCrearPublicacion.Name = "buttonCrearPublicacion";
            this.buttonCrearPublicacion.UseVisualStyleBackColor = false;
            this.buttonCrearPublicacion.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonRegresar
            // 
            this.buttonRegresar.BackColor = System.Drawing.Color.Plum;
            this.buttonRegresar.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.buttonRegresar, "buttonRegresar");
            this.buttonRegresar.Name = "buttonRegresar";
            this.buttonRegresar.UseVisualStyleBackColor = false;
            this.buttonRegresar.Click += new System.EventHandler(this.button2_Click);
            // 
            // FormPublicacion
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Black;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.buttonRegresar);
            this.Controls.Add(this.buttonCrearPublicacion);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxPublicacion);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormPublicacion";
            this.Load += new System.EventHandler(this.FrmPublicacion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxPublicacion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonCrearPublicacion;
        private System.Windows.Forms.Button buttonRegresar;
    }
}
namespace Reconnaissance
{
    partial class FrmDetect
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
            this.components = new System.ComponentModel.Container();
            this.btnRetour = new System.Windows.Forms.Button();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEntrainer = new System.Windows.Forms.Button();
            this.imageBox2 = new Emgu.CV.UI.ImageBox();
            this.btnDetection = new System.Windows.Forms.Button();
            this.imageBox1 = new Emgu.CV.UI.ImageBox();
            this.btnArret = new System.Windows.Forms.Button();
            this.btnDemarrer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRetour
            // 
            this.btnRetour.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetour.Location = new System.Drawing.Point(1057, 551);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(237, 33);
            this.btnRetour.TabIndex = 26;
            this.btnRetour.Text = "Retour a l\'ecran de demarrage";
            this.btnRetour.UseVisualStyleBackColor = true;
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            // 
            // txtNom
            // 
            this.txtNom.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNom.Location = new System.Drawing.Point(944, 440);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(377, 30);
            this.txtNom.TabIndex = 25;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(940, 405);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(259, 23);
            this.label1.TabIndex = 24;
            this.label1.Text = "Entrez le nom de la personne ";
            // 
            // btnEntrainer
            // 
            this.btnEntrainer.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrainer.Location = new System.Drawing.Point(1057, 480);
            this.btnEntrainer.Name = "btnEntrainer";
            this.btnEntrainer.Size = new System.Drawing.Size(176, 56);
            this.btnEntrainer.TabIndex = 23;
            this.btnEntrainer.Text = "Entrainer le model";
            this.btnEntrainer.UseVisualStyleBackColor = true;
            this.btnEntrainer.Click += new System.EventHandler(this.btnEntrainer_Click);
            // 
            // imageBox2
            // 
            this.imageBox2.Location = new System.Drawing.Point(951, 31);
            this.imageBox2.Name = "imageBox2";
            this.imageBox2.Size = new System.Drawing.Size(370, 325);
            this.imageBox2.TabIndex = 22;
            this.imageBox2.TabStop = false;
            // 
            // btnDetection
            // 
            this.btnDetection.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDetection.Location = new System.Drawing.Point(757, 236);
            this.btnDetection.Name = "btnDetection";
            this.btnDetection.Size = new System.Drawing.Size(131, 77);
            this.btnDetection.TabIndex = 21;
            this.btnDetection.Text = " 2Detection faciale";
            this.btnDetection.UseVisualStyleBackColor = true;
            this.btnDetection.Click += new System.EventHandler(this.btnDetection_Click);
            // 
            // imageBox1
            // 
            this.imageBox1.Location = new System.Drawing.Point(291, 31);
            this.imageBox1.Name = "imageBox1";
            this.imageBox1.Size = new System.Drawing.Size(370, 325);
            this.imageBox1.TabIndex = 20;
            this.imageBox1.TabStop = false;
            // 
            // btnArret
            // 
            this.btnArret.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnArret.Location = new System.Drawing.Point(420, 428);
            this.btnArret.Name = "btnArret";
            this.btnArret.Size = new System.Drawing.Size(156, 75);
            this.btnArret.TabIndex = 19;
            this.btnArret.Text = "Arreter la camera";
            this.btnArret.UseVisualStyleBackColor = true;
            this.btnArret.Click += new System.EventHandler(this.btnArret_Click);
            // 
            // btnDemarrer
            // 
            this.btnDemarrer.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDemarrer.Location = new System.Drawing.Point(125, 236);
            this.btnDemarrer.Name = "btnDemarrer";
            this.btnDemarrer.Size = new System.Drawing.Size(131, 56);
            this.btnDemarrer.TabIndex = 18;
            this.btnDemarrer.Text = "1Demarrer";
            this.btnDemarrer.UseVisualStyleBackColor = true;
            this.btnDemarrer.Click += new System.EventHandler(this.btnDemarrer_Click);
            // 
            // FrmDetect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1447, 614);
            this.Controls.Add(this.btnRetour);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnEntrainer);
            this.Controls.Add(this.imageBox2);
            this.Controls.Add(this.btnDetection);
            this.Controls.Add(this.imageBox1);
            this.Controls.Add(this.btnArret);
            this.Controls.Add(this.btnDemarrer);
            this.Name = "FrmDetect";
            this.Text = "FrmDetect";
            ((System.ComponentModel.ISupportInitialize)(this.imageBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnEntrainer;
        private Emgu.CV.UI.ImageBox imageBox2;
        private System.Windows.Forms.Button btnDetection;
        private Emgu.CV.UI.ImageBox imageBox1;
        private System.Windows.Forms.Button btnArret;
        private System.Windows.Forms.Button btnDemarrer;
    }
}
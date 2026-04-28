namespace AppNotas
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
            lbAlumnos = new ListBox();
            nameTB = new TextBox();
            lastNameTB = new TextBox();
            nota1NUD = new NumericUpDown();
            nota2NUD = new NumericUpDown();
            nota3NUD = new NumericUpDown();
            notaFinalTB = new TextBox();
            addBTN = new Button();
            updateBTN = new Button();
            deleteBTN = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            save = new Button();
            Open = new Button();
            fileRutaTB = new Label();
            ((System.ComponentModel.ISupportInitialize)nota1NUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nota2NUD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nota3NUD).BeginInit();
            SuspendLayout();
            // 
            // lbAlumnos
            // 
            lbAlumnos.FormattingEnabled = true;
            lbAlumnos.Location = new Point(24, 44);
            lbAlumnos.Name = "lbAlumnos";
            lbAlumnos.Size = new Size(530, 454);
            lbAlumnos.TabIndex = 0;
            lbAlumnos.SelectedIndexChanged += lbAlumnos_SelectedIndexChanged;
            // 
            // nameTB
            // 
            nameTB.Font = new Font("Segoe UI", 12F);
            nameTB.Location = new Point(771, 44);
            nameTB.Name = "nameTB";
            nameTB.Size = new Size(287, 39);
            nameTB.TabIndex = 1;
            // 
            // lastNameTB
            // 
            lastNameTB.Font = new Font("Segoe UI", 12F);
            lastNameTB.Location = new Point(771, 94);
            lastNameTB.Name = "lastNameTB";
            lastNameTB.Size = new Size(287, 39);
            lastNameTB.TabIndex = 2;
            // 
            // nota1NUD
            // 
            nota1NUD.Location = new Point(574, 190);
            nota1NUD.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nota1NUD.Name = "nota1NUD";
            nota1NUD.Size = new Size(180, 31);
            nota1NUD.TabIndex = 3;
            nota1NUD.ValueChanged += nota1NUD_ValueChanged;
            // 
            // nota2NUD
            // 
            nota2NUD.Location = new Point(782, 190);
            nota2NUD.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nota2NUD.Name = "nota2NUD";
            nota2NUD.Size = new Size(180, 31);
            nota2NUD.TabIndex = 4;
            nota2NUD.ValueChanged += nota2NUD_ValueChanged;
            // 
            // nota3NUD
            // 
            nota3NUD.Location = new Point(982, 190);
            nota3NUD.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nota3NUD.Name = "nota3NUD";
            nota3NUD.Size = new Size(180, 31);
            nota3NUD.TabIndex = 5;
            nota3NUD.ValueChanged += nota3NUD_ValueChanged;
            // 
            // notaFinalTB
            // 
            notaFinalTB.Location = new Point(843, 249);
            notaFinalTB.Name = "notaFinalTB";
            notaFinalTB.ReadOnly = true;
            notaFinalTB.Size = new Size(234, 31);
            notaFinalTB.TabIndex = 6;
            // 
            // addBTN
            // 
            addBTN.Location = new Point(583, 322);
            addBTN.Name = "addBTN";
            addBTN.Size = new Size(194, 47);
            addBTN.TabIndex = 7;
            addBTN.Text = "Agregar";
            addBTN.UseVisualStyleBackColor = true;
            addBTN.Click += addBTN_Click;
            // 
            // updateBTN
            // 
            updateBTN.Location = new Point(803, 322);
            updateBTN.Name = "updateBTN";
            updateBTN.Size = new Size(194, 47);
            updateBTN.TabIndex = 8;
            updateBTN.Text = "Modificar";
            updateBTN.UseVisualStyleBackColor = true;
            updateBTN.Click += updateBTN_Click;
            // 
            // deleteBTN
            // 
            deleteBTN.Location = new Point(1022, 322);
            deleteBTN.Name = "deleteBTN";
            deleteBTN.Size = new Size(194, 47);
            deleteBTN.TabIndex = 9;
            deleteBTN.Text = "Eliminar";
            deleteBTN.UseVisualStyleBackColor = true;
            deleteBTN.Click += deleteBTN_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(676, 53);
            label1.Name = "label1";
            label1.Size = new Size(78, 25);
            label1.TabIndex = 10;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(676, 103);
            label2.Name = "label2";
            label2.Size = new Size(86, 25);
            label2.TabIndex = 11;
            label2.Text = "Apellidos";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(574, 162);
            label3.Name = "label3";
            label3.Size = new Size(66, 25);
            label3.TabIndex = 12;
            label3.Text = "Nota 1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(782, 162);
            label4.Name = "label4";
            label4.Size = new Size(66, 25);
            label4.TabIndex = 13;
            label4.Text = "Nota 2";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(982, 162);
            label5.Name = "label5";
            label5.Size = new Size(66, 25);
            label5.TabIndex = 14;
            label5.Text = "Nota 3";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(714, 249);
            label6.Name = "label6";
            label6.Size = new Size(92, 25);
            label6.TabIndex = 15;
            label6.Text = "Nota Final";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // save
            // 
            save.Location = new Point(725, 410);
            save.Name = "save";
            save.Size = new Size(165, 52);
            save.TabIndex = 16;
            save.Text = "Guardar Lista";
            save.UseVisualStyleBackColor = true;
            save.Click += save_Click;
            // 
            // Open
            // 
            Open.Location = new Point(910, 410);
            Open.Name = "Open";
            Open.Size = new Size(165, 52);
            Open.TabIndex = 17;
            Open.Text = "Cargar Lista";
            Open.UseVisualStyleBackColor = true;
            Open.Click += Open_Click;
            // 
            // fileRutaTB
            // 
            fileRutaTB.AutoSize = true;
            fileRutaTB.Location = new Point(581, 496);
            fileRutaTB.Name = "fileRutaTB";
            fileRutaTB.Size = new Size(47, 25);
            fileRutaTB.TabIndex = 18;
            fileRutaTB.Text = "File: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1228, 554);
            Controls.Add(fileRutaTB);
            Controls.Add(Open);
            Controls.Add(save);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(deleteBTN);
            Controls.Add(updateBTN);
            Controls.Add(addBTN);
            Controls.Add(notaFinalTB);
            Controls.Add(nota3NUD);
            Controls.Add(nota2NUD);
            Controls.Add(nota1NUD);
            Controls.Add(lastNameTB);
            Controls.Add(nameTB);
            Controls.Add(lbAlumnos);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nota1NUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)nota2NUD).EndInit();
            ((System.ComponentModel.ISupportInitialize)nota3NUD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lbAlumnos;
        private TextBox nameTB;
        private TextBox lastNameTB;
        private NumericUpDown nota1NUD;
        private NumericUpDown nota2NUD;
        private NumericUpDown nota3NUD;
        private TextBox notaFinalTB;
        private Button addBTN;
        private Button updateBTN;
        private Button deleteBTN;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private Button save;
        private Button Open;
        private Label fileRutaTB;
    }
}

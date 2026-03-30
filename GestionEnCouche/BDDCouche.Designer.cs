namespace GestionEnCouche
{
    partial class BDDCouche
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
            dgvPersonne = new DataGridView();
            cID = new DataGridViewTextBoxColumn();
            cAffiche = new DataGridViewTextBoxColumn();
            btnAjouter = new Button();
            btnEditer = new Button();
            btnSupprimer = new Button();
            lblID = new Label();
            lblPrenom = new Label();
            lblNom = new Label();
            lblNaissance = new Label();
            dtpNaissance = new DateTimePicker();
            btnConfirmer = new Button();
            btnAnnuler = new Button();
            tbxID = new TextBox();
            tbxPrenom = new TextBox();
            tbxNom = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvPersonne).BeginInit();
            SuspendLayout();
            // 
            // dgvPersonne
            // 
            dgvPersonne.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonne.Columns.AddRange(new DataGridViewColumn[] { cID, cAffiche });
            dgvPersonne.Location = new Point(22, 26);
            dgvPersonne.Margin = new Padding(6, 6, 6, 6);
            dgvPersonne.Name = "dgvPersonne";
            dgvPersonne.RowHeadersWidth = 82;
            dgvPersonne.Size = new Size(1441, 474);
            dgvPersonne.TabIndex = 0;
            // 
            // cID
            // 
            cID.DataPropertyName = "ID";
            cID.HeaderText = "ID";
            cID.MinimumWidth = 10;
            cID.Name = "cID";
            cID.Visible = false;
            cID.Width = 200;
            // 
            // cAffiche
            // 
            cAffiche.DataPropertyName = "Afficher";
            cAffiche.HeaderText = "Prénom et Nom";
            cAffiche.MinimumWidth = 10;
            cAffiche.Name = "cAffiche";
            cAffiche.Width = 300;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(22, 512);
            btnAjouter.Margin = new Padding(6, 6, 6, 6);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(139, 49);
            btnAjouter.TabIndex = 1;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnEditer
            // 
            btnEditer.Location = new Point(630, 512);
            btnEditer.Margin = new Padding(6, 6, 6, 6);
            btnEditer.Name = "btnEditer";
            btnEditer.Size = new Size(139, 49);
            btnEditer.TabIndex = 2;
            btnEditer.Text = "Editer";
            btnEditer.UseMnemonic = false;
            btnEditer.UseVisualStyleBackColor = true;
            btnEditer.Click += btnEditer_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(1324, 512);
            btnSupprimer.Margin = new Padding(6, 6, 6, 6);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(139, 49);
            btnSupprimer.TabIndex = 3;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(22, 617);
            lblID.Margin = new Padding(6, 0, 6, 0);
            lblID.Name = "lblID";
            lblID.Size = new Size(37, 32);
            lblID.TabIndex = 4;
            lblID.Text = "ID";
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Location = new Point(360, 617);
            lblPrenom.Margin = new Padding(6, 0, 6, 0);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(97, 32);
            lblPrenom.TabIndex = 5;
            lblPrenom.Text = "Prenom";
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Location = new Point(722, 617);
            lblNom.Margin = new Padding(6, 0, 6, 0);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(67, 32);
            lblNom.TabIndex = 6;
            lblNom.Text = "Nom";
            // 
            // lblNaissance
            // 
            lblNaissance.AutoSize = true;
            lblNaissance.Location = new Point(1033, 617);
            lblNaissance.Margin = new Padding(6, 0, 6, 0);
            lblNaissance.Name = "lblNaissance";
            lblNaissance.Size = new Size(207, 32);
            lblNaissance.TabIndex = 7;
            lblNaissance.Text = "Date de naissance";
            // 
            // dtpNaissance
            // 
            dtpNaissance.Location = new Point(1033, 685);
            dtpNaissance.Margin = new Padding(6, 6, 6, 6);
            dtpNaissance.Name = "dtpNaissance";
            dtpNaissance.Size = new Size(368, 39);
            dtpNaissance.TabIndex = 8;
            // 
            // btnConfirmer
            // 
            btnConfirmer.Location = new Point(360, 838);
            btnConfirmer.Margin = new Padding(6, 6, 6, 6);
            btnConfirmer.Name = "btnConfirmer";
            btnConfirmer.Size = new Size(139, 49);
            btnConfirmer.TabIndex = 9;
            btnConfirmer.Text = "Confirmer";
            btnConfirmer.UseVisualStyleBackColor = true;
            btnConfirmer.Click += btnConfirmer_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(890, 838);
            btnAnnuler.Margin = new Padding(6, 6, 6, 6);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(139, 49);
            btnAnnuler.TabIndex = 10;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // tbxID
            // 
            tbxID.Location = new Point(22, 685);
            tbxID.Margin = new Padding(6, 6, 6, 6);
            tbxID.Name = "tbxID";
            tbxID.Size = new Size(182, 39);
            tbxID.TabIndex = 11;
            // 
            // tbxPrenom
            // 
            tbxPrenom.Location = new Point(360, 685);
            tbxPrenom.Margin = new Padding(6, 6, 6, 6);
            tbxPrenom.Name = "tbxPrenom";
            tbxPrenom.Size = new Size(231, 39);
            tbxPrenom.TabIndex = 12;
            // 
            // tbxNom
            // 
            tbxNom.Location = new Point(722, 685);
            tbxNom.Margin = new Padding(6, 6, 6, 6);
            tbxNom.Name = "tbxNom";
            tbxNom.Size = new Size(231, 39);
            tbxNom.TabIndex = 13;
            // 
            // BDDCouche
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1486, 960);
            Controls.Add(tbxNom);
            Controls.Add(tbxPrenom);
            Controls.Add(tbxID);
            Controls.Add(btnAnnuler);
            Controls.Add(btnConfirmer);
            Controls.Add(dtpNaissance);
            Controls.Add(lblNaissance);
            Controls.Add(lblNom);
            Controls.Add(lblPrenom);
            Controls.Add(lblID);
            Controls.Add(btnSupprimer);
            Controls.Add(btnEditer);
            Controls.Add(btnAjouter);
            Controls.Add(dgvPersonne);
            Margin = new Padding(6, 6, 6, 6);
            Name = "BDDCouche";
            Text = "Form1";
            Load += BDDCouche_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPersonne).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPersonne;
        private Button btnAjouter;
        private Button btnEditer;
        private Button btnSupprimer;
        private Label lblID;
        private Label lblPrenom;
        private Label lblNom;
        private Label lblNaissance;
        private DateTimePicker dtpNaissance;
        private Button btnConfirmer;
        private Button btnAnnuler;
        private DataGridViewTextBoxColumn cID;
        private DataGridViewTextBoxColumn cAffiche;
        private TextBox tbxID;
        private TextBox tbxPrenom;
        private TextBox tbxNom;
    }
}

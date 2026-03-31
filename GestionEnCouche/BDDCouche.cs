using System.Drawing;
using System.Configuration;
using Microsoft.VisualBasic;
using System.Data;
using System.Windows.Forms;

namespace GestionEnCouche
{
    public partial class BDDCouche : Form
    {

        #region members
        private G_Personne _service;
        private DataTable dtPersonnne;
        private BindingSource bsPersonne;


        //
        private enum ModeEdition
        {
            Aucun,
            Ajout,
            Edition
        }

        private ModeEdition _mode;

        #endregion

        public BDDCouche()
        {
            InitializeComponent();

        }
        private void BDDCouche_Load(object sender, EventArgs e)
        {
            //Ajout de la connexion à la DB
            _service = new G_Personne(Properties.Settings.Default.maConnexion);
            //Génération du dataSet
            RemplirDGV();
            //Gestion des boutons
            ModeEdition _mode = ModeEdition.Aucun;
            ActiverBoutonPrincipal(_mode);
            

        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            
            // Reset Champs
            tbxID.Text = "";
            tbxNom.Text = "";
            tbxPrenom.Text = "";
            dtpNaissance.Value = DateTime.Today;

            // Gestion des boutons
            _mode = ModeEdition.Ajout;
            ActiverBoutonPrincipal(_mode);


        }

        private void btnEditer_Click(object sender, EventArgs e)
        {
             
            C_Personne Personne = _service.LirePersonne_ID((int)dgvPersonne.CurrentRow.Cells[0].Value);
            tbxID.Text = Personne.ID.ToString();
            tbxNom.Text = Personne.nom.ToString();
            tbxPrenom.Text = Personne.prenom.ToString();

            // Gestion des boutons
            _mode = ModeEdition.Edition;
            ActiverBoutonPrincipal(_mode);

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int id = (int)dgvPersonne.CurrentRow.Cells[0].Value;
            _service.SupprimerPersonne(id);
            RemplirDGV();

        }

        private void btnConfirmer_Click(object sender, EventArgs e)
        {
            try
            {
                switch (_mode)
                {
                    case ModeEdition.Ajout:
                        _service.AjouterPersonne(
                            tbxNom.Text,
                            tbxPrenom.Text,
                            dtpNaissance.Value
                        );
                        break;

                    case ModeEdition.Edition:
                        _service.ModifierPersonne(
                            int.Parse(tbxID.Text),
                            tbxNom.Text,
                            tbxPrenom.Text,
                            dtpNaissance.Value
                        );
                        break;

                    default:
                        return;
                }

                RemplirDGV();
                
                _mode = ModeEdition.Aucun;
                ActiverBoutonPrincipal(_mode);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            _mode = ModeEdition.Aucun;
            ActiverBoutonPrincipal(_mode);
        }



        private void ActiverBoutonPrincipal(ModeEdition _mode)
        {
            if (_mode == ModeEdition.Aucun)
            {
                btnAjouter.Enabled = true;
                btnEditer.Enabled = true;
                btnSupprimer.Enabled = true;
                btnConfirmer.Enabled = false;
                btnAnnuler.Enabled = false;
                tbxID.Enabled = false;
                tbxPrenom.Enabled = false;
                tbxNom.Enabled = false;
                dtpNaissance.Enabled = false;
            }
            else if (_mode == ModeEdition.Ajout)
            {
                btnAjouter.Enabled = false;
                btnEditer.Enabled = false;
                btnSupprimer.Enabled = false;
                btnConfirmer.Enabled = true;
                btnAnnuler.Enabled = true;
                tbxID.Enabled = false;
                tbxPrenom.Enabled = true;
                tbxNom.Enabled = true;
                dtpNaissance.Enabled = true;
            }
            else if (_mode == ModeEdition.Edition)
            {
                btnAjouter.Enabled = false;
                btnEditer.Enabled = false;
                btnSupprimer.Enabled = false;
                btnConfirmer.Enabled = true;
                btnAnnuler.Enabled = true;
                tbxID.Enabled = false;
                tbxPrenom.Enabled = true;
                tbxNom.Enabled = true;
                dtpNaissance.Enabled = true;
            }
            


        }

        private void RemplirDGV()
        {
            //Peupler la dataTable
            dtPersonnne = new DataTable();
            dtPersonnne.Columns.Add(new DataColumn("ID", System.Type.GetType("System.Int32")));
            dtPersonnne.Columns.Add(new DataColumn("Afficher"));
            List <C_Personne> ltmp = _service.LirePersonnes();
            foreach (C_Personne person in ltmp)
            {
                dtPersonnne.Rows.Add(person.ID, person.prenom + " " + person.nom);
            }
            //Lier les données de la DataTable avec une binding source
            bsPersonne = new BindingSource();
            bsPersonne.DataSource = dtPersonnne;

            //Lier le DataGridView créé dans l'interface à la binding source
            dgvPersonne.DataSource = bsPersonne;


        }
    }
}


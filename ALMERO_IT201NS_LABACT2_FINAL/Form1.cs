using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using QRCoder;
using System.IO;
namespace ALMERO_IT201NS_LABACT2_FINAL
{
    public partial class frmLostFounde : Form
    {
        MySqlConnection conne = new MySqlConnection("server=localhost;database=db_lost_founde;uid=root;pwd=qw3rty!;"
);
        public frmLostFounde()
        {
            InitializeComponent();
        }
        private void GenerateItemCodee()
        {
            Random rnd = new Random();

            txtItemCodee.Text =
                "ITEM-" + rnd.Next(1000, 9999);
        }
        private void LoadRecordse()
        {
            conne.Open();

            string querye = "SELECT * FROM LostItems";

            MySqlDataAdapter adpe =
                new MySqlDataAdapter(querye, conne);
            DataTable dte = new DataTable();
            adpe.Fill(dte);

            dgvLostItemse.DataSource = dte;

            conne.Close();
        }
        private void frmLostFounde_Load(object sender, EventArgs e)
        {
            GenerateItemCodee();
            LoadRecordse();
        }

        private void btnAdde_Click(object sender, EventArgs e)
        {
            try
            {
                conne.Open();

                string querye = "INSERT INTO LostItems " +
                    "(ItemCode, ItemName, Description, LocationFound, DateReported, Status, QRCodeData) " +
                    "VALUES (@ItemCode, @ItemName, @Description, @LocationFound, @DateReported, @Status, @QRCodeData)";

                MySqlCommand cmde = new MySqlCommand(querye, conne);

                cmde.Parameters.AddWithValue("@ItemCode", txtItemCodee.Text);
                cmde.Parameters.AddWithValue("@ItemName", txtItemNamee.Text);
                cmde.Parameters.AddWithValue("@Description", txtDescriptione.Text);
                cmde.Parameters.AddWithValue("@LocationFound", txtLocationFounde.Text);
                cmde.Parameters.AddWithValue("@DateReported", dtpDateReportede.Value);
                cmde.Parameters.AddWithValue("@Status", cboStatuse.Text);
                cmde.Parameters.AddWithValue("@QRCodeData", txtItemCodee.Text);

                cmde.ExecuteNonQuery();
                MessageBox.Show("Record Added Successfully");
                conne.Close();
                LoadRecordse();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLoade_Click(object sender, EventArgs e)
        {
            conne.Open();
            string querye = "SELECT * FROM LostItems";

            MySqlDataAdapter adpe = new MySqlDataAdapter(querye, conne);

            DataTable dte = new DataTable();

            adpe.Fill(dte);
            dgvLostItemse.DataSource = dte;
            conne.Close();
        }

        private void btnGenerateQRe_Click(object sender, EventArgs e)
        {
            QRCodeGenerator qre = new QRCodeGenerator();
            QRCodeData datae = qre.CreateQrCode(
                txtItemCodee.Text,
                QRCodeGenerator.ECCLevel.Q
            );

            QRCode qrcodee = new QRCode(datae);

            Bitmap qrimagee = qrcodee.GetGraphic(5);
            picQRCodde.Image = qrimagee;
        }

        private void btnSaveQRe_Click(object sender, EventArgs e)
        {
            SaveFileDialog savee = new SaveFileDialog();

            savee.Filter = "PNG Image|*.png";
            if (savee.ShowDialog() == DialogResult.OK)
            {
                picQRCodde.Image.Save(savee.FileName);

                MessageBox.Show("QR Saved");
            }
        }

        private void btnDeletee_Click(object sender, EventArgs e)
        {
            conne.Open();
            string querye = "DELETE FROM LostItems WHERE ItemCode=@ItemCode";
            MySqlCommand cmde = new MySqlCommand(querye, conne);

            cmde.Parameters.AddWithValue("@ItemCode", txtItemCodee.Text);
            cmde.ExecuteNonQuery();
            conne.Close();
            MessageBox.Show("Deleted Successfully");

            LoadRecordse();
        }

        private void btnUpdatee_Click(object sender, EventArgs e)
        {
            conne.Open();

            string querye = "UPDATE LostItems SET " +
                "ItemName=@ItemName, " +
                "Description=@Description, " +
                "LocationFound=@LocationFound, " +
                "DateReported=@DateReported, " +
                "Status=@Status " +
                "WHERE ItemCode=@ItemCode";

            MySqlCommand cmde = new MySqlCommand(querye, conne);
            cmde.Parameters.AddWithValue("@ItemCode", txtItemCodee.Text);
            cmde.Parameters.AddWithValue("@ItemName", txtItemNamee.Text);
            cmde.Parameters.AddWithValue("@Description", txtDescriptione.Text);
            cmde.Parameters.AddWithValue("@LocationFound", txtLocationFounde.Text);
            cmde.Parameters.AddWithValue("@DateReported", dtpDateReportede.Value);
            cmde.Parameters.AddWithValue("@Status", cboStatuse.Text);
            cmde.ExecuteNonQuery();
            conne.Close();

            MessageBox.Show("Updated Successfully");

            LoadRecordse();

        }

        private void dgvLostItemse_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtItemCodee.Text =
        dgvLostItemse.CurrentRow.Cells[1].Value.ToString();

            txtItemNamee.Text =
                dgvLostItemse.CurrentRow.Cells[2].Value.ToString();

            txtDescriptione.Text =
                dgvLostItemse.CurrentRow.Cells[3].Value.ToString();

            txtLocationFounde.Text =
                dgvLostItemse.CurrentRow.Cells[4].Value.ToString();

            cboStatuse.Text =
                dgvLostItemse.CurrentRow.Cells[6].Value.ToString();
        }
    }
}

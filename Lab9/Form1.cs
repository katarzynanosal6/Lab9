namespace Lab9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DatabaseManager db = new DatabaseManager();
            db.InitializeDatabase();
        }

        private void btnZapisz_Click(object sender, EventArgs e)
        {
            DatabaseManager db = new DatabaseManager();
            db.WriteData(
                dtpDataZlozenia.Text, txtNumerAlbumu.Text, txtNazwiskoImie.Text,
                cmbSemestr.Text, txtRok.Text, txtKierunek.Text, cmbStopien.Text,
                txtPrzedmiot.Text, txtPunkty.Text, txtProwadzacy.Text,
                txtUzasadnienie.Text, dtpDataPodpisu.Text,
                cmbDecyzja.Text, txtSkladKomisji.Text, dtpDataDecyzji.Text
            );
        }

        private void btnOdczytaj_Click(object sender, EventArgs e)
        {
            DatabaseManager db = new DatabaseManager();
            db.ReadData();
        }
    }
}

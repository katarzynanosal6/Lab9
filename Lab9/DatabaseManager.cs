using System;
using System.Data.SQLite;

public class DatabaseManager
{
    private string connectionString = @"Data Source=WnioskiKomisyjne.db;Version=3;";

    public void InitializeDatabase()
    {
        using SQLiteConnection connection = new SQLiteConnection(connectionString);
        string query = @"CREATE TABLE IF NOT EXISTS Wnioski (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                DataZlozenia TEXT, NumerAlbumu TEXT, NazwiskoImie TEXT,
                                Semestr TEXT, Rok TEXT, Kierunek TEXT, Stopien TEXT,
                                Przedmiot TEXT, Punkty TEXT, Prowadzacy TEXT,
                                Uzasadnienie TEXT, DataPodpisuStudenta TEXT,
                                Decyzja TEXT, SkladKomisji TEXT, DataDecyzji TEXT
                            )";
        SQLiteCommand command = new SQLiteCommand(query, connection);
        try
        {
            connection.Open();
            command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            System.Windows.Forms.MessageBox.Show("Błąd inicjalizacji: " + ex.Message);
        }
    }

    public void ReadData()
    {
        using (SQLiteConnection connection = new SQLiteConnection(connectionString))
        {
            string query = "SELECT * FROM Wnioski";
            SQLiteCommand command = new SQLiteCommand(query, connection);
            try
            {
                connection.Open();
                SQLiteDataReader reader = command.ExecuteReader();
                string result = "Zapisane wnioski:\n\n";
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string nazwisko = reader.GetString(3);
                    string przedmiot = reader.GetString(8);
                    result += $"ID: {id} | Student: {nazwisko} | Przedmiot: {przedmiot}\n";
                }
                reader.Close();
                System.Windows.Forms.MessageBox.Show(result, "Dane z bazy");
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Błąd odczytu: " + ex.Message);
            }
        }
    }

    public void WriteData(
        string dataZlozenia, string numerAlbumu, string nazwiskoImie,
        string semestr, string rok, string kierunek, string stopien,
        string przedmiot, string punkty, string prowadzacy,
        string uzasadnienie, string dataPodpisuStudenta,
        string decyzja, string skladKomisji, string dataDecyzji)
    {
        using (SQLiteConnection connection = new SQLiteConnection(connectionString))
        {
            string query = @"INSERT INTO Wnioski (
                                DataZlozenia, NumerAlbumu, NazwiskoImie, Semestr, Rok, 
                                Kierunek, Stopien, Przedmiot, Punkty, Prowadzacy, 
                                Uzasadnienie, DataPodpisuStudenta, Decyzja, SkladKomisji, DataDecyzji
                             ) VALUES (
                                @DataZlozenia, @NumerAlbumu, @NazwiskoImie, @Semestr, @Rok, 
                                @Kierunek, @Stopien, @Przedmiot, @Punkty, @Prowadzacy, 
                                @Uzasadnienie, @DataPodpisuStudenta, @Decyzja, @SkladKomisji, @DataDecyzji
                             )";
            SQLiteCommand command = new SQLiteCommand(query, connection);

            command.Parameters.AddWithValue("@DataZlozenia", dataZlozenia);
            command.Parameters.AddWithValue("@NumerAlbumu", numerAlbumu);
            command.Parameters.AddWithValue("@NazwiskoImie", nazwiskoImie);
            command.Parameters.AddWithValue("@Semestr", semestr);
            command.Parameters.AddWithValue("@Rok", rok);
            command.Parameters.AddWithValue("@Kierunek", kierunek);
            command.Parameters.AddWithValue("@Stopien", stopien);
            command.Parameters.AddWithValue("@Przedmiot", przedmiot);
            command.Parameters.AddWithValue("@Punkty", punkty);
            command.Parameters.AddWithValue("@Prowadzacy", prowadzacy);
            command.Parameters.AddWithValue("@Uzasadnienie", uzasadnienie);
            command.Parameters.AddWithValue("@DataPodpisuStudenta", dataPodpisuStudenta);
            command.Parameters.AddWithValue("@Decyzja", decyzja);
            command.Parameters.AddWithValue("@SkladKomisji", skladKomisji);
            command.Parameters.AddWithValue("@DataDecyzji", dataDecyzji);

            try
            {
                connection.Open();
                command.ExecuteNonQuery();
                System.Windows.Forms.MessageBox.Show("Pomyślnie zapisano wniosek do bazy!", "Sukces");
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Błąd zapisu: " + ex.Message);
            }
        }
    }
}
using SingletonPattern_DLL;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace Lab3
{
    public partial class Form1 : Form
    {
        dbManager db;
        Logger logger;
        DocumentSaver documentSaver;

        public Form1()
        {
            InitializeComponent();
            db = dbManager.getInstance();
            logger = Logger.GetInstance();
            documentSaver = DocumentSaver.GetInstance();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            db.Connect();
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            LoadTicketsByDate(dateTimePicker1.Value);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            LoadTicketsByDate(dateTimePicker1.Value);
        }

        private void LoadTicketsByDate(DateTime selectedDate)
        {
            try
            {
                string formattedDate = selectedDate.ToString("yyyy-MM-dd");

                string query = $@"
                    SELECT 
                        t.ticket_id AS 'ID квитка',
                        tr.train_number AS 'Потяг',
                        tr.route_name AS 'Маршрут',
                        cs.carriage_number AS 'Вагон',
                        cs.carriage_class AS 'Клас',
                        cs.seat_num AS 'Місце',
                        p.full_name AS 'Пасажир',
                        t.final_price AS 'Ціна (грн)',
                        t.payment_method AS 'Оплата',
                        TIME(t.purchase_datetime) AS 'Час покупки'
                    FROM sold_train_tickets t
                    JOIN trips tp ON t.trip_id = tp.trip_id
                    JOIN trains tr ON tp.train_id = tr.train_id
                    JOIN carriage_seats cs ON t.seat_id = cs.seat_id
                    JOIN passengers p ON t.passenger_id = p.passenger_id
                    WHERE DATE(t.purchase_datetime) = '{formattedDate}'
                    ORDER BY t.purchase_datetime ASC;";

                DataTable table = db.ExecuteSelect(query);
                dataGridView1.DataSource = table;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                richTextBox1.Text = documentSaver.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження даних: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog1.Title = "Відкрити файл логів";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Зчитуємо обраний файл і записуємо його в Singleton DocumentSaver
                    documentSaver.Text = File.ReadAllText(openFileDialog1.FileName);
                    richTextBox1.Text = documentSaver.Text;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка відкриття файлу: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                sfd.FileName = "Logs.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        documentSaver.Text = richTextBox1.Text;
                        File.WriteAllText(sfd.FileName, documentSaver.Text);

                        // Також зберігаємо у стандартний файл самого Singleton-класу
                        documentSaver.SaveDocument();

                        MessageBox.Show("Логи успішно збережено!", "Збереження", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка збереження файлу: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
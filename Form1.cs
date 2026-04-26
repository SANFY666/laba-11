using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb; // для роботи з базами даних Access
using System.IO;         // для роботи з файлами та папками

namespace laba_11
{
    public partial class Form1 : Form
    {
        // підключення до бази даних
        string connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=VideoDB.mdb";
        OleDbConnection myConnection;

        // шлях до папки з постерами
        string imgFolder = Application.StartupPath + "\\Images\\";

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            pictureBoxPoster.Click += pictureBoxPoster_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        // завантаження форми 
        private void Form1_Load(object sender, EventArgs e)
        {
            myConnection = new OleDbConnection(connString);

            // якщо Images немає то само створює її
            if (Directory.Exists(imgFolder) == false)
            {
                Directory.CreateDirectory(imgFolder);
            }

            // заванта даних при запуску
            LoadGenres();
            LoadMovies();
        }

        //переклад назв із бази даних
        private void FormatGrid()
        {
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["MovieID"].Visible = false;
                dataGridView1.Columns["PosterImg"].Visible = false;
                dataGridView1.Columns["Title"].HeaderText = "Назва";
                dataGridView1.Columns["Director"].HeaderText = "Режисер";
                dataGridView1.Columns["ReleaseYear"].HeaderText = "Рік";
                dataGridView1.Columns["GenresName"].HeaderText = "Жанр";
            }
        }

        //завантаження жанрів
        private void LoadGenres()
        {
            try
            {
                myConnection.Open();
                string query = "SELECT GenreID, GenresName FROM Genres";
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, myConnection);

                // дані для списку додавання фільмів
                DataTable dtAdd = new DataTable();
                adapter.Fill(dtAdd);
                cmbGenre.DataSource = dtAdd;
                cmbGenre.DisplayMember = "GenresName";
                cmbGenre.ValueMember = "GenreID";

                // копія даних для списку пошуку
                DataTable dtSearch = new DataTable();
                adapter.Fill(dtSearch);
                cmbSearchGenre.DataSource = dtSearch;
                cmbSearchGenre.DisplayMember = "GenresName";
                cmbSearchGenre.ValueMember = "GenreID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження жанрів: " + ex.Message);
            }
            finally
            {
                myConnection.Close();
            }
        }

        // завантаження списку фільмів
        private void LoadMovies()
        {
            try
            {
                myConnection.Open();

                string query = "SELECT Movies.MovieID, Movies.Title, Movies.Director, Movies.ReleaseYear, Genres.GenresName, Movies.PosterImg " +
                               "FROM Movies INNER JOIN Genres ON Movies.GenreID = Genres.GenreID";

                OleDbDataAdapter adapter = new OleDbDataAdapter(query, myConnection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt;

                // назви колонок українською
                FormatGrid(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження фільмів: " + ex.Message);
            }
            finally
            {
                myConnection.Close();
            }
        }

        // завантаження постера фільму при кліку на PictureBox
        private void pictureBoxPoster_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Вибери постер фільму";
            openFileDialog1.Filter = "Фотографії|*.jpg;*.jpeg;*.png|Всі файли|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string safeName = openFileDialog1.SafeFileName; // збереження у форматі image.jpg
                string destPath = imgFolder + safeName;         // повний шлях

                try
                {
                    // копіювання файлу в папку Images
                    File.Copy(openFileDialog1.FileName, destPath, true);

                    // відображення картинки на формі
                    pictureBoxPoster.Image = Image.FromFile(destPath);

                    // запис назви файлу в прихований TextBox для бази даних
                    txtPosterName.Text = safeName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка копіювання фото: " + ex.Message);
                }
            }
        }

        // додавання фільму в базу даних
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                myConnection.Open();
                string query = "INSERT INTO Movies (Title, Director, ReleaseYear, GenreID, PosterImg) VALUES (?, ?, ?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(query, myConnection);

                cmd.Parameters.AddWithValue("?", txtTitle.Text);
                cmd.Parameters.AddWithValue("?", txtDirector.Text);
                cmd.Parameters.AddWithValue("?", txtYear.Text);
                cmd.Parameters.AddWithValue("?", cmbGenre.SelectedValue);
                cmd.Parameters.AddWithValue("?", txtPosterName.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Фільм успішно додано!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при додаванні: " + ex.Message);
            }
            finally
            {
                myConnection.Close();
                LoadMovies(); 
            }
        }

        // пошук по назві фільму
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                myConnection.Open();
                string query = "SELECT Movies.MovieID, Movies.Title, Movies.Director, Movies.ReleaseYear, Genres.GenresName, Movies.PosterImg " +
                               "FROM Movies INNER JOIN Genres ON Movies.GenreID = Genres.GenreID " +
                               "WHERE Movies.Title LIKE '%" + txtSearch.Text + "%'";

                OleDbDataAdapter adapter = new OleDbDataAdapter(query, myConnection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                FormatGrid(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка пошуку: " + ex.Message);
            }
            finally
            {
                myConnection.Close();
            }
        }

        // фільми одного жанру
        private void btnReport_Click(object sender, EventArgs e)
        {
            try
            {
                myConnection.Open();
                string query = "SELECT Movies.MovieID, Movies.Title, Movies.Director, Movies.ReleaseYear, Genres.GenresName, Movies.PosterImg " +
                               "FROM Movies INNER JOIN Genres ON Movies.GenreID = Genres.GenreID " +
                               "WHERE Movies.GenreID = ?";
                OleDbCommand cmd = new OleDbCommand(query, myConnection);
                cmd.Parameters.AddWithValue("?", cmbSearchGenre.SelectedValue);

                OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка звіту: " + ex.Message);
            }
            finally
            {
                myConnection.Close();
            }
        }

        //при кліці на колонку появляється фото
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // заповнення текстових полів даними з клітинки
                txtTitle.Text = row.Cells["Title"].Value.ToString();
                txtDirector.Text = row.Cells["Director"].Value.ToString();
                txtYear.Text = row.Cells["ReleaseYear"].Value.ToString();
                cmbGenre.Text = row.Cells["GenresName"].Value.ToString();

                string imgName = row.Cells["PosterImg"].Value.ToString();
                string fullImgPath = imgFolder + imgName;

                if (imgName != "" && File.Exists(fullImgPath))
                {
                    pictureBoxPoster.Image = Image.FromFile(fullImgPath);
                    txtPosterName.Text = imgName;
                }
                else
                {
                    pictureBoxPoster.Image = null;
                    txtPosterName.Text = "";
                }
            }
        }

        //видалення фільму
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("вибери фільм для видалення");
                return;
            }

            // захист випадкового видалення
            DialogResult result = MessageBox.Show("Ти точно хочеш видалити цей фільм?", "Видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string selectedMovieID = dataGridView1.CurrentRow.Cells["MovieID"].Value.ToString();

                    myConnection.Open();

                    // видалення фільму по ID
                    string query = "DELETE FROM Movies WHERE MovieID = ?";
                    OleDbCommand cmd = new OleDbCommand(query, myConnection);
                    cmd.Parameters.AddWithValue("?", selectedMovieID);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Фільм успішно видалено!");

                    txtTitle.Text = "";
                    txtDirector.Text = "";
                    txtYear.Text = "";
                    txtPosterName.Text = "";
                    pictureBoxPoster.Image = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка при видаленні: " + ex.Message);
                }
                finally
                {
                    myConnection.Close();
                    LoadMovies();
                }
            }
        }

        //пошук фільмів після конкретного року
        private void btnYearSearch_Click(object sender, EventArgs e)
        {
            if (txtSearchYear.Text == "")
            {
                MessageBox.Show("напиши рік для пошуку");
                return;
            }

            try
            {
                myConnection.Open();

                string query = "SELECT Movies.MovieID, Movies.Title, Movies.Director, Movies.ReleaseYear, Genres.GenresName, Movies.PosterImg " +
                               "FROM Movies INNER JOIN Genres ON Movies.GenreID = Genres.GenreID " +
                               "WHERE Movies.ReleaseYear > ? " +
                               "ORDER BY Movies.ReleaseYear DESC";

                OleDbCommand cmd = new OleDbCommand(query, myConnection);
                cmd.Parameters.AddWithValue("?", Convert.ToInt32(txtSearchYear.Text));

                OleDbDataAdapter adapter = new OleDbDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                FormatGrid(); 
            }
            catch (FormatException)
            {
                MessageBox.Show("Рік має бути введений цифрами!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка другого звіту: " + ex.Message);
            }
            finally
            {
                myConnection.Close();
            }
        }
    }
}

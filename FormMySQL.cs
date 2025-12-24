using System;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

using System.Data;
using Microsoft.Data.SqlClient;
using System.Diagnostics.CodeAnalysis;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.Data.Sql;
using System.Text;


namespace WinFormProject
{
    public partial class FormMySQL : Form

    {
        private readonly FormControls _formControls;
        private readonly ReadDataControls _readDataControls;
        public FormMySQL()
        {
            InitializeComponent();
            var connectionString = ConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString;
            _formControls = new FormControls(connectionString);
            _formControls.AddToForm(this);
            _readDataControls = new ReadDataControls(connectionString);
            _readDataControls.AddToFormSecond(this);

        }
        
        
    }
    
    public class FormControls
    {
        private string _connectionString;

        private Label _idLabel = new Label();

        private TextBox _idTB = new TextBox();

        private Label _nameOfPersonLabel = new Label();

        private TextBox _nameOfPersonTB = new TextBox();

        private Label _emailOfPersonLabel = new Label();

        private TextBox _emailOfPersonTB = new TextBox();

        private Button _insertDataButton = new Button();
        public Control[] ArrayControls => new Control[]
        {   
            _idTB,
            _idLabel,
            _nameOfPersonLabel,
            _nameOfPersonTB,
            _emailOfPersonLabel,
            _emailOfPersonTB,
            _insertDataButton
        };
        public void AddToForm(Form form)
        {
            // Настройка полей ввода и меток
            _idLabel.AutoSize = true;
            _idLabel.Location = new Point(10, 10); // Координата X,Y на форме
            form.Controls.Add(_idLabel);

            _idTB.Location = new Point(80, 10);
            form.Controls.Add(_idTB);

            _nameOfPersonLabel.AutoSize = true;
            _nameOfPersonLabel.Location = new Point(10, 40);
            form.Controls.Add(_nameOfPersonLabel);

            _nameOfPersonTB.Location = new Point(80, 40);
            form.Controls.Add(_nameOfPersonTB);

            _emailOfPersonLabel.AutoSize = true;
            _emailOfPersonLabel.Location = new Point(10, 70);
            form.Controls.Add(_emailOfPersonLabel);

            _emailOfPersonTB.Location = new Point(80, 70);
            form.Controls.Add(_emailOfPersonTB);

            // Кнопка вставки данных
            _insertDataButton.Text = "Сохранить";
            _insertDataButton.Location = new Point(10, 100);
            form.Controls.Add(_insertDataButton);
        }

        public FormControls(string connectionString)
        {
            
            _idLabel = new Label() { Text = "ID:" };     
            _nameOfPersonLabel = new Label() { Text = "Имя:" };
            _emailOfPersonLabel = new Label() { Text = "E-mail:" };

            _connectionString = connectionString;
            _insertDataButton.Click += InsertData;
        }
        private void InsertData(object sender, EventArgs eventArgs)
        {
            using (SqlConnection sqlConnection = new SqlConnection (_connectionString))
            {
                sqlConnection.Open();

                string sqlRequest = @"
                USE CDATABASE;
                INSERT INTO CTABLE (Id, Name, Email)
                VALUES (@Id, @Name, @Email)";

                using (SqlCommand sqlCommand = new SqlCommand(sqlRequest, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@Id", Convert.ToInt32(_idTB.Text));
                    sqlCommand.Parameters.AddWithValue("@Name", _nameOfPersonTB.Text);
                    sqlCommand.Parameters.AddWithValue("@Email", _emailOfPersonTB.Text);
                    
                    int rowsAffected = sqlCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Данные успешно сохранены в БД",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _nameOfPersonTB.Clear();
                        _emailOfPersonTB.Clear();
                    }
                }
            }
        }


    }
    public class ReadDataControls
    {
        private string _connectionString;

        private Label _dataLabel = new Label();

        private Button _loadDataButton = new Button();

        public Control[] ArrayControls => new Control[]
        {
            _dataLabel,
            _loadDataButton
        };

        public ReadDataControls(string connectionString)
        {
            _connectionString = connectionString;
            _loadDataButton.Click += LoadData;
        }
        public void AddToFormSecond(Form form)
        {
            _dataLabel.Size = new Size(700,700);
            _dataLabel.Location = new Point(700,0);

            _loadDataButton.Size = new Size(100,30);
            _loadDataButton.Location = new Point(700,800);
            
            form.Controls.Add(_dataLabel);
            form.Controls.Add(_loadDataButton);
        }
        private void LoadData(object sender,EventArgs eventArgs)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                sqlConnection.Open();

                string sqlRequest= @"
                    USE CDATABASE
                    SELECT Id, Name, Email FROM CTABLE";
                
                using (SqlCommand sqlCommand = new SqlCommand(sqlRequest, sqlConnection))
                {
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        StringBuilder sb = new StringBuilder();

                        while (reader.Read())
                        {
                            for (int i = 0; i< reader.FieldCount; i++)
                            {
                                sb.Append(reader[i]);
                                if (i < reader.FieldCount - 1)
                                    sb.Append(" | ");
                                
                            }
                            sb.AppendLine();
                        }
                        _dataLabel.Text = sb.ToString();
                        
                    }
                }
            }
        }

    }
    
    
    

    
    

}

      

        
        


        

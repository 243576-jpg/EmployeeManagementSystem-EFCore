using Microsoft.EntityFrameworkCore;
using System.Windows.Forms;
namespace employe_registration
{
    public partial class Form1 : Form
    {
        public Form1()

        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Employeecontext db = new Employeecontext();
            EMPLOYEE emp = new EMPLOYEE()
            {
                EmpID = int.Parse(textBox1.Text),
                EmpName = textBox2.Text,
                fatherName = textBox3.Text,
                CNIC = textBox4.Text,
                designation = comboBox1.Text,
                salary = int.Parse(textBox5.Text),
                DateTime = dateTimePicker1.Value

            };
            db.Employees.Add(emp);
            db.SaveChanges();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Employeecontext db = new Employeecontext();
            EMPLOYEE emp = new EMPLOYEE()
            {
                EmpID = int.Parse(textBox1.Text),
                EmpName = textBox2.Text,
                fatherName = textBox3.Text,
                CNIC = textBox4.Text,
                designation = comboBox1.Text,
                salary = int.Parse(textBox5.Text),
                DateTime = dateTimePicker1.Value

            };
            db.Employees.Update(emp);
            db.SaveChanges();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Employeecontext db = new Employeecontext();
            EMPLOYEE emp = new EMPLOYEE()
            {
                EmpID = int.Parse(textBox1.Text),


            };
            db.Employees.Remove(emp);
            db.SaveChanges();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Employeecontext db = new Employeecontext();
            dataGridView1.DataSource = db.Employees.ToList();
        }

        // Add the following field declarations to the Form1 class to fix CS0103 errors.
        // These fields represent the controls referenced in your event handlers.

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private ComboBox comboBox1;
        private TextBox textBox5;
        private DateTimePicker dateTimePicker1;
        private DataGridView dataGridView1;

        // Add this method to your Form1 class to fix CS0103: The name 'InitializeComponent' does not exist in the current context
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            textBox9 = new TextBox();
            textBox10 = new TextBox();
            textBox11 = new TextBox();
            dateTimePicker2 = new DateTimePicker();
            comboBox2 = new ComboBox();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 22);
            label1.Name = "label1";
            label1.Size = new Size(113, 25);
            label1.TabIndex = 0;
            label1.Text = "Employee ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 63);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 1;
            label2.Text = "Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 107);
            label3.Name = "label3";
            label3.Size = new Size(112, 25);
            label3.TabIndex = 2;
            label3.Text = "Father Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 155);
            label4.Name = "label4";
            label4.Size = new Size(52, 25);
            label4.TabIndex = 3;
            label4.Text = "CNIC";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 197);
            label5.Name = "label5";
            label5.Size = new Size(107, 25);
            label5.TabIndex = 4;
            label5.Text = "Designation";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 239);
            label6.Name = "label6";
            label6.Size = new Size(59, 25);
            label6.TabIndex = 5;
            label6.Text = "Salary";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(13, 285);
            label7.Name = "label7";
            label7.Size = new Size(107, 25);
            label7.TabIndex = 6;
            label7.Text = "Department";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(14, 335);
            label8.Name = "label8";
            label8.Size = new Size(86, 25);
            label8.TabIndex = 7;
            label8.Text = "Hire Date";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(178, 19);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(305, 31);
            textBox6.TabIndex = 8;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(177, 60);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(306, 31);
            textBox7.TabIndex = 9;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(178, 106);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(305, 31);
            textBox8.TabIndex = 10;
            // 
            // textBox9
            // 
            textBox9.Location = new Point(180, 149);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(303, 31);
            textBox9.TabIndex = 11;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(183, 191);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(300, 31);
            textBox10.TabIndex = 12;
            // 
            // textBox11
            // 
            textBox11.Location = new Point(183, 237);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(300, 31);
            textBox11.TabIndex = 13;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(183, 329);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(300, 31);
            dateTimePicker2.TabIndex = 14;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "HR", "IT", "Finance", "Marketing", "Operations" });
            comboBox2.Location = new Point(183, 285);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(300, 33);
            comboBox2.TabIndex = 15;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(606, -6);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(360, 582);
            dataGridView1.TabIndex = 16;
            // 
            // button1
            // 
            button1.Location = new Point(4, 414);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 17;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(120, 415);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 18;
            button2.Text = "Update";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(240, 415);
            button3.Name = "button3";
            button3.Size = new Size(112, 34);
            button3.TabIndex = 19;
            button3.Text = "Delete";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(356, 416);
            button4.Name = "button4";
            button4.Size = new Size(112, 34);
            button4.TabIndex = 20;
            button4.Text = "Load All";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(474, 417);
            button5.Name = "button5";
            button5.Size = new Size(112, 34);
            button5.TabIndex = 21;
            button5.Text = "Clear";
            button5.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            ClientSize = new Size(966, 575);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(comboBox2);
            Controls.Add(dateTimePicker2);
            Controls.Add(textBox11);
            Controls.Add(textBox10);
            Controls.Add(textBox9);
            Controls.Add(textBox8);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
            // This method should be auto-generated by the Windows Forms designer.
            // If you are missing the designer file (Form1.Designer.cs), you need to create it or use the designer in Visual Studio.
            // For now, this stub will prevent the CS0103 error, but you should use the designer for proper initialization.
        }
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
        private TextBox textBox9;
        private TextBox textBox10;
        private TextBox textBox11;
        private DateTimePicker dateTimePicker2;
        private ComboBox comboBox2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}
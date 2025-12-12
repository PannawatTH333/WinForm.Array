namespace WinForm.Array
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] data = textBox1.Lines;
            int[] numbers = new int[data.Length];

            // --- แปลงข้อมูลเป็นตัวเลข ---
            for (int i = 0; i < data.Length; i++)
            {
                if (int.TryParse(data[i], out int number))
                {
                    numbers[i] = number;
                }
                else
                {
                    numbers[i] = 0; // ถ้าแปลงไม่ได้ให้เก็บค่า 0
                }
            }

            // --- คำนวณผลรวม ---
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }

            // --- คำนวณค่าเฉลี่ย ---
            double average = (double)sum / numbers.Length;

            // --- แสดงผล ---
            label2.Text = "จำนวนสมาชิกข้อมูล : " + numbers.Length;
            label3.Text = "ผลรวม : " + sum;
            label4.Text = "ค่าเฉลี่ย : " + average;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string[,] data = new string[5, 3]
            {
                { "ธันวา", "ท็อบ","หนองคาย"},
                { "ณัฐภูมิ", "น็อต","หนองคาย"},
                { "วัชชิระ", "สเน็ค","อุดรธานี"},
                { "ภูริณัฐ", "ทีนนี่","อุดรธานี"},
                { "อินทิรา", "เอ็มมี่","หนองคาย"}
            };
            int row = data.GetLength(0);//หาจำนวนแถว
            //int col = data.GetLength(1); //หาคอลัมน์
            string result = "";
            for (int i = 0; i< row; i++)
            {
                result += "ข้อมูลที่ " + (i + 1) + " : ";
                result += "ชื่อจริง : " + data[i, 0] + ", ";
                result += "ชื่อเล่น : " + data[i, 1] + ", ";
                result += "จังหวัด : " + data[i, 2] + Environment.NewLine;
            }
            MessageBox.Show(result, "ข้อมูลใน Array 2 ,มิติ");
        }
    }
}

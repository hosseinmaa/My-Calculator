using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MyCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            //    string input = txtNumber.Text.Replace(" ", ""); // حذف فاصله‌ها اگر بود

            //    int result = 0;              // متغیر نتیجه نهایی

            //    int currentNumber = 0;       // عددی که داریم می‌سازیم

            //    char lastOperator = '+';     // عملگر قبلی، اول با + شروع می‌کنیم



            //    for (int i = 0; i < input.Length; i++)

            //    {

            //        char c = input[i];
            //        int.Parse(c.ToString());



            //        // اگر کاراکتر یک عدد بود

            //        if (c >= '0' && c <= '9')

            //        {

            //            // ساخت عدد: عدد قبلی ضرب در 10 به علاوه رقم فعلی (بدون Parse)

            //            currentNumber = currentNumber * 10 + (c - '0');

            //        }



            //        // اگر عملگر دیدیم یا به آخر رشته رسیدیم

            //        if (c == '+' || c == '-' || i == input.Length - 1)

            //        {

            //            // بسته به عملگر قبلی عدد را به نتیجه اضافه یا کم می‌کنیم

            //            if (lastOperator == '+')

            //            {

            //                result += currentNumber;

            //            }

            //            else if (lastOperator == '-')

            //            {

            //                result -= currentNumber;

            //            }



            //            lastOperator = c;     // عملگر جدید را ذخیره می‌کنیم

            //            currentNumber = 0;    // عدد فعلی را صفر می‌کنیم برای عدد بعدی

            //        }

            //    }



            //    MessageBox.Show("نتیجه: " + result);


            //}
            string input = txtNumber.Text.Replace(" ", ""); // حذف فاصله‌ها
            int result = 0;              // نتیجه نهایی
            string currentNumberStr = ""; // عدد فعلی به صورت رشته
            char lastOperator = '+';     // عملگر قبلی
          
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                // اگر کاراکتر عدد بود
                if (char.IsDigit(c))
                {
                    currentNumberStr += c;
                }

                // اگر عملگر دیدیم یا آخر رشته رسیدیم
                if (c == '+' || c == '-' || i == input.Length - 1)
                {
                    int currentNumber = 0;
                    int.TryParse(currentNumberStr, out currentNumber); // تبدیل رشته به عدد

                    if (lastOperator == '+')
                        result += currentNumber;
                    else if (lastOperator == '-')
                        result -= currentNumber;

                    lastOperator = c; // ذخیره عملگر جدید
                    currentNumberStr = ""; // پاک کردن عدد فعلی
                }
            }

            txtShowNum.Text = result.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
    
}

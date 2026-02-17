using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomeWork
{
    public partial class Form1 : Form
    {
        string history = "", number1 = "", number2 = "";
        string isOprator = "";
        bool usedOprator = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void n1_btn_Click(object sender, EventArgs e)
        {
            string output = num_view.Text;
            string result = output + "1";
            num_view.Text = result;
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void n2_btn_Click(object sender, EventArgs e)
        {
            string output = num_view.Text;
            string result = output + "2";
            num_view.Text = result;
        }

        private void n3_btn_Click(object sender, EventArgs e)
        {
            string output = num_view.Text;
            string result = output + "3";
            num_view.Text = result;
        }

        private void n4_btn_Click(object sender, EventArgs e)
        {
            string output = num_view.Text;
            string result = output + "4";
            num_view.Text = result;
        }

        private void n5_btn_Click(object sender, EventArgs e)
        {
            string output = num_view.Text;
            string result = output + "5";
            num_view.Text = result;
        }

        private void n6_btn_Click(object sender, EventArgs e)
        {
            string output = num_view.Text;
            string result = output + "6";
            num_view.Text = result;
        }

        private void n7_btn_Click(object sender, EventArgs e)
        {
            string output = num_view.Text;
            string result = output + "7";
            num_view.Text = result;
        }

        private void n8_btn_Click(object sender, EventArgs e)
        {
            string output = num_view.Text;
            string result = output + "8";
            num_view.Text = result;
        }

        private void n9_btn_Click(object sender, EventArgs e)
        {
            string output = num_view.Text;
            string result = output + "9";
            num_view.Text = result;
        }

        private void zero_btn_Click(object sender, EventArgs e)
        {
            string output = num_view.Text;
            string result = output + "0";
            num_view.Text = result;
        }

        private void dot_btn_Click(object sender, EventArgs e)
        {
            string output = num_view.Text;
            string result = output + ".";
            num_view.Text = result;
        }

        private void beazafe_btn_Click(object sender, EventArgs e)
        {
            if (usedOprator == false)
            {
                string output = num_view.Text;
                string result = output + "+";
                num_view.Text = result;
                usedOprator = true;
            }
            else
            {
                foreach (char item in num_view.Text)
                {
                    if (item == '×')
                    {
                        isOprator = "*";
                    }
                    else if (item == '+')
                    {
                        isOprator = "+";
                    }
                    else if (item == '-')
                    {
                        isOprator = "-";
                    }
                    else if (item == '÷')
                    {
                        isOprator = "/";
                    }
                    else
                    {
                        if (isOprator != "")
                        {
                            number2 += item;
                        }
                        else
                        {
                            number1 += item;
                        }
                    }
                }

                if (isOprator == "+")
                {
                    history += $"{number1} + {number2} = {double.Parse(number1) + double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) + double.Parse(number2)).ToString();
                    num_view.Text = result+"+";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "-")
                {
                    history += $"{number1} - {number2} = {double.Parse(number1) - double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) - double.Parse(number2)).ToString();
                    num_view.Text = result + "+";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "/")
                {
                    history += $"{number1} ÷ {number2} = {double.Parse(number1) / double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) / double.Parse(number2)).ToString();
                    num_view.Text = result + "+";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "*")
                {
                    history += $"{number1} × {number2} = {double.Parse(number1) * double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) * double.Parse(number2)).ToString();
                    num_view.Text = result + "+";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
            }
        }

        private void menha_btn_Click(object sender, EventArgs e)
        {
            if (usedOprator == false)
            {
                string output = num_view.Text;
                string result = output + "-";
                num_view.Text = result;
                usedOprator = true;
            }
            else
            {
                foreach (char item in num_view.Text)
                {
                    if (item == '×')
                    {
                        isOprator = "*";
                    }
                    else if (item == '+')
                    {
                        isOprator = "+";
                    }
                    else if (item == '-')
                    {
                        isOprator = "-";
                    }
                    else if (item == '÷')
                    {
                        isOprator = "/";
                    }
                    else
                    {
                        if (isOprator != "")
                        {
                            number2 += item;
                        }
                        else
                        {
                            number1 += item;
                        }
                    }
                }

                if (isOprator == "+")
                {
                    history += $"{number1} + {number2} = {double.Parse(number1) + double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) + double.Parse(number2)).ToString();
                    num_view.Text = result + "-";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "-")
                {
                    history += $"{number1} - {number2} = {double.Parse(number1) - double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) - double.Parse(number2)).ToString();
                    num_view.Text = result + "-";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "/")
                {
                    history += $"{number1} ÷ {number2} = {double.Parse(number1) / double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) / double.Parse(number2)).ToString();
                    num_view.Text = result + "-";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "*")
                {
                    history += $"{number1} × {number2} = {double.Parse(number1) * double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) * double.Parse(number2)).ToString();
                    num_view.Text = result + "-";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
            }
        }

        private void zarbdar_btn_Click(object sender, EventArgs e)
        {
            if (usedOprator == false)
            {
                string output = num_view.Text;
                string result = output + "×";
                num_view.Text = result;
                usedOprator = true;
            }
            else
            {
                foreach (char item in num_view.Text)
                {
                    if (item == '×')
                    {
                        isOprator = "*";
                    }
                    else if (item == '+')
                    {
                        isOprator = "+";
                    }
                    else if (item == '-')
                    {
                        isOprator = "-";
                    }
                    else if (item == '÷')
                    {
                        isOprator = "/";
                    }
                    else
                    {
                        if (isOprator != "")
                        {
                            number2 += item;
                        }
                        else
                        {
                            number1 += item;
                        }
                    }
                }

                if (isOprator == "+")
                {
                    history += $"{number1} + {number2} = {double.Parse(number1) + double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) + double.Parse(number2)).ToString();
                    num_view.Text = result + "×";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "-")
                {
                    history += $"{number1} - {number2} = {double.Parse(number1) - double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) - double.Parse(number2)).ToString();
                    num_view.Text = result + "×";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "/")
                {
                    history += $"{number1} ÷ {number2} = {double.Parse(number1) / double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) / double.Parse(number2)).ToString();
                    num_view.Text = result + "×";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "*")
                {
                    history += $"{number1} × {number2} = {double.Parse(number1) * double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) * double.Parse(number2)).ToString();
                    num_view.Text = result + "×";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
            }
        }

        private void taghsim_btn_Click(object sender, EventArgs e)
        {
            if (usedOprator == false)
            {
                string output = num_view.Text;
                string result = output + "÷";
                num_view.Text = result;
                usedOprator = true;
            }
            else
            {
                foreach (char item in num_view.Text)
                {
                    if (item == '×')
                    {
                        isOprator = "*";
                    }
                    else if (item == '+')
                    {
                        isOprator = "+";
                    }
                    else if (item == '-')
                    {
                        isOprator = "-";
                    }
                    else if (item == '÷')
                    {
                        isOprator = "/";
                    }
                    else
                    {
                        if (isOprator != "")
                        {
                            number2 += item;
                        }
                        else
                        {
                            number1 += item;
                        }
                    }
                }

                if (isOprator == "+")
                {
                    history += $"{number1} + {number2} = {double.Parse(number1) + double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) + double.Parse(number2)).ToString();
                    num_view.Text = result + "÷";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "-")
                {
                    history += $"{number1} - {number2} = {double.Parse(number1) - double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) - double.Parse(number2)).ToString();
                    num_view.Text = result + "÷";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "/")
                {
                    history += $"{number1} ÷ {number2} = {double.Parse(number1) / double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) / double.Parse(number2)).ToString();
                    num_view.Text = result + "÷";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
                else if (isOprator == "*")
                {
                    history += $"{number1} × {number2} = {double.Parse(number1) * double.Parse(number2)}\n";
                    history_lbl.Text = history;
                    string result = (double.Parse(number1) * double.Parse(number2)).ToString();
                    num_view.Text = result + "÷";
                    number2 = "";
                    number1 = "";
                    isOprator = "";
                }
            }
        }

        private void ce_btn_Click(object sender, EventArgs e)
        {
            history_lbl.Text = "";
            history = "";
        }

        private void c_btn_Click(object sender, EventArgs e)
        {
            num_view.Text = "";
        }

        private void mosavi_btn_Click(object sender, EventArgs e)
        {
            usedOprator = false;
            foreach (char item in num_view.Text)
            {
                if (item == '×')
                {
                    isOprator = "*";
                }
                else if (item == '+')
                {
                    isOprator = "+";
                }
                else if (item == '-')
                {
                    isOprator = "-";
                }
                else if (item == '÷')
                {
                    isOprator = "/";
                }
                else
                {
                    if (isOprator != "")
                    {
                        number2 += item;
                    }
                    else
                    {
                        number1 += item;
                    }
                }
            }

            if (isOprator == "+")
            {
                history += $"{number1} + {number2} = {double.Parse(number1) + double.Parse(number2)}\n";
                history_lbl.Text = history;
                num_view.Text = (double.Parse(number1) + double.Parse(number2)).ToString();
                number2 = "";
                number1 = "";
                isOprator = "";
            }
            else if (isOprator == "-")
            {
                history += $"{number1} - {number2} = {double.Parse(number1) - double.Parse(number2)}\n";
                history_lbl.Text = history;
                num_view.Text = (double.Parse(number1) - double.Parse(number2)).ToString();
                number2 = "";
                number1 = "";
                isOprator = "";
            }
            else if (isOprator == "*")
            {
                history += $"{number1} × {number2} = {double.Parse(number1) * double.Parse(number2)}\n";
                history_lbl.Text = history;
                num_view.Text = (double.Parse(number1) * double.Parse(number2)).ToString();
                number2 = "";
                number1 = "";
                isOprator = "";
            }
            else if (isOprator == "/")
            {
                history += $"{number1} ÷ {number2} = {double.Parse(number1) / double.Parse(number2)}\n";
                history_lbl.Text = history;
                num_view.Text = (double.Parse(number1) / double.Parse(number2)).ToString();
                number2 = "";
                number1 = "";
                isOprator = "";
            }
        }
    }
}

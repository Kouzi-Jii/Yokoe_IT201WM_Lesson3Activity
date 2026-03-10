using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Yokoe_IT201WM_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string[] programs = {
                "BS Information Technology",
                "BS Computer Engineering",
                "BS Electrical Engineering",
                "BS Computer Science",
                "BS Mechanical Engineering",
                "BS Industrial Engineering"
        };
        string[] YearLevel = { "1st Year", "2nd Year", "3rd Year", "4th Year" };
        string[] Scholarships = { "JPL Scholarship", "Alumni Discount", "Sibling Discount" };
        string[] MOP = { "Installment" };
        public const int lecturefee = 1500;
        public const int laboratoryfee = 2500;
        public const int ciscolabfee = 4500;
        public const int exambookletfee = 450;
        public const int sapfee = 2000;
        public const int downpayment = 8000;
        public static string MoP = "Installment";

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i < 8; i++)
            {
                dataGridView1.Rows.Add(i.ToString());
            }
            cmbPro.Items.AddRange(programs);
            cmbYL.Items.AddRange(YearLevel);
            cmbSchol.Items.AddRange(Scholarships);
            cmbMode.Items.AddRange(MOP);
            InitializeScheduleBindings();
            UpdateAllScheduleGridRows();
        }

        private void InitializeScheduleBindings()
        {
            // arrays of controls for each column; index 0 -> row 0 (course 1)
            TextBox[] cc = { txtCC1, txtCC2, txtCC3, txtCC4, txtCC5, txtCC6, txtCC7 };
            TextBox[] sec = { txtSec1, txtSec2, txtSec3, txtSec4, txtSec5, txtSec6, txtSec7 };
            TextBox[] desc = { txtDesc1, txtDesc2, txtDesc3, txtDesc4, txtDesc5, txtDesc6, txtDesc7 };
            TextBox[] lec = { txtLec1, txtLec2, txtLec3, txtLec4, txtLec5, txtLec6, txtLec7 };
            TextBox[] lab = { txtLab1, txtLab2, txtLab3, txtLab4, txtLab5, txtLab6, txtLab7 };
            TextBox[] cred = { txtCred1, txtCred2, txtCred3, txtCred4, txtCred5, txtCred6, txtCred7 };
            TextBox[] time = { txtTime1, txtTime2, txtTime3, txtTime4, txtTime5, txtTime6, txtTime7 };
            TextBox[] day = { txtDay1, txtDay2, txtDay3, txtDay4, txtDay5, txtDay6, txtDay7 };
            TextBox[] room = { txtRoom1, txtRoom2, txtRoom3, txtRoom4, txtRoom5, txtRoom6, txtRoom7 };

            for (int i = 0; i < 7; i++)
            {
                int idx = i; 
                cc[i].TextChanged += (s, e) => UpdateScheduleRow(idx);
                sec[i].TextChanged += (s, e) => UpdateScheduleRow(idx);
                desc[i].TextChanged += (s, e) => UpdateScheduleRow(idx);
                lec[i].TextChanged += (s, e) =>
                {
                
                    int lecUnit = int.TryParse(lec[idx].Text, out lecUnit) ? lecUnit : 0;
                    int labUnit = int.TryParse(lab[idx].Text, out labUnit) ? labUnit : 0;
                    cred[idx].Text = (lecUnit + labUnit).ToString();
                    UpdateScheduleRow(idx);
                };
                lab[i].TextChanged += (s, e) =>
                {
                    int lecUnit = int.TryParse(lec[idx].Text, out lecUnit) ? lecUnit : 0;
                    int labUnit = int.TryParse(lab[idx].Text, out labUnit) ? labUnit : 0;
                    cred[idx].Text = (lecUnit + labUnit).ToString();
                    UpdateScheduleRow(idx);
                };
                cred[i].TextChanged += (s, e) =>
                {
                    // update total credits when any cred cell changes
                    UpdateScheduleRow(idx);
                    // recalculate total cred units
                    CalculateTotalCredUnit(txtCred1, txtCred2, txtCred3, txtCred4, txtCred5, txtCred6, txtCred7, txtTotalCred);
                };
                time[i].TextChanged += (s, e) => UpdateScheduleRow(idx);
                day[i].TextChanged += (s, e) => UpdateScheduleRow(idx);
                room[i].TextChanged += (s, e) => UpdateScheduleRow(idx);
            }
        }

        private void UpdateAllScheduleGridRows()
        {
            for (int i = 0; i < 7; i++)
            {
                UpdateScheduleRow(i);
            }
        }

        private void UpdateScheduleRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dataGridView1.Rows.Count) return;
            var row = dataGridView1.Rows[rowIndex];
            // columns: 0=index,1=cc,2=sec,3=Desc,4=Lec,5=Lab,6=Cred,7=T,8=D,9=R
            // safe-guard for nulls
            row.Cells[1].Value = GetTextSafeByIndex(rowIndex, 0);
            row.Cells[2].Value = GetTextSafeByIndex(rowIndex, 1);
            row.Cells[3].Value = GetTextSafeByIndex(rowIndex, 2);
            row.Cells[4].Value = GetTextSafeByIndex(rowIndex, 3);
            row.Cells[5].Value = GetTextSafeByIndex(rowIndex, 4);
            row.Cells[6].Value = GetTextSafeByIndex(rowIndex, 5);
            row.Cells[7].Value = GetTextSafeByIndex(rowIndex, 6);
            row.Cells[8].Value = GetTextSafeByIndex(rowIndex, 7);
            row.Cells[9].Value = GetTextSafeByIndex(rowIndex, 8);
        }

        private string GetTextSafeByIndex(int rowIndex, int columnIndex)
        {
            // Map columnIndex to the corresponding textbox control value
            switch (columnIndex)
            {
                case 0: return GetCC(rowIndex);
                case 1: return GetSec(rowIndex);
                case 2: return GetDesc(rowIndex);
                case 3: return GetLec(rowIndex);
                case 4: return GetLab(rowIndex);
                case 5: return GetCred(rowIndex);
                case 6: return GetTime(rowIndex);
                case 7: return GetDay(rowIndex);
                case 8: return GetRoom(rowIndex);
                default: return string.Empty;
            }
        }
        private string GetCC(int i)
        {
            switch (i)
            {
                case 0: return txtCC1.Text;
                case 1: return txtCC2.Text;
                case 2: return txtCC3.Text;
                case 3: return txtCC4.Text;
                case 4: return txtCC5.Text;
                case 5: return txtCC6.Text;
                case 6: return txtCC7.Text;
                default: return string.Empty;
            }
        }
        private string GetSec(int i)
        {
            switch (i)
            {
                case 0: return txtSec1.Text;
                case 1: return txtSec2.Text;
                case 2: return txtSec3.Text;
                case 3: return txtSec4.Text;
                case 4: return txtSec5.Text;
                case 5: return txtSec6.Text;
                case 6: return txtSec7.Text;
                default: return string.Empty;
            }
        }
        private string GetDesc(int i)
        {
            switch (i)
            {
                case 0: return txtDesc1.Text;
                case 1: return txtDesc2.Text;
                case 2: return txtDesc3.Text;
                case 3: return txtDesc4.Text;
                case 4: return txtDesc5.Text;
                case 5: return txtDesc6.Text;
                case 6: return txtDesc7.Text;
                default: return string.Empty;
            }
        }
        private string GetLec(int i)
        {
            switch (i)
            {
                case 0: return txtLec1.Text;
                case 1: return txtLec2.Text;
                case 2: return txtLec3.Text;
                case 3: return txtLec4.Text;
                case 4: return txtLec5.Text;
                case 5: return txtLec6.Text;
                case 6: return txtLec7.Text;
                default: return string.Empty;
            }
        }
        private string GetLab(int i)
        {
            switch (i)
            {
                case 0: return txtLab1.Text;
                case 1: return txtLab2.Text;
                case 2: return txtLab3.Text;
                case 3: return txtLab4.Text;
                case 4: return txtLab5.Text;
                case 5: return txtLab6.Text;
                case 6: return txtLab7.Text;
                default: return string.Empty;
            }
        }
        private string GetCred(int i)
        {
            switch (i)
            {
                case 0: return txtCred1.Text;
                case 1: return txtCred2.Text;
                case 2: return txtCred3.Text;
                case 3: return txtCred4.Text;
                case 4: return txtCred5.Text;
                case 5: return txtCred6.Text;
                case 6: return txtCred7.Text;
                default: return string.Empty;
            }
        }
        private string GetTime(int i)
        {
            switch (i)
            {
                case 0: return txtTime1.Text;
                case 1: return txtTime2.Text;
                case 2: return txtTime3.Text;
                case 3: return txtTime4.Text;
                case 4: return txtTime5.Text;
                case 5: return txtTime6.Text;
                case 6: return txtTime7.Text;
                default: return string.Empty;
            }
        }
        private string GetDay(int i)
        {
            switch (i)
            {
                case 0: return txtDay1.Text;
                case 1: return txtDay2.Text;
                case 2: return txtDay3.Text;
                case 3: return txtDay4.Text;
                case 4: return txtDay5.Text;
                case 5: return txtDay6.Text;
                case 6: return txtDay7.Text;
                default: return string.Empty;
            }
        }
        private string GetRoom(int i)
        {
            switch (i)
            {
                case 0: return txtRoom1.Text;
                case 1: return txtRoom2.Text;
                case 2: return txtRoom3.Text;
                case 3: return txtRoom4.Text;
                case 4: return txtRoom5.Text;
                case 5: return txtRoom6.Text;
                case 6: return txtRoom7.Text;
                default: return string.Empty;
            }
        }

        private void tbLecUnit1_TextChanged(object sender, EventArgs e)
        {
            int lecUnit1 = int.TryParse(txtLec1.Text, out lecUnit1) ? lecUnit1 : 0;
            int labUnit1 = int.TryParse(txtLab1.Text, out labUnit1) ? labUnit1 : 0;
            txtCred1.Text = (lecUnit1 + labUnit1).ToString();
        }

        private void tbLabUnit1_TextChanged(object sender, EventArgs e)
        {
            int lecUnit1 = int.TryParse(txtLec1.Text, out lecUnit1) ? lecUnit1 : 0;
            int labUnit1 = int.TryParse(txtLab1.Text, out labUnit1) ? labUnit1 : 0;
            txtCred1.Text = (lecUnit1 + labUnit1).ToString();
        }

        private void tbLecUnit2_TextChanged(object sender, EventArgs e)
        {
            int lecUnit2 = int.TryParse(txtLec2.Text, out lecUnit2) ? lecUnit2 : 0;
            int labUnit2 = int.TryParse(txtLab2.Text, out labUnit2) ? labUnit2 : 0;
            txtCred2.Text = (lecUnit2 + labUnit2).ToString();
        }

        private void tbLabUnit2_TextChanged(object sender, EventArgs e)
        {
            int lecUnit2 = int.TryParse(txtLec2.Text, out lecUnit2) ? lecUnit2 : 0;
            int labUnit2 = int.TryParse(txtLab2.Text, out labUnit2) ? labUnit2 : 0;
            txtCred2.Text = (lecUnit2 + labUnit2).ToString();
        }

        private void tbLecUnit3_TextChanged(object sender, EventArgs e)
        {
            int lecUnit3 = int.TryParse(txtLec3.Text, out lecUnit3) ? lecUnit3 : 0;
            int labUnit3 = int.TryParse(txtLab3.Text, out labUnit3) ? labUnit3 : 0;
            txtCred3.Text = (lecUnit3 + labUnit3).ToString();
        }

        private void tbLabUnit3_TextChanged(object sender, EventArgs e)
        {
            int lecUnit3 = int.TryParse(txtLec3.Text, out lecUnit3) ? lecUnit3 : 0;
            int labUnit3 = int.TryParse(txtLab3.Text, out labUnit3) ? labUnit3 : 0;
            txtCred3.Text = (lecUnit3 + labUnit3).ToString();
        }

        private void tbLecUnit4_TextChanged(object sender, EventArgs e)
        {
            int lecUnit4 = int.TryParse(txtLec4.Text, out lecUnit4) ? lecUnit4 : 0;
            int labUnit4 = int.TryParse(txtLab4.Text, out labUnit4) ? labUnit4 : 0;
            txtCred4.Text = (lecUnit4 + labUnit4).ToString();
        }

        private void tbLabUnit4_TextChanged(object sender, EventArgs e)
        {
            int lecUnit4 = int.TryParse(txtLec4.Text, out lecUnit4) ? lecUnit4 : 0;
            int labUnit4 = int.TryParse(txtLab4.Text, out labUnit4) ? labUnit4 : 0;
            txtCred4.Text = (lecUnit4 + labUnit4).ToString();
        }

        private void tbLecUnit5_TextChanged(object sender, EventArgs e)
        {
            int lecUnit5 = int.TryParse(txtLec5.Text, out lecUnit5) ? lecUnit5 : 0;
            int labUnit5 = int.TryParse(txtLab5.Text, out labUnit5) ? labUnit5 : 0;
            txtCred5.Text = (lecUnit5 + labUnit5).ToString();
        }

        private void tbLabUnit5_TextChanged(object sender, EventArgs e)
        {
            int lecUnit5 = int.TryParse(txtLec5.Text, out lecUnit5) ? lecUnit5 : 0;
            int labUnit5 = int.TryParse(txtLab5.Text, out labUnit5) ? labUnit5 : 0;
            txtCred5.Text = (lecUnit5 + labUnit5).ToString();
        }

        private void tbLecUnit6_TextChanged(object sender, EventArgs e)
        {
            int lecUnit6 = int.TryParse(txtLec6.Text, out lecUnit6) ? lecUnit6 : 0;
            int labUnit6 = int.TryParse(txtLab6.Text, out labUnit6) ? labUnit6 : 0;
            txtCred6.Text = (lecUnit6 + labUnit6).ToString();
        }

        private void tbLabUnit6_TextChanged(object sender, EventArgs e)
        {
            int lecUnit6 = int.TryParse(txtLec6.Text, out lecUnit6) ? lecUnit6 : 0;
            int labUnit6 = int.TryParse(txtLab6.Text, out labUnit6) ? labUnit6 : 0;
            txtCred6.Text = (lecUnit6 + labUnit6).ToString();
        }

        private void tbLecUnit7_TextChanged(object sender, EventArgs e)
        {
            int lecUnit7 = int.TryParse(txtLec7.Text, out lecUnit7) ? lecUnit7 : 0;
            int labUnit7 = int.TryParse(txtLab7.Text, out labUnit7) ? labUnit7 : 0;
            txtCred7.Text = (lecUnit7 + labUnit7).ToString();
        }

        private void tbLabUnit7_TextChanged(object sender, EventArgs e)
        {
            int lecUnit7 = int.TryParse(txtLec7.Text, out lecUnit7) ? lecUnit7 : 0;
            int labUnit7 = int.TryParse(txtLab7.Text, out labUnit7) ? labUnit7 : 0;
            txtCred7.Text = (lecUnit7 + labUnit7).ToString();
        }

        public static void CalculateTotalCredUnit(TextBox tbCredUnit1, TextBox tbCredUnit2, TextBox tbCredUnit3, TextBox tbCredUnit4, TextBox tbCredUnit5, TextBox tbCredUnit6, TextBox tbCredUnit7, TextBox tbTotalCredUnit)
        {
            int totalCredUnit = 0;
            totalCredUnit += int.TryParse(tbCredUnit1.Text, out int credUnit1) ? credUnit1 : 0;
            totalCredUnit += int.TryParse(tbCredUnit2.Text, out int credUnit2) ? credUnit2 : 0;
            totalCredUnit += int.TryParse(tbCredUnit3.Text, out int credUnit3) ? credUnit3 : 0;
            totalCredUnit += int.TryParse(tbCredUnit4.Text, out int credUnit4) ? credUnit4 : 0;
            totalCredUnit += int.TryParse(tbCredUnit5.Text, out int credUnit5) ? credUnit5 : 0;
            totalCredUnit += int.TryParse(tbCredUnit6.Text, out int credUnit6) ? credUnit6 : 0;
            totalCredUnit += int.TryParse(tbCredUnit7.Text, out int credUnit7) ? credUnit7 : 0;
            tbTotalCredUnit.Text = totalCredUnit.ToString();
        }

        private void tbCredUnit1_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(txtCred1, txtCred2, txtCred3, txtCred4, txtCred5, txtCred6, txtCred7, txtTotalCred);
        }

        private void tbCredUnit2_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(txtCred1, txtCred2, txtCred3, txtCred4, txtCred5, txtCred6, txtCred7, txtTotalCred);
        }

        private void tbCredUnit3_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(txtCred1, txtCred2, txtCred3, txtCred4, txtCred5, txtCred6, txtCred7, txtTotalCred);
        }

        private void tbCredUnit4_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(txtCred1, txtCred2, txtCred3, txtCred4, txtCred5, txtCred6, txtCred7, txtTotalCred);
        }

        private void tbCredUnit5_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(txtCred1, txtCred2, txtCred3, txtCred4, txtCred5, txtCred6, txtCred7, txtTotalCred);
        }

        private void tbCredUnit6_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(txtCred1, txtCred2, txtCred3, txtCred4, txtCred5, txtCred6, txtCred7, txtTotalCred);
        }

        private void tbCredUnit7_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalCredUnit(txtCred1, txtCred2, txtCred3, txtCred4, txtCred5, txtCred6, txtCred7, txtTotalCred);
        }

        private void btnComputeFees_Click(object sender, EventArgs e)
        {
            int totalLecUnits = 0;
            totalLecUnits += int.TryParse(txtLec1.Text, out int lecUnit1) ? lecUnit1 : 0;
            totalLecUnits += int.TryParse(txtLec2.Text, out int lecUnit2) ? lecUnit2 : 0;
            totalLecUnits += int.TryParse(txtLec3.Text, out int lecUnit3) ? lecUnit3 : 0;
            totalLecUnits += int.TryParse(txtLec4.Text, out int lecUnit4) ? lecUnit4 : 0;
            totalLecUnits += int.TryParse(txtLec5.Text, out int lecUnit5) ? lecUnit5 : 0;
            totalLecUnits += int.TryParse(txtLec6.Text, out int lecUnit6) ? lecUnit6 : 0;
            totalLecUnits += int.TryParse(txtLec7.Text, out int lecUnit7) ? lecUnit7 : 0;

            int totaltuitionfee = totalLecUnits * lecturefee;
            txtTotTuitionFee.Text = totaltuitionfee.ToString();

            int totalLabUnits = 0;
            totalLabUnits += int.TryParse(txtLab1.Text, out int labUnit1) ? labUnit1 : 0;
            totalLabUnits += int.TryParse(txtLab2.Text, out int labUnit2) ? labUnit2 : 0;
            totalLabUnits += int.TryParse(txtLab3.Text, out int labUnit3) ? labUnit3 : 0;
            totalLabUnits += int.TryParse(txtLab4.Text, out int labUnit4) ? labUnit4 : 0;
            totalLabUnits += int.TryParse(txtLab5.Text, out int labUnit5) ? labUnit5 : 0;
            totalLabUnits += int.TryParse(txtLab6.Text, out int labUnit6) ? labUnit6 : 0;
            totalLabUnits += int.TryParse(txtLab7.Text, out int labUnit7) ? labUnit7 : 0;

            int comLabFee = totalLabUnits * laboratoryfee;
            txtComlabFee.Text = comLabFee.ToString();

            txtSAPFee.Text = sapfee.ToString();
            txtCiscoLabFee.Text = ciscolabfee.ToString();
            txtExambookletFee.Text = exambookletfee.ToString();

            int totalOthFee = comLabFee + sapfee + ciscolabfee + exambookletfee;
            txtTotalOthFee.Text = totalOthFee.ToString();

            txtMiscFee.Text = totalOthFee.ToString();

            int totaltuitionandfees = totaltuitionfee + totalOthFee;
            txtTotTuitionAndFees.Text = totaltuitionandfees.ToString();

            txtMOP.Text = cmbMode.SelectedItem?.ToString() ?? MoP;
            txtInsCharge.Text = "0";
            txtDP.Text = downpayment.ToString();

            double beforeinstallmentdivision = totaltuitionandfees - downpayment;
            double afterinstallmentdivision = beforeinstallmentdivision / 3;
            double firstinstallment = Math.Round(afterinstallmentdivision, 1);
            double secondinstallment = Math.Round(afterinstallmentdivision, 1);
            double thirdinstallment = beforeinstallmentdivision - (firstinstallment + secondinstallment);
            txt1stINS.Text = firstinstallment.ToString();
            txt2ndINS.Text = secondinstallment.ToString();
            txt3rdINS.Text = thirdinstallment.ToString();
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClearStudentInformation_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in groupBox1.Controls)
            {
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Clear();
                }
                else if (ctrl is ComboBox)
                {
                    ((ComboBox)ctrl).SelectedIndex = -1;
                }
            }
        }

        private void btnClearScheduleOfCourses_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 2; i++)
            {
                foreach (Control ctrl in groupBox2.Controls)
                {
                    if (ctrl is TextBox)
                    {
                        ((TextBox)ctrl).Clear();
                    }
                }
            }
            txtCC1.Focus();
        }

       
        private void cmbPro_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        private void textBox65_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox80_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox63_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox47_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void textBox30_TextChanged(object sender, EventArgs e)
        {
          
        }

        private void textBox42_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void btnComp_Click(object sender, EventArgs e)
        {
            // call main compute method
            btnComputeFees_Click(sender, e);
        }

        private void btnCLRStuInfo_Click(object sender, EventArgs e)
        {
            btnClearStudentInformation_Click(sender, e);
        }

        private void btnCLRSched_Click(object sender, EventArgs e)
        {
            btnClearScheduleOfCourses_Click(sender, e);
        }
    }
}
